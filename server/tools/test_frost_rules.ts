// Frost rules (keyword 150007 / states 11, 68):
// 1. "If the target already has Frost ... the damage dealt is doubled" (state 11 LE113): a second Ice Scroll on a frozen target
//    deals double, once.
// 2. Frostbite (68): +1 stack each time Frost is newly applied; at 3 stacks it is removed and the target discards its Attack cards.
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number, hp = 0) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, hp || Number(lv(h).hpMax), hp || Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const a = new BTeam('A', false, 'A');
const mage = mk(a, 1, 110004);
a.cells.push(mage);
const b = new BTeam('B', true, 'B');
const foe = mk(b, 1, 110001, 1000);
b.cells.push(foe);
const e = new Engine('fr', [a, b], { seed: 1 });
e.start();
const ice = () => {
  const before = foe.hpNow;
  const card = new BCard('ice' + Math.random(), 100430, a, mage);
  e.withCtx({ atkTeam: a, atkCell: mage, nowSkill: card, skillTarget: foe, nowState: null, effRow: 0 }, () => e.runEffect(100430, {}, { target: foe }));
  return before - foe.hpNow;
};
const d1 = ice(), d2 = ice(), d3 = ice();
console.log(`Ice Scroll damage: fresh ${d1}, on Frost ${d2}, again ${d3}`);
let ok = d2 === 2 * d1 && d3 === d1;
// The used-up doubling keeps LE113 in the Frost state: the client draws the ice on the attack cards from it and removes the
// ice only when a state carrying LE113 goes away (a ty-3 update without LE113 left the ice behind after Frost ended).
const frostSt = foe.states.find((s) => Number(s.cfg.state_id) === 11);
const keeps = !!frostSt?.seq.some((q) => q.key === 'LE113');
console.log(`Frost still carries LE113 after the doubled hit: ${keeps}`);
ok = ok && keeps;
// Frostbite: give the foe attack cards, apply Frost three times (Frost wears off in between)
b.cardsNow = [new BCard('atk1', 100110, b, foe), new BCard('atk2', 100110, b, foe), new BCard('sk', 100120, b, foe)];
const stacks = () => foe.states.find((s) => Number(s.cfg.state_id) === 68)?.nowStack ?? 0;
foe.states = foe.states.filter((s) => Number(s.cfg.state_id) !== 68); // start from no Frostbite
for (let i = 0; i < 3; i++) {
  foe.states = foe.states.filter((s) => Number(s.cfg.state_id) !== 11);
  if (i === 2) console.log(`  before 3rd Frost: Frostbite ${stacks()}`);
  e.withCtx({ atkTeam: a, atkCell: mage, nowSkill: null, skillTarget: foe, nowState: null, effRow: 0 }, () => e.runEffect(5047, { atkCell: foe, atkTeam: b }, { target: foe })); // as useEffect(5047, foe)
}
const left = b.cardsNow.map((c) => c.skillId);
console.log(`after 3 Frosts: Frostbite ${stacks()}, foe hand ${left.join(',')}`);
ok = ok && !left.includes(100110) && left.includes(100120) && stacks() === 0;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
