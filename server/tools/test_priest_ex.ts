// Priest EX "Holy Redemption" (100220) on a fallen ally: the ally keeps its energy through death (footage of the original; no
// 2.1 script clears it) and gains none while dead; the EX revives it (1 HP), heals atk x 3, and it comes back with that energy.
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const a = new BTeam('A', false, 'A');
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, Number(lv(h).hpMax), Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
const priest = mk(a, 1, 110002);
const ally = mk(a, 2, 110001);
a.cells.push(priest, ally);
const b = new BTeam('B', true, 'B');
const foe = mk(b, 1, 110001);
b.cells.push(foe);
const e = new Engine('px', [a, b], { seed: 1 });
e.start();
e.takeEvents();
ally.anger = 30;
e.withCtx({ atkTeam: b, atkCell: foe, nowSkill: null, skillTarget: ally, nowState: null, effRow: 0 }, () => e.damage(1, ally, 9999, 'AF', 'ABCDEFGHI'));
const dead = ally.hpNow <= 0, kept = ally.anger;
e.addAnger(ally, 20); // no energy while dead
const whileDead = ally.anger;
const card = new BCard('skillex1', 100220, a, priest);
e.withCtx({ atkTeam: a, atkCell: priest, nowSkill: card, skillTarget: ally, nowState: null, effRow: 0 }, () => e.runEffect(100220, {}, { target: ally }));
const heal = Math.ceil(Number(lv(110002).attack) * 3);
console.log(`fell: ${dead}, energy kept ${kept}, after +20 while dead ${whileDead}; after the EX: hp ${ally.hpNow} (1 + ${heal}), energy ${ally.anger}`);
const ok = dead && kept === 30 && whileDead === 30 && ally.hpNow === 1 + heal && ally.anger === 30;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
