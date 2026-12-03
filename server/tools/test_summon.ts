// Summons: the reveal screen (UIDrawCardsLayer) needs exactly one award per pull (it finishes when every award was opened and has
// one orb per pull), so x1 -> 1 award, x10 -> 10; the Fantasy Plume gift comes separately (backAwards). No offered banner may be
// empty (draw tables missing).
import { loadPlayer } from '../src/players.ts';
import { draw, activePools } from '../src/shop.ts';
const base = loadPlayer(Number(process.argv[2]) || 1000015)!;
const checks: [string, boolean][] = [];
for (const { row } of activePools(base)) {
  for (const type of [1, 2]) {
    const counts = new Set<number>();
    let gift = 0;
    for (let i = 0; i < 300; i++) {
      const p = structuredClone(base);
      for (const it of p.items) if ([120608, 120609, 120601, 120610].includes(it.itemid)) it.itemnum = 99999;
      const r = draw(p, Number(row.id), type) as { err: number; awards?: unknown[]; gift?: unknown[] };
      if (r.err) { counts.add(-r.err); continue; }
      counts.add(r.awards!.length);
      // every pull must hold an item (an empty one leaves its orb unopenable)
      if ((r.awards as { award: { originAward?: unknown } }[]).some((x) => !x.award.originAward)) counts.add(0);
      gift += r.gift?.length ?? 0;
    }
    const want = type === 2 ? 10 : 1;
    checks.push([`pool ${row.id} x${want}: awards per draw ${[...counts].join('/')}, gift separately in ${gift}/300`, counts.size === 1 && counts.has(want)]);
  }
}
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);
