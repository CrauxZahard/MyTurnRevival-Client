// Delayed heals (Restorative Spell 101030: "Delay: heal that ally for 3 x Attack HP", state 101031): the amount stored when the
// card is played is the full heal, not the HP missing at that moment (live report 2026-12-01: "heals 30, only does 12").
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

function team(id: string, heroes: number[], npc = true): BTeam {
  const t = new BTeam(id, npc, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, 100, h * 10, `${id}_${h}`, [], 0));
  });
  return t;
}
const a = team('A', [110010, 110001, 110003, 110004], false);
const b = team('B', [110006, 110002, 110004, 110011]);
const e = new Engine('delayheal', [a, b], { seed: 3 });
e.start();
e.startTurn(a);
const druid = a.cells[0], ally = a.cells[1];
const max = ally.hpNow;
ally.hpNow = max - 5; // only 5 missing now
const card = e.createCard(druid, 101030) as BCard;
a.cardsNow.push(card);
a.manaNow = 10;
const want = Math.ceil(3 * e.atkNow(druid));
e.useCard(a, card.uid, ally.cellid);
const st = ally.states.find((s) => s.cfgId === 101031);
const stored = st ? st.seq.reduce((s, x) => s + Number((x as { value?: number }).value ?? 0), 0) : -1;
ally.hpNow = max - 40; // hit hard before the heal lands
e.endTurn(a);
e.startTurn(b); e.endTurn(b);
e.startTurn(a);
const healed = ally.hpNow - (max - 40);
const checks: [string, boolean][] = [
  [`stored heal ${stored} = 3 x Attack (${want})`, stored === want],
  [`healed ${healed} at the next turn start`, healed === want],
];
for (const [what, ok] of checks) console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
process.exit(checks.every(([, ok]) => ok) ? 0 : 1);
