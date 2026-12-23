// Hand and deck rules: (1) a turn's draw fills the hand up to the limit and stops (8 -> 10, 10 -> none, 3 -> 8; nothing burns);
// (2) Lunar Essence (gear 109938, "Hand size +2") raises the limit to 12 while its hero wears it; (3) gear a hero has equipped
// does not come back when the library is rebuilt.
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';

const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number, items: number[] = []) =>
  new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, Number(lv(h).hpMax), Number(lv(h).hpMax), Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, items, 0);
const LUNAR = 109938;
function setup(gear: number[] = []) {
  const mkTeam = (id: string, g: number[]) => {
    const t = new BTeam(id, true, id);
    t.manaBase = Number(globalStr('initMana')) || 3;
    [110001, 110003, 110004, 110002].forEach((h, i) => t.cells.push(mk(t, i + 1, h, i === 0 ? g : [])));
    return t;
  };
  const e = new Engine('hand', [mkTeam('A', gear), mkTeam('B', [])], { seed: 3 });
  e.start();
  e.takeEvents();
  return e;
}
let fails = 0;
const check = (what: string, ok: boolean) => { console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`); if (!ok) fails++; };
const burnedIn = (evs: { type: string; body: Record<string, unknown> }[]) =>
  evs.filter((v) => v.type === 'CardGroupEvent').reduce((n, v) => n + ((v.body.cards as { ty: number }[]) ?? []).filter((c) => Number(c.ty) === 9).length, 0);

// (1) draw up to the limit
for (const [have, want] of [[8, 10], [10, 10], [3, 8], [0, 5]]) {
  const e = setup();
  const A = e.teams[0];
  A.cardsNow = A.cardsLib.splice(0, have);
  e.startTurn(A);
  const evs = e.takeEvents();
  check(`hand ${have} -> ${A.cardsNow.length} (want ${want}), burned ${burnedIn(evs)}`, A.cardsNow.length === want && burnedIn(evs) === 0);
}

// (2) Lunar Essence: hand limit 12 while worn
{
  const e = setup([LUNAR]);
  const A = e.teams[0];
  const base = e.handLimit(A);
  const card = new BCard('lunar', LUNAR, A, A.cells[0]);
  A.cardsNow = [card];
  A.manaNow = 10;
  const r = e.useCard(A, card.uid, A.cells[0].cellid);
  check(`Lunar Essence played (result ${r}), limit ${base} -> ${e.handLimit(A)}`, r === 0 && e.handLimit(A) === base + 2);
  A.cardsNow = A.cardsLib.splice(0, 9);
  e.endTurn(A);
  e.endTurn(e.teams[1]);
  check(`with Lunar Essence a turn fills to ${A.cardsNow.length} (want 12)`, A.cardsNow.length === 12);

  // (3) the equipped gear is not rebuilt into the library
  check(`usedItems on its hero: [${A.cells[0].usedItems}]`, A.cells[0].usedItems.includes(LUNAR));
  A.cardsLib = [];
  A.cardsNow = [];
  e.draw(A, 1); // empty library -> createCardsLib
  const all = [...A.cardsLib, ...A.cardsNow].map((c) => c.skillId);
  check(`rebuilt library has no Lunar Essence (${all.length} cards)`, !all.includes(LUNAR));
}
// gear not yet played does come back
{
  const e = setup([LUNAR]);
  const A = e.teams[0];
  const all = [...A.cardsLib].map((c) => c.skillId);
  check('unplayed gear is in the starting library', all.includes(LUNAR));
}
// gear drawn as the old library's last card is in the hand when the library is rebuilt mid-draw (live battle: two Holy Codex)
{
  const e = setup([LUNAR]);
  const A = e.teams[0];
  const card = A.cardsLib.find((c) => c.skillId === LUNAR)!;
  A.cardsLib = [card];
  A.cardsNow = [];
  e.draw(A, 3);
  const inHand = A.cardsNow.filter((c) => c.skillId === LUNAR).length;
  const inLib = A.cardsLib.filter((c) => c.skillId === LUNAR).length;
  check(`rebuild mid-draw: Lunar Essence in hand ${inHand}, in the new library ${inLib} (want 1 / 0), hand ${A.cardsNow.length}`,
    inHand === 1 && inLib === 0 && A.cardsNow.length === 3);
}
console.log(fails ? `${fails} FAILED` : 'ALL OK');
process.exit(fails ? 1 : 0);
