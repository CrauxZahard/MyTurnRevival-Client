// Counter answers every direct hit, also one that Block stopped or a Shield took whole (getDamage = "when attacked"; live report
// 2026-12-02: no counter on a blocked hit). "When dealing damage" (dealDamage) still needs HP lost.
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

function team(id: string, heroes: number[]): BTeam {
  const t = new BTeam(id, true, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, 100, h * 10, `${id}_${h}`, [], 0));
  });
  return t;
}
const checks: [string, boolean][] = [];
for (const guard of ['none', 'Block', 'Shield'] as const) {
  const a = team('A', [110001, 110002, 110003, 110004]);
  const b = team('B', [110006, 110002, 110004, 110011]);
  const e = new Engine('counter', [a, b], { seed: 5 });
  e.start(); e.startTurn(a);
  const target = b.cells[0];
  e.addState(target, 52, 1, [{ key: 'LEX', value: 6, perStack: false }]); // Counter 6
  if (guard === 'Block') e.addState(target, 8, 1);
  if (guard === 'Shield') e.addState(target, 19, 1, [{ key: 'LE18', value: 50, perStack: false }]);
  const atk = a.cells[0];
  const hp0 = atk.hpNow, thp0 = target.hpNow;
  const c = e.createCard(atk, 100110) as BCard; // Attack
  a.cardsNow = [c]; a.manaNow = 10;
  e.useCard(a, c.uid, target.cellid);
  checks.push([`${guard}: target HP ${thp0} -> ${target.hpNow}, attacker countered ${hp0} -> ${atk.hpNow}`, atk.hpNow < hp0 && (guard === 'none' || target.hpNow === thp0)]);
}
for (const [what, ok] of checks) console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
process.exit(checks.every(([, ok]) => ok) ? 0 : 1);
