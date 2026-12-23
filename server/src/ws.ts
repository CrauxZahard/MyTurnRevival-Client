// WebSocket transport for the game socket (production, M5). The client's native shim (client/native/) carries the game's
// TCP byte stream as binary WebSocket messages to wss://myturn.eclip5e.com/ws; Cloudflare terminates TLS and the tunnel
// forwards to this listener (LAN only, MT_WS_PORT, default 10822). Every binary/continuation payload is fed to the same frame
// handler as the TCP port (game.ts openSession), so message boundaries don't matter; server frames go out as one binary
// message each. Plain RFC 6455, no extensions (permessage-deflate is not offered, so clients won't use it).
// The player's address is CF-Connecting-IP when the peer is local/private (the tunnel), like the usercenter.
import http from 'node:http';
import crypto from 'node:crypto';
import type { Duplex } from 'node:stream';
import { config } from './config.ts';
import { log } from './log.ts';
import { openSession, type Conn } from './game.ts';
import { clientIp } from './usercenter.ts';

const GUID = '258EAFA5-E914-47DA-95CA-C5AB0DC85B11';
const IDLE_MS = 5 * 60_000; // same as the TCP socket timeout

/** One WebSocket frame header + payload (server frames are never masked). */
export function wsFrame(opcode: number, payload: Buffer): Buffer {
  const n = payload.length;
  const head = n < 126 ? Buffer.alloc(2) : n < 65536 ? Buffer.alloc(4) : Buffer.alloc(10);
  head[0] = 0x80 | opcode;
  if (n < 126) head[1] = n;
  else if (n < 65536) { head[1] = 126; head.writeUInt16BE(n, 2); }
  else { head[1] = 127; head.writeBigUInt64BE(BigInt(n), 2); }
  return Buffer.concat([head, payload]);
}

function reject(socket: Duplex, status: string) {
  socket.end(`HTTP/1.1 ${status}\r\nConnection: close\r\nContent-Length: 0\r\n\r\n`);
}

function onUpgrade(req: http.IncomingMessage, socket: Duplex, head: Buffer) {
  const url = (req.url ?? '').split('?')[0];
  const key = req.headers['sec-websocket-key'];
  if (url !== config.wsPath || String(req.headers.upgrade).toLowerCase() !== 'websocket' || typeof key !== 'string'
    || Buffer.from(key, 'base64').length !== 16 || req.headers['sec-websocket-version'] !== '13') {
    return reject(socket, '400 Bad Request');
  }
  const accept = crypto.createHash('sha1').update(key + GUID).digest('base64');
  socket.write(`HTTP/1.1 101 Switching Protocols\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Accept: ${accept}\r\n\r\n`);

  const ip = clientIp(req);
  let destroyed = false;
  let closeSent = false;
  const conn: Conn = {
    write: (data) => { if (!destroyed) socket.write(wsFrame(2, data)); },
    destroy: () => {
      if (destroyed) return;
      destroyed = true;
      if (!closeSent) { closeSent = true; socket.write(wsFrame(8, Buffer.from([0x03, 0xe8]))); } // 1000 normal closure
      socket.end();
      setTimeout(() => socket.destroy(), 2000).unref?.();
    },
    get destroyed() { return destroyed || socket.destroyed; },
  };
  const s = openSession(conn, ip, `${ip} (ws via ${String(req.socket.remoteAddress ?? '').replace(/^::ffff:/, '')})`);
  if (!s) return;
  if ('setNoDelay' in socket) (socket as unknown as { setNoDelay(v: boolean): void }).setNoDelay(true);
  let idle = setTimeout(() => conn.destroy(), IDLE_MS);

  let buf = head.length ? Buffer.from(head) : Buffer.alloc(0);
  const limit = config.maxFrame + 16;
  socket.on('data', (chunk: Buffer) => {
    buf = buf.length ? Buffer.concat([buf, chunk]) : chunk;
    clearTimeout(idle);
    idle = setTimeout(() => conn.destroy(), IDLE_MS);
    while (buf.length >= 2) {
      const op = buf[0] & 0x0f;
      const masked = (buf[1] & 0x80) !== 0;
      let len = buf[1] & 0x7f;
      let off = 2;
      if (len === 126) { if (buf.length < 4) return; len = buf.readUInt16BE(2); off = 4; }
      else if (len === 127) {
        if (buf.length < 10) return;
        const big = buf.readBigUInt64BE(2);
        if (big > BigInt(limit)) { log.warn(`ws ${ip}: message of ${big} B, closing`); return conn.destroy(); }
        len = Number(big);
        off = 10;
      }
      if (len > limit) { log.warn(`ws ${ip}: message of ${len} B, closing`); return conn.destroy(); }
      if (!masked) { log.warn(`ws ${ip}: unmasked client frame, closing`); return conn.destroy(); } // RFC 6455 5.1
      if (buf.length < off + 4 + len) return;
      const mask = buf.subarray(off, off + 4);
      const payload = Buffer.from(buf.subarray(off + 4, off + 4 + len));
      for (let i = 0; i < payload.length; i++) payload[i] ^= mask[i & 3];
      buf = buf.subarray(off + 4 + len);
      if (op === 0 || op === 2) s.feed(payload); // binary / continuation: game byte stream
      else if (op === 8) { closeSent = true; socket.write(wsFrame(8, payload.subarray(0, 2))); return conn.destroy(); }
      else if (op === 9) socket.write(wsFrame(10, payload)); // ping -> pong
      else if (op === 10) { /* pong */ }
      else { log.warn(`ws ${ip}: opcode ${op} not supported, closing`); return conn.destroy(); } // text frames: not ours
    }
  });
  socket.on('close', () => { destroyed = true; clearTimeout(idle); s.closed(); });
  socket.on('error', (e: Error) => log.warn(`ws ${ip}: ${e.message}`));
}

export function startWs() {
  const server = http.createServer((_req, res) => { res.writeHead(426, { Upgrade: 'websocket' }); res.end(); });
  server.on('upgrade', onUpgrade);
  server.listen(config.wsPort, config.wsHost, () => log.info(`game WebSocket listening on ${config.wsHost}:${config.wsPort}${config.wsPath}`));
  return server;
}
