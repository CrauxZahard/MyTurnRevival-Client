// Frost goes on the target: a single-Frost card effect (100330 -> useEffect(5047, target)) from A's hero at B's hero puts Frost
// (state 11) and Frostbite (68) on B, nothing on A.
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';
const a = new BTeam('A', false, 'A');
const ca = new BCell(a, 'A_1', 1, 110001, 1, 100, 100, 10, 0, 100, 1100010, 'A_110001', [], 0);
a.cells.push(ca);
const b = new BTeam('B', true, 'B');
const cb = new BCell(b, 'B_1', 1, 110001, 1, 100, 100, 10, 0, 100, 1100010, 'B_110001', [], 0);
b.cells.push(cb);
const e = new Engine('frost', [a, b], { seed: 1 });
e.withCtx({ atkTeam: a, atkCell: ca, nowSkill: null, skillTarget: cb, nowState: null, effRow: 0 }, () => e.runEffect(100330, {}, { target: cb }));
const ids = (c: BCell) => c.states.map((s) => s.cfgId);
console.log('attacker', ids(ca), 'target', ids(cb));
const ok = ids(cb).includes(11) && !ids(ca).includes(11);
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
