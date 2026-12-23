// Heal modifiers by stage: Rune Pupil (109915, "Skill card damage, healing and Shield +50%") installs LE9_2 / LE9_4 / LE9_7. A
// card's own heal counts only the general stage and the card's types, so the Nurse's EX (type 3) delayed heal keeps its value
// (live report 2026-12-01: 15 became 51 = 15 x 1.5^3) and a skill card heals +50% (not x3.375).
// Python Scale (109917, "On death, give other allies N Block"): a hero wearing it falls -> the others get Block (state 8).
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
const delayed = (c: BCell) => c.states.filter((s) => s.cfgId === 101031).reduce((n, s) => n + s.seq.reduce((m, e) => m + e.value, 0), 0);
const checks: [string, boolean][] = [];
const run = (pupil: boolean) => {
  const a = team('A', [110028, 110001, 110003, 110004]);
  const b = team('B', [110006, 110002, 110004, 110011]);
  const e = new Engine('heal', [a, b], { seed: 3 });
  e.start(); e.startTurn(a);
  const nurse = a.cells[0];
  for (const gid of pupil ? [109996, 109915] : [109996]) { // Dryad Seed ("EX skills grant: Delay: heal all allies") [+ Rune Pupil]
    const g = e.createCard(nurse, gid) as BCard; a.cardsNow = [g]; a.manaNow = 10; e.useCard(a, g.uid, nurse.cellid);
  }
  for (const c of a.cells) c.hpNow = 10;
  const ex = e.createCard(nurse, 102820) as BCard;
  a.bigskills = [ex]; nurse.anger = nurse.angerMax; a.manaNow = 10;
  const r1 = e.useCard(a, ex.uid, a.cells[1].cellid); if (r1) console.log('  EX refused', r1);
  const exHeal = Math.max(...a.cells.map(delayed));
  // a skill card heal (Healing Spell 100230 if the Nurse has it, else any heal skill of hers)
  const before = a.cells[1].hpNow;
  const sk = e.createCard(nurse, 102860) as BCard; // Ether Flask (type 4): heal an ally
  a.cardsNow = [sk]; a.manaNow = 10;
  const r2 = e.useCard(a, sk.uid, a.cells[1].cellid); if (r2) console.log('  skill refused', r2);
  return { exHeal, skillHeal: a.cells[1].hpNow - before };
};
const plain = run(false), withPupil = run(true);
checks.push([`Dryad Seed delayed heal after the Nurse's EX: ${plain.exHeal} without, ${withPupil.exHeal} with Rune Pupil (EX is no skill card)`, plain.exHeal > 0 && withPupil.exHeal === plain.exHeal]);
checks.push([`skill card heal: ${plain.skillHeal} -> ${withPupil.skillHeal} with Rune Pupil (+50%)`, plain.skillHeal > 0 && withPupil.skillHeal === Math.ceil(plain.skillHeal * 1.5)]);

// Python Scale
{
  const a = team('A', [110001, 110002, 110003, 110004]);
  const b = team('B', [110006, 110002, 110004, 110011]);
  const e = new Engine('scale', [a, b], { seed: 3 });
  e.start(); e.startTurn(a);
  const g = e.createCard(a.cells[0], 109917) as BCard; a.cardsNow = [g]; a.manaNow = 10;
  e.useCard(a, g.uid, a.cells[0].cellid);
  const blockOf = (c: BCell) => c.states.filter((s) => s.cfgId === 8).reduce((n, s) => n + s.nowStack, 0);
  const before = a.cells.slice(1).map(blockOf);
  e.endTurn(a); e.startTurn(b);
  e.damage(0, a.cells[0], 10000, 'AF', 'all');
  const after = a.cells.slice(1).map(blockOf);
  checks.push([`Python Scale: wearer fell (${a.cells[0].hpNow} HP), allies' Block ${before} -> ${after}`, a.cells[0].hpNow <= 0 && after.every((x, i) => x > before[i])]);
}
// Python Scale with one ally left (live report 2026-12-02: bot 608's wearer fell last-but-one, the ally got nothing): the dying
// hero still counts in liveAtkCells() while its getDeadlyHurt triggers run, so size(...) > 1 holds.
{
  const a = team('A', [110001, 110002, 110003, 110004]);
  const b = team('B', [110006, 110002, 110004, 110011]);
  const e = new Engine('scale2', [a, b], { seed: 3 });
  e.start(); e.startTurn(a);
  const g = e.createCard(a.cells[0], 109917) as BCard; a.cardsNow = [g]; a.manaNow = 10;
  e.useCard(a, g.uid, a.cells[0].cellid);
  e.endTurn(a); e.startTurn(b);
  e.damage(0, a.cells[1], 10000, 'AF', 'all');
  e.damage(0, a.cells[2], 10000, 'AF', 'all');
  const blockOf = (c: BCell) => c.states.filter((s) => s.cfgId === 8).reduce((n, s) => n + s.nowStack, 0);
  const last = a.cells[3];
  const before = blockOf(last);
  e.damage(0, a.cells[0], 10000, 'AF', 'all');
  checks.push([`Python Scale, one ally left: wearer ${a.cells[0].hpNow} HP, last ally's Block ${before} -> ${blockOf(last)}`,
    a.cells[0].hpNow <= 0 && blockOf(last) > before]);
}
for (const [what, ok] of checks) console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
process.exit(checks.every(([, ok]) => ok) ? 0 : 1);
