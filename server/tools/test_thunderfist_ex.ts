// Supernova Ironfist (Thunder Fist's EX, 101920 / talent 1: 101921): 1.5 x Attack to every enemy, +2 per card in hand and per Charge. The +2 was 20% of
// Attack rounded up: 11 Attack already gave +3 (half again as much for one Attack), and Attack counted once per card and Charge.
import { globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
let ok = true;
const check = (w: string, c: unknown) => { console.log(`${c ? 'ok  ' : 'FAIL'} ${w}`); ok &&= !!c; };
function play(skill: number, atk: number, hand: number, charge: number, bonus = 0): number[] {
  const team = (id: string, heroes: number[], a: number) => {
    const t = new BTeam(id, true, id);
    t.manaBase = Number(globalStr('initMana')) || 3;
    heroes.forEach((h, i) => t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, 900, 900, a, 0, 100, h * 10, `${id}_${h}`, [], 0)));
    return t;
  };
  const a = team('A', [110019, 110002, 110003, 110004], atk), b = team('B', [110006, 110002, 110004, 110011], 10);
  const e = new Engine('tf', [a, b], { seed: 5 });
  e.start(); e.startTurn(a);
  const me = a.cells[0];
  for (const t of [...a.cells, ...b.cells]) t.states = [];
  if (bonus) e.addState(me, 104, 1, ['LE5_3', 'LE9_3'].map((key) => ({ key, value: bonus, perStack: false })));
  if (charge) e.addState(me, 56, charge);
  me.anger = 100;
  const card = e.createCard(me, skill) as BCard;
  a.bigskills = [card];
  a.cardsNow = Array.from({ length: hand }, () => e.createCard(a.cells[1], 100210) as BCard);
  const err = e.useCard(a, card.uid, b.cells[0].cellid);
  check(`${skill}: played, hand and Charge gone`, !err && !a.cardsNow.length && !me.states.some((s) => s.cfgId === 56));
  return b.cells.map((c) => 900 - c.hpNow);
}
for (const skill of [101920, 101921]) {
  for (const atk of [6, 10, 11, 13, 15, 16, 20]) {
    const base = Math.ceil(1.5 * atk), hits = play(skill, atk, 7, 5);
    check(`${skill}: ${atk} Attack, 7 cards + 5 Charge: ${hits.join('/')} = ${base} + 24 to everyone`, hits.every((x) => x === base + 24));
  }
  check(`${skill}: no cards, no Charge: only 1.5 x Attack`, play(skill, 13, 0, 0).every((x) => x === 20));
  check(`${skill}: +50% damage: 15 -> 23, +2 -> +3`, play(skill, 10, 7, 5, 0.5).every((x) => x === 23 + 36));
}
if (!ok) process.exit(1);
console.log('thunder fist EX: all checks passed');
process.exit(0);
