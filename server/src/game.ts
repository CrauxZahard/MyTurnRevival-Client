// TCP game server: framing + Lv1Msg envelope + dispatch (docs/PROTOCOL.md §2).
// Frame: [int32 BE length incl. these 4 bytes][Lv1Msg protobuf]. Lv1Msg.lv2Msg = Protocol.requestNNNN / responseNNNN.
import net from 'node:net';
import { config } from './config.ts';
import { log } from './log.ts';
import { AddField, Lv1Msg, msgType, type Header } from './proto.ts';

/** A client connection: the raw TCP socket (local dev) or a WebSocket carrying the same byte stream (ws.ts, production). */
export interface Conn {
  write(data: Buffer): void;
  destroy(): void;
  readonly destroyed: boolean;
}

export interface Session {
  id: number;
  userId: number;
  socket: Conn;
  /** Client address (TCP peer, or the CF-Connecting-IP the WebSocket bridge trusted). */
  ip: string;
  /** The loginWeb token this session logged in with (revoked when another device takes over). */
  token?: string;
  /** When this session last opened a screen that can start a crystal purchase (pay.ts requires a recent one). */
  lastShopAt?: number;
  send(cmdid: number, body: Record<string, unknown>, opts?: { uid?: Header['uid']; errcode?: number }): void;
}

export type Handler = (s: Session, req: Record<string, unknown>, hdr: Header) => void;
const handlers = new Map<number, Handler>();
export const on = (cmdid: number, h: Handler) => handlers.set(cmdid, h);
/** Tests only: the registered handler of a request (tools/test_task_triggers.ts). */
export const handlerForTest = (cmdid: number) => handlers.get(cmdid);

export function encodeFrame(cmdid: number, body: Record<string, unknown>, uid: Header['uid'] = 0, errcode = 0): Buffer {
  const t = msgType('response', cmdid);
  const lv2 = t ? t.encode(t.fromObject(body)).finish() : new Uint8Array();
  const env = Lv1Msg.encode(
    Lv1Msg.fromObject({
      fields: { uid, pyrid: 0, errcode, secretkey: 0, cmdid, iszip: false, tm: Math.floor(Date.now() / 1000) },
      lv2Msg: lv2,
    }),
  ).finish();
  const frame = Buffer.alloc(4 + env.length);
  frame.writeInt32BE(4 + env.length, 0);
  Buffer.from(env).copy(frame, 4);
  return frame;
}

let nextId = 1;
/** Requests allowed before the TCP login (request1002) succeeded: time sync and the login itself. */
const PRE_LOGIN = new Set([1001, 1002, 1010]);
const perIp = new Map<string, number>();
const MAX_CONN_PER_IP = Number(process.env.MT_MAX_CONN_PER_IP ?? 8);
/** Token bucket per connection: RATE frames/s sustained, BURST at once; a client far above it is disconnected. */
const RATE = 30;
const BURST = 120;
/** Open connections (pushes from outside a request, e.g. a crystal payment arriving over HTTP). */
export const sessions = new Set<Session>();
/** The logged-in connection of a user, if any. */
export const sessionOf = (userId: number) => [...sessions].find((x) => x.userId === userId);

/**
 * Start a session on a connection. The transport feeds received bytes (any chunking) to `feed` and calls `closed` once.
 * Returns null when the address already has too many connections (the connection is destroyed).
 */
