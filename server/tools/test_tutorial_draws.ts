// Tutorial level 1 (Cfg_NewerLevel playerHandNumInit 1): the first turn draws 1 card, every later turn the normal amount.
// Also: a played card's cost reaches the opponent's mana display (AttributeEvent ty 2 = MP, defcell = the team id).
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, Number(lv(h).hpMax), Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const team = (id: string, npc: boolean) => { const t = new BTeam(id, npc, id); t.manaBase = 3; [110001, 110003, 110004, 110002].forEach((h, i) => t.cells.push(mk(t, i + 1, h))); return t; };
const A = team('A', false), B = team('B', true);
A.firstDraw = 1; B.firstDraw = 1; // what tutorialTeams sets for level 1
const e = new Engine('tut', [A, B], { seed: 2 });
e.start();
e.startTurn(A);
const t1 = A.cardsNow.length;
e.endTurn(A); e.endTurn(B);
const t2 = A.cardsNow.length - t1;
const normal = Number(globalStr('drawCardNumPerTurn')) || 5;
// the opponent plays a card: its cost goes out as a team MP attribute inside the perform
e.endTurn(A);
B.manaNow = 5;
B.cardsNow = [new BCard('bc', 100230, B, B.cells[0])];
e.takeEvents();
e.useCard(B, 'bc', 'B_2');
const mp = e.takeEvents().find((v) => v.type === 'AttributeEvent' && v.body.ty === 2 && v.body.defcell === 'B');
console.log(`turn 1 drew ${t1}, turn 2 drew ${t2} (normal ${normal}); opponent MP attribute: ${JSON.stringify(mp?.body ? { fvalue: mp.body.fvalue, show: mp.body.fvalueshow } : null)}`);
const ok = t1 === 1 && t2 === normal && mp?.body.fvalue === 4 && mp.body.fvalueshow === -1;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
