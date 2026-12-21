// Log out (usercenter logout, accounts.ts logoutDevice) and the profile's "Highest" rank (arena.ts profileArenaRecords).
// Usage (from server/): npx tsx tools/test_logout.ts
//   1. an unlinked save is refused (2): it would be lost; a wrong token / device / user is refused (1)
//   2. a linked save: the phone forgets it, its session ends, the Penumbra link stays, other phones of the save keep playing
//   3. the phone's next loginWeb without a link gets a new save; the login-screen link brings the old save back
//   4. the profile shows the season's best tier and points, not the current ones
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import assert from 'node:assert/strict';

process.env.MT_DATA_DIR = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-logout-'));
const acc = await import('../src/accounts.ts');
const { getOrCreatePlayer, savePlayer, loadPlayer } = await import('../src/players.ts');
const { loadConfigs } = await import('../src/cfg.ts');
const { newDeviceLinkToken, confirmFor } = await import('../src/linkwindow.ts');
const { profileArenaRecords, rankOf, applyResult, STANDARD } = await import('../src/arena.ts');
loadConfigs?.();

// 1. unlinked
const a = acc.deviceAccount('phoneA');
getOrCreatePlayer(a, 'phoneA');
const tokA = acc.newSession(a);
assert.equal(acc.logoutDevice('phoneA', a, tokA), 2, 'unlinked save refused');
assert.equal(acc.logoutDevice('phoneA', a, 'nope'), 1, 'wrong token');
assert.equal(acc.logoutDevice('phoneX', a, tokA), 1, 'device not on this save');
assert.equal(acc.logoutDevice('phoneA', a + 1, tokA), 1, 'other user');
assert.equal(acc.deviceUserOf('phoneA'), a);

// 2. linked, with a second phone on the same save
acc.linkPenumbra(501, a);
acc.moveDevice('phoneB', a);
const tokB = acc.newSession(a);
const tokA2 = acc.newSession(a);
assert.equal(acc.logoutDevice('phoneA', a, tokA2), 0, 'linked save logs out');
assert.equal(acc.deviceUserOf('phoneA'), undefined, 'phone A forgot the save');
assert.equal(acc.checkSession(a, tokA2), false, 'its session ended');
assert.equal(acc.checkSession(a, tokB), true, 'phone B keeps playing');
assert.equal(acc.deviceUserOf('phoneB'), a);
assert.equal(acc.accountOfPenumbra(501), a, 'the Penumbra link stays');
assert.ok(loadPlayer(a), 'the save is untouched');

// 3. the login-screen link brings it back
const t = newDeviceLinkToken('phoneA');
const r = confirmFor({ id: 501, username: 'user501' }, t);
assert.equal(r.body.result, 160491, 'switched to the linked save');
assert.equal(acc.deviceUserOf('phoneA'), a);
// without a link, a logged-out phone gets a new save
assert.equal(acc.logoutDevice('phoneA', a, acc.newSession(a)), 0);
assert.notEqual(acc.deviceAccount('phoneA'), a, 'a start without link is a new save');

// 4. profile: all-time best
const p = loadPlayer(a)!;
const rec = rankOf(p, STANDARD);
Object.assign(rec, { score: 20, maxScore: 70 });
savePlayer(p);
const shown = profileArenaRecords(loadPlayer(a)!, STANDARD)[0];
assert.equal(shown.score, 70, 'best points of this season');
assert.ok(shown.segment > rankOf(loadPlayer(a)!, STANDARD).rank, 'best tier above the current one');
// a season change keeps it (the record is moved to last month and rolled over by rankOf)
const q = loadPlayer(a)!;
const rq = rankOf(q, STANDARD);
Object.assign(rq, { season: '202611', score: 40, maxScore: 75 });
const after = rankOf(q, STANDARD);
assert.equal(after.score, 0, 'new season starts at 0');
assert.equal(after.best, 75, 'the old season peak is kept');
assert.equal(profileArenaRecords(q, STANDARD)[0].score, 75, 'profile shows the all-time best');
// later wins past it raise it; the archived final score of an older season counts too
q.arena!.modes!['5'].score = 0;
applyResult(q, STANDARD, true, true);
assert.equal(profileArenaRecords(q, STANDARD, 80)[0].score, 80, 'archived season score');
Object.assign(rankOf(q, STANDARD), { score: 90 });
applyResult(q, STANDARD, true, true);
assert.ok(rankOf(q, STANDARD).best! > 90, 'a new peak raises best');
console.log('test_logout: all passed');
process.exit(0);
