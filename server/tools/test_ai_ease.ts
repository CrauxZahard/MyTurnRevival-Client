// AI ease per mode: the 2.1 attack-skill weights drop to 0 when the opposing team's average HP is below 50%. Standard keeps that;
// Ranked (aiEase 0.5) only eases below 25%.
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
function setup(aiEase?: number, hpRate = 0.4) {
  const mk = (id: string, hs: number[]) => {
    const t = new BTeam(id, true, id);
    t.manaBase = Number(globalStr('initMana')) || 3;
    hs.forEach((h, i) => t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv(h).hpMax), Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${id}_${h}`, [], 0)));
    return t;
  };
  const A = mk('A', [110015, 110001, 110002, 110003]), B = mk('B', [110001, 110002, 110003, 110004]);
  const e = new Engine('ease', [A, B], { seed: 1, ...(aiEase !== undefined ? { aiEase } : {}) });
  e.start();
  for (const c of B.cells) c.hpNow = Math.floor(e.hpMax(c) * hpRate);
  const card = new BCard('silver', 101550, A, A.cells[0]); // Silver Holy Bullet: "skill card, attack, difficulty lowered" (< 50%)
  A.cardsNow = [card, ...Array.from({ length: 6 }, (_, i) => new BCard(`pad${i}`, 101530, A, A.cells[0]))]; // above aiCardNumLeft
  return Number(e.evalFor(String(card.cfg.AIWeight ?? ''), card)) || 0;
}
const checks: [string, boolean][] = [];
const std40 = setup(undefined, 0.4), rk40 = setup(0.5, 0.4), rk20 = setup(0.5, 0.2), std60 = setup(undefined, 0.6);
checks.push([`Standard, enemy at 40%: weight ${std40} (eases off, want 0)`, std40 === 0]);
checks.push([`Ranked, enemy at 40%: weight ${rk40} (keeps attacking, want > 0)`, rk40 > 0]);
checks.push([`Ranked, enemy at 20%: weight ${rk20} (eases off below 25%, want 0)`, rk20 === 0]);
checks.push([`Standard, enemy at 60%: weight ${std60} (attacks, want > 0)`, std60 > 0]);
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);
