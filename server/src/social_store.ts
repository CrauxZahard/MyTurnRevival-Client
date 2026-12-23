// Social data shared by friends.ts / circle.ts / follows: one JSON store per subject in <dataDir>/social/, written atomically like
// comments.json. Relationships live here (not in the player files) so both sides of a friendship or follow change together.
import fs from 'node:fs';
import path from 'node:path';
import { config } from './config.ts';
import { log } from './log.ts';

const dir = path.join(config.dataDir, 'social');

/** A lazily loaded JSON document with an atomic save. */
export function jsonStore<T>(name: string, init: () => T) {
  const file = path.join(dir, `${name}.json`);
  let data: T | null = null;
  const get = (): T => {
    if (data) return data;
    try {
      data = { ...init(), ...(JSON.parse(fs.readFileSync(file, 'utf-8')) as T) };
    } catch {
      data = init();
    }
    return data!;
  };
  const write = () => {
    fs.mkdirSync(dir, { recursive: true });
    fs.writeFileSync(`${file}.tmp`, JSON.stringify(get()));
    fs.renameSync(`${file}.tmp`, file);
  };
  // Coalesced: circle.json alone is MBs (a week of battles) and was rewritten at every battle end, post and like. Now changes
  // within WRITE_DELAY_MS go out as one write; flushStores() writes at once (shutdown, tests).
  const save = () => {
    pending.add(write);
    timer ??= setTimeout(flushStores, WRITE_DELAY_MS);
  };
  return { get, save };
}

const WRITE_DELAY_MS = 500;
const pending = new Set<() => void>();
let timer: ReturnType<typeof setTimeout> | null = null;
/** Write every store with unsaved changes now (index.ts calls it on shutdown). */
export function flushStores() {
  if (timer) clearTimeout(timer);
  timer = null;
  for (const write of [...pending]) {
    pending.delete(write);
    try {
      write();
    } catch (e) {
      log.warn(`store write failed: ${(e as Error).message}`);
      pending.add(write); // kept: tried again with the next change or at shutdown
    }
  }
}
// A normal exit (also after SIGTERM / SIGINT, see index.ts) never loses pending changes.
process.on('exit', flushStores);

export { nowSec } from './util.ts';
/** Trim, drop control characters, cap the length. Empty = rejected by callers. */
export const cleanText = (s: unknown, max: number) => String(s ?? '').replace(/[\u0000-\u001f\u007f]/g, ' ').trim().slice(0, max);

/** Simple per-user rate limit: true when `key` was used less than `gapMs` ago (and records the use otherwise). */
const lastUse = new Map<string, number>();
export function tooSoon(userId: number, key: string, gapMs: number): boolean {
  const k = `${userId}:${key}`;
  const t = Date.now();
  if (t - (lastUse.get(k) ?? 0) < gapMs) return true;
  lastUse.set(k, t);
  return false;
}
