// Neuvillette (hero 110052, H052): content integrity and skill behaviour on the battle engine.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { baseTable, table } from '../src/cfg.ts';

const HERO = '110052';
const BLUE_GOLD = ['110035', '110041', '110045', '110051'];

const lv = (hero: string, level: number) =>
  Object.values(table('Cfg_HeroLvUp_Json')).find((r) => String(r.hero_id) === hero && r.heroLv === level)!;

test('hero row', () => {
  const h = table('Cfg_Hero_Json')[HERO];
  assert.ok(h, 'Cfg_Hero 110052 missing');
  assert.equal(h.rare, 3);
  assert.equal(h.heroType, 3);
  assert.equal(h.skills, '105210;105220;105230;105240;105250');
  assert.equal(h.skillUnlockLv, '1;1;1;1;1');
});

test('level table follows the blue gold average', () => {
  for (const level of [1, 15]) {
    for (const col of ['hpMax', 'attack'] as const) {
      const mean = BLUE_GOLD.reduce((a, id) => a + Number(lv(id, level)[col]), 0) / BLUE_GOLD.length;
      const mine = Number(lv(HERO, level)?.[col]);
      assert.ok(Math.abs(mine - mean) <= mean * 0.1, `level ${level} ${col}: ${mine} vs mean ${mean}`);
    }
  }
  assert.equal(Object.values(table('Cfg_HeroLvUp_Json')).filter((r) => String(r.hero_id) === HERO).length, 15);
});

test('economy rows exist', () => {
  assert.equal(table('Cfg_Item_Json')['120252']?.para1, 110052);
  assert.equal(table('Cfg_Item_Json')['127252']?.para1, 110052);
  assert.ok(table('Cfg_Award_Json')['1100521']);
  assert.equal(table('Cfg_HeroSkin_Json')['1100520']?.heroId, 110052);
  assert.equal(table('Cfg_HeroStory_Json')['1100520']?.heroId, 110052);
  assert.ok(table('Cfg_Portrait_Json')[String(table('Cfg_Item_Json')[String(portraitOf())].para1)]);
});

// The portrait item chain: hero card (para2) -> portrait item (para1) -> portrait row (activeItem). It must use ids the 2.1 tables
// do not use (126552 / portrait 552 are the Ninja's), and every link must point back.
function portraitOf() {
  return Number(table('Cfg_Item_Json')['120252'].para2);
}
test('portrait ids are new and linked', () => {
  const itemId = portraitOf();
  const item = table('Cfg_Item_Json')[String(itemId)];
  const portrait = table('Cfg_Portrait_Json')[String(item.para1)];
  assert.equal(baseTable('Cfg_Item_Json')[String(itemId)], undefined, 'portrait item id is taken by the 2.1 tables');
  assert.equal(baseTable('Cfg_Portrait_Json')[String(item.para1)], undefined, 'portrait id is taken by the 2.1 tables');
  assert.equal(portrait.activeItem, itemId);
  assert.match(String(portrait.Portrait), /H052/);
  const orders = Object.entries(table('Cfg_Portrait_Json')).filter(([k]) => k !== String(item.para1)).map(([, r]) => r.order);
  assert.ok(!orders.includes(portrait.order), 'portrait order is used twice');
});

test('droplet states', () => {
  for (const id of ['105201', '105202']) {
    const s = table('Cfg_SkillState_Json')[id];
    assert.ok(s, `state ${id} missing`);
    assert.ok(Number(s.stack_limit) >= 99, 'stack cap');
    assert.equal(s.duration, -1);
    assert.equal(s.dead_clear, 1);
    assert.ok(table('Cfg_Language_Json')[String(s.name_language)]?.en, 'state name text');
    assert.ok(table('Cfg_Language_Json')[String(s.desc_language)]?.en, 'state desc text');
  }
});

// ---- skills on the battle engine -------------------------------------------------------------------------------------
const { Engine, BTeam, BCell, BCard } = await import('../src/battle/engine.ts');

const SK1 = 105230; // As Water Seeks Equilibrium (0 mana)
const SK2 = 105240; // O Tears, I Shall Repay (2 mana)
const SK3 = 105250; // Gather Like the Tide (1 mana)
const EX = 105220; // O Tides, I Have Returned
const DROP = 105201;
const GREAT = 105202;
const EMPOWER = 22;

