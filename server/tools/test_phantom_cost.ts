// Phantom (keyword 150030, e.g. Stormbringer 102050): "costs 1 less for each other card you play this turn" is card state 24
// (LE13_0). The turn-end duration tick removes it through setCardAttr(c, states, ...); that removal must reach the client as a
// StateEvent ty 2, or the hand keeps showing the lowered cost in later turns (live report 2026-11-30).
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
const a = team('A', [110020, 110001, 110003, 110004], false);
const b = team('B', [110006, 110010, 110004, 110011]);
const e = new Engine('phantom', [a, b], { seed: 3 });
e.start();
e.startTurn(a);
e.takeEvents();
const ph = e.createCard(a.cells[0], 102050) as BCard;
const others = [e.createCard(a.cells[1], 100110) as BCard, e.createCard(a.cells[1], 100110) as BCard];
a.cardsNow.push(ph, ...others);
a.manaNow = 10;
const base = e.cardMp(ph);
for (const c of others) e.useCard(a, c.uid, b.cells[0].cellid);
const lowered = e.cardMp(ph);
e.takeEvents();
e.endTurn(a);
const removed = e.takeEvents().some((x) => x.type === 'StateEvent' && x.body.ty === 2 && x.body.ownerid === ph.uid && x.body.statecfgid === 24);
const checks: [string, boolean][] = [
  [`two cards played lower the cost ${base} -> ${lowered}`, lowered === base - 2],
  [`back to ${base} after the turn (${e.cardMp(ph)})`, e.cardMp(ph) === base],
  ['the client is told (StateEvent ty 2 for state 24 on the card)', removed],
];
for (const [what, ok] of checks) console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
process.exit(checks.every(([, ok]) => ok) ? 0 : 1);
