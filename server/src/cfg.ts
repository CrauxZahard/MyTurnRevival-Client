// Read-only access to the game config tables the server needs (same data the client gets in cfg.bundle):
// base = 2.1 client tables (extracted/2.1/cfg/TextAsset/<Name>), then content/cfg_patches/<Name>.json merged on top
// (row id -> object adds/replaces, null deletes, `_comment` ignored), exactly like cdn/build.py.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const repo = path.resolve(here, '..', '..');
const baseDir = process.env.MT_CFG_DIR ?? path.join(repo, 'extracted', '2.1', 'cfg', 'TextAsset');
const patchDir = process.env.MT_CFG_PATCH_DIR ?? path.join(process.env.MT_CONTENT_DIR ?? path.join(repo, 'content'), 'cfg_patches');

export type Row = Record<string, unknown>;
const cache = new Map<string, Record<string, Row>>();
/** Rows put over a table at runtime (live.ts: the event and season schedule), on top of base + content patches. */
const overrides = new Map<string, Record<string, Row>>();

/** The unpatched 2.1 table. */
export function baseTable(name: string): Record<string, Row> {
  return JSON.parse(fs.readFileSync(path.join(baseDir, name), 'utf8'));
}

/** Replace rows of a table at runtime; the next table() call sees them. */
export function setOverride(name: string, rows: Record<string, Row>) {
  overrides.set(name, rows);
  cache.delete(name);
}

type Patch = Record<string, Row | null>;

/** The 2.1 table with a content patch merged on top. */
function merged(name: string, patch: Patch): Record<string, Row> {
  const t = baseTable(name);
  for (const [k, v] of Object.entries(patch)) {
    if (k.startsWith('_')) continue; // _comment, _image_fallback, ...: notes, not rows
    if (v === null) delete t[k];
    else t[k] = v;
  }
  return t;
}

/** content/cfg_patches/<name>.json ({} when there is none). */
export function patchOf(name: string): Patch {
  const pf = path.join(patchDir, `${name}.json`);
  return fs.existsSync(pf) ? JSON.parse(fs.readFileSync(pf, 'utf8')) as Patch : {};
}

function latest(name: string): Record<string, Row> {
  const hit = cache.get(name);
  if (hit) return hit;
  const t = merged(name, patchOf(name));
  if (name === 'Cfg_Language_Json') {
    // content/lang/<column>.json translations, as in cdn/build.py
    const langDir = path.join(path.dirname(patchDir), 'lang');
    for (const col of ['en', 'zh', 'zht', 'ja']) {
      const f = path.join(langDir, `${col}.json`);
      if (!fs.existsSync(f)) continue;
      for (const [k, text] of Object.entries(JSON.parse(fs.readFileSync(f, 'utf8')) as Record<string, string>)) {
        if (!k.startsWith('_') && t[k]) t[k] = { ...t[k], [col]: text };
      }
    }
  }
  for (const [k, v] of Object.entries(overrides.get(name) ?? {})) t[k] = v;
  cache.set(name, t);
  return t;
}

/** The tables as one version of the content has them. Without `patches` the latest; else the tables listed there come from those
 *  patches (a battle that started before an update, cfg_versions.ts) and all others are the latest. */
export class Cfg {
  private own = new Map<string, Record<string, Row>>();
  constructor(private patches?: Record<string, Patch>) {}
  table(name: string): Record<string, Row> {
    const patch = this.patches?.[name];
    if (!patch) return latest(name);
    let t = this.own.get(name);
    if (!t) this.own.set(name, t = merged(name, patch));
    return t;
  }
  /** Cfg_GlobalConfig value as string ('' if missing). */
  globalStr(id: string): string {
    return String(this.table('Cfg_GlobalConfig_Json')[id]?.value ?? '');
  }
}

let current = new Cfg();
/** The version table() reads: the latest, or the one of the withCfg() call it runs in. A battle's teams keep it (BTeam.cfg). */
export const currentCfg = () => current;
/** Run `f` (synchronous) with table() and globalStr() reading that version. */
export function withCfg<T>(cfg: Cfg, f: () => T): T {
  const before = current;
  current = cfg;
  try {
    return f();
  } finally {
    current = before;
  }
}

export const table = (name: string): Record<string, Row> => current.table(name);
export const globalStr = (id: string): string => current.globalStr(id);

/** Cfg_GlobalConfig ';'-separated int list (zeros kept). */
export function globalInts(id: string): number[] {
  const s = globalStr(id);
  return s ? s.split(';').map((x) => Number(x) || 0) : [];
}