function duel(enemyHps: number[]) {
  const a = new BTeam('A', false, 'A');
  const lvRow = lv(HERO, 1);
  const neu = new BCell(a, 'A_1', 1, 110052, 1, 100, 100, Number(lvRow.attack), 0, 100, 1100520, 'A_110052', [], 0);
  a.cells.push(neu);
  const b = new BTeam('B', true, 'B');
  const foes = enemyHps.map((hp, i) => {
    const c = new BCell(b, `B_${i + 1}`, i + 1, 110001, 1, hp, hp, 10, 0, 100, 1100010, `B_${i}`, [], 0);
    b.cells.push(c);
    return c;
  });
  const e = new Engine('nv', [a, b], { seed: 1 });
  e.start();
  e.takeEvents();
  const withCtx = (card: InstanceType<typeof BCard> | null, target: InstanceType<typeof BCell> | null, f: () => void) =>
    e.withCtx({ atkTeam: a, atkCell: neu, nowSkill: card, skillTarget: target, nowState: null, effRow: 0 }, f);
  const give = (id: number, n: number) => withCtx(null, null, () => e.addState(neu, id, n));
  const stacks = (id: number) => neu.states.find((s) => s.cfgId === id)?.nowStack ?? 0;
  const play = (skill: number, target: InstanceType<typeof BCell> | null = foes[0] ?? null) => {
    const card = new BCard(`c${skill}`, skill, a, neu);
    withCtx(card, target, () => e.runEffect(Number(table('Cfg_SkillDefine_Json')[skill].inst_effect), {}, { target: target ?? undefined }));
  };
  return { e, neu, foes, give, stacks, play };
}

test('skill 1 without enough droplets: 5 damage, nothing consumed, no heal', () => {
  const d = duel([100]);
  d.neu.hpNow = 90;
  d.give(DROP, 1);
  d.play(SK1);
  assert.equal(d.foes[0].hpNow, 95);
  assert.equal(d.stacks(DROP), 1);
  assert.equal(d.neu.hpNow, 90);
});

test('skill 1 with 2 droplets: 10 damage, droplets consumed, heals 1', () => {
  const d = duel([100]);
  d.neu.hpNow = 90;
  d.give(DROP, 2);
  d.play(SK1);
  assert.equal(d.foes[0].hpNow, 90);
  assert.equal(d.stacks(DROP), 0);
  assert.equal(d.neu.hpNow, 91); // the consumption restores 1 HP
});

test('skill 1 with one Great droplet counts as 2 and heals 2', () => {
  const d = duel([100]);
  d.neu.hpNow = 90;
  d.give(GREAT, 1);
  d.play(SK1);
  assert.equal(d.foes[0].hpNow, 90);
  assert.equal(d.stacks(GREAT), 0);
  assert.equal(d.neu.hpNow, 92);
});

test('skill 1 never heals above max HP', () => {
  const d = duel([100]);
  d.give(DROP, 3);
  d.play(SK1);
  assert.equal(d.neu.hpNow, 100);
});

test('skill 2: 20 damage and 2 droplets; a kill gives a third', () => {
  const d = duel([100, 15]);
  d.play(SK2, d.foes[0]);
  assert.equal(d.foes[0].hpNow, 80);
  assert.equal(d.stacks(DROP), 2);
  d.play(SK2, d.foes[1]);
  assert.ok(d.foes[1].hpNow <= 0);
  assert.equal(d.stacks(DROP), 2 + 3);
});

test('skill 3 at full HP: one Great droplet, no heal', () => {
  const d = duel([100]);
  d.play(SK3, null);
  assert.equal(d.stacks(GREAT), 1);
  assert.equal(d.neu.hpNow, 100);
});

test('skill 3 with 40% HP missing: heals 20% and gives 3 Great droplets', () => {
  const d = duel([100]);
  d.neu.hpNow = 60;
  d.play(SK3, null);
  assert.equal(d.neu.hpNow, 80);
  assert.equal(d.stacks(GREAT), 3);
});

test('skill 3 with 1 HP left: 99% missing is 4 whole steps of 20%', () => {
  const d = duel([100]);
  d.neu.hpNow = 1;
  d.play(SK3, null);
  assert.equal(d.neu.hpNow, 1 + 40);
  assert.equal(d.stacks(GREAT), 1 + 4);
});

test('EX: 40 to all, +10 to the highest HP, strengthens self, 2 Great droplets', () => {
  const d = duel([100, 80, 60]);
  d.play(EX, null);
  assert.equal(d.foes[0].hpNow, 50);
  assert.equal(d.foes[1].hpNow, 40);
  assert.equal(d.foes[2].hpNow, 20);
  assert.equal(d.stacks(GREAT), 2);
  assert.ok(d.neu.states.some((s) => s.cfgId === EMPOWER));
});

