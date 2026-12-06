// The game's Link Account window (linkwindow.ts) against a fake Penumbra and a temp data dir.
// Usage (from server/): npx tsx tools/test_link_window.ts
//   1. 9110 state of a fresh save: not linked
//   2. 9111 token -> website linkConfirm while the game is disconnected (it is in the background): linked anyway, the result is
//      handed out once with the next 9110, with the Penumbra name
//   3. a used / unknown token is refused
//   4. a played phone of the same Penumbra user: "choose"; 9110 shows both saves; 9113 choice 1 keeps the linked save
//   5. another played phone: 9113 choice 2 keeps the phone's save; a second 9113 has nothing to choose
//   6. login screen (preLink, no save on the phone): a new Penumbra user -> the phone's save id is made and linked, no guest
//      save before; the first login gets that id, the name shows once the save exists
//   7. login screen, no save on the phone, the Penumbra user has a save -> the phone plays it from its first login
//   8. login screen on a phone that already plays: the same rules as in the game (here: choose)
import http from 'node:http';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import assert from 'node:assert/strict';

const fake = http.createServer((req, res) => {
  const m = /^Bearer tok-(\d+)$/.exec(String(req.headers.authorization ?? ''));
  if (!req.url?.startsWith('/api/userinfo.php') || !m) return res.writeHead(401).end('{}');
  res.writeHead(200, { 'Content-Type': 'application/json' }).end(JSON.stringify({ user: { id: Number(m[1]), username: `user${m[1]}`, role: 'user' }, app: '000016' }));
}).listen(0);
await new Promise((r) => fake.once('listening', r));
process.env.MT_PENUMBRA_URL = `http://127.0.0.1:${(fake.address() as { port: number }).port}`;
process.env.MT_PENUMBRA_APP_ID = '000016';
process.env.MT_DATA_DIR = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-linkwin-'));

const { deviceAccount } = await import('../src/accounts.ts');
const { getOrCreatePlayer, savePlayer } = await import('../src/players.ts');
const { sessions } = await import('../src/game.ts');
const { CD } = await import('../src/link.ts');
const { accountApi } = await import('../src/account.ts');
const { linkState, newLinkToken, chooseFor, newDeviceLinkToken, deviceLinkState } = await import('../src/linkwindow.ts');
const { deviceUserOf, accountOfPenumbra } = await import('../src/accounts.ts');
const { arenaOf } = await import('../src/arena.ts');

type Sess = { id: number; userId: number; ip: string; socket: unknown; send: (id: number, body: unknown) => void; pushed: unknown[] };
const live = new Map<number, Sess>();
function phone(device: string, played: boolean, online = true) {
  const userId = deviceAccount(device);
  const p = getOrCreatePlayer(userId, { uuid: device, deviceUuid: device, nickname: `${device}-save` });
  if (played) { p.playerLv = 9; arenaOf(p).winBattleCount = 30; }
  savePlayer(p);
  if (online) {
    const s: Sess = { id: userId, userId, ip: '10.0.0.5', socket: { write() {}, destroy() {}, destroyed: false }, pushed: [], send(id, body) { this.pushed.push([id, body]); } };
    sessions.add(s as never);
    live.set(userId, s);
  }
  return userId;
}
const offline = (userId: number) => { const s = live.get(userId); if (s) sessions.delete(s as never); };
const confirm = async (token: string, bearer = 'tok-42') => (await accountApi('linkConfirm', bearer, { token })) as { status: number; body: any };

