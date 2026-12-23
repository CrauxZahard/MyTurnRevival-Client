// A blocked hit still burns and still gives the target hit energy. Footage of the original (tournament final,
// youtu.be/JqsAoux59xU at 2:21-2:23): Volcanic Hammer (101130, "To the enemy in front: deal 10 fire damage") on a hero with
// Block -> "Block", HP stays 40, Burn is applied, energy 26 -> 32 (10 x 50 / max HP). The server returned 0 from damageCal for
// a blocked hit (Burn = last(damageCal) -> nothing) and gave energy only for HP actually lost.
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
for (const guard of ['Block', 'Shield', 'none'] as const) {
  const a = team('A', [110011, 110002, 110003, 110004]); // 110011 has Volcanic Hammer
  const b = team('B', [110001, 110002, 110004, 110006]);
  const e = new Engine('blockburn', [a, b], { seed: 3 });
  e.start(); e.startTurn(a);
  const front = b.cells[0];
  if (guard === 'Block') e.addState(front, 8, 1, []);
  if (guard === 'Shield') e.addState(front, 19, 1, [{ key: 'LE18', value: 50, perStack: false }]);
  front.anger = 0;
  const hp0 = front.hpNow;
  const card = e.createCard(a.cells[0], 101130) as BCard;
  a.cardsNow = [card]; a.manaNow = 10;
  e.useCard(a, card.uid, front.cellid);
  const burn = front.states.filter((s) => s.cfgId === 15).flatMap((s) => s.seq).reduce((n, x) => n + x.value, 0);
  const wantEnergy = Math.floor((10 * 50) / e.hpMax(front));
  const hpWant = guard === 'none' ? hp0 - 10 : hp0;
  checks.push([`${guard}: HP ${hp0} -> ${front.hpNow} (want ${hpWant}), Burn ${burn} (want 10), energy ${front.anger} (want ${wantEnergy})`,
    front.hpNow === hpWant && burn === 10 && front.anger === wantEnergy]);
}
for (const [what, ok] of checks) console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
process.exit(checks.every(([, ok]) => ok) ? 0 : 1);