test('EX with tied highest HP hits exactly one for the extra 10; skips the dead; works with one enemy', () => {
  const tie = duel([100, 100]);
  tie.play(EX, null);
  assert.equal(tie.foes[0].hpNow + tie.foes[1].hpNow, 60 + 50);
  const solo = duel([100]);
  solo.play(EX, null);
  assert.equal(solo.foes[0].hpNow, 50);
  const dead = duel([100, 30]);
  dead.play(EX, null);
  assert.ok(dead.foes[1].hpNow <= 0);
  assert.equal(dead.foes[0].hpNow, 50);
});

test('skill rows reference only existing keys', () => {
  for (const id of [105210, 105220, SK1, SK2, SK3]) {
    const s = table('Cfg_SkillDefine_Json')[id];
    assert.ok(s, `skill ${id}`);
    assert.equal(s.owner, 110052);
    for (const k of ['name_language', 'skillDesc_language'] as const) {
      assert.ok(table('Cfg_Language_Json')[String(s[k])]?.en, `${id} ${k}`);
    }
  }
  assert.equal(table('Cfg_SkillDefine_Json')[SK1].mp ?? 0, 0);
  assert.equal(table('Cfg_SkillDefine_Json')[SK2].mp, 2);
  assert.equal(table('Cfg_SkillDefine_Json')[SK3].mp, 1);
  assert.equal(table('Cfg_SkillDefine_Json')[EX].skill_type, 3);
});

// ---- art ---------------------------------------------------------------------------------------------------------------------
import fs from 'node:fs';
import path from 'node:path';

test('every asset the rows name exists (own art in content/native/heroes/h052, shared art in the project)', () => {
  const repo = path.resolve(import.meta.dirname, '..', '..');
  const own = path.join(repo, 'content', 'native', 'heroes', 'h052', 'Assets', 'hotres');
  const shared = path.join(repo, 'native', 'Assets', 'hotres');
  const rows: Record<string, unknown>[] = [
    table('Cfg_Hero_Json')[HERO],
    table('Cfg_Item_Json')['120252'],
    table('Cfg_Item_Json')['127252'],
    table('Cfg_Item_Json')[String(portraitOf())],
    table('Cfg_Portrait_Json')[String(table('Cfg_Item_Json')[String(portraitOf())].para1)],
    table('Cfg_HeroSkin_Json')['1100520'],
    ...[105210, 105220, 105230, 105240, 105250].map((id) => table('Cfg_SkillDefine_Json')[id]),
  ];
  const paths = new Set<string>();
  const walk = (v: unknown) => {
    if (typeof v === 'string' && v.startsWith('Assets/HotRes/')) paths.add(v.split('|')[0]);
    else if (Array.isArray(v)) v.forEach(walk);
  };
  for (const r of rows) Object.values(r).forEach(walk);
  assert.ok(paths.size > 10, 'collected paths');
  // the rip turns some pictures into Sprite .asset files: a shared file counts when its name matches without the extension
  const find = (root: string, p: string, anyExt = false) => {
    let dir = root;
    for (const part of p.slice('Assets/HotRes/'.length).split('/')) {
      const stem = part.replace(/\.[^.]+$/, '').toLowerCase();
      const hit = fs.existsSync(dir) && fs.readdirSync(dir).find((f) => f.toLowerCase() === part.toLowerCase() || (anyExt && f.toLowerCase().replace(/(_0)?\.[^.]+$/, '') === stem));
      if (!hit) return false;
      dir = path.join(dir, hit);
    }
    return true;
  };
  const missing = [...paths].filter((p) => {
    if (/H052/i.test(p)) return !find(own, p);
    return fs.existsSync(shared) ? !find(shared, p, true) : false;
  });
  assert.deepEqual(missing, []);
});

test('gold summon pool lists Neuvillette next to the other gold hero', () => {
  const drops = Object.values(table('Cfg_Drop_Json')).filter((r) => r.dropId === 10011);
  const mine = drops.find((r) => r.itemId === 120252);
  assert.ok(mine, 'no drop row for 120252 in dropId 10011');
  assert.equal(mine.dropWeight, drops.find((r) => r.itemId !== 120252)!.dropWeight);
  assert.equal(mine.itemNum, 1);
});
