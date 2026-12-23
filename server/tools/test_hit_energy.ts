// Energy for taking damage: 1 per 2% of max HP of the hit, fractions carried between hits. A hit on a Shield gives it too (the
// hit before Block / Shield, as in footage of the original: a blocked 10-damage hit took a hero's energy 26 -> 32).
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, 200, 200, 10, 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const a = new BTeam('A', false, 'A');
const me = mk(a, 1, 110001);
a.cells.push(me);
const b = new BTeam('B', true, 'B');
const foe = mk(b, 1, 110003);
b.cells.push(foe);
const e = new Engine('he', [a, b], { seed: 1 });
e.start();
const max = e.hpMax(me);
const hit = (v: number) => e.withCtx({ atkTeam: b, atkCell: foe, nowSkill: null, skillTarget: me, nowState: null, effRow: 0 }, () => e.damage(0, me, v, '', ''));
me.anger = 0;
hit(Math.round(max * 0.1)); // 10% -> 5
const a1 = me.anger;
hit(Math.round(max * 0.03)); hit(Math.round(max * 0.01)); // 3% + 1% -> 2
const a2 = me.anger;
e.addState(me, 19, 1, [{ key: 'LE18', value: 1000, perStack: false }]);
hit(Math.round(max * 0.1)); // fully shielded -> still 5
const a3 = me.anger;
console.log(`max HP ${max}: after 10% hit ${a1}, after 3%+1% ${a2}, after a shielded hit ${a3}`);
const ok = a1 === 5 && a2 === 7 && a3 === 12;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
