// Neuvillette (hero 110052, H052): content integrity and skill behaviour on the battle engine.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { table } from '../src/cfg.ts';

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
  assert.ok(table('Cfg_Portrait_Json')['552']);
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
