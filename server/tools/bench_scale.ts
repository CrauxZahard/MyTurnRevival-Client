// Scalability benchmark: N synthetic saves (copies of a local test save with other ids / scores) in a temp data dir, then times
// the operations whose cost grows with players: loading / saving one save, the leaderboards, a full save scan.
//   npx tsx tools/bench_scale.ts [N=2000] [template=data/players/1000001.json]
// Never point it at live data: it writes only into a fresh temp directory and deletes it afterwards.
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';

const N = Number(process.argv[2]) || 2000;
const template = JSON.parse(fs.readFileSync(process.argv[3] ?? 'data/players/1000001.json', 'utf8'));
const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-bench-'));
process.env.MT_DATA_DIR = tmp;
fs.mkdirSync(path.join(tmp, 'players'), { recursive: true });
for (let i = 0; i < N; i++) {
  const id = 2000000 + i;
  const p = { ...template, userId: id, uuid: `bench-${id}`, nickname: `bench${i}` };
  const modes = { 5: { score: (i * 37) % 3000, season: '' }, 6: { score: (i * 53) % 2000, season: '' } };
  (p as { arena?: unknown }).arena = { ...(template.arena ?? {}), modes: { ...(template.arena?.modes ?? {}), ...modes } };
  fs.writeFileSync(path.join(tmp, 'players', `${id}.json`), JSON.stringify(p, null, 2));
}

const players = await import('../src/players.ts');
const ranking = await import('../src/ranking.ts');

const time = (label: string, reps: number, f: () => unknown) => {
  f(); // warm up
  const t = performance.now();
  for (let i = 0; i < reps; i++) f();
  const ms = (performance.now() - t) / reps;
  console.log(`${label.padEnd(34)} ${ms.toFixed(ms < 1 ? 3 : 1).padStart(9)} ms`);
  return ms;
};

console.log(`${N} saves, ${(fs.readdirSync(path.join(tmp, 'players')).length)} files, template ${(JSON.stringify(template).length / 1024).toFixed(0)} KB`);
const id = 2000000 + Math.floor(N / 2);
time('loadPlayer', 200, () => players.loadPlayer(id));
time('savePlayer', 200, () => players.savePlayer(players.loadPlayer(id)!));
const once = (label: string, f: () => unknown) => { const t = performance.now(); f(); const ms = performance.now() - t; console.log(`${label.padEnd(34)} ${ms.toFixed(1).padStart(9)} ms`); };
const heap = () => { (globalThis as { gc?: () => void }).gc?.(); return (process.memoryUsage().heapUsed / 1048576).toFixed(0); };
const h0 = heap();
once('first board (reads every save once)', () => ranking.leaderboard(5));
console.log(`views: heap ${h0} -> ${heap()} MB`);
time('board, cached', 200, () => ranking.leaderboard(5));
time('place on the board (1441)', 200, () => ranking.leaderboardPosition(5, id));
time('save + board after a score change', 20, () => {
  const p = players.loadPlayer(id)!;
  (p as { arena: { modes: Record<number, { score: number }> } }).arena.modes[5].score++;
  players.savePlayer(p);
  return ranking.leaderboard(5);
});
time('allPlayers (admin only)', 2, () => players.allPlayers());
console.log(`heap ${(process.memoryUsage().heapUsed / 1048576).toFixed(0)} MB, rss ${(process.memoryUsage().rss / 1048576).toFixed(0)} MB`);
fs.rmSync(tmp, { recursive: true, force: true });
