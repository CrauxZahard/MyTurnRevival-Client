// Fatigue (state 28, LE14_0, put on a HERO by the scripts: "Skill and Gear cards cost +1") must cost what the card shows. The client
// shows a card's cost as base + LE13/LE14 (_0 and _<skill_type>) of the card's hero, team and card (ResetCardPower); the server
// read Fatigue from the card and the team only, so it showed +1 and cost nothing extra (live report 2026-12-01). Fatigue installs
// LE14_2/_4/_8 (content/cfg_patches/Cfg_SkillEffect_Json.json), so attack cards stay as they are on both sides.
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
const a = team('A', [110010, 110001, 110003, 110004]);
const b = team('B', [110006, 110002, 110004, 110011]);
const e = new Engine('fatigue', [a, b], { seed: 4 });
e.start();
e.startTurn(a);
const hero = a.cells[0];
const skill = e.createCard(hero, 101030) as BCard; // a skill card (Restorative Spell, 2)
const attack = e.createCard(hero, 100110) as BCard;
const other = e.createCard(a.cells[1], 100210) as BCard; // another hero's card: unaffected
const base = [e.cardMp(skill), e.cardMp(attack), e.cardMp(other)];
e.addState(hero, 28, 1); // Fatigue on the hero, as the scripts install it
const now = [e.cardMp(skill), e.cardMp(attack), e.cardMp(other)];
a.cardsNow = [skill];
a.manaNow = 10;
e.useCard(a, skill.uid, a.cells[1].cellid);
const checks: [string, boolean][] = [
  [`skill card ${base[0]} -> ${now[0]} with Fatigue on its hero`, now[0] === base[0] + 1],
  [`attack card unchanged ${base[1]} -> ${now[1]} (Fatigue: Skill and Gear only)`, now[1] === base[1]],
  [`another hero's card unchanged ${base[2]} -> ${now[2]}`, now[2] === base[2]],
  [`playing it charges the Fatigue cost: mana 10 -> ${a.manaNow}`, a.manaNow === 10 - now[0]],
];
for (const [what, ok] of checks) console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
process.exit(checks.every(([, ok]) => ok) ? 0 : 1);
