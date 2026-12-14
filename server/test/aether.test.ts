// Aether (hero 110053, H053): content integrity and the Fate Shard kit on the battle engine.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { baseTable, table } from '../src/cfg.ts';

const HERO = 110053;
const YELLOW_GOLD = ['110026', '110038', '110042', '110049'];

const lv = (hero: string | number, level: number) =>
  Object.values(table('Cfg_HeroLvUp_Json')).find((r) => String(r.hero_id) === String(hero) && r.heroLv === level)!;
const lang = (k: unknown) => table('Cfg_Language_Json')[String(k)]?.en;

test('hero row: yellow, gold, the five skills', () => {
  const h = table('Cfg_Hero_Json')[String(HERO)];
  assert.ok(h, 'Cfg_Hero 110053 missing');
  assert.equal(h.rare, 3);
  assert.equal(h.heroType, 1);
  assert.match(String(h.career_icon), /IconYellow/);
  assert.equal(h.skills, '105310;105320;105330;105340;105350');
  assert.equal(lang(h.hero_name_language), "Teyvat's Anomaly");
  assert.equal(lang(h.hero_name1_language), 'Aether');
});

test('level table follows the yellow gold average', () => {
  for (const level of [1, 8, 15]) {
    for (const col of ['hpMax', 'attack'] as const) {
      const mean = YELLOW_GOLD.reduce((a, id) => a + Number(lv(id, level)[col]), 0) / YELLOW_GOLD.length;
      assert.ok(Math.abs(Number(lv(HERO, level)?.[col]) - mean) <= 1, `level ${level} ${col}`);
    }
  }
  assert.equal(Object.values(table('Cfg_HeroLvUp_Json')).filter((r) => String(r.hero_id) === String(HERO)).length, 15);
});

test('economy rows exist and use ids the 2.1 tables do not', () => {
  const item = table('Cfg_Item_Json');
  assert.equal(item['120253']?.para1, HERO);
  assert.equal(item['127253']?.para1, HERO);
  const portraitItem = item[String(item['120253'].para2)];
  assert.equal(baseTable('Cfg_Item_Json')[String(portraitItem.itemId)], undefined);
  const portrait = table('Cfg_Portrait_Json')[String(portraitItem.para1)];
  assert.equal(baseTable('Cfg_Portrait_Json')[String(portraitItem.para1)], undefined);
  assert.equal(portrait.activeItem, portraitItem.itemId);
  assert.match(String(portrait.Portrait), /H053/);
  const orders = Object.entries(table('Cfg_Portrait_Json')).filter(([k]) => k !== String(portraitItem.para1)).map(([, r]) => r.order);
  assert.ok(!orders.includes(portrait.order), 'portrait order is used twice');
  assert.ok(table('Cfg_Award_Json')['1100531']);
  assert.equal(table('Cfg_HeroSkin_Json')['1100530']?.heroId, HERO);
  assert.equal(table('Cfg_HeroStory_Json')['1100530']?.heroId, HERO);
  const drops = Object.values(table('Cfg_Drop_Json')).filter((r) => r.dropId === 10011);
  const mine = drops.find((r) => r.itemId === 120253);
  assert.ok(mine, 'gold summon pool has no row for 120253');
  assert.equal(mine.dropWeight, drops.find((r) => r.itemId !== 120253 && r.itemId !== 120252)!.dropWeight);
});

