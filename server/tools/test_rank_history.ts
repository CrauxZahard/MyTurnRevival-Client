// Leaderboard past seasons: the month dropdown lists the current season and the saved past ones; a past season's board is the
// final scores of that month (rebuilt from score / lastMonthScore the first time a board is asked for in the new month).
import { allPlayers } from '../src/players.ts';
import { STANDARD, seasonKeyNow, rankOf, type RankRecord } from '../src/arena.ts';
import { seasonBoardForTest, seasonListForTest } from '../src/ranking.ts';
const now = seasonKeyNow();
const y = Number(now.slice(0, 4)), m = Number(now.slice(4));
const prev = m === 1 ? `${y - 1}12` : `${y}${String(m - 1).padStart(2, '0')}`;
// expected: every player's score in the previous season
const want = new Map<number, number>();
for (const p of allPlayers()) {
  const rec = (p as { arena?: { modes?: Record<string, RankRecord> } }).arena?.modes?.[STANDARD];
  if (!rec) continue;
  const v = rec.season === prev ? rec.score : rec.season === now ? rec.lastMonthScore : 0;
  if (v > 0) want.set(p.userId, v);
}
const list = seasonListForTest(STANDARD);
const board = seasonBoardForTest(STANDARD, prev);
const checks: [string, boolean][] = [
  [`dropdown ${list.join(',')} starts with ${now}`, list[0] === now],
  [`previous season ${prev} listed (${want.size} players had points)`, want.size === 0 || list.includes(prev)],
  [`board ${prev}: ${board.length} rows, scores match`, board.length === Math.min(200, want.size) && board.every((r) => want.get(r.userId) === r.score)],
  ['sorted by score', board.every((r, i) => i === 0 || board[i - 1].score >= r.score)],
];
// a player rolling over now does not change the saved board
for (const p of allPlayers().slice(0, 3)) rankOf(p, STANDARD);
checks.push(['saved board stays the same', JSON.stringify(seasonBoardForTest(STANDARD, prev)) === JSON.stringify(board)]);
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);
