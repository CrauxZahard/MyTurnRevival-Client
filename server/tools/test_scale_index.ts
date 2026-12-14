// Scalability pass (2026-12-14): leaderboards from in-memory player views, coalesced social store writes, compact saves.
// Boards must match a full read of every save from disk (what they did before), follow every change, and never touch saves.
//   npx tsx tools/test_scale_index.ts
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { spawnSync } from 'node:child_process';

const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-scale-'));
process.env.MT_DATA_DIR = tmp;
fs.mkdirSync(path.join(tmp, 'players'), { recursive: true });
const season = (() => { const d = new Date(); return `${d.getUTCFullYear()}${String(d.getUTCMonth() + 1).padStart(2, '0')}`; })();
const base = (id: number, score: number, stars: number, wins: number) => ({
  userId: id, uuid: `u-${id}`, nickname: `P${id}`, signature: '', avatar: '', playerLv: 1, items: [], roles: [], equips: [], lineups: [],
  arena: { stars, starLv: 1, winBattleCount: 0, modes: { 5: { score, rank: 1, maxScore: 0, streak: 0, winBattleCount: 0, season, lastMonthScore: 0, monthRewardSt: 0 } } },
  cards: { 109909: { star: wins, standardWinCount: wins, rankingWinCount: 0 } }, cardStarFix: 1,
});
for (let i = 0; i < 40; i++) {
  const id = 3000000 + i;
  fs.writeFileSync(path.join(tmp, 'players', `${id}.json`), JSON.stringify(base(id, (i * 7) % 11 * 100, i % 5, i % 4), null, 2));
}

const { handlerForTest } = await import('../src/game.ts');
const players = await import('../src/players.ts');
const { loadPlayer, savePlayer, allPlayers, archivePlayer, playerViews, boardVersion } = players;
const { leaderboard, leaderboardPosition, registerRanking } = await import('../src/ranking.ts');
const { registerProfile } = await import('../src/profile.ts');
const { rankOf, arenaOf, STANDARD } = await import('../src/arena.ts');
const { jsonStore, flushStores } = await import('../src/social_store.ts');
registerRanking(); registerProfile();

const checks: [string, boolean][] = [];
const ok = (name: string, cond: boolean) => checks.push([name, cond]);
const call = (cmd: number, userId: number, req: Record<string, unknown>) => {
  let got: any = null;
  handlerForTest(cmd)!({ userId, id: 1, ip: '', send: (_c: number, body: unknown) => { got = body; } } as never, req, { uid: 1 } as never);
  return got;
};
// the old way: every save from disk
const fromDisk = () => allPlayers().map((p) => ({ userId: p.userId, score: rankOf(p, STANDARD).score, star: arenaOf(p).stars }))
  .filter((r) => r.score > 0 || r.star > 0).sort((a, b) => b.score - a.score || b.star - a.star);
const same = () => {
  const a = leaderboard(STANDARD).map((r) => `${r.userId}:${r.score}:${r.star}`).join(',');
  const b = fromDisk().map((r) => `${r.userId}:${r.score}:${r.star}`).join(',');
  return a === b && a.length > 0;
};

ok('board = full read of every save', same());
const first = leaderboard(STANDARD);
ok('second call is the cached board (no rebuild)', leaderboard(STANDARD) === first);
const top = first[0].userId;
ok('leaderboardPosition = index in the board', first.every((r, i) => leaderboardPosition(STANDARD, r.userId) === i + 1) && leaderboardPosition(STANDARD, 1) === 0);

// a save that changes nothing a board shows keeps the cache
let p = loadPlayer(3000005)!;
const ver = boardVersion();
(p as { playerExp?: number }).playerExp = 12345;
savePlayer(p);
ok('save without a board change keeps the version and the cache', boardVersion() === ver && leaderboard(STANDARD) === first);

