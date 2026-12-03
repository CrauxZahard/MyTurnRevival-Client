// replaceEXskill check: hero 110023 with talent 110023003 plays skill 102331 (pick an enemy hero's card -> copy that hero's EX).
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

function team(id: string, heroes: number[], talent = 0, npc = true): BTeam {
  const t = new BTeam(id, npc, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    const c = new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, 100, h * 10, `${id}_${h}`, [], 0);
    if (i === 0) c.talent = talent;
    t.cells.push(c);
  });
  return t;
}
const exOf = (heroId: number) => String(table('Cfg_Hero_Json')[heroId]?.skills ?? '').split(';').map(Number)
  .find((s) => Number(table('Cfg_SkillDefine_Json')[s]?.skill_type) === 3);

const a = team('A', [110023, 110001, 110003, 110004], 110023003, false);
const b = team('B', [110006, 110010, 110004, 110011]);
for (const t of [a, b]) for (const c of t.cells) {
  const list = (c.talent && String(table('Cfg_HeroTalent_Json')[c.talent]?.skill ?? '')) || String(table('Cfg_Hero_Json')[c.heroId]?.skills ?? '');
  const ex = list.split(';').map(Number).find((s) => Number(table('Cfg_SkillDefine_Json')[s]?.skill_type) === 3);
  if (ex) t.bigskills.push(new BCard(`skillex${c.cellid}`, ex, t, c));
}
const e = new Engine('ex', [a, b], { seed: 7 });
e.start();
e.startTurn(a);
e.takeEvents();
const before = a.bigskills.find((k) => k.ownerCell === a.cells[0])!.skillId;
const card = e.createCard(a.cells[0], 102331) as BCard;
a.cardsNow.push(card);
a.manaNow = 10;
const err = e.useCard(a, card.uid, '');
console.log('useCard err', err, 'pending choice', !!e.pendingChoice, 'offered', a.selectLib1.map((c) => `${c.skillId}@${c.ownerCell?.heroId}`).join(' '));
const pick = a.selectLib1[0];
if (e.pendingChoice) e.choose(a, pick ? [pick.uid] : []);
const after = a.bigskills.find((k) => k.ownerCell === a.cells[0])!.skillId;
const src = Number(table('Cfg_SkillDefine_Json')[pick?.skillId ?? 0]?.owner); // the picked card's own hero
const want = exOf(src);
const all = e.takeEvents();
// the other player's client resolves the face-down choice with ShowChooseOneEvent (the picked card), before its effect plays
const one = all.findIndex((x) => x.type === 'ShowChooseOneEvent');
const oneOk = one >= 0 && all[one].body.teamid === 'A' && (all[one].body.cards as { uid: string }[])[0]?.uid === pick?.uid
  && one < all.findIndex((x) => x.type === 'ReplaceCardEvent');
console.log('ShowChooseOneEvent before the effect, with the picked card:', oneOk);
const evs = all.filter((x) => x.type === 'ReplaceCardEvent').map((x) => JSON.stringify(x.body).slice(0, 120));
console.log(`EX before ${before}, after ${after}, copied hero ${src} whose EX is ${want}`);
console.log('ReplaceCardEvent', evs);
process.exit(after === want && after !== before && oneOk ? 0 : 1);
