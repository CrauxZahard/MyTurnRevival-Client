// Website referral counts (referrals.ts). Usage (from server/): npx tsx tools/test_referrals.ts
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import assert from 'node:assert/strict';

const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-ref-'));
process.env.MT_DATA_DIR = dir;
const { visit, referrals, sourceOf } = await import('../src/referrals.ts');
const { flushStores } = await import('../src/social_store.ts');
const { stats } = await import('../src/admin.ts');

// names: one per site, the link's own tag first, junk never stored as given
for (const [ref, host, want] of [
  ['', 'www.google.de', 'google'], ['', 'www.google.co.uk', 'google'], ['', 'l.facebook.com', 'facebook'], ['', 'lm.facebook.com', 'facebook'],
  ['', 'm.youtube.com', 'youtube'], ['', 'com.google.android.youtube', 'youtube'], ['', 'old.reddit.com', 'reddit'], ['', 't.co', 'x / twitter'],
  ['', 'www.taptap.io', 'taptap.io'], ['', 'notreddit.com', 'notreddit.com'], ['', 'google.evil.example', 'google.evil.example'],
  ['Discord', 'www.reddit.com', 'ref: discord'], ['<script>x', '', 'ref: scriptx'], ['', '', 'direct / unknown'], ['', '<b>', 'other'],
  ['', '__proto__', 'other'], ['贴吧', '', 'ref: 贴吧'],
] as const) assert.equal(sourceOf(ref, host), want, `${ref}|${host}`);

const now = Date.now(), DAY = 86_400_000;
for (let i = 0; i < 3; i++) assert.equal(visit({ kind: 'visit', host: 'www.reddit.com' }, `a${i}`, now).code, 0);
visit({ kind: 'download', host: 'www.reddit.com' }, 'a1', now);
visit({ kind: 'visit', ref: 'discord' }, 'b', now - 3 * DAY);
visit({ kind: 'visit', host: 'bing.com' }, 'c', now - 10 * DAY);
assert.equal(visit({ kind: 'nonsense' }, 'd', now).code, 1);
assert.equal(visit({}, 'd', now).code, 1);
assert.deepEqual(referrals(7, now).sources, [{ source: 'reddit', visits: 3, downloads: 1 }, { source: 'ref: discord', visits: 1, downloads: 0 }]);
assert.equal(referrals(14, now).sources.length, 3);
assert.deepEqual(stats(7).referrals.sources, referrals(7).sources, 'in the admin statistics');
assert.equal(stats(7).days.find((d) => d.date === new Date(now).toISOString().slice(0, 10))?.visits, 3, 'visits per day, also without game events');

// a flood from one address stops, many made-up sources become "other"
const codes = Array.from({ length: 30 }, () => visit({ kind: 'visit', host: 'flood.example' }, 'flood', now).code);
assert.equal(codes.filter((c) => c === 0).length, 20);
for (let i = 0; i < 300; i++) visit({ kind: 'visit', ref: `spam${i}` }, `s${i}`, now);
const today = referrals(1, now).sources;
assert.ok(today.length <= 101 && today.find((s) => s.source === 'other')!.visits > 150);

// the file holds counts only
flushStores();
const saved = fs.readFileSync(path.join(dir, 'social', 'referrals.json'), 'utf8');
assert.ok(!/flood"|"a1|"s1"/.test(saved), 'no address in the file');
// old days go
visit({ kind: 'visit' }, 'z', now + 500 * DAY);
assert.equal(referrals(3000, now + 500 * DAY).sources.length, 1);
console.log('referrals: all checks passed');
process.exit(0);
