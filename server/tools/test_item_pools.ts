// Item cards that hand out other items (live report 2026-12-14: "the new items can't be picked from the Chaotic or Cosmos
// Cube"). Their scripts pick from a fixed list that ended at 109960 / 109964; the battle items released 2026-12-10 (109961 Soul
// Chest, 109962 Perfume O'Love, 109963 Guru Scroll) are added by content/cfg_patches/Cfg_SkillEffect_Json.json.
// Chaotic Cube 109948 (pick 1 of 3), Cosmos Cube 1009 (pick 1 of 5), Tactical Pack 109949 (3 into the draw pile).
//   npx tsx tools/test_item_pools.ts
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, 300, 300, Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const NEW = [109961, 109962, 109963];
const checks: [string, boolean][] = [];
let seq = 0;
function setup(seed: number) {
  const A = new BTeam('A', false, 'A'), B = new BTeam('B', true, 'B');
  [110001, 110002, 110003, 110004].forEach((h, i) => A.cells.push(mk(A, i + 1, h)));
  [110006, 110008, 110014, 110024].forEach((h, i) => B.cells.push(mk(B, i + 1, h)));
  const e = new Engine(`ip${seed}`, [A, B], { seed });
  e.start();
  e.startTurn(A);
  return { e, A, B };
}
for (const [id, name, pick] of [[109948, 'Chaotic Cube', true], [1009, 'Cosmos Cube', true], [109949, 'Tactical Pack', false]] as const) {
  const seen = new Set<number>();
  let errors = 0, played = 0;
  for (let i = 0; i < 120; i++) {
    const { e, A, B } = setup(i + 1);
    A.cardsNow = [];
    A.manaNow = 10;
    const before = new Set(A.cardsLib.map((c) => c.uid));
    const card = new BCard('ip' + seq++, id, A, null);
    A.cardsNow.push(card);
    const r = e.useCard(A, card.uid, '');
    if (r) { errors++; continue; }
    if (pick) {
      const offer = A.selectLib1.map((c) => c.skillId);
      offer.forEach((s) => seen.add(s));
      const want = A.selectLib1.find((c) => NEW.includes(c.skillId)) ?? A.selectLib1[0];
      e.choose(A, [want.uid]);
      const got = A.cardsNow.find((c) => c.skillId === want.skillId);
      if (got && NEW.includes(got.skillId) && played < 6) { // the picked new item can be played
        A.manaNow = 10;
        const target = got.skillId === 109962 ? A.cells[1].cellid : B.cells[0].cellid;
        const r2 = e.useCard(A, got.uid, target);
        if (e.pendingChoice) e.choose(A, [A.selectLib1[0].uid]);
        if (r2) { errors++; console.log(`  ${name}: picked ${got.skillId} refused: ${r2}`); } else played++;
      }
    } else {
      A.cardsLib.filter((c) => !before.has(c.uid)).forEach((c) => seen.add(c.skillId));
    }
  }
  const has = NEW.filter((s) => seen.has(s));
  checks.push([`${name}: new items offered ${has.join(',') || 'none'} (of ${seen.size} kinds)${pick ? `, ${played} picked new ones played` : ''}, errors ${errors}`,
    has.length === 3 && errors === 0 && !seen.has(id) && (!pick || played > 0)]);
}
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);