test('skills: ids, costs, Chant, texts', () => {
  const sd = table('Cfg_SkillDefine_Json');
  const want: [number, number, number][] = [[105310, 1, 0], [105320, 3, 0], [105330, 2, 3], [105340, 2, 3], [105350, 2, 5]];
  for (const [id, type, mp] of want) {
    const s = sd[id];
    assert.ok(s, `skill ${id}`);
    assert.equal(s.owner, HERO);
    assert.equal(s.skill_type, type);
    assert.equal(s.mp ?? 0, mp, `mp of ${id}`);
    for (const k of ['name_language', 'skillDesc_language'] as const) assert.ok(lang(s[k]), `${id} ${k}`);
  }
  assert.equal(sd[105320].xp, 100);
  const chant = String(table('Cfg_SkillEffect_Json')['1020001'].para3);
  for (const id of [105330, 105340, 105350]) {
    assert.ok(chant.includes(String(id)), `Chant list lacks ${id}`);
    assert.ok((sd[id].keyWords as number[]).includes(150017), `${id} lacks the Chant keyword`);
  }
  assert.equal(lang(sd[105330].name_language), 'Unwritten Destiny');
  assert.equal(lang(sd[105340].name_language), 'Irminsul Rejection');
  assert.equal(lang(sd[105350].name_language), 'Power Beyond This World');
  assert.equal(lang(sd[105320].name_language), 'Genesis: The Fourth Descender');
});

test('states: Fate Shard is no buff and stops at 3; every state has text', () => {
  const st = table('Cfg_SkillState_Json');
  const shard = st['105301'];
  assert.equal(shard.stack_limit, 3);
  assert.equal(shard.positive, 0);
  assert.equal(shard.remove, 0, 'buff removal selects remove == 1 and positive == 1');
  for (const id of [105301, 105302, 105303, 105304, 105305, 105306]) {
    assert.ok(st[id], `state ${id}`);
    assert.ok(lang(st[id].name_language) && lang(st[id].desc_language), `text of ${id}`);
  }
});

// ---- the kit on the battle engine -------------------------------------------------------------------------------------------
const { Engine, BTeam, BCell, BCard } = await import('../src/battle/engine.ts');
const { Scope, exec } = await import('../src/battle/script.ts');

const SHARD = 105301, MARK = 105302, SEALED = 105303, RECORD = 105304, ECHO = 105305, REALITY = 105306;
const ATK = 105310, GENESIS = 105320, UNWRITTEN = 105330, IRMINSUL = 105340, POWER = 105350;
const FOE_SKILL = 103030; // 2 mana, damage = the user's attack to one target
const FOE_ATTACK = 100110;
type Cell = InstanceType<typeof BCell>;

function arena(foes = 1) {
  const a = new BTeam('A', false, 'A');
  const b = new BTeam('B', true, 'B');
  const aether = new BCell(a, 'A_1', 1, HERO, 1, 100, 100, Number(lv(HERO, 1).attack), 0, 100, 1100530, 'A_110053', [], 0);
  a.cells.push(aether);
  const enemy: Cell[] = [];
  for (let i = 0; i < foes; i++) {
    const c = new BCell(b, `B_${i + 1}`, i + 1, 110030, 1, 100, 100, 10, 0, 100, 1100300, `B_${i}`, [], 0);
    b.cells.push(c);
    enemy.push(c);
  }
  const e = new Engine('aether', [a, b], { seed: 1 });
  e.start();
  e.takeEvents();
  let n = 0;
  /** Plays a card of `cell` through the real turn flow (useCard): trigger, cancel, cost. */
  const cast = (cell: Cell, skillId: number, target: Cell | null = null) => {
    const t = cell.team;
    const card = new BCard(`skillT${++n}`, skillId, t, cell);
    t.cardsNow = [card];
    t.manaNow = 10;
    e.turnTeam = t;
    return { code: e.useCard(t, card.uid, target?.cellid ?? ''), card };
  };
  const castEx = (cell: Cell, skillId: number) => {
    const t = cell.team;
    const card = new BCard(`skillex${++n}`, skillId, t, cell);
    t.bigskills = [card];
    cell.anger = cell.angerMax;
    e.turnTeam = t;
    return { code: e.useCard(t, card.uid, ''), card };
  };
  const stack = (c: Cell, id: number) => c.states.find((s) => s.cfgId === id)?.nowStack ?? 0;
  const has = (c: Cell, id: number) => c.states.some((s) => s.cfgId === id);
  const giveShards = (k: number) => e.addState(aether, SHARD, k);
  const foeHits = (foe: Cell = enemy[0]) => cast(foe, FOE_SKILL, aether);
  const script = (src: string, vars: Record<string, unknown>) => {
    const sc = new Scope(e.builtins);
    for (const [k, v] of Object.entries(vars)) sc.set(k, v);
    return exec(src, sc);
  };
  return { e, a, b, aether, enemy, cast, castEx, stack, has, giveShards, foeHits, script };
}

