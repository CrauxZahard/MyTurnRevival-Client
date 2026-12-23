// The client redraws a hero's white Shield bar only on HP / Shield AttributeEvents, and picks the number's colour from strshowtype
// (HurtValueNormal: "A" red, "B" green, none white). A Shield gained or used up sends AttributeEvent ty 4 with the new total;
// HP loss is tagged "A", healing "B".
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';

function team(id: string, heroes: number[], npc = true): BTeam {
  const t = new BTeam(id, npc, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, 100, h * 10, `${id}_${h}`, [], 0));
  });
  return t;
}
const a = team('A', [110010, 110001, 110003, 110004]);
const b = team('B', [110006, 110002, 110004, 110011]);
const e = new Engine('shieldev', [a, b], { seed: 3 });
e.start();
e.startTurn(a);
e.takeEvents();
const c = b.cells[0];
type Ev = { type: string; body: Record<string, unknown> };
const attrs = (evs: Ev[], ty: number) => evs.filter((x) => x.type === 'AttributeEvent' && x.body.ty === ty && x.body.defcell === c.cellid);
e.addState(c, 19, 1, [{ key: 'LE18', value: 20, perStack: false }]);
const gained = attrs(e.takeEvents() as Ev[], 4);
e.damage(0, c, 8, 'AF', 'all');
const hit = e.takeEvents() as Ev[];
e.damage(0, c, 30, 'AF', 'all');
const broke = e.takeEvents() as Ev[];
// a Shield that runs out (removed through setStates, as the duration tick does) sends 0
e.addState(c, 19, 1, [{ key: 'LE18', value: 15, perStack: false }]);
e.takeEvents();
e.setStates(c, c.states.filter((st) => st.cfgId !== 19));
const expired = attrs(e.takeEvents() as Ev[], 4);
const checks: [string, boolean][] = [
  [`shield expired: ty 4 -> ${expired.at(-1)?.body.fvalue}`, expired.at(-1)?.body.fvalue === 0],
  [`shield gained: ty 4 fvalue ${gained[0]?.body.fvalue} show ${gained[0]?.body.fvalueshow}`, gained.length === 1 && gained[0].body.fvalue === 20 && gained[0].body.fvalueshow === 20],
  [`absorbed hit: shield ${attrs(hit, 4)[0]?.body.fvalue}`, attrs(hit, 4)[0]?.body.fvalue === 12],
  [`shield broken: ty 4 -> 0, HP hit tagged A`, attrs(broke, 4).at(-1)?.body.fvalue === 0 && attrs(broke, 1).some((x) => x.body.strshowtype === 'A')],
];
for (const [what, ok] of checks) console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
process.exit(checks.every(([, ok]) => ok) ? 0 : 1);
