// Two live reports (2026-12-12):
// - Curse (104651, "Healing and Shield received -50%" = LE11_0) did not halve delayed heals: their turn-start scripts (5004001,
//   2104103) heal with healCal(...,E), stage E only, so the receiver's stage-0 modifier was skipped. The patched rows apply it.
// - Frost-Fire Flask (item 109957, Frost keyword) did not deal double damage to an enemy that already had Frost: items run with
//   no hero (atkCell null), and the Frost doubling only looked at hero-owned cards.
// Usage: npx tsx tools/test_curse_frostflask.ts
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

const n = (v: unknown) => Number(v) || 0;
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, 300, 300, n(lv(h).attack), 0, 100,
  h * 10, `${t.teamid}_${h}`, [], 0);
let ok = true;
const check = (what: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${what}`); ok &&= cond; };

function setup(id: string) {
  const A = new BTeam('A', false, 'A'), B = new BTeam('B', true, 'B');
  [110028, 110001, 110002, 110003].forEach((h, i) => A.cells.push(mk(A, i + 1, h)));
  [110006, 110008, 110014, 110024].forEach((h, i) => B.cells.push(mk(B, i + 1, h)));
  const e = new Engine(id, [A, B], { seed: 1 });
  e.start();
  return { e, A, B };
}

/** HP a delayed heal of 21 (state 101031) restores at the bearer's next turn start. */
function delayedHeal(curse: boolean) {
  const { e, A } = setup('dh' + curse);
  const c = A.cells[1];
  c.hpNow = 100;
  e.addState(c, 101031, 1, [{ key: 'LEX', value: 21, perStack: false }]);
  if (curse) e.addState(c, 104651, 1);
  e.startTurn(A);
  return c.hpNow - 100;
}
const h0 = delayedHeal(false), h1 = delayedHeal(true);
check(`delayed heal 21: ${h0} without Curse, ${h1} with Curse (-50%, rounded down)`, h0 === 21 && h1 === 10);

/** Damage of Frost-Fire Flask on an enemy, with or without Frost on it. */
function flask(frozen: boolean) {
  const { e, A, B } = setup('ff' + frozen);
  e.startTurn(A);
  A.manaNow = 10;
  const t = B.cells[0];
  if (frozen) e.addState(t, 11, 1);
  const hp = t.hpNow;
  const card = new BCard('flask', 109957, A, null);
  A.cardsNow.push(card);
  e.useCard(A, card.uid, t.cellid);
  return hp - t.hpNow;
}
const d0 = flask(false), d1 = flask(true);
check(`Frost-Fire Flask: ${d0} damage, ${d1} on a hero with Frost (doubled)`, d0 > 0 && d1 === 2 * d0);
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
