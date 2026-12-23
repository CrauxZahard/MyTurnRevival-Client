// Save text cache and the once-a-minute .bak (players.ts): loads give the latest save without reading the file, each load is
// its own copy, a save changed on disk by hand is read from the file, the stale-copy warning still fires, a damaged save
// falls back to its .bak, archived players are gone, and a small cache still loads every player right.
//   npx tsx tools/test_save_cache.ts
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';

const tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-savecache-'));
process.env.MT_DATA_DIR = tmp;
process.env.MT_SAVE_CACHE = '2';
fs.mkdirSync(path.join(tmp, 'players'), { recursive: true });
const template = JSON.parse(fs.readFileSync('data/players/1000001.json', 'utf8'));
const seed = (id: number) => fs.writeFileSync(path.join(tmp, 'players', `${id}.json`), JSON.stringify({ ...template, userId: id, uuid: `t-${id}`, nickname: `n${id}` }));
for (const id of [3000001, 3000002, 3000003]) seed(id);

const players = await import('../src/players.ts');
let fails = 0;
const check = (ok: boolean, what: string) => { console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`); if (!ok) fails++; };
const f = (id: number) => path.join(tmp, 'players', `${id}.json`);
let reads = 0;
const realRead = fs.readFileSync;
(fs as { readFileSync: unknown }).readFileSync = (...a: Parameters<typeof fs.readFileSync>) => {
  if (String(a[0]).includes(`${path.sep}players${path.sep}`)) reads++;
  return realRead(...a);
};
const warns: string[] = [];
const realWarn = console.warn;
console.warn = (m: string) => { warns.push(m); };

const A = 3000001;
// 1. save, then load: the new data, no file read, an independent copy each time
const p = players.loadPlayer(A)!;
p.nickname = 'renamed';
players.savePlayer(p);
reads = 0;
const l1 = players.loadPlayer(A)!, l2 = players.loadPlayer(A)!;
check(l1.nickname === 'renamed' && reads === 0, `load after save from memory (file reads: ${reads})`);
l1.nickname = 'changed in memory only';
check(l2.nickname === 'renamed' && players.loadPlayer(A)!.nickname === 'renamed', 'each load is its own copy');
check(JSON.parse(realRead(f(A), 'utf8')).nickname === 'renamed', 'the file on disk has the save');

// 2. stale copy warning: two copies, the newer saved first, then the older one
const old = players.loadPlayer(A)!, fresh = players.loadPlayer(A)!;
fresh.playerLv = 7; players.savePlayer(fresh);
old.playerLv = 3; players.savePlayer(old);
check(warns.some((w) => w.includes(`user ${A}: an older copy`)), 'older copy saved over a newer one is still logged');

// 3. a save changed on disk by hand (same size, other content, mtime moved) is read from the file
const onDisk = realRead(f(A), 'utf8');
const edited = onDisk.replace('"nickname":"renamed"', '"nickname":"handedt"');
check(edited.length === onDisk.length && edited !== onDisk, 'hand edit keeps the size (worst case)');
fs.writeFileSync(f(A), edited);
const st = fs.statSync(f(A));
fs.utimesSync(f(A), st.atime, new Date(st.mtimeMs + 2000));
check(players.loadPlayer(A)!.nickname === 'handedt', 'hand edit on disk is loaded, not the cached text');

// 4. .bak: refreshed on the first save of the run, then at most once a minute
const B = 3000002;
const b0 = players.loadPlayer(B)!;
b0.playerLv = 11; players.savePlayer(b0);
const bakAfterFirst = JSON.parse(realRead(`${f(B)}.bak`, 'utf8')).playerLv;
check(bakAfterFirst !== 11, `first save copies the previous save to .bak (bak level ${bakAfterFirst})`);
const b1 = players.loadPlayer(B)!; b1.playerLv = 12; players.savePlayer(b1);
check(JSON.parse(realRead(`${f(B)}.bak`, 'utf8')).playerLv === bakAfterFirst, 'a second save within a minute leaves .bak alone');
const realNow = Date.now;
Date.now = () => realNow() + 61_000;
const b2 = players.loadPlayer(B)!; b2.playerLv = 13; players.savePlayer(b2);
Date.now = realNow;
check(JSON.parse(realRead(`${f(B)}.bak`, 'utf8')).playerLv === 12, 'after a minute the next save refreshes .bak');

// 5. damaged save: falls back to .bak, the cache does not hide the damage
fs.writeFileSync(f(B), '{"broken":');
check(players.loadPlayer(B)?.playerLv === 12, 'damaged save loads its .bak');

// 6. cache of 2 entries: three players saved in turn all load their own latest data
for (const [i, id] of [A, B, 3000003].entries()) { const x = players.loadPlayer(id)!; x.signature = `sig${i}`; players.savePlayer(x); }
check([A, B, 3000003].every((id, i) => players.loadPlayer(id)?.signature === `sig${i}`), 'more players than cache entries load right');

// 7. archived player is gone
players.archivePlayer(3000003);
check(players.loadPlayer(3000003) === null, 'archived player no longer loads');

console.warn = realWarn;
fs.rmSync(tmp, { recursive: true, force: true });
console.log(fails ? `FAILED: ${fails}` : 'all ok');
process.exit(fails ? 1 : 0);
