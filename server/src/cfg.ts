// Read-only access to the game config tables the server needs (same data the client gets in cfg.bundle):
// base = 2.1 client tables (extracted/2.1/cfg/TextAsset/<Name>), then content/cfg_patches/<Name>.json merged on top
// (row id -> object adds/replaces, null deletes, `_comment` ignored), exactly like cdn/build.py.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const repo = path.resolve(here, '..', '..');
const baseDir = process.env.MT_CFG_DIR ?? path.join(repo, 'build', 'extracted', '2.1', 'cfg', 'TextAsset');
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

export function table(name: string): Record<string, Row> {
  const hit = cache.get(name);
  if (hit) return hit;
  const t: Record<string, Row> = JSON.parse(fs.readFileSync(path.join(baseDir, name), 'utf8'));
  const pf = path.join(patchDir, `${name}.json`);
  if (fs.existsSync(pf)) {
    for (const [k, v] of Object.entries(JSON.parse(fs.readFileSync(pf, 'utf8')) as Record<string, Row | null>)) {
      if (k.startsWith('_')) continue; // _comment, _image_fallback, ...: notes, not rows
      if (v === null) delete t[k];
      else t[k] = v;
    }
  }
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

/** Cfg_GlobalConfig value as string ('' if missing). */
export function globalStr(id: string): string {
  return String(table('Cfg_GlobalConfig_Json')[id]?.value ?? '');
}

/** Cfg_GlobalConfig ';'-separated int list (zeros kept). */
export function globalInts(id: string): number[] {
  const s = globalStr(id);
  return s ? s.split(';').map((x) => Number(x) || 0) : [];
}
