// Leah (hero 110058, H058, tools/content_leah.py): rows, texts, pictures, summon rates, and her Ale kit on the battle engine.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import { baseTable, table } from '../src/cfg.ts';

const HERO = 110058;
const CARD = 120258;
const ALE = 105801, EMPOWER = 22, WEAKEN = 12;
const ATTACK = 105810, CHEERS = 105820, HOUSE_ALE = 105830, BASH = 105840, ROUND = 105850;
const GREEN_SILVER = ['110021', '110066'];
const repo = path.resolve(import.meta.dirname, '../..');

type Row = Record<string, unknown>;
const lv = (hero: string | number, level: number) =>
  Object.values(table('Cfg_HeroLvUp_Json')).find((r) => String(r.hero_id) === String(hero) && r.heroLv === level)!;
/** A text in every language, as players get it: content/lang/<language>.json goes over Cfg_Language. */
const over = Object.fromEntries(['en', 'ja', 'de'].map((g) => [g, JSON.parse(fs.readFileSync(path.join(repo, `content/lang/${g}.json`), 'utf8')) as Record<string, string>]));
const lang = (k: unknown): Row | undefined => {
  const row = table('Cfg_Language_Json')[String(k)] as Row | undefined;
  return row && { ...row, ...Object.fromEntries(Object.entries(over).filter(([, t]) => t[String(k)]).map(([g, t]) => [g, t[String(k)]])) };
};

test('hero row: green, silver, five skills, a name in every language', () => {
  const h = table('Cfg_Hero_Json')[String(HERO)];
  assert.ok(h, 'Cfg_Hero 110058 missing');
  assert.equal(h.rare, 2);
  assert.equal(h.heroType, 4);
  assert.equal(h.selectable, 1);
  assert.equal(h.skills, [ATTACK, CHEERS, HOUSE_ALE, BASH, ROUND].join(';'));
  for (const g of ['zh', 'zht', 'en', 'ja', 'de']) for (const k of [h.hero_name_language, h.hero_name1_language]) assert.ok(lang(k)?.[g], `${k} ${g}`);
});

test('levels: 15, like the other silver healers', () => {
  assert.equal(Object.values(table('Cfg_HeroLvUp_Json')).filter((r) => r.hero_id === HERO).length, 15);
  for (const level of [1, 8, 15]) for (const col of ['hpMax', 'attack', 'consumeNum1', 'consumeNum2'])
    assert.ok(GREEN_SILVER.some((id) => lv(id, level)[col] === lv(HERO, level)[col]), `level ${level} ${col}`);
  for (let i = 1; i < 15; i++) {
    const r = lv(HERO, i);
    assert.equal(r.consumeId1, CARD);
    if (r.levelUpAward) assert.ok(table('Cfg_Award_Json')[String(r.levelUpAward)], `award ${r.levelUpAward}`);
  }
});

test('card, talent stone, portrait, skin and story belong together and use new ids', () => {
  const item = table('Cfg_Item_Json');
  assert.equal(item[CARD].para1, HERO);
  assert.equal(item['127258'].para1, HERO);
  const pi = item[String(item[CARD].para2)];
  const portrait = table('Cfg_Portrait_Json')[String(pi.para1)];
  assert.equal(portrait.activeItem, pi.itemId);
  for (const [t, id] of [['Cfg_Item_Json', CARD], ['Cfg_Item_Json', pi.itemId], ['Cfg_Item_Json', 127258], ['Cfg_Portrait_Json', pi.para1], ['Cfg_Hero_Json', HERO]] as const)
    assert.equal(baseTable(t)[String(id)], undefined, `${t} ${id} is a row of the game`);
  const orders = Object.entries(table('Cfg_Portrait_Json')).filter(([k]) => k !== String(pi.para1)).map(([, r]) => r.order);
  assert.ok(!orders.includes(portrait.order), 'portrait order is used twice');
  assert.equal(table('Cfg_HeroSkin_Json')[`${HERO}0`].heroId, HERO);
  assert.equal(table('Cfg_HeroStory_Json')[`${HERO}0`].heroId, HERO);
});

