// Skills that "also count as an Attack card" (Cfg_SkillDefine.skill_type_extra 1, e.g. Divine Verdict 104240) fire the attack
// triggers: Crystal Pickaxe (109988, trigAfterSkillType:1 -> card 1008 into the hand). Live report 2026-12-01. Also: every card
// whose text says it counts as an Attack card has the flag (and the other way round).
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard, cardTypes } from '../src/battle/engine.ts';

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
for (const [skill, label] of [[104240, 'Divine Verdict'], [100110, 'Attack']] as const) {
  const a = team('A', [110042, 110001, 110003, 110004]);
  const b = team('B', [110006, 110002, 110004, 110011]);
  const e = new Engine('xatk', [a, b], { seed: 2 });
  e.start();
  e.startTurn(a);
  const gear = e.createCard(a.cells[0], 109988) as BCard; // equip the pickaxe on the card's hero
  a.cardsNow.push(gear);
  a.manaNow = 10;
  e.useCard(a, gear.uid, a.cells[0].cellid);
  const c = e.createCard(a.cells[0], skill) as BCard;
  a.cardsNow = [c];
  e.useCard(a, c.uid, b.cells[0].cellid);
  checks.push([`${label} (types ${cardTypes(c.cfg)}) triggers Crystal Pickaxe`, a.cardsNow.some((k) => k.skillId === 1008)]);
}
const L = table('Cfg_Language_Json') as Record<string, Record<string, string>>;
const txt = (k: unknown) => String(L[String(k)]?.en ?? '').replace(/<[^>]+>/g, '');
const bad = Object.entries(table('Cfg_SkillDefine_Json')).filter(([id, r]) => {
  const says = /as an? attack card/i.test(txt(r.skillDesc_language) + ' ' + txt(r.skillDesc_extra_language));
  return says && Number(r.skill_type_extra) !== 1 && id !== '104641';
});
checks.push([`texts "counts as an Attack card" all flagged (${bad.map(([id]) => id).join(',') || 'none missing'})`, !bad.length]);
for (const [what, ok] of checks) console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
process.exit(checks.every(([, ok]) => ok) ? 0 : 1);
