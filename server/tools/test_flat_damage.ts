// Damage whose value is already worked out (the scripts' stages "DEF": Counter, Burn, Lockdown, ...) takes no damage bonus of the hero it
// runs on. Live report 2026-12-17: Rune Pupil (skill cards +50%) and Infinite Helmet (EX +50%) raised Counter damage; the same way a
// hero's own Rune Pupil raised the Burn / Lockdown damage it took. And a hit plays its effect once (Lockdown, Iron Anchor: twice).
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
function team(id: string, heroes: number[]): BTeam {
  const t = new BTeam(id, true, id);
  t.manaBase = Number(globalStr('initMana')) || 3;
  heroes.forEach((h, i) => {
    const lv = table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
    t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, 200, 200, Number(lv.attack), 0, 100, h * 10, `${id}_${h}`, [], 0));
  });
  return t;
}
let ok = true;
const check = (w: string, c: unknown) => { console.log(`${c ? 'ok  ' : 'FAIL'} ${w}`); ok &&= !!c; };
const setup = () => {
  const a = team('A', [110001, 110002, 110003, 110004]), b = team('B', [110006, 110002, 110004, 110011]);
  const e = new Engine('flat', [a, b], { seed: 5 });
  e.start(); e.startTurn(a);
  return { a, b, e };
};
const lex = (value: number) => [{ key: 'LEX', value, perStack: false }];
const play = (e: Engine, a: BTeam, c: BCell, skill: number, target: BCell) => {
  const card = e.createCard(c, skill) as BCard;
  a.cardsNow = [card]; a.manaNow = 10;
  const r = e.useCard(a, card.uid, target.cellid);
  if (r) console.log('  card refused', skill, r);
};
const GEAR: [string, number[]][] = [['no gear', []], ['Rune Pupil', [109915]], ['Infinite Helmet', [109900]], ['both', [109915, 109900]]];
for (const [what, id] of [['Counter', 52], ['Frost Counter', 58], ['Burn Counter', 59]] as const) {
  const got = GEAR.map(([, gear]) => {
    const { a, b, e } = setup();
    for (const g of gear) e.addState(b.cells[0], g, 1);
    e.addState(b.cells[0], id, 1, lex(10));
    const hp = a.cells[0].hpNow;
    play(e, a, a.cells[0], 100110, b.cells[0]);
    return hp - a.cells[0].hpNow;
  });
  check(`${what} 10 with ${GEAR.map(([n], i) => `${n} ${got[i]}`).join(', ')}`, got.every((x) => x === 10));
}
for (const gear of [[], [109915], [109900]]) {
  const { a, b, e } = setup();
  for (const g of gear) { e.addState(a.cells[0], g, 1); }
  e.addState(a.cells[0], 103241, 1, lex(20));
  const hp = a.cells[0].hpNow;
  play(e, a, a.cells[0], 100110, b.cells[0]);
  check(`Lockdown 20 on a hero with ${gear[0] ?? 'no gear'}: took ${hp - a.cells[0].hpNow}`, hp - a.cells[0].hpNow === 20);
}
{ // the receiver's "damage taken" still counts: Vulnerable & co. on the countered hero
  const { a, b, e } = setup();
  e.addState(b.cells[0], 52, 1, lex(10));
  e.addState(a.cells[0], 104, 1, [{ key: 'LE7_0', value: 0.5, perStack: false }]);
  const hp = a.cells[0].hpNow;
  play(e, a, a.cells[0], 100110, b.cells[0]);
  check(`Counter 10 on a hero taking +50%: ${hp - a.cells[0].hpNow}`, hp - a.cells[0].hpNow === 15);
}
{ // a card's own bonuses stay: Rune Pupil on a skill card, Infinite Helmet on an EX
  const dmg = (gear: number[], skill: number) => {
    const { a, b, e } = setup();
    for (const g of gear) e.addState(a.cells[0], g, 1);
    const hp = b.cells.reduce((s, c) => s + c.hpNow, 0);
    play(e, a, a.cells[0], skill, b.cells[0]);
    return hp - b.cells.reduce((s, c) => s + c.hpNow, 0);
  };
  check(`Tracking Shot-type skill card: ${dmg([], 100330)} -> ${dmg([109915], 100330)} with Rune Pupil`, dmg([109915], 100330) > dmg([], 100330));
}
{ // Burn 10 on a hero with their own Rune Pupil / Infinite Helmet
  const got = GEAR.map(([, gear]) => {
    const { a, e } = setup();
    for (const g of gear) e.addState(a.cells[0], g, 1);
    e.addState(a.cells[0], 15, 1, lex(10));
    const hp = a.cells[0].hpNow;
    e.endTurn(a);
    return hp - a.cells[0].hpNow;
  });
  check(`Burn 10 on a hero with ${GEAR.map(([n], i) => `${n} ${got[i]}`).join(', ')}`, got.every((x) => x === 10));
}
{ // each hit plays its effect once
  const fx = (skill: number, row: number, prep: (a: BTeam, b: BTeam, e: Engine) => void) => {
    const { a, b, e } = setup();
    prep(a, b, e);
    e.takeEvents();
    play(e, a, a.cells[0], skill, b.cells[0]);
    const n = new Map<string, number>();
    for (const x of e.takeEvents()) {
      const q = x.body as { skeffcfgid: number; defcell: string };
      if (x.type === 'AttributeEvent' && q.skeffcfgid === row) n.set(q.defcell, (n.get(q.defcell) ?? 0) + 1);
    }
    return [...n].map(([c, k]) => `${c} x${k}`).join(', ');
  };
  const lock = fx(100110, 3324001, (a, _b, e) => { e.addState(a.cells[0], 103241, 1, lex(20)); });
  check(`Lockdown effect: ${lock}`, lock === 'A_1 x1');
  const anchor = fx(103631, 2363102, () => {}), anchor2 = fx(103631, 2363103, () => {});
  check(`Iron Anchor effects: ${anchor}; ${anchor2}`, anchor === 'B_1 x1' && anchor2 === 'B_2 x1');
}
console.log(ok ? 'OK' : 'FAILED');
process.exit(ok ? 0 : 1);