// score, name, card wins: shown at once
p = loadPlayer(3000005)!;
rankOf(p, STANDARD).score = 99999;
p.nickname = 'Renamed';
savePlayer(p);
ok('a new score moves the player to first place', leaderboard(STANDARD)[0].userId === 3000005 && leaderboardPosition(STANDARD, 3000005) === 1 && same());
ok('a new name shows', leaderboard(STANDARD)[0].nickname.startsWith('Renamed'));
const before = call(3000, 3000005, { rankType: 1, rankId: 109909, month: '-All time' });
p = loadPlayer(3000006)!;
(p as any).cards[109909].standardWinCount = 500;
savePlayer(p);
const after = call(3000, 3000005, { rankType: 1, rankId: 109909, month: '-All time' });
ok(`card board follows card wins (${before.ranks[0]?.userId} -> ${after.ranks[0]?.userId})`, after.ranks[0]?.userId === 3000006 && after.ranks[0]?.score === 500);

// arena overview (1441): the same place as the board
const ov = call(1441, 3000005, {});
ok(`1441 rankOrder ${ov.rankOrder}`, ov.rankOrder === 1);

// new player, archived player
const fresh = base(3000100, 1, 0, 0);
savePlayer(fresh as never);
ok('a new player shows', leaderboard(STANDARD).some((r) => r.userId === 3000100) && same());
archivePlayer(3000005);
ok('an archived player is gone', !leaderboard(STANDARD).some((r) => r.userId === 3000005) && playerViews().every((v) => v.userId !== 3000005) && same());

// views are copies: changing one changes no save; boards never write saves
const file = path.join(tmp, 'players', `${top}.json`);
const text = fs.readFileSync(file, 'utf8');
const v = playerViews().find((x) => x.userId === top)!;
v.nickname = 'hacked';
rankOf(v, STANDARD).season = '200001'; // a season rollover on the view
ok('changing a view changes no save', loadPlayer(top)!.nickname !== 'hacked' && fs.readFileSync(file, 'utf8') === text);

// profile lookup (1012) by uuid and by id
ok('1012 finds by uuid', call(1012, 1, { uuid: 'u-3000007' })?.role?.userId === 3000007);
ok('1012 finds by id', call(1012, 1, { uuid: '3000008' })?.role?.userId === 3000008);
ok('1012 unknown = empty', !call(1012, 1, { uuid: 'nobody' })?.role);

// compact saves, still with a backup
savePlayer(loadPlayer(3000009)!);
const saved = fs.readFileSync(path.join(tmp, 'players', '3000009.json'), 'utf8');
ok('saves are compact JSON and load back', !saved.includes('\n  ') && loadPlayer(3000009)!.userId === 3000009 && fs.existsSync(path.join(tmp, 'players', '3000009.json.bak')));

// coalesced store writes
const sf = path.join(tmp, 'social', 'scaletest.json');
const st = jsonStore<{ n: number }>('scaletest', () => ({ n: 0 }));
for (let i = 1; i <= 5; i++) { st.get().n = i; st.save(); }
ok('a burst of saves is not written at once', !fs.existsSync(sf));
await new Promise((r) => setTimeout(r, 700));
ok('written by the timer with the last value', fs.existsSync(sf) && JSON.parse(fs.readFileSync(sf, 'utf8')).n === 5);
st.get().n = 6; st.save();
flushStores();
ok('flushStores writes at once', JSON.parse(fs.readFileSync(sf, 'utf8')).n === 6);

// a process that exits right after a change still writes it
const child = path.join(tmp, 'child.mts'); // .mts: an ES module outside the package
fs.writeFileSync(child, `process.env.MT_DATA_DIR = ${JSON.stringify(tmp)};
const { jsonStore } = await import(${JSON.stringify(new URL('../src/social_store.ts', import.meta.url).href)});
const s = jsonStore('exittest', () => ({ n: 0 })); s.get().n = 42; s.save(); process.exit(0);\n`);
const res = spawnSync(process.execPath, ['--import', 'tsx', child], { encoding: 'utf8' });
const ef = path.join(tmp, 'social', 'exittest.json');
ok(`exit writes pending changes (exit ${res.status})`, fs.existsSync(ef) && JSON.parse(fs.readFileSync(ef, 'utf8')).n === 42);

for (const [name, good] of checks) console.log(good ? 'ok  ' : 'FAIL', name);
fs.rmSync(tmp, { recursive: true, force: true });
process.exit(checks.every((c) => c[1]) ? 0 : 1);