test('battle start: Aether carries the Fate passive, the enemy does not', () => {
  const d = arena();
  assert.ok(d.has(d.aether, 105300));
  assert.ok(!d.has(d.enemy[0], 105300));
  assert.equal(d.stack(d.aether, SHARD), 0);
});

test('Fate Shards: +1 per enemy active skill, none for Attack cards or his own skills, at most 3', () => {
  const d = arena();
  d.cast(d.enemy[0], FOE_ATTACK, d.aether);
  assert.equal(d.stack(d.aether, SHARD), 0, 'an Attack card is no active skill');
  d.foeHits();
  assert.equal(d.stack(d.aether, SHARD), 1);
  d.cast(d.aether, IRMINSUL);
  assert.equal(d.stack(d.aether, SHARD), 1, 'his own skill gives nothing');
  for (let i = 0; i < 5; i++) d.foeHits();
  assert.equal(d.stack(d.aether, SHARD), 3);
});

test('Fate Shards are not buffs: buff removal leaves them', () => {
  const d = arena();
  d.giveShards(2);
  d.e.addState(d.aether, 22, 1); // Empower, a buff
  d.script('sts=getCellAttr(c,states);b=stateFilter(stateFilter(sts,remove,EQ,1),positive,EQ,1);setCellAttr(c,states,diff(sts,b));', { c: d.aether });
  assert.ok(!d.has(d.aether, 22), 'the buff went');
  assert.equal(d.stack(d.aether, SHARD), 2);
});

// ---- 1. Unwritten Destiny ---------------------------------------------------------------------------------------------------
test('Unwritten Destiny: 30 damage, the enemy hero\'s next active skill does nothing, then it works again', () => {
  const d = arena(2);
  assert.equal(d.cast(d.aether, UNWRITTEN, d.enemy[0]).code, 0);
  assert.equal(d.enemy[0].hpNow, 70);
  assert.ok(d.has(d.enemy[0], MARK));
  d.foeHits(d.enemy[1]); // the other enemy hero is not marked
  assert.equal(d.aether.hpNow, 90);
  d.aether.hpNow = 100;
  d.foeHits(d.enemy[0]);
  assert.equal(d.aether.hpNow, 100, 'cancelled: no damage');
  assert.ok(!d.has(d.enemy[0], MARK), 'the mark is used up');
  d.foeHits(d.enemy[0]);
  assert.equal(d.aether.hpNow, 90, 'the next one works');
  assert.ok(!d.has(d.enemy[0], SEALED), 'no shard: no seal');
});

test('Unwritten Destiny ignores Attack cards (only active skills are cancelled)', () => {
  const d = arena();
  d.cast(d.aether, UNWRITTEN, d.enemy[0]);
  d.cast(d.enemy[0], FOE_ATTACK, d.aether);
  assert.equal(d.aether.hpNow, 90);
  assert.ok(d.has(d.enemy[0], MARK), 'still waiting for a skill');
});

test('Unwritten Destiny with a Fate Shard: the skill is also sealed for the hero\'s next turn only', () => {
  const d = arena();
  d.giveShards(1);
  d.cast(d.aether, UNWRITTEN, d.enemy[0]);
  assert.equal(d.stack(d.aether, SHARD), 0, 'the shard is spent');
  d.foeHits(); // cancelled (and Aether hears of it)
  assert.equal(d.aether.hpNow, 100);
  assert.equal(d.stack(d.aether, SHARD), 1);
  const sealed = d.enemy[0].states.find((s) => s.cfgId === SEALED);
  assert.ok(sealed, 'sealed');
  assert.ok(sealed.seq.some((x) => x.key === `LE304_${FOE_SKILL}`));
  const probe = new BCard('probe', FOE_SKILL, d.b, d.enemy[0]);
  assert.notEqual(d.e.canUse(probe, false), 0, 'sealed in the rest of this turn');
  d.e.endTurn(d.b); // A's turn
  d.e.endTurn(d.a); // B's next turn
  assert.notEqual(d.e.canUse(probe, false), 0, 'sealed in the next turn');
  assert.equal(d.cast(d.enemy[0], FOE_SKILL, d.aether).code, 8, 'the engine refuses the sealed skill');
  d.e.endTurn(d.b);
  d.e.endTurn(d.a); // the turn after
  assert.equal(d.e.canUse(probe, false), 0, 'free again');
  assert.equal(d.cast(d.enemy[0], FOE_SKILL, d.aether).code, 0);
  const other = new BCard('other', 100130, d.b, d.enemy[0]);
  assert.equal(d.e.canUse(other, false), 0, 'other skills were never sealed');
});