try {
  // 1
  const a = phone('winA', true);
  assert.equal(linkState(a).linked, 0);
  assert.equal(linkState(a).result, 0);

  // 2: the game went to the background (disconnected) while the player signs in
  const t = newLinkToken(a);
  offline(a);
  const r = await confirm(t);
  assert.equal(r.status, 200);
  assert.equal(r.body.result, CD.linked);
  const st = linkState(a);
  assert.equal(st.linked, 1);
  assert.equal(st.penumbraName, 'user42');
  assert.equal(st.result, CD.linked, 'the window gets the result it missed');
  assert.equal(linkState(a).result, 0, '... only once');

  // 3
  assert.equal((await confirm(t)).status, 410, 'a token works once');
  assert.equal((await confirm('nope')).status, 410);
  assert.equal((await confirm(newLinkToken(a), 'bad')).status, 401);

  // 4: same Penumbra user on a played phone -> choose in the game
  const c = phone('winC', true);
  const rc = await confirm(newLinkToken(c));
  assert.equal(rc.body.result, CD.choose);
  assert.deepEqual(live.get(c)!.pushed.at(-1), [9112, { result: CD.choose, username: 'user42' }], 'connected: pushed at once');
  const sc = linkState(c);
  assert.equal(sc.pending, 1);
  assert.equal(sc.pendLinked!.userId, a);
  assert.equal(sc.pendDevice!.userId, c);
  assert.equal(chooseFor(c, 1).ok, 1, 'keep the linked save');
  assert.equal(deviceAccount('winC'), a, 'phone C now plays the linked save');
  assert.equal(linkState(c).pending, 0);

  // 5: another played phone keeps its own save
  const d = phone('winD', true);
  assert.equal((await confirm(newLinkToken(d))).body.result, CD.choose);
  assert.equal(chooseFor(d, 2).ok, 1, "keep the phone's save");
  assert.equal(linkState(d).linked, 1);
  assert.equal(linkState(d).penumbraName, 'user42');
  for (const ph of ['winA', 'winC', 'winD']) assert.equal(deviceAccount(ph), d, `${ph} follows the account`);
  assert.equal(chooseFor(d, 1).ok, 0, 'nothing left to choose');

  // 6: a new player links on the login screen with a new Penumbra account
  const t6 = newDeviceLinkToken('winE');
  assert.equal(deviceLinkState(t6).result, 0, 'waiting');
  assert.equal(deviceUserOf('winE'), undefined, 'no guest save made by asking');
  const r6 = await confirm(t6, 'tok-77');
  assert.equal(r6.body.result, CD.linked);
  const e = deviceUserOf('winE')!;
  assert.ok(e, 'the save id is made at the link');
  assert.equal(accountOfPenumbra(77), e);
  assert.deepEqual(deviceLinkState(t6), { result: CD.linked, username: 'user77' });
  assert.equal(deviceAccount('winE'), e, 'the first login (loginWeb) gets the linked id');
  phone('winE', false); // the first login makes the save
  assert.equal(linkState(e).linked, 1);
  assert.equal(linkState(e).penumbraName, 'user77', 'the name is kept once the save exists');
  assert.equal((await confirm(t6, 'tok-77')).status, 410, 'one-time');

  // 7: a returning player on a new phone: no save made, the linked one is played
  const t7 = newDeviceLinkToken('winF');
  assert.equal((await confirm(t7, 'tok-77')).body.result, CD.switched);
  assert.equal(deviceAccount('winF'), e, 'the new phone plays the linked save');
  assert.equal(deviceLinkState(t7).result, CD.switched);

  // 8: a phone that already plays a save of its own -> as linking in the game
  phone('winG', true);
  const g = deviceUserOf('winG')!;
  const t8 = newDeviceLinkToken('winG');
  assert.equal((await confirm(t8, 'tok-77')).body.result, CD.choose);
  assert.equal(linkState(g).pending, 1, 'the choice waits in Settings -> Link Account');
  assert.equal(deviceLinkState('nope').result, -1, 'unknown token');

  console.log('link window: state, offline confirm, one-time result, tokens, both choices, login-screen links: all checks passed');
} finally {
  fake.closeAllConnections();
  fake.close();
  // let the event loop drain (process.exit right after fetch() trips a libuv assertion on Windows)
  setTimeout(() => process.exit(process.exitCode ?? 0), 200);
}