export function openSession(conn: Conn, ip: string, peer: string): { feed(chunk: Buffer): void; closed(): void } | null {
  if ((perIp.get(ip) ?? 0) >= MAX_CONN_PER_IP) {
    log.warn(`too many connections from ${ip}, refused`);
    conn.destroy();
    return null;
  }
  perIp.set(ip, (perIp.get(ip) ?? 0) + 1);
  const sess: Session = {
    id: nextId++,
    userId: 0,
    ip,
    socket: conn,
    send(cmdid, body, opts = {}) {
      const f = encodeFrame(cmdid, body, opts.uid ?? 0, opts.errcode ?? 0);
      if (config.logFrames) log.game(`#${sess.id} -> response${cmdid} ${cmdid === 1112 ? `(${(body.srvevents as unknown[] | undefined)?.length ?? 0} events)` : JSON.stringify(body).slice(0, 600)}`);
      // Refusals are what players see as "unknown error": log them even when frames are not logged (production).
      if (opts.errcode) log.game(`#${sess.id} user ${sess.userId} -> response${cmdid} errcode ${opts.errcode}`);
      if (!conn.destroyed) conn.write(f);
    },
  };
  log.game(`#${sess.id} connected from ${peer}`);
  sessions.add(sess);
  let buf = Buffer.alloc(0);
  // not logged in after 30 s: drop the connection
  const loginTimer = setTimeout(() => { if (!sess.userId) conn.destroy(); }, 30_000);
  let tokens = BURST;
  let last = Date.now();
  let done = false;
  return {
    feed(chunk) {
      if (done) return;
      buf = buf.length ? Buffer.concat([buf, chunk]) : chunk;
      if (buf.length > config.maxFrame + 4) {
        log.warn(`#${sess.id} receive buffer over ${config.maxFrame} B, closing`);
        conn.destroy();
        return;
      }
      while (buf.length >= 4) {
        const len = buf.readInt32BE(0);
        if (len < 4 || len > config.maxFrame) {
          log.warn(`#${sess.id} bad frame length ${len}, closing`);
          conn.destroy();
          return;
        }
        if (buf.length < len) break;
        const payload = buf.subarray(4, len);
        buf = buf.subarray(len);
        const now = Date.now();
        tokens = Math.min(BURST, tokens + ((now - last) / 1000) * RATE);
        last = now;
        if (--tokens < -BURST) {
          log.warn(`#${sess.id} (user ${sess.userId}) flooding, closing`);
          conn.destroy();
          return;
        }
        if (tokens < 0) continue; // over the rate: drop the frame
        handleFrame(sess, payload);
      }
    },
    closed() {
      if (done) return;
      done = true;
      clearTimeout(loginTimer);
      perIp.set(ip, (perIp.get(ip) ?? 1) - 1);
      if (!perIp.get(ip)) perIp.delete(ip);
      sessions.delete(sess);
      log.game(`#${sess.id} closed`);
    },
  };
}

/** Plain TCP game server (local development; production clients come through ws.ts). */
export function startGame() {
  const server = net.createServer((socket) => {
    const ip = String(socket.remoteAddress ?? '').replace(/^::ffff:/, '');
    const s = openSession(socket, ip, `${socket.remoteAddress}:${socket.remotePort}`);
    if (!s) return;
    socket.setNoDelay(true);
    socket.setTimeout(5 * 60_000, () => socket.destroy());
    socket.on('data', (chunk) => s.feed(chunk));
    socket.on('close', () => s.closed());
    socket.on('error', (e) => log.warn(`game socket ${ip}: ${e.message}`));
  });
  server.listen(config.gamePort, () => log.info(`game server listening on :${config.gamePort}`));
  return server;
}

function handleFrame(sess: Session, payload: Buffer) {
  let env: { fields?: Header; lv2Msg?: Uint8Array };
  try {
    env = Lv1Msg.toObject(Lv1Msg.decode(payload), { longs: String, defaults: true }) as typeof env;
  } catch (e) {
    log.warn(`#${sess.id} undecodable envelope (${payload.length} B): ${payload.subarray(0, 32).toString('hex')}`);
    return;
  }
  const hdr = (env.fields ?? AddField.toObject(AddField.create(), { defaults: true })) as Header;
  const t = msgType('request', hdr.cmdid);
  let req: Record<string, unknown> = {};
  if (t && env.lv2Msg?.length) {
    try {
      req = t.toObject(t.decode(env.lv2Msg), { longs: String, defaults: false });
    } catch {
      log.warn(`#${sess.id} request${hdr.cmdid}: body does not decode`);
    }
  }
  if (config.logFrames) log.game(`#${sess.id} <- request${hdr.cmdid} uid=${hdr.uid} ${JSON.stringify(req)}`);
  if (!sess.userId && !PRE_LOGIN.has(hdr.cmdid)) {
    log.warn(`#${sess.id} request${hdr.cmdid} before login, ignored`);
    return;
  }
  // screens from which the patched SDK pay call can start: shop pages (1605 ty 15, 1711, 1741, 1712), the Set (2061),
  // and the purchase confirm click (1618 stepId 202)
  if ([1711, 1741, 1712, 2061].includes(hdr.cmdid) || (hdr.cmdid === 1605 && (req as { ty?: number }).ty === 15)
    || (hdr.cmdid === 1618 && (req as { stepId?: number }).stepId === 202)) sess.lastShopAt = Date.now();
  const h = handlers.get(hdr.cmdid);
  if (!h) {
    log.warn(`#${sess.id} no handler for request${hdr.cmdid}`);
    return;
  }
  try {
    h(sess, req, hdr);
  } catch (e) {
    log.warn(`#${sess.id} handler ${hdr.cmdid} threw: ${(e as Error).stack}`);
  }
}
