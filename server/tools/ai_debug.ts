// Prints AIWeight/AITarget per hand card at several points of a simulated battle (AI tuning aid).
import { table, globalInts, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';
function team(id: string, heroes: number[], equips: number[]): BTeam {
  const t = new BTeam(id, true, id); t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => { const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {}; const hero = table('Cfg_Hero_Json')[h] ?? {};
    t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, Number(hero.max_anger) || 100, h * 10, `${id}_${h}`, equips[i] ? [equips[i]] : [], 0)); });
  return t;
}
const a = team('A', globalInts('initTeam'), globalInts('EquipsDefaultValue'));
const b = team('B', [110006, 110010, 110004, 110011], [109972, 109909, 109916, 109923]);
const e = new Engine('dbg', [a, b]); e.start(); e.startTurn(a); e.takeEvents();
for (let turn = 0; turn < 14 && !e.over; turn++) {
  const t = e.turnTeam;
  if (turn % 3 === 0) {
    console.log(`--- r${e.roundIdx} ${t.teamid} mana ${t.manaNow} hand ${t.cardsNow.length}`);
    for (const c of t.cardsNow) {
      const w = e.evalFor(String(c.cfg.AIWeight ?? ''), c);
      console.log(`   ${c.skillId} type ${c.cfg.skill_type} mp ${e.cardMp(c)} weight ${JSON.stringify(w)}`);
    }
  }
  for (let i = 0; i < 10; i++) { const p = e.aiPick(t); if (!p) break; e.useCard(t, p.card.uid, p.target?.cellid ?? ''); }
  e.endTurn(t); e.takeEvents();
}