// ---- 2. Irminsul Rejection --------------------------------------------------------------------------------------------------
test('Irminsul Rejection: removes debuffs, 40 Shield, records the next damage', () => {
  const d = arena();
  d.e.addState(d.aether, 12, 1); // Weak, a debuff
  d.e.addState(d.aether, 22, 1); // Empower, a buff stays
  d.giveShards(2);
  d.cast(d.aether, IRMINSUL);
  assert.ok(!d.has(d.aether, 12), 'debuff removed');
  assert.ok(d.has(d.aether, 22), 'buff kept');
  assert.equal(d.stack(d.aether, SHARD), 2, 'shards are not touched when casting');
  const shield = d.aether.states.find((s) => s.cfgId === 19)!;
  assert.equal(shield.seq.find((x) => x.key === 'LE18')!.value, 40);
  assert.ok(d.has(d.aether, RECORD));
});

test('Irminsul Rejection: with a shard at the end of that turn the recorded damage goes back to its source', () => {
  const d = arena(2);
  d.cast(d.aether, IRMINSUL);
  d.foeHits(d.enemy[1]); // 10 damage into the Shield; the enemy's skill also gives the shard
  assert.equal(d.aether.hpNow, 100, 'the Shield took it');
  assert.ok(!d.has(d.aether, RECORD));
  assert.ok(d.has(d.aether, ECHO));
  assert.equal(d.stack(d.aether, SHARD), 1);
  d.foeHits(d.enemy[0]); // a second hit is not recorded
  assert.equal(d.enemy[1].hpNow, 100);
  d.e.endTurn(d.b);
  assert.equal(d.enemy[1].hpNow, 90, 'the recorded 10 came back to its source');
  assert.equal(d.enemy[0].hpNow, 100, 'only the recorded hit is returned');
  assert.equal(d.stack(d.aether, SHARD), 1 + 1 - 1, 'one shard was spent');
  assert.ok(!d.has(d.aether, ECHO));
});

test('Irminsul Rejection: without a shard at the end of the turn nothing is returned', () => {
  const d = arena();
  d.cast(d.aether, IRMINSUL);
  d.cast(d.enemy[0], FOE_ATTACK, d.aether); // an Attack card: damage but no shard
  assert.ok(d.has(d.aether, ECHO));
  assert.equal(d.stack(d.aether, SHARD), 0);
  d.e.endTurn(d.b);
  assert.equal(d.enemy[0].hpNow, 100);
  assert.ok(!d.has(d.aether, ECHO), 'the record is spent either way');
});

