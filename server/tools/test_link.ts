// Penumbra link flows and the website account API, against a fake Penumbra (no real accounts) and a temp data dir.
// Usage (from server/): npx tsx tools/test_link.ts
//   1. first link: guest save -> linked
//   2. new phone with a brand-new save: switches to the linked save at once
//   3. phone with a played save: "choose on the website" (160494); account API shows both saves
//   4. choice "keep": the phone moves to the linked save, its own save is detached
//   5. again with another played phone, choice "device": the account moves to that phone's save, every device follows
//   6. account / globalStats / auth errors
import http from 'node:http';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import assert from 'node:assert/strict';

// fake Penumbra: token "tok-<id>" -> user <id>, issued to our app
const fake = http.createServer((req, res) => {
  const m = /^Bearer tok-(\d+)$/.exec(String(req.headers.authorization ?? ''));
  if (!req.url?.startsWith('/api/userinfo.php') || !m) return res.writeHead(401).end('{}');
  res.writeHead(200, { 'Content-Type': 'application/json' }).end(JSON.stringify({ user: { id: Number(m[1]), username: `user${m[1]}`, role: 'user' }, app: '000016' }));
}).listen(0);
await new Promise((r) => fake.once('listening', r));
process.env.MT_PENUMBRA_URL = `http://127.0.0.1:${(fake.address() as { port: number }).port}`;
process.env.MT_PENUMBRA_APP_ID = '000016';
process.env.MT_DATA_DIR = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-link-'));
process.env.MT_ADMIN_TOKEN = 'test-token-0123456789abcdefghij';

const { deviceAccount } = await import('../src/accounts.ts');
const { getOrCreatePlayer, savePlayer, loadPlayer } = await import('../src/players.ts');
const { sessions } = await import('../src/game.ts');
const { receiveCdKey, CD } = await import('../src/link.ts');
const { accountApi } = await import('../src/account.ts');
const { arenaOf } = await import('../src/arena.ts');

const IP = '10.0.0.9';
/** A phone: its device save, a live game session (receiveCdKey needs one from the same address). */
function phone(device: string, played: boolean) {
  const userId = deviceAccount(device);
  const p = getOrCreatePlayer(userId, { uuid: device, deviceUuid: device, nickname: `${device}-save` });
  if (played) { p.playerLv = 7; arenaOf(p).stars = 120; arenaOf(p).winBattleCount = 12; }
  savePlayer(p);
  const destroyed = { v: false };
  sessions.add({ id: userId, userId, ip: IP, socket: { write() {}, destroy() { destroyed.v = true; }, get destroyed() { return destroyed.v; } }, send() {} });
  return userId;
}
const api = (name: string, token = 'tok-42', body: Record<string, unknown> = {}) => accountApi(name, token, body) as Promise<{ status: number; body: any }>;
const code = async (token = 'tok-42') => (await api('linkCode', token)).body.code as string;
const redeem = async (userId: number, token = 'tok-42') => receiveCdKey({ userId, cdKeyCode: await code(token) }, IP).code;
const deviceSaveOf = (device: string) => deviceAccount(device);

