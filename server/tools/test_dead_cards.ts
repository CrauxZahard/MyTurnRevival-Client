// Dead hero's cards: the hand ones become Tears (script 1010002), the library ones go (engine); revive puts a full set back
// (script 1044004: attack cards twice, basic skills once).
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell } from '../src/battle/engine.ts';

function team(id: string, heroes: number[], npc = true): BTeam {
  const t = new BTeam(id, npc, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, Number(lv.hpMax), Number(lv.hpMax), Number(lv.attack), 0, 100, h * 10, `${id}_${h}`, [], 0));
  });
  return t;
}
const a = team('A', [110001, 110003, 110004, 110006], false);
const b = team('B', [110006, 110010, 110004, 110011]);
const e = new Engine('dead', [a, b], { seed: 3 });
e.start();
e.startTurn(a);
e.takeEvents();
const victim = a.cells[1];
const own = (l: { ownerCell: BCell | null }[]) => l.filter((k) => k.ownerCell === victim).length;
for (const id of e.heroSkills(victim).slice(0, 2)) a.cardsNow.push(e.createCard(victim, id));
const inHand = own(a.cardsNow);
const tearsBefore = a.cardsNow.filter((k) => k.skillId === 1000).length;
console.log('before: own in hand', inHand, 'own in lib', own(a.cardsLib));
e.damage(0, victim, 99999, 'all', 'all');
e.takeEvents();
const tears = a.cardsNow.filter((k) => k.skillId === 1000).length - tearsBefore;
console.log('after death: own in hand', own(a.cardsNow), 'tears', tears, 'own in lib', own(a.cardsLib));
e.revive(victim);
const kit = (ty: number) => e.heroSkills(victim).filter((id) => Number(table('Cfg_SkillDefine_Json')[id]?.skill_type) === ty).length;
console.log('after revive: own in lib', own(a.cardsLib), 'expected', kit(1) * 2 + kit(2));
const ok = own(a.cardsNow) === 0 && tears === inHand && own(a.cardsLib) === kit(1) * 2 + kit(2);
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
