// Fire (state 15) with value 0 (a fully shielded hit) adds no state and keeps an existing Fire as it is; stacks taken to 0 end a state.
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';
const t = new BTeam('A', false, 'A');
const lv = table('Cfg_HeroLvUp_Json')[11000101] ?? {};
const c = new BCell(t, 'A_1', 1, 110001, 1, Number(lv.hpMax) || 100, Number(lv.hpMax) || 100, 10, 0, 100, 1100010, 'A_110001', [], 0);
t.cells.push(c);
const b = new BTeam('B', true, 'B');
b.cells.push(new BCell(b, 'B_1', 1, 110001, 1, 100, 100, 10, 0, 100, 1100010, 'B_110001', [], 0));
const e = new Engine('f', [t, b], { seed: 1 });
const fire = () => c.states.filter((s) => s.cfgId === 15).map((s) => s.seq[0]?.value);
e.addState(c, 15, 1, [{ key: 'LEX', value: 7, perStack: false }]);
const a = fire();
e.addState(c, 15, 1, [{ key: 'LEX', value: 0, perStack: false }]);
const z = fire();
e.addState(c, 11, 2);
e.addState(c, 11, -2);
const s11 = c.states.some((s) => s.cfgId === 11);
console.log('fire after 7:', a, 'after a 0 hit:', z, 'state 11 after -2:', s11);
// a fresh hero hit for 0 gets no Fire at all
const c2 = new BCell(t, 'A_2', 2, 110001, 1, 100, 100, 10, 0, 100, 1100010, 'A_110002', [], 0);
t.cells.push(c2);
e.addState(c2, 15, 1, [{ key: 'LEX', value: 0, perStack: false }]);
const none = !c2.states.some((s) => s.cfgId === 15);
const ok = a[0] === 7 && z.length === 1 && z[0] === 7 && none && !s11;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
