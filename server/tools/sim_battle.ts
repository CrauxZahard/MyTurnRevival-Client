// Headless AI-vs-AI battle with the real configs: smoke test for src/battle/engine.ts.
import { table, globalInts, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';

function team(id: string, heroes: number[], equips: number[]): BTeam {
  const t = new BTeam(id, true, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    const hero = table('Cfg_Hero_Json')[h] ?? {};
    const c = new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, Number(hero.max_anger) || 100,
      h * 10, `${id}_${h}`, equips[i] ? [equips[i]] : [], 0);
    t.cells.push(c);
  });
  return t;
}
const a = team('A', globalInts('initTeam'), globalInts('EquipsDefaultValue'));
const b = team('B', [110006, 110010, 110004, 110011], [109972, 109909, 109916, 109923]);
const e = new Engine('sim', [a, b]);
e.start();
e.startTurn(a);
let turns = 0;
const evCount: Record<string, number> = {};
const count = () => { for (const ev of e.takeEvents()) evCount[ev.type] = (evCount[ev.type] ?? 0) + 1; };
count();
while (!e.over && turns < 40) {
  const t = e.turnTeam;
  for (let i = 0; i < 12 && !e.over; i++) {
    const p = e.aiPick(t);
    if (!p) break;
    const err = e.useCard(t, p.card.uid, p.target?.cellid ?? '');
    if (err) { console.log('useCard err', err, p.card.skillId); break; }
    console.log(`r${e.roundIdx} ${t.teamid} plays ${p.card.skillId} -> ${p.target?.cellid ?? '-'}  | hp A ${a.cells.map(c => c.hpNow)} B ${b.cells.map(c => c.hpNow)} mana ${t.manaNow} hand ${t.cardsNow.length} lib ${t.cardsLib.length}`);
  }
  count();
  e.endTurn(t);
  count();
  turns++;
}
console.log('winner', e.over?.teamid ?? 'none', 'after', turns, 'turns'); console.log(evCount);
