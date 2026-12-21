// The number a card shows is what it gives (live reports 2026-12-17): its descPara1 counts what its script adds for Block, Energy, lost HP, hand,
// Charge, Shield or Mana. Evaluates descPara1 the way the client does (the port's SkillDescExpression.cs, in floats) and plays the card.
import { table, globalStr } from '../src/cfg.ts';
import { Engine, BTeam, BCell, BCard } from '../src/battle/engine.ts';
let ok = true;
const check = (w: string, c: unknown) => { console.log(`${c ? 'ok  ' : 'FAIL'} ${w}`); ok &&= !!c; };
const f = Math.fround;
interface Case { atk: number; bonus: number; block: number; energy: number; lost: number; hand: number; charge: number; shield: number; mana: number }
const NONE: Case = { atk: 10, bonus: 0, block: 0, energy: 0, lost: 0, hand: 0, charge: 0, shield: 0, mana: 10 };
function shown(skill: number, c: Case): number {
  const d = table('Cfg_SkillDefine_Json')[skill], mod = f(1 + c.bonus);
  const up = (x: number) => Math.ceil(f(x));
  // float arithmetic: every product is rounded to a float as the client's parser does (a / b is a * (1 / b) there)
  const js = String(d.descPara1).replace(/attacker\.curAtk/g, 'atk').replace(/\/(B|100)/g, '*F(1/$1)');
  const v = new Function('A', 'B', 'atk', 'Damage', 'Heal', 'curAnger', 'lostHp', 'curShield', 'curMana', 'cardsNowNum', 'cellStateAdd', 'toCeil', 'toClamp', 'toDamage', 'F',
    `return ${js}`)(f(Number(d.A)), f(Number(d.B)), c.atk, mod, mod, c.energy, c.lost, c.shield, c.mana, c.hand,
    (id: number) => ({ 8: c.block, 56: c.charge })[id] ?? 0, up, (x: number) => Math.max(1, x), (x: number) => Math.max(1, Math.ceil(f(f(x * mod) - 0.0001))), f);
  return mod >= 1 ? Math.ceil(f(f(v) - 0.0001)) : Math.floor(f(f(v) + 0.0001));
}
function play(skill: number, c: Case): number {
  const def = table('Cfg_SkillDefine_Json')[skill], type = Number(def.skill_type);
  const team = (id: string, heroes: number[], a: number) => {
    const t = new BTeam(id, true, id);
    t.manaBase = Number(globalStr('initMana')) || 3;
    heroes.forEach((h, i) => t.cells.push(new BCell(t, `${id}_${i + 1}`, i + 1, h, 1, 900, 900, a, 0, 100, h * 10, `${id}_${h}`, [], 0)));
    return t;
  };
  const a = team('A', [Number(def.owner), 110002, 110003, 110004], c.atk), b = team('B', [110006, 110002, 110004, 110011], 10);
  const e = new Engine('totals', [a, b], { seed: 5 });
  e.start(); e.startTurn(a);
  const me = a.cells[0];
  for (const t of [...a.cells, ...b.cells]) t.states = [];
  if (c.bonus) e.addState(me, 104, 1, [`LE5_${type}`, `LE9_${type}`].map((key) => ({ key, value: c.bonus, perStack: false })));
  if (c.block) e.addState(me, 8, c.block);
  if (c.charge) e.addState(me, 56, c.charge);
  if (c.shield) e.addState(me, 19, 1, [{ key: 'LE18', value: c.shield, perStack: false }]);
  me.anger = type === 3 ? 100 : c.energy; me.hpNow -= c.lost;
  const card = e.createCard(me, skill) as BCard;
  a.cardsNow = [...(type === 3 ? [] : [card]), ...Array.from({ length: c.hand }, () => e.createCard(a.cells[1], 100210) as BCard)];
  if (type === 3) a.bigskills = [card];
  a.manaNow = c.mana;
  const hp = b.cells.map((x) => x.hpNow), own = me.hpNow;
  e.takeEvents();
  const r = e.useCard(a, card.uid, b.cells[0].cellid);
  if (r) { console.log('  card refused', skill, r); ok = false; }
  if (skill === 102631) return Number(me.states.find((s) => s.cfgId === 52)?.seq[0]?.value);
  if (skill === 102240 || skill === 102241) return me.hpNow - own;
  const hits = b.cells.map((x, i) => hp[i] - x.hpNow), hit = hits.filter((x) => x > 0);
  if (skill === 103920 || skill === 103921) return hits.reduce((s, x) => s + x, 0);
  if (skill === 101530 || skill === 101531) { // the first of its two hits
    const ev = e.takeEvents().find((x) => x.type === 'AttributeEvent' && String((x.body as any).defcell ?? '').startsWith('B_'));

    return hp[0] - Number((ev?.body as any)?.fvalue);
  }
  return skill === 104221 ? hits[1] : hit[0];
}
const each = (k: keyof Case, vs: number[]) => vs.map((v) => ({ [k]: v }));
const cards: [string, number[], Partial<Case>[]][] = [
  ['Counter Blade', [102631], each('block', [0, 1, 2, 3])],
  ['Positron Cannon', [103341], each('energy', [0, 1, 7, 20, 33, 50, 99, 100])],
  ['Cosmic Dragon Breath', [103531], each('energy', [0, 1, 7, 20, 33, 50, 99, 100])],
  ['Reckless Slash', [100820], each('lost', [0, 1, 2, 3, 37, 80, 131])],
  ['Rage Recovery', [102240, 102241], each('lost', [100, 101, 102, 103, 150, 250])],
  ['Chain Dance', [102250, 102251], each('lost', [0, 1, 9, 10, 11, 50, 99])],
  ['Quick Shot', [101530, 101531], each('block', [0, 1, 2, 3])],
  ['Silver Holy Bullet', [101550, 101551, 101552], each('block', [0, 1, 2, 3])],
  ['Supernova Ironfist', [101920, 101921], [0, 1, 4, 9].flatMap((hand) => [0, 1, 3].map((charge) => ({ hand, charge })))],
  ['Light of Daybreak', [104220, 104221], each('shield', [0, 1, 5, 6, 23, 40])],
];
for (const [name, skills, cases] of cards) for (const skill of skills) {
  const bad: string[] = [];
  let n = 0;
  for (let atk = 6; atk <= 30; atk += 3) for (const bonus of [0, 0.2, 0.5, 0.65, -0.25]) for (const x of cases) {
    const c = { ...NONE, atk, bonus, ...x }, s = shown(skill, c), g = play(skill, c);
    n++;
    if (g !== (name === 'Rage Recovery' ? Math.min(s, c.lost) : s)) bad.push(`attack ${atk} bonus ${bonus} ${JSON.stringify(x)}: shows ${s}, gives ${g}`);
  }
  check(`${name} ${skill}: shows what it gives in ${n - bad.length} of ${n} cases ${bad.slice(0, 4).join('; ')}`, !bad.length);
}
for (const skill of [103920, 103921]) { // split among four: each share is rounded up, so up to 3 more in total
  const bad: string[] = [];
  let n = 0;
  for (let atk = 6; atk <= 30; atk += 3) for (const bonus of [0, 0.5, -0.25]) for (const mana of [0, 1, 4, 10]) {
    const c = { ...NONE, atk, bonus, mana }, s = shown(skill, c), g = play(skill, c);
    n++;
    if (g !== Math.ceil(s / 4) * 4) bad.push(`attack ${atk} bonus ${bonus} Mana ${mana}: shows ${s}, gives ${g}`);
  }
  check(`Astral Blast ${skill}: the shown total is split among the enemies in ${n - bad.length} of ${n} cases ${bad.slice(0, 4).join('; ')}`, !bad.length);
}
const rep = shown(102631, { ...NONE, atk: 11, bonus: 0.5, block: 3 });
check(`the reported Counter Blade: 11 attack, Rune Pupil, 3 Blocks shows ${rep}`, rep === 27);
console.log(ok ? 'OK' : 'FAILED');
process.exit(ok ? 0 : 1);
