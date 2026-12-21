// Frieda's EX (Genesis-Prototype) puts a random Amazing Invention into the hand, whatever was chosen with Great Creation of talent 2
// before (live report 2026-12-17: "after using Great Creation, the next EX will always get the same card").
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const INV = [102960, 102970, 102980];
let ok = true;
const check = (w: string, c: unknown) => { console.log(`${c ? 'ok  ' : 'FAIL'} ${w}`); ok &&= !!c; };
/** Choose `pick` with Great Creation (0: skip it), then the EX: the invention it gave. */
function ex(pick: number, seed: number, times = 1): number[] {
  const team = (id: string, heroes: number[]) => {
    const t = new BTeam(id, id !== 'A', id);
    t.manaBase = Number(globalStr('initMana')) || 3;
    heroes.forEach((h, i) => t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, 900, 900, 10, 0, 100, h * 10, `${id}_${h}`, [], 0)));
    return t;
  };
  const a = team('A', [110029, 110002, 110003, 110004]), b = team('B', [110006, 110002, 110004, 110011]);
  a.isNPC = false;
  const e = new Engine('frieda', [a, b], { seed });
  e.start(); e.startTurn(a);
  const me = a.cells[0], out: number[] = [];
  if (pick) {
    const gc = e.createCard(me, 102931) as BCard;
    a.cardsNow = [gc]; a.manaNow = 10;
    const r = e.useCard(a, gc.uid, '');
    if (r) { console.log('  card refused', r); ok = false; }
    const c = a.selectLib1.find((x) => x.skillId === pick)!;
    e.choose(a, [c.uid]);
    if (!a.cardsLib.some((x) => x.skillId === pick)) { console.log('  the choice is not in the draw pile'); ok = false; }
  }
  for (let i = 0; i < times; i++) {
    a.cardsNow = []; me.anger = 100;
    const card = e.createCard(me, 102920) as BCard;
    a.bigskills = [card];
    const r = e.useCard(a, card.uid, '');
    if (r) { console.log('  EX refused', r); ok = false; }
    out.push(a.cardsNow.at(-1)?.skillId ?? 0);
  }
  return out;
}
const N = 600;
for (const pick of [0, ...INV]) for (const nth of [1, 2]) {
  const n = new Map<number, number>();
  for (let s = 1; s <= N; s++) { const g = ex(pick, s * 7919, nth).at(-1)!; n.set(g, (n.get(g) ?? 0) + 1); }
  const got = INV.map((i) => n.get(i) ?? 0);
  check(`${pick ? `after choosing ${pick}` : 'without Great Creation'}, EX no. ${nth}: ${INV.map((i, k) => `${i} x${got[k]}`).join(', ')}`, got.every((x) => x > N / 4 && x < N / 2.4));
}
console.log(ok ? 'OK' : 'FAILED');
process.exit(ok ? 0 : 1);