// ---- 3. Power Beyond This World ---------------------------------------------------------------------------------------------
test('Power Beyond This World: 30 damage and a once-usable copy of the enemy\'s last Skill card, at its cost', () => {
  const d = arena();
  assert.equal(d.cast(d.aether, POWER, d.enemy[0]).code, 0);
  assert.equal(d.enemy[0].hpNow, 70);
  assert.equal(d.aether.team.cardsNow.filter((c) => c.skillId === FOE_SKILL).length, 0, 'nothing to copy yet');
  d.foeHits(); // Aether 100 -> 90, 1 shard
  d.cast(d.aether, POWER, d.enemy[0]);
  const copy = d.a.cardsNow.find((c) => c.skillId === FOE_SKILL)!;
  assert.ok(copy, 'the copy is in the hand');
  assert.equal(copy.ownerCell, d.aether);
  assert.equal(d.e.cardMp(copy), 2, 'one shard: the copy keeps its cost');
  assert.equal(d.stack(d.aether, SHARD), 1, 'and the shard is kept');
  const hp = d.enemy[0].hpNow;
  d.e.turnTeam = d.a;
  d.a.manaNow = 10;
  assert.equal(d.e.useCard(d.a, copy.uid, d.enemy[0].cellid), 0);
  assert.equal(d.enemy[0].hpNow, hp - Number(lv(HERO, 1).attack), 'the copied effect ran for Aether');
  assert.ok(!d.a.cardsNow.includes(copy), 'used once');
});

test('Power Beyond This World with 2 Fate Shards: the copy costs nothing and 2 shards are spent', () => {
  const d = arena();
  d.foeHits();
  d.giveShards(1); // 2 now
  d.cast(d.aether, POWER, d.enemy[0]);
  const copy = d.a.cardsNow.find((c) => c.skillId === FOE_SKILL)!;
  assert.ok(copy);
  assert.equal(d.e.cardMp(copy), 0);
  assert.equal(d.stack(d.aether, SHARD), 0);
});

test('Power Beyond This World copies only what that enemy hero played, not Attack cards and not another hero\'s skill', () => {
  const d = arena(2);
  d.cast(d.enemy[0], FOE_ATTACK, d.aether);
  d.foeHits(d.enemy[1]);
  d.cast(d.aether, POWER, d.enemy[0]);
  assert.equal(d.a.cardsNow.filter((c) => c.skillId !== POWER && c.skillId !== 0).length, 0, 'nothing copied');
});

// ---- Genesis: The Fourth Descender ------------------------------------------------------------------------------------------
test('Genesis: 50 to all, removes buffs, spends all shards for +15 each, heals 30', () => {
  const d = arena(2);
  d.aether.hpNow = 50;
  d.giveShards(2);
  d.e.addState(d.enemy[0], 22, 1); // a buff
  d.e.addState(d.enemy[1], 19, 1, [{ key: 'LE18', value: 20, perStack: false }]); // a Shield
  assert.equal(d.castEx(d.aether, GENESIS).code, 0);
  assert.equal(d.enemy[0].hpNow, 100 - 80);
  assert.equal(d.enemy[1].hpNow, 100 - 80, 'the Shield went with the buffs and took nothing');
  assert.ok(!d.has(d.enemy[0], 22));
  assert.equal(d.stack(d.aether, SHARD), 0);
  assert.equal(d.aether.hpNow, 80);
  assert.ok(d.has(d.aether, REALITY));
});

test('Genesis without shards deals exactly 50', () => {
  const d = arena();
  d.castEx(d.aether, GENESIS);
  assert.equal(d.enemy[0].hpNow, 50);
});

test('Genesis ignores Shield and Defense (the P flag), a plain hit does not', () => {
  const d = arena();
  const foe = d.enemy[0];
  const hit = (flags: string) =>
    (d.e as any).withCtx({ atkTeam: d.a, atkCell: d.aether, nowSkill: null }, () => d.e.damage(0, foe, 40, flags, 'all'));
  d.e.addState(foe, 19, 1, [{ key: 'LE18', value: 15, perStack: false }]);
  d.e.addState(foe, 6, 1, [{ key: 'LE7_0', value: -0.5, perStack: false }]); // Deathmatch: damage taken -50%, not a removable state
  hit('AF');
  assert.ok(foe.hpNow > 100 - 40, 'Shield and Defense reduced the plain hit');
  const before = foe.hpNow;
  hit('APF');
  assert.equal(foe.hpNow, before - 40, 'the pierce hit lost nothing');
});