try {
  // 1. first link
  const a = phone('phoneA', true);
  assert.equal((await api('account')).body.save, null);
  assert.equal(await redeem(a), CD.linked);
  assert.equal((await api('account')).body.save.userId, a);
  assert.equal(await redeem(a), CD.linked, 'same save again: just "linked"');

  // 2. new phone, fresh save -> switches at once
  const b = phone('phoneB', false);
  assert.equal(await redeem(b), CD.switched);
  assert.equal(deviceSaveOf('phoneB'), a);

  // 3. played phone -> choose on the website
  const c = phone('phoneC', true);
  assert.equal(await redeem(c), CD.choose);
  assert.equal(deviceSaveOf('phoneC'), c, 'nothing changes before the choice');
  const acc = (await api('account')).body;
  assert.equal(acc.pending.linked.userId, a);
  assert.equal(acc.pending.device.userId, c);
  assert.equal(acc.pending.device.level, 7);

  // 4. keep the linked save
  assert.equal((await api('linkResolve', 'tok-42', { choice: 'keep' })).body.save.userId, a);
  assert.equal(deviceSaveOf('phoneC'), a, 'phone C now plays the linked save');
  assert.equal((await api('account')).body.pending, null);
  assert.equal((await api('linkResolve', 'tok-42', { choice: 'keep' })).status, 409, 'nothing left to resolve');

  // 5. another played phone, take the phone's save
  const d = phone('phoneD', true);
  assert.equal(await redeem(d), CD.choose);
  assert.equal((await api('linkResolve', 'tok-42', { choice: 'bogus' })).status, 400);
  assert.equal((await api('linkResolve', 'tok-42', { choice: 'device' })).body.save.userId, d);
  assert.equal((await api('account')).body.save.userId, d, 'account moved to phone D\'s save');
  for (const ph of ['phoneA', 'phoneB', 'phoneC', 'phoneD']) assert.equal(deviceSaveOf(ph), d, `${ph} follows the account`);
  assert.equal((await api('account')).body.devices, 4);
  const detached = JSON.parse(fs.readFileSync(path.join(process.env.MT_DATA_DIR!, 'accounts.json'), 'utf8')).detached;
  assert.ok(detached[String(c)] && detached[String(a)], 'both left-behind saves are recorded as detached');
  assert.ok(loadPlayer(a) && loadPlayer(c), 'detached saves stay on disk');

  // 6. a save linked to someone else is protected; a second Penumbra user can't take it
  const e = phone('phoneE', true);
  assert.equal(await redeem(e, 'tok-77'), CD.linked, 'user 77 links phone E');
  // user 42 redeems on phone E: E's save belongs to user 77, so phone E just switches to 42's save (nothing lost)
  assert.equal(await redeem(e, 'tok-42'), CD.switched);
  assert.equal((await api('account', 'tok-77')).body.save.userId, e, "user 77's save is untouched");

  assert.equal((await api('account', 'nope')).status, 401);
  assert.equal((await api('linkResolve', 'nope', { choice: 'keep' })).status, 401);
  const g = (await api('globalStats', '')).body;
  assert.equal(typeof g.players, 'number');
  assert.ok(Array.isArray(g.leaderboard) && g.leaderboard.length >= 1, 'played saves appear on the leaderboard');
  assert.equal((await api('webConfig', '')).body.appId, '000016');
  // 7. admin: list detached saves, restore one (swap back)
  const { handleAdmin } = await import('../src/admin.ts');
  const srv = http.createServer(handleAdmin).listen(0);
  await new Promise((r) => srv.once('listening', r));
  const admin = async (method: string, p: string, body?: unknown) => (await fetch(`http://127.0.0.1:${(srv.address() as { port: number }).port}/usercenter/admin${p}`,
    { method, headers: { Authorization: `Bearer ${process.env.MT_ADMIN_TOKEN}`, 'Content-Type': 'application/json' }, body: body ? JSON.stringify(body) : undefined })).json();
  const list = await admin('GET', '/api/detached');
  assert.deepEqual(list.map((x: { userId: number }) => x.userId).sort(), [a, c].sort());
  assert.equal(list.find((x: { userId: number }) => x.userId === c).current, d);
  assert.deepEqual(await admin('POST', '/api/detached/restore', { userId: c }), { ok: true, replaced: d });
  assert.equal((await api('account')).body.save.userId, c, 'account 42 plays save C again');
  for (const ph of ['phoneA', 'phoneB', 'phoneC', 'phoneD']) assert.equal(deviceSaveOf(ph), c, `${ph} follows the restore`);
  const after = (await admin('GET', '/api/detached')).map((x: { userId: number }) => x.userId).sort();
  assert.deepEqual(after, [a, d].sort(), 'C is back, D is detached now');
  assert.ok((await admin('POST', '/api/detached/restore', { userId: 123 })).error);
  // 8. staff button: role in the account answer
  assert.equal((await api('account', 'tok-77')).body.staff, null);
  assert.deepEqual(await admin('POST', '/api/staff', { id: 77, name: 'Mod', role: 'moderator' }), { ok: true });
  assert.equal((await api('account', 'tok-77')).body.staff, 'moderator');
  srv.close();
  console.log('link flows + account API + admin restore + staff role: all checks passed');
} finally {
  fake.close();
  process.exit(process.exitCode ?? 0);
}
