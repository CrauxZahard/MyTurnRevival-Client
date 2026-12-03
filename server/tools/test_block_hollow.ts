// Block (state 8) stops only direct ("initiative") damage: hits the scripts tag 'AF'. Burn (state 15, script 5045 at turn end)
// and the other delayed damage scripts tag 'AC' and go through Block, which stays. Hollow (state 57: LE15 -1) stops every energy
// gain: hit energy and addCellAnger.
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, Number(lv(h).hpMax), Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const a = new BTeam('A', false, 'A'), b = new BTeam('B', true, 'B');
const foe = mk(a, 1, 110004);
a.cells.push(foe);
const me = mk(b, 1, 110001), hollow = mk(b, 2, 110003);
b.cells.push(me, hollow);
const e = new Engine('bh', [a, b], { seed: 1 });
e.start();
const ctx = { atkTeam: a, atkCell: foe, nowSkill: null, skillTarget: me, nowState: null, effRow: 0 };
const hasBlock = (c: BCell) => c.states.some((s) => Number(s.cfg.state_id) === 8);
let ok = true;
const check = (name: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${name}`); ok &&= cond; };

// delayed damage ('AC') goes through Block
e.addState(me, 8, 1);
let hp = me.hpNow;
e.withCtx(ctx, () => e.damage(0, me, 10, 'AC', 'DEF'));
check(`delayed damage ignores Block (hp ${hp} -> ${me.hpNow}, Block kept)`, me.hpNow === hp - 10 && hasBlock(me));
// Burn at the end of B's turn goes through Block too
e.addState(me, 15, 1, [{ key: 'LEX', value: 7 }] as never);
hp = me.hpNow;
(e as any).turnTeam = b;
e.endTurn(b);
check(`Burn ignores Block (hp ${hp} -> ${me.hpNow}, Block kept)`, me.hpNow < hp && hasBlock(me));
// a direct hit ('AF') is blocked and uses the Block up
hp = me.hpNow;
e.withCtx(ctx, () => e.damage(0, me, 10, 'AF', 'ABCDEFGHI'));
check(`direct hit is blocked (hp ${hp} -> ${me.hpNow}, Block used)`, me.hpNow === hp && !hasBlock(me));

// Hollow: no energy from hits or from scripts
e.addState(hollow, 57, 1);
const en0 = hollow.anger;
e.withCtx({ ...ctx, skillTarget: hollow }, () => e.damage(0, hollow, 30, 'AF', 'ABCDEFGHI'));
e.addAnger(hollow, 40);
check(`Hollow blocks energy (energy ${en0} -> ${hollow.anger})`, hollow.anger === en0);
const en1 = me.anger;
e.addAnger(me, 40);
check(`energy without Hollow (energy ${en1} -> ${me.anger})`, me.anger === Math.min(me.angerMax, en1 + 40));

console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
