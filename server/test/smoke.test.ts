// End-to-end smoke test: behaves like the client for getSvrList/loginWeb and a framed request1010 over TCP.
import { test, after } from 'node:test';
import assert from 'node:assert/strict';
import net from 'node:net';

process.env.MT_USERCENTER_PORT = '18819';
process.env.MT_GAME_PORT = '18820';
process.env.MT_LOG_FRAMES = '0';
process.env.MT_DATA_DIR ??= (await import('node:fs')).mkdtempSync((await import('node:path')).join((await import('node:os')).tmpdir(), 'mt-smoke-'));

const { startUsercenter } = await import('../src/usercenter.ts');
const { startGame, on } = await import('../src/game.ts');
const { Lv1Msg, msgType } = await import('../src/proto.ts');

on(1010, (s, _r, hdr) => s.send(1010, { serverTime: '1234567890123' }, { uid: hdr.uid }));
const uc = startUsercenter();
const gs = startGame();
after(() => {
  uc.close();
  gs.close();
});

async function post(path: string, data: object) {
  const r = await fetch(`http://127.0.0.1:18819/usercenter/${path}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
    body: new URLSearchParams({ data: JSON.stringify(data) }).toString(),
  });
  assert.equal(r.status, 200);
  return r.json();
}

test('getSvrList returns one server', async () => {
  const j = await post('getSvrList', { gameid: 20035, version: '2.1', channel: 'x', phoneUuid: 'p', language: 'en' });
  assert.equal(j.svrlist.length, 1);
  assert.equal(j.svrlist[0].status, 1);
});

test('loginWeb returns game endpoint and stable userId', async () => {
  const a = await post('loginWeb', { uuid: 'device-a' });
  const b = await post('loginWeb', { uuid: 'device-a' });
  assert.equal(a.code, 1);
  assert.equal(a.userId, b.userId);
  assert.ok(a.ip && a.port);
});

test('TCP frame round-trip (request1010 -> response1010, uid echoed)', async () => {
  const req = msgType('request', 1010)!;
  const env = Lv1Msg.encode(
    Lv1Msg.fromObject({ fields: { uid: '777', cmdid: 1010 }, lv2Msg: req.encode(req.fromObject({ serverTime: '1' })).finish() }),
  ).finish();
  const frame = Buffer.alloc(4 + env.length);
  frame.writeInt32BE(frame.length, 0);
  Buffer.from(env).copy(frame, 4);

  const reply: Buffer = await new Promise((resolve, reject) => {
    const s = net.connect(18820, '127.0.0.1', () => {
      // send in two pieces to exercise reassembly
      s.write(frame.subarray(0, 3));
      setTimeout(() => s.write(frame.subarray(3)), 20);
    });
    let buf = Buffer.alloc(0);
    s.on('data', (c) => {
      buf = Buffer.concat([buf, c]);
      if (buf.length >= 4 && buf.length >= buf.readInt32BE(0)) {
        s.end();
        resolve(buf);
      }
    });
    s.on('error', reject);
  });
  assert.equal(reply.readInt32BE(0), reply.length);
  const out = Lv1Msg.toObject(Lv1Msg.decode(reply.subarray(4)), { longs: String }) as {
    fields: { uid: string; cmdid: number };
    lv2Msg: Uint8Array;
  };
  assert.equal(out.fields.cmdid, 1010);
  assert.equal(out.fields.uid, '777');
  const res = msgType('response', 1010)!;
  assert.equal(String((res.toObject(res.decode(out.lv2Msg), { longs: String }) as { serverTime: string }).serverTime), '1234567890123');
});

test('lenientJson handles unescaped client JSON', async () => {
  const { lenientJson } = await import('../src/usercenter.ts');
  const j = lenientJson('{"uuid":"","svrId":1,"debugInfo":"line1\nline2 "quoted" end","token":"x"}');
  assert.equal(j.svrId, 1);
  assert.equal(j.uuid, '');
  assert.equal(j.token, 'x');
});

test('sessions: only the token loginWeb issued opens that user', async () => {
  const { checkSession } = await import('../src/accounts.ts');
  const a = await post('loginWeb', { uuid: 'device-b' });
  const other = await post('loginWeb', { uuid: 'device-c' });
  assert.notEqual(a.userId, other.userId);
  assert.ok(checkSession(a.userId, a.loginToken));
  assert.ok(!checkSession(other.userId, a.loginToken)); // someone else's token
  assert.ok(!checkSession(a.userId, `dev-${a.userId}`)); // the old dev token
  assert.ok(!checkSession(a.userId, ''));
});
