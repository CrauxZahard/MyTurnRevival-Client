// Result-screen stats: Guiding Light (Archbishop 104430 -> state 104431 on an enemy) heals the Archbishop's most injured ally
// whenever the marked enemy is hit; that healing counts for the Archbishop, not for the marked enemy (live report 2026-12-11:
// a hero without any healing showed 144 healing). A hero's own heal still counts for itself.
// Usage: npx tsx tools/test_heal_credit.ts
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

const n = (v: unknown) => Number(v) || 0;
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, 200, 200, n(lv(h).attack), 0, 100,
  h * 10, `${t.teamid}_${h}`, [], 0);
let ok = true;
const check = (what: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${what}`); ok &&= cond; };

const A = new BTeam('A', false, 'A'), B = new BTeam('B', false, 'B');
[110001, 110002, 110003, 110004].forEach((h, i) => A.cells.push(mk(A, i + 1, h)));
[110044, 110006, 110008, 110014].forEach((h, i) => B.cells.push(mk(B, i + 1, h)));
const e = new Engine('heal', [A, B], { seed: 3 });
e.start();
e.startTurn(B);
B.manaNow = 10;
const arch = B.cells[0], marked = A.cells[0];
B.cells[1].hpNow = 100; // an injured ally to heal
const play = (id: number, owner: BCell, target: BCell) => {
  const c = new BCard('skill_' + id + Math.random(), id, owner.team, owner);
  owner.team.cardsNow.push(c);
  owner.team.manaNow = 10;
  const r = e.useCard(owner.team, c.uid, target.cellid);
  if (r) console.log(`  card ${id} refused: ${r}`);
};
play(104430, arch, marked); // Guiding Light on the enemy
const before = B.cells[1].hpNow;
play(100610, B.cells[1], marked); // an ally's Attack hits the marked enemy
check(`the Archbishop's ally was healed (${before} -> ${B.cells[1].hpNow})`, B.cells[1].hpNow > before);
check(`healing counts for the Archbishop (${arch.stats.heal}), not the marked enemy (${marked.stats.heal})`,
  arch.stats.heal === B.cells[1].hpNow - before && marked.stats.heal === 0);
const own = B.cells[2];
own.hpNow = 150;
const h0 = arch.stats.heal;
play(104420, arch, own); // Holy Grail: the Archbishop's own heal
check(`own heal still counts for the healer (+${arch.stats.heal - h0})`, arch.stats.heal > h0);
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
