// Spectators and Battle TV replays see a "Choose: A or B" (kind 2, e.g. Apprentice's Blank Scroll) as a played pick (ty 2), the
// watched player's own too; the chooser keeps ty 1 (its dialog), the opponent gets ty 2 as before. With ty 1 the spectator's
// client added the picked offer card to the hand next to the scroll the effect creates: two copies (live report 2026-12-11).
// Usage: npx tsx tools/test_spectator_choice.ts
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
import { maskFor } from '../src/battle.ts';

const n = (v: unknown) => Number(v) || 0;
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number, talent = 0) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, 200, 200, n(lv(h).attack), 0, 100,
  h * 10, `${t.teamid}_${h}`, [], talent);
let ok = true;
const check = (what: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${what}`); ok &&= cond; };

const A = new BTeam('A', false, 'A'), B = new BTeam('B', false, 'B');
[110004, 110001, 110002, 110003].forEach((h, i) => A.cells.push(mk(A, i + 1, h, i ? 0 : 110004001)));
[110006, 110008, 110014, 110024].forEach((h, i) => B.cells.push(mk(B, i + 1, h)));
const e = new Engine('spec', [A, B], { seed: 7 });
e.start();
e.startTurn(A);
A.manaNow = 10;
const scroll = new BCard('skill_blank', 100460, A, A.cells[0]);
A.cardsNow.push(scroll);
e.takeEvents();
e.useCard(A, scroll.uid, B.cells[0].cellid);
e.choose(A, [A.selectLib1[0].uid]);
const evs = e.takeEvents();
const tyOf = (list: typeof evs) => list.filter((x) => x.type === 'ShowChooseCardEvent').map((x) => x.body.ty);
const oneFor = (list: typeof evs, team: string) => list.some((x) => x.type === 'ShowChooseOneEvent' && x.body.teamid === team);
check(`the engine offers the Blank Scroll choice as kind 2 (ty ${tyOf(evs)})`, evs.some((x) => x.type === 'ShowChooseCardEvent' && x.body.kind === 2));
check(`chooser: dialog ty 1, no ShowChooseOne (got ${tyOf(maskFor(evs, 'A'))})`, tyOf(maskFor(evs, 'A')).join() === '1' && !oneFor(maskFor(evs, 'A'), 'A'));
check(`opponent: ty 2 (got ${tyOf(maskFor(evs, 'B'))})`, tyOf(maskFor(evs, 'B')).join() === '2');
for (const team of ['A', 'B']) {
  const w = maskFor(evs, team, true);
  check(`spectator watching ${team}: ty 2 and the ShowChooseOne that closes it (got ${tyOf(w)})`, tyOf(w).join() === '2' && oneFor(w, 'A'));
}
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
