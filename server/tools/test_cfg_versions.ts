// A battle keeps the card data it started with (cfg_versions.ts). Usage (from server/): npx tsx tools/test_cfg_versions.ts
// An "older" version of the content where Thunder Fist's EX adds 5 damage per card instead of the current value.
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import assert from 'node:assert/strict';

const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-cfgver-'));
process.env.MT_DATA_DIR = tmp;
const { table, currentCfg, withCfg, Cfg } = await import('../src/cfg.ts');
const { battleCfg, battleCfgVersion, sweepBattleCfgs } = await import('../src/cfg_versions.ts');
const { rebuild } = await import('../src/battle.ts');
const { applyAct, digest } = await import('../src/battle/replay.ts');
type Rec = Parameters<typeof rebuild>[0];
const dir = path.join(tmp, 'battles', 'cfg');

const now = battleCfgVersion();
const kept = JSON.parse(fs.readFileSync(path.join(dir, `${now}.json`), 'utf8'));
assert.ok(kept.Cfg_SkillEffect_Json['2192001'] && kept.Cfg_Hero_Json, 'the version in use is written, tables without a patch too');
assert.equal(battleCfg(now), currentCfg(), 'its battles read the live tables');

const old = structuredClone(kept);
const flat = (n: number) => String(old.Cfg_SkillEffect_Json['2192001'].para2).replace(/b=[\d.]+;/, `b=${n};`);
old.Cfg_SkillEffect_Json['2192001'].para2 = flat(5);
old.Cfg_SkillDefine_Json['101920'].B = '5';
old.Cfg_HeroLvUp_Json['11001901'].hpMax = 777;
fs.writeFileSync(path.join(dir, 'older.json'), JSON.stringify(old));

const hs = [110019, 110002, 110003, 110004];
const human = (userId: number) => ({ human: { userId, nickname: 'x', avatar: '', playerLv: 1, equips: [],
  roles: hs.map((h) => ({ roleuid: `${userId}_${h}`, rolecfgid: h, rolelv: 1, skin: h * 10, skins: [h * 10] })),
  lineups: [{ itype: 1, lineupId: 0, used: 1, name: '', members: hs.map((h) => ({ roleuid: `${userId}_${h}`, equipId: 0, talentId: 0 })), itemsid: [] }] } });
const rec = (cfg?: string) => ({ battleId: 'bt_1', battleType: 5, seed: 7, teams: [human(1), human(2)], mulligan: false, drawInit: 5, actions: [], flatDef: true, ...(cfg ? { cfg } : {}) }) as unknown as Rec;
/** Set up, then Thunder Fist's EX in the first turn: the damage one enemy takes, and the number of bonus cards. */
function ex(b: ReturnType<typeof rebuild>) {
  const e = b.engine, t = e.teams[0];
  applyAct(e, b, { op: 'startFight' });
  const me = t.cells[0], foe = e.teams[1].cells[1], hp = foe.hpNow, cards = t.cardsNow.length;
  me.anger = 100;
  assert.equal(applyAct(e, b, { op: 'useCard', t: 0, uid: t.bigskills.find((c) => c.ownerCell === me)!.uid, target: foe.cellid }), 0);
  return { perCard: (hp - foe.hpNow - 15) / cards, hp: me.hpBase, shown: String(table('Cfg_SkillDefine_Json')[101920].B) };
}
const cur = Number(table('Cfg_SkillDefine_Json')[101920].B);
assert.notEqual(cur, 5);
// both at the same time: each keeps its own numbers in every later action, table() stays the latest
const a = rebuild(rec('older')), b = rebuild(rec(now));
assert.equal(a.engine.teams[0].bigskills[0].cfg.B, '5');
const ra = ex(a), rb = ex(b);
assert.deepEqual([ra.perCard, ra.hp, ra.shown], [5, 777, String(cur)], 'the older battle: its card and hero numbers');
assert.equal(rb.perCard, cur, 'the new battle: the latest');
assert.notEqual(rb.hp, 777);
const again = rebuild(rec('older'));
ex(again);
assert.equal(digest(again.engine), digest(a.engine), 'the same when rebuilt again');

// records without a version: "base" when there is one, else the latest; a version that is gone: the latest
assert.equal(ex(rebuild(rec())).perCard, cur);
assert.equal(ex(rebuild(rec('gone'))).perCard, cur);
assert.equal(battleCfg('../../accounts'), currentCfg());
fs.copyFileSync(path.join(dir, 'older.json'), path.join(dir, 'base.json'));
assert.equal(ex(rebuild(rec())).perCard, 5);

// an error while a battle is set up does not leave the old version switched on
assert.throws(() => withCfg(new Cfg({}), () => { throw new Error('x'); }));
assert.equal(Number(table('Cfg_SkillDefine_Json')[101920].B), cur);

// kept while records can name it, then gone; the latest always stays
const DAY = 86_400_000;
sweepBattleCfgs(8, Date.now() + 7 * DAY);
assert.ok(fs.existsSync(path.join(dir, 'older.json')));
sweepBattleCfgs(8, Date.now() + 9 * DAY);
assert.deepEqual(fs.readdirSync(dir), [`${now}.json`]);
fs.rmSync(tmp, { recursive: true, force: true });
console.log('battle card data versions: all checks passed');
process.exit(0);
