// Crusader Emblem (109992): the first Skill card the team plays each turn has +50% damage, healing and Shield (state 46 on the card).
// A "Choose" Skill card's effect is its picked option (skill_type 7, played by the card: BCard.parent), which got no +50%:
// Alchemist's Healing Spray heal and Ground Elixir Shield (live report 2026-12-12). Now the option takes its card's bonus.
// Usage: npx tsx tools/test_emblem_choice.ts
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

const n = (v: unknown) => Number(v) || 0;
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, 300, 300, n(lv(h).attack), 0, 100,
  h * 10, `${t.teamid}_${h}`, [], 0);
let ok = true;
const check = (what: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${what}`); ok &&= cond; };

/** Plays `skill` (a Choose card) with the given option index; returns [heal given, Shield given] to the team. */
function run(skill: number, pick: number, emblem: boolean) {
  const A = new BTeam('A', false, 'A'), B = new BTeam('B', true, 'B');
  [110028, 110001, 110002, 110003].forEach((h, i) => A.cells.push(mk(A, i + 1, h)));
  [110006, 110008, 110014, 110024].forEach((h, i) => B.cells.push(mk(B, i + 1, h)));
  const e = new Engine('em' + skill + pick + emblem, [A, B], { seed: 1 });
  e.start();
  e.startTurn(A);
  A.manaNow = 10;
  for (const c of A.cells) c.hpNow = 100;
  const alch = A.cells[0];
  const card = new BCard('skill_choice', skill, A, alch);
  A.cardsNow.push(card);
  if (emblem) e.addState(card, 46, 1); // what the Emblem's hand script puts on the first Skill card
  e.useCard(A, card.uid, alch.cellid);
  const offer = A.selectLib1;
  // what the chooser's client gets: it adds up the card's own LE35_0 / LE35_7 entries for the number it shows
  const shown = e.takeEvents().filter((x) => x.type === 'ShowChooseCardEvent').pop()!.body.cards as { uid: string; states: { owner: string; seqtype: string[]; seqvalue: number[] }[] }[];
  const bonus = shown.map((c) => c.states.reduce((t, x) => t + x.seqtype.reduce((u, k, i) => u + (/^LE35_[07]$/.test(k) ? x.seqvalue[i] : 0), 0), 0));
  check(`${skill} options ${emblem ? 'with' : 'without'} the Emblem show a bonus of ${bonus}`, shown.length === 2 && bonus.every((x) => x === (emblem ? 0.5 : 0)));
  check(`  the engine's options stay without states`, offer.every((c) => c.states.every((x) => x.seq.every((q) => q.key !== 'LE35_7'))));
  e.choose(A, [offer[pick].uid]);
  const heal = A.cells.reduce((s, c) => s + c.hpNow - 100, 0);
  const shield = A.cells.reduce((s, c) => s + (c.states.find((x) => x.cfgId === 19)?.seq.find((q) => q.key === 'LE18')?.value ?? 0), 0);
  return [heal, shield];
}
const [h0] = run(102850, 0, false), [h1] = run(102850, 0, true);
check(`Healing Spray heal: ${h0} -> ${h1} with the Emblem (+50%)`, h0 > 0 && h1 === 4 * Math.ceil(1.5 * (h0 / 4) - 1e-9));
const [, s0] = run(102840, 1, false), [, s1] = run(102840, 1, true);
check(`Ground Elixir Shield: ${s0} -> ${s1} with the Emblem (+50%)`, s0 > 0 && s1 === 4 * Math.ceil(1.5 * (s0 / 4) - 1e-9));
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
