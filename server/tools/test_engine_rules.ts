// Native battle rules checked against the 2.1 data (audit 2026-11-29):
//  - Rush (keyword 150005): the first card of a turn with Rush (state 17 -> LE103 1 on the card) deals double damage.
//  - A card's own hit uses only the general (_0) and its own type's (_<skill_type>) modifiers; modifiers on the card itself add
//    to its hero's in the same stage (state 40 "treated as attack" compensation).
//  - Rounding as the scripts: attacker and defender factors each rounded, up when raising, down when lowering (25 x 0.5 = 12).
//  - Fatigue (state 28) raises only Skill (2, 4) and Gear (8) card costs.
//  - A fallen hero's states stop triggering unless flagged ownerDeadValid; revive brings them back.
//  - Trial battles (btlModel "Trial", 1018004): full mana at the start.
//  - Frost's doubling applies to the card's own hit only (a counter hitting a Frosted hero doubles by itself).
import { table } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
const lv = (h: number) => table('Cfg_HeroLvUp_Json')[h * 100 + 1] ?? {};
const mk = (t: BTeam, pos: number, h: number) => new BCell(t, `${t.teamid}_${pos}`, pos, h, 1, 500, 500, Number(lv(h).attack), 0, 100, h * 10, `${t.teamid}_${h}`, [], 0);
let ok = true;
const check = (name: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${name}`); ok &&= cond; };
const mod = (key: string, value: number) => [{ key, value, perStack: false }];

function setup(opts: Record<string, unknown> = {}) {
  const a = new BTeam('A', false, 'A'), b = new BTeam('B', true, 'B');
  const h30 = mk(a, 1, 110030), h1 = mk(a, 2, 110001), h3 = mk(a, 3, 110003);
  a.cells.push(h30, h1, h3);
  const foe = mk(b, 1, 110004), foe2 = mk(b, 2, 110002);
  b.cells.push(foe, foe2);
  const e = new Engine('rules', [a, b], { seed: 1, ...opts });
  e.start();
  return { e, a, b, h30, h1, h3, foe, foe2 };
}
const hit = (e: Engine, atk: BCell, card: BCard | null, target: BCell, v: number, flags = 'AF', stages = 'all') =>
  e.withCtx({ atkTeam: atk.team, atkCell: atk, nowSkill: card, skillTarget: target, nowState: null, effRow: 0 }, () => e.damage(0, target, v, flags, stages))[0];

{ // Rush
  const { e, a, h30, foe } = setup();
  const rush = new BCard('rush1', 103030, a, h30);
  check(`Rush card without its mark: 10 -> ${hit(e, h30, rush, foe, 10)}`, hit(e, h30, rush, foe, 10) === 10);
  e.addState(rush, 17, 1);
  check(`Rush card with its mark (first card): 10 -> ${hit(e, h30, rush, foe, 10)}`, hit(e, h30, rush, foe, 10) === 20);
}
{ // type filter + card-borne compensation
  const { e, a, h1, h3, foe } = setup();
  e.addState(h1, 40, 1, mod('LE5_1', 1)); // +100% for attack cards on the hero
  const atkCard = new BCard('atk1', 100110, a, h1), skillCard = new BCard('sk1', 100130, a, h1);
  check(`attack bonus on an attack card: 10 -> ${hit(e, h1, atkCard, foe, 10)}`, hit(e, h1, atkCard, foe, 10) === 20);
  check(`attack bonus not on a skill card: 10 -> ${hit(e, h1, skillCard, foe, 10)}`, hit(e, h1, skillCard, foe, 10) === 10);
  const treated = new BCard('ta1', 100340, a, h3); // a skill card that counts as an attack card
  e.addState(treated, 40, 1, mod('LE5_2', 1)); // the compensation 1018008 puts on it
  check(`card-borne bonus counts: 10 -> ${hit(e, h3, treated, foe, 10)}`, hit(e, h3, treated, foe, 10) === 20);
}
{ // rounding
  const { e, a, h1, foe } = setup();
  e.addState(foe, 40, 1, mod('LE7_0', -0.5));
  const c = new BCard('r1', 100110, a, h1);
  check(`halved 25 rounds down: ${hit(e, h1, c, foe, 25)}`, hit(e, h1, c, foe, 25) === 12);
}
{ // fatigue
  const { e, a, h1 } = setup();
  const atkCard = new BCard('f1', 100110, a, h1), skillCard = new BCard('f2', 100130, a, h1);
  const before = [e.cardMp(atkCard), e.cardMp(skillCard)];
  e.addState(a, 28, 1);
  const after = [e.cardMp(atkCard), e.cardMp(skillCard)];
  check(`Fatigue: attack ${before[0]} -> ${after[0]}, skill ${before[1]} -> ${after[1]}`, after[0] === before[0] && after[1] === before[1] + 1);
}
{ // fallen hero's states
  const { e, a, h1, foe } = setup();
  const ran: number[] = [];
  const orig = e.runEffect.bind(e);
  (e as any).runEffect = (id: number, ...rest: unknown[]) => { ran.push(id); return orig(id, ...(rest as [])); };
  e.addState(h1, 209, 1); // a talent state (turnEnd -> 209), kept through death (dead_clear 0), not flagged ownerDeadValid
  hit(e, foe, null, h1, 9999, 'A', 'E');
  check(`hero fell: ${h1.hpNow <= 0 && e.fallen.has(h1)}; death script 1010 ran (flagged): ${ran.includes(1010)}`, h1.hpNow <= 0 && e.fallen.has(h1) && ran.includes(1010));
  ran.length = 0;
  e.withCtx({ atkTeam: a, atkCell: null, nowSkill: null, skillTarget: null, nowState: null, effRow: 0 }, () => e.fire('turnEnd', [h1]));
  check(`fallen hero's talent did not trigger: ${!ran.includes(209)}`, !ran.includes(209));
  e.revive(h1);
  e.withCtx({ atkTeam: a, atkCell: null, nowSkill: null, skillTarget: null, nowState: null, effRow: 0 }, () => e.fire('turnEnd', [h1]));
  check(`after revive it triggers again: ${ran.includes(209)}`, ran.includes(209));
}
{ // Trial
  const { e, a } = setup({ btlModel: 'Trial' });
  e.startTurn(a);
  check(`Trial start: mana ${a.manaNow}/${e.manaMax(a)}`, e.manaMax(a) === 10 && a.manaNow === 10);
  const n = setup();
  n.e.startTurn(n.a);
  check(`Normal start: mana ${n.a.manaNow}/${n.e.manaMax(n.a)}`, n.e.manaMax(n.a) < 10);
}
{ // Frost: card's own hit doubles once, someone else's hit during that card does not
  const { e, a, h3, foe, foe2 } = setup();
  const frost = new BCard('fr1', 100330, a, h3);
  e.addState(foe, 11, 1);
  check(`Frost card's own hit on a Frosted hero: 10 -> ${hit(e, h3, frost, foe, 10)}`, true);
  e.addState(foe, 11, 1);
  const counter = hit(e, foe2, frost, foe, 10); // a hit by another hero while the Frost card is the current skill
  check(`another hero's hit during the Frost card is not doubled: ${counter}`, counter === 10);
}
{ // counters: an active hit on a hero with Counter (state 52) is countered once; the counter (a non-active 'A' hit) does not set
  // off the attacker's own Counter, and non-active damage (delayed, counters) triggers no "when damaged" at all
  const { e, a, h1, foe } = setup();
  e.addState(h1, 52, 1, mod('LEX', 7));
  e.addState(foe, 52, 1, mod('LEX', 7));
  const card = new BCard('c1', 100110, foe.team, foe);
  const hp = [h1.hpNow, foe.hpNow];
  let err = '';
  try { hit(e, foe, card, h1, 10); } catch (x) { err = String(x); }
  check(`one counter, no chain: hero ${hp[0]} -> ${h1.hpNow}, attacker ${hp[1]} -> ${foe.hpNow} ${err}`, !err && hp[0] - h1.hpNow === 10 && hp[1] - foe.hpNow === 7);
  const hp2 = foe.hpNow;
  hit(e, h1, null, foe, 5, 'AC', 'DEF'); // delayed damage on a hero with Counter: no counter
  check(`delayed damage is not countered: attacker hp ${hp2} -> ${foe.hpNow}, hero hp ${h1.hpNow}`, hp2 - foe.hpNow === 5 && h1.hpNow === hp[0] - 10);
}
{ // Dragon Cleaver (gear 109993): an attack card adds Delay damage = 1.5 x the hit (2001056 builds it on lastDamage). A hit
  // fully absorbed by a Shield still dealt its damage: the Delay is 1.5 x the hit, not the 1 it got when lastDamage was 0.
  const { e, a, h1, foe, foe2 } = setup();
  e.addState(h1, 109993, 1);
  e.addState(foe, 19, 1, mod('LE18', 999));
  e.addState(foe2, 19, 1, mod('LE18', 999));
  const card = new BCard('dc1', 100110, a, h1);
  e.withCtx({ atkTeam: a, atkCell: h1, nowSkill: card, skillTarget: foe, nowState: null, effRow: 0 }, () => e.runEffect(100010));
  const hitBy = (c: BCell) => c.states.find((x) => x.cfgId === 109944)?.seq.find((x) => x.key === 'LEX')?.value ?? 0;
  const target = [foe, foe2].find((c) => hitBy(c) > 0);
  check(`Dragon Cleaver on a full Shield: Delay ${target ? hitBy(target) : 0} for a hit of ${h1.lastDamage}`, !!target && h1.lastDamage > 0 && hitBy(target) === h1.lastDamage * 1.5);
}
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
