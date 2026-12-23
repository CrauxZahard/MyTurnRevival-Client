// Reflux Glove (gear 109916, trigger trigAfterSkillType:3): its wearer gains 40 energy when *the wearer* uses an EX, not when an
// ally does. Two heroes on team A, the glove on hero 2; hero 1's EX gives hero 2 nothing, hero 2's own EX gives it +40.
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const a = new BTeam('A', false, 'A');
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number, gear: number[] = []) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, Number(lv(h).hpMax), Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, gear, 0);
const h1 = mk(a, 1, 110001), h2 = mk(a, 2, 110003);
a.cells.push(h1, h2);
const b = new BTeam('B', true, 'B');
b.cells.push(mk(b, 1, 110001));
const e = new Engine('rg', [a, b], { seed: 1 });
e.start();
// an EX card (skill_type 3) for each hero; the Warrior's EX hits the foe
const EX = Number(Object.values(table('Cfg_SkillDefine_Json')).find((r) => Number(r.skill_type) === 3 && Number(r.inst_effect))!.skill_id);
a.bigskills = [new BCard('ex1', EX, a, h1), new BCard('ex2', EX, a, h2)];
(e as any).turnTeam = a;
const ex = (c: BCell) => a.bigskills.find((k) => k.ownerCell === c)!;
const useEx = (c: BCell) => {
  c.anger = c.angerMax;
  return e.useCard(a, ex(c).uid, b.cells[0].cellid);
};
e.addState(h2, 109916, 1);
h2.anger = 0;
const r1 = useEx(h1);
const afterAlly = h2.anger;
const r2 = useEx(h2);
const afterOwn = h2.anger;
console.log(`ally EX (${r1}): wearer energy ${afterAlly}; own EX (${r2}): wearer energy ${afterOwn}`);
const ok = r1 === 0 && r2 === 0 && afterAlly === 0 && afterOwn === 40;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
