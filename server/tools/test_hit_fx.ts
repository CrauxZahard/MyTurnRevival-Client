// showHitFx (a hit effect without a number) must reach the client as AttributeEvent ty 5 (FrameEvent.FxEffect); ty 0 is ignored there,
// so no such effect played: the golden sword of the Valkyrie's EX (101320, effect row 2132001; live report 2026-12-16).
// Usage: npx tsx tools/test_hit_fx.ts
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const team = (id: string, heroes: number[]) => { const t = new BTeam(id, id === 'B', id);
  heroes.forEach((h, i) => t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, 300, 300, Number(lv(h).attack), 100, 100, h * 10, `${id}_${h}`, [], 0))); return t; };
const A = team('A', [110013, 110001, 110002, 110003]), B = team('B', [110006, 110008, 110014, 110024]);
const e = new Engine('hitfx', [A, B], { seed: 1 });
e.start();
e.startTurn(A);
const ex = e.createCard(A.cells[0], 101320);
A.bigskills.push(ex);
e.takeEvents();
const err = e.useCard(A, ex.uid, B.cells[0].cellid);
const attrs = e.takeEvents().filter((x) => x.type === 'AttributeEvent').map((x) => x.body as { ty: number; skeffcfgid: number; defcell: string });
let ok = true;
const check = (what: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${what}`); ok &&= cond; };
check(`the EX plays (${err})`, err === 0);
check('the sword (row 2132001) is an effect-only hit on the target', attrs.some((a) => a.ty === 5 && a.skeffcfgid === 2132001 && a.defcell === B.cells[0].cellid));
check(`no event of the ignored type 0 (${attrs.filter((a) => a.ty === 0).length})`, !attrs.some((a) => a.ty === 0));
check('the damage still comes as HP events', attrs.some((a) => a.ty === 1));
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
