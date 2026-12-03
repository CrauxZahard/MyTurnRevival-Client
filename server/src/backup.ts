// Daily snapshots of the persistent state (<dataDir>/backups/YYYY-MM-DD/: accounts.json, players/, admin/), kept for
// MT_BACKUP_DAYS days (default 7). Copy <dataDir>/backups off the machine as well (deploy/README.md).
import fs from 'node:fs';
import path from 'node:path';
import { config } from './config.ts';
import { log } from './log.ts';

const keepDays = Number(process.env.MT_BACKUP_DAYS ?? 7);

export function backupNow(): string {
  const root = path.join(config.dataDir, 'backups');
  const day = new Date().toISOString().slice(0, 10);
  const dst = path.join(root, day);
  fs.mkdirSync(dst, { recursive: true });
  for (const name of ['accounts.json', 'players', 'admin']) {
    const src = path.join(config.dataDir, name);
    if (fs.existsSync(src)) fs.cpSync(src, path.join(dst, name), { recursive: true, filter: (s) => !s.endsWith('.tmp') });
  }
  for (const d of fs.readdirSync(root)) {
    if (/^\d{4}-\d{2}-\d{2}$/.test(d) && Date.now() - Date.parse(d) > keepDays * 86_400_000) fs.rmSync(path.join(root, d), { recursive: true, force: true });
  }
  log.info(`backup written to ${dst}`);
  return dst;
}

export function startBackups() {
  const run = () => {
    try {
      backupNow();
    } catch (e) {
      log.warn(`backup failed: ${(e as Error).message}`);
    }
  };
  setTimeout(run, 60_000); // shortly after start, then daily
  setInterval(run, 24 * 3600_000).unref();
}