test('Genesis: for 1 turn enemy skill effects cannot change Aether\'s HP, Shield or status effects', () => {
  const d = arena();
  d.castEx(d.aether, GENESIS);
  d.e.endTurn(d.a); // B's turn
  d.foeHits();
  assert.equal(d.aether.hpNow, 100, 'no damage');
  (d.e as any).withCtx({ atkTeam: d.b, atkCell: d.enemy[0], nowSkill: null }, () => {
    assert.equal(d.e.addState(d.aether, 12, 1), null, 'no status effect');
    d.e.heal(0, d.aether, 5);
  });
  assert.ok(!d.has(d.aether, 12));
  // his own team's effects still work on him
  (d.e as any).withCtx({ atkTeam: d.a, atkCell: d.aether, nowSkill: null }, () => assert.ok(d.e.addState(d.aether, 22, 1)));
  d.e.endTurn(d.b); // Aether's next turn starts: Reality Rewritten ends
  assert.ok(!d.has(d.aether, REALITY));
  d.foeHits();
  assert.equal(d.aether.hpNow, 90, 'normal again');
});

test('Aether\'s basic Attack card is a normal Attack', () => {
  const d = arena();
  d.cast(d.aether, ATK, d.enemy[0]);
  assert.equal(d.enemy[0].hpNow, 100 - Number(lv(HERO, 1).attack));
});

test('second skin "Outlander" (S0_X1): a row, a shop item that grants it, texts', () => {
  const skins = table('Cfg_HeroSkin_Json');
  const lang = table('Cfg_Language_Json');
  const row = skins['1100531'];
  assert.equal(row.heroId, HERO);
  assert.equal(row.isActive, 1);
  assert.ok(Number(row.order) > Number(skins['1100530'].order));
  assert.match(String(row.model), /Char_H053_S0_X1_Bip\.prefab$/);
  assert.match(String(row.uiem), /CharL_Multiple_H053_S0_X1\.png\|1$/);
  const item = table('Cfg_Item_Json')[String(row.itemId)];
  assert.ok(!baseTable('Cfg_Item_Json')[String(row.itemId)], 'item id is new');
  assert.equal(item.itemType, 8);
  assert.equal(item.para1, 1100531);
  for (const k of [row.skinName_language, row.tips_language, item.itemName_language, item.itemDesc_language, item.itemUnlock_language]) {
    assert.ok(String(lang[String(k)]?.en ?? '').length > 0, `text ${k}`);
  }
  assert.ok(skins['1100530'].model !== row.model, 'own model');
});

// ---- art ---------------------------------------------------------------------------------------------------------------------
test('every asset the rows name exists (own art in content/native/heroes/h053, shared art in the project)', () => {
  const repo = path.resolve(import.meta.dirname, '..', '..');
  const own = path.join(repo, 'content', 'native', 'heroes', 'h053', 'Assets', 'hotres');
  const shared = path.join(repo, 'native', 'Assets', 'hotres');
  const item = table('Cfg_Item_Json');
  const rows: Record<string, unknown>[] = [
    table('Cfg_Hero_Json')[String(HERO)], item['120253'], item['127253'], item[String(item['120253'].para2)],
    table('Cfg_Portrait_Json')[String(item[String(item['120253'].para2)].para1)], table('Cfg_HeroSkin_Json')['1100530'], table('Cfg_HeroSkin_Json')['1100531'], item['120398'],
    ...[ATK, GENESIS, UNWRITTEN, IRMINSUL, POWER].map((id) => table('Cfg_SkillDefine_Json')[id]),
    ...Object.values(table('Cfg_SkillEffect_Json')).filter((r) => Number(r.effect_id) >= 105300 && Number(r.effect_id) < 105400),
  ];
  const paths = new Set<string>();
  const walk = (v: unknown) => {
    if (typeof v === 'string' && v.startsWith('Assets/HotRes/')) paths.add(v.split('|')[0]);
    else if (Array.isArray(v)) v.forEach(walk);
  };
  for (const r of rows) Object.values(r).forEach(walk);
  assert.ok(paths.size > 10, 'collected paths');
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
    if (/H053/i.test(p)) return !find(own, p);
    return fs.existsSync(shared) ? !find(shared, p, true) : false;
  });
  assert.deepEqual(missing, []);
});
