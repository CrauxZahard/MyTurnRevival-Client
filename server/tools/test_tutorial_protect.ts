// Tutorial levels can only be won: the protected team's heroes never drop below 1 HP (Engine opts.protect); the NPC can die.
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';

function team(id: string, heroes: number[], npc: boolean): BTeam {
  const t = new BTeam(id, npc, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, 100, h * 10, `${id}_${h}`, [], 0));
  });
  return t;
}
const a = team('1000015', [110001], false);
const b = team('9001', [110081], true);
const e = new Engine('t', [a, b], { seed: 1, levelId: 1, protect: a.teamid });
e.start();
e.startTurn(a);
e.damage(0, a.cells[0], 99999, 'all', 'all');
e.damage(0, b.cells[0], 99999, 'all', 'all');
console.log('player hp', a.cells[0].hpNow, 'npc hp', b.cells[0].hpNow, 'over', e.over?.teamid);
const ok = a.cells[0].hpNow === 1 && b.cells[0].hpNow === 0 && e.over === a;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
