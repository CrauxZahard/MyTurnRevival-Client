// Battles keep the card data they started with. A battle is rebuilt from its record after a restart and for Battle TV (battle.ts), so an update
// that changes a card would change what already happened in it. Each record names its version of the content patches of the battle tables
// (BattleRec.cfg), and every version in use is kept in <dataDir>/battles/cfg/<version>.json as long as records can refer to it.
// Covers data only: a change to the battle code (battle/engine.ts) still changes running battles.
import crypto from 'node:crypto';
import fs from 'node:fs';
import path from 'node:path';
import { config } from './config.ts';
import { Cfg, currentCfg, patchOf } from './cfg.ts';
import { log } from './log.ts';

/** The tables a battle is set up and played with. */
const TABLES = ['SkillDefine', 'SkillEffect', 'SkillState', 'Hero', 'HeroLvUp', 'HeroTalent', 'Equip', 'EquipLvUp', 'Item', 'ArenaNPC', 'NewerLevel', 'GlobalConfig']
  .map((t) => `Cfg_${t}_Json`);
const dir = path.join(config.dataDir, 'battles', 'cfg');
const file = (version: string) => path.join(dir, `${version}.json`);

/** Records from before versions were kept (2026-12) have none: they use this file, if it exists. */
const UNNAMED = 'base';

const patches = () => Object.fromEntries(TABLES.map((t) => [t, Object.fromEntries(Object.entries(patchOf(t)).filter(([k]) => !k.startsWith('_')))]));

let latest: string | undefined;
/** The version new battles are played with. */
export function battleCfgVersion(): string {
  if (latest) return latest;
  const text = JSON.stringify(patches());
  latest = crypto.createHash('sha256').update(text).digest('hex').slice(0, 12);
  fs.mkdirSync(dir, { recursive: true });
  if (!fs.existsSync(file(latest))) {
    fs.writeFileSync(`${file(latest)}.tmp`, text);
    fs.renameSync(`${file(latest)}.tmp`, file(latest));
  }
  return latest;
}

const loaded = new Map<string, WeakRef<Cfg>>();
/** The card data of a recorded battle; the latest when its version is not kept any more. */
export function battleCfg(version = UNNAMED): Cfg {
  if (version === battleCfgVersion()) return currentCfg();
  const hit = loaded.get(version)?.deref();
  if (hit) return hit;
  if (!/^\w+$/.test(version) || !fs.existsSync(file(version))) {
    if (version !== UNNAMED) log.warn(`battle card data ${version} is not kept any more: using the latest`);
    return currentCfg();
  }
  const cfg = new Cfg(JSON.parse(fs.readFileSync(file(version), 'utf8')));
  loaded.set(version, new WeakRef(cfg));
  return cfg;
}

/** Drop versions no record can name: not the latest, and not written or used as the latest for `days`. */
export function sweepBattleCfgs(days: number, now = Date.now()) {
  fs.utimesSync(file(battleCfgVersion()), now / 1000, now / 1000);
  for (const f of fs.readdirSync(dir)) {
    if (now - fs.statSync(path.join(dir, f)).mtimeMs > days * 86_400_000) fs.rmSync(path.join(dir, f), { force: true });
  }
}