test('every text key and every picture or effect of hers exists', () => {
  const rows: Row[] = [
    table('Cfg_Hero_Json')[HERO], table('Cfg_HeroSkin_Json')[`${HERO}0`], table('Cfg_HeroStory_Json')[`${HERO}0`], table('Cfg_SkillState_Json')[ALE],
    table('Cfg_Item_Json')[CARD], ...Object.values(table('Cfg_SkillDefine_Json')).filter((s) => s.owner === HERO),
    ...Object.values(table('Cfg_HeroTalent_Json')).filter((t) => t.heroId === HERO), table('Cfg_KeyWord_Json')['150038'],
  ];
  assert.equal(rows.length, 5 + 8 + 3 + 1);
  const files = new Set<string>();
  for (const r of rows) for (const [k, v] of Object.entries(r)) {
    if (k.endsWith('_language') && v) assert.ok(lang(v), `${k}: ${v}`);
    if (k.endsWith('_vlanguage') && v) assert.ok(table('Cfg_LanguageVoice_Json')[String(v)], `${k}: ${v}`);
    for (const x of Array.isArray(v) ? v : [v]) if (typeof x === 'string' && /H058|State_Ale/.test(x) && x.startsWith('Assets/')) files.add(x.split('|')[0]);
  }
  const own = path.join(repo, 'content/native/heroes/h058/Assets/hotres');
  const have = new Set((fs.readdirSync(own, { recursive: true }) as string[]).map((f) => f.replaceAll('\\', '/').toLowerCase()));
  for (const f of files) {
    if (f.includes('SglPic_CharL')) continue; // the game's own portrait of her
    assert.ok(have.has(f.replace(/^Assets\/HotRes\//, '').toLowerCase()), f);
  }
  assert.ok(files.size >= 10);
});

test('summon: in the Star and Cosmic Summon, and the shown rates add up', () => {
  for (const [group, key] of [[10023, 'cardPoolProDesc_Basic'], [10273, 'cardPoolProDesc_Advanced17']] as const) {
    const heroes = Object.values(table('Cfg_Drop_Json')).filter((r) => r.dropId === group);
    assert.equal(heroes.length, 11);
    assert.equal(new Set(heroes.map((r) => r.dropWeight)).size, 1);
    assert.ok(heroes.some((r) => r.itemId === CARD));
    for (const g of ['zh', 'zht', 'en', 'ja', 'de']) {
      const name = String(lang('itemName_H058')![g]);
      const lines = String(lang(key)![g]).split('\n').filter((l) => l.startsWith(' ·'));
      assert.equal(lines.filter((l) => l.includes(name) && l.includes('1.27%')).length, 1, `${key} ${g}`);
      assert.equal(lines.filter((l) => l.includes('1.27%')).length, 11, `${key} ${g}`);
    }
  }
});

// ---- the kit on the battle engine -------------------------------------------------------------------------------------------
const { Engine, BTeam, BCell, BCard } = await import('../src/battle/engine.ts');
type Cell = InstanceType<typeof BCell>;
const ATK = Number(lv(HERO, 1).attack);

function arena() {
  const a = new BTeam('A', false, 'A');
  const b = new BTeam('B', true, 'B');
  const add = (t: typeof a, i: number, hero: number, atk: number) => {
    const c = new BCell(t, `${t === a ? 'A' : 'B'}_${i}`, i, hero, 1, 100, 100, atk, 0, 100, hero * 10, `${hero}_${i}`, [], 0);
    t.cells.push(c);
    return c;
  };
  const leah = add(a, 1, HERO, ATK);
  const ally = add(a, 2, 110030, 10);
  const foe = add(b, 1, 110030, 10);
  const e = new Engine('leah', [a, b], { seed: 1 });
  e.start();
  e.takeEvents();
  for (const c of [leah, ally, foe]) { c.states = []; c.hpNow = 50; c.anger = 0; }
  let n = 0;
  const cast = (cell: Cell, skillId: number, target: Cell | null = null) => {
    const t = cell.team;
    const ex = Number(table('Cfg_SkillDefine_Json')[skillId].skill_type) === 3;
    const card = new BCard(`skill${ex ? 'ex' : 'T'}${++n}`, skillId, t, cell);
    if (ex) { t.bigskills = [card]; cell.anger = cell.angerMax; } else t.cardsNow = [card];
    t.manaNow = 10;
    e.turnTeam = t;
    assert.equal(e.useCard(t, card.uid, target?.cellid ?? ''), 0, `skill ${skillId} was refused`);
  };
  const stack = (c: Cell, id: number) => c.states.find((s) => s.cfgId === id)?.nowStack ?? 0;
  return { e, a, b, leah, ally, foe, cast, stack };
}

test('House Ale heals and serves; the ally drinks after their own card only', () => {
  const d = arena();
  d.cast(d.leah, HOUSE_ALE, d.ally);
  assert.equal(d.ally.hpNow, 50 + 1.5 * ATK);
  assert.equal(d.stack(d.ally, ALE), 1, 'served, not drunk: it was Leah\'s card');
  const hp = d.ally.hpNow;
  d.cast(d.foe, 100110); // the enemy's card changes nothing about the Ale
  assert.equal(d.stack(d.ally, ALE), 1);
  d.ally.hpNow = hp; d.ally.anger = 0;
  d.cast(d.ally, 100110);
  assert.equal(d.stack(d.ally, ALE), 0);
  assert.ok(!d.ally.states.some((s) => s.cfgId === ALE), 'the state is gone with the last one');
  assert.equal(d.ally.hpNow, hp + 8);
  const without = arena();
  without.cast(without.ally, 100110);
  assert.equal(d.ally.anger - without.ally.anger, 5);
});

test('three Ales at most, one per card', () => {
  const d = arena();
  for (let i = 0; i < 5; i++) d.e.addState(d.ally, ALE, 1);
  assert.equal(d.stack(d.ally, ALE), 3);
  d.cast(d.ally, 100110);
  assert.equal(d.stack(d.ally, ALE), 2);
  assert.equal(d.ally.hpNow, 58);
});

test('Tray Bash: 1.3x damage and Weaken, which only cancels an Empower', () => {
  const d = arena();
  d.cast(d.leah, BASH, d.foe);
  assert.equal(d.foe.hpNow, 50 - Math.ceil(1.3 * ATK));
  assert.equal(d.stack(d.foe, WEAKEN), 1);
  const f = arena();
  f.e.addState(f.foe, EMPOWER, 1);
  f.cast(f.leah, BASH, f.foe);
  assert.equal(f.stack(f.foe, EMPOWER), 0);
  assert.equal(f.stack(f.foe, WEAKEN), 0);
});

test('On the House: an Ale for everyone and a card', () => {
  const d = arena();
  d.cast(d.leah, ROUND);
  assert.equal(d.stack(d.ally, ALE), 1);
  assert.equal(d.leah.hpNow, 58, 'Leah drinks hers at once: it was her card');
  assert.equal(d.a.cardsNow.length, 1);
  assert.equal(d.stack(d.foe, ALE), 0);
});

test('Cheers!: heals and serves all, Empower only for those who already held Ale', () => {
  const d = arena();
  d.e.addState(d.ally, ALE, 1);
  d.cast(d.leah, CHEERS);
  assert.equal(d.ally.hpNow, 50 + 1.5 * ATK);
  assert.equal(d.stack(d.ally, EMPOWER), 1);
  assert.equal(d.stack(d.ally, ALE), 2);
  assert.equal(d.stack(d.leah, EMPOWER), 0);
  assert.equal(d.leah.hpNow, 50 + 1.5 * ATK + 8);
  assert.equal(d.foe.hpNow, 50);
});

test('a fallen ally is neither healed nor served', () => {
  const d = arena();
  d.ally.hpNow = 0;
  d.cast(d.leah, CHEERS);
  assert.equal(d.ally.hpNow, 0);
  assert.equal(d.stack(d.ally, ALE), 0);
});

test('talents swap one card each', () => {
  const sd = table('Cfg_SkillDefine_Json');
  const t = Object.values(table('Cfg_HeroTalent_Json')).filter((r) => r.heroId === HERO);
  assert.equal(t.length, 3);
  for (const r of t) {
    const own = String(r.skill).split(';').filter((id) => !String(table('Cfg_Hero_Json')[HERO].skills).split(';').includes(id));
    assert.equal(own.length, 1);
    assert.equal(sd[own[0]].owner, HERO);
  }
  const d = arena();
  d.cast(d.leah, 105831, d.ally);
  assert.equal(d.stack(d.ally, ALE), 2);
  const f = arena();
  f.cast(f.leah, 105841, f.foe);
  assert.equal(f.leah.hpNow, 58, 'her own Ale, drunk after the bash');
  const g = arena();
  g.cast(g.leah, 105851);
  assert.equal(g.a.cardsNow.length, 0);
  assert.equal(g.stack(g.ally, ALE), 1);
  assert.equal(sd[105851].mp, 2);
});
