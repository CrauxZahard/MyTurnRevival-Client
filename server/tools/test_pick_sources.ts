// Choice boxes (itemType 24) and Madust (20) can't be opened from the bag: each reward that holds one must take the player's pick
// (awards.ts shapeDust). This scans every config table for rewards that can give one and fails on a source no claim handles,
// so new content (patches, new seasons) can't bring the "Items received: Name / Description" box back unnoticed.
// Then it checks the pass extra reward (request2072) with a rolled Madust.
import fs from 'node:fs';
import path from 'node:path';
import { table } from '../src/cfg.ts';
import { loadPlayer, type PlayerRecord } from '../src/players.ts';
import { takeExtra } from '../src/active.ts';

const n = (v: unknown) => Number(v) || 0;
const items = table('Cfg_Item_Json');
const pickItems = new Set(Object.entries(items).filter(([, r]) => [20, 24].includes(n(r.itemType))).map(([k]) => n(k)));
const pickDrops = new Set(Object.values(table('Cfg_Drop_Json')).filter((d) => pickItems.has(n(d.itemId))).map((d) => n(d.dropId)));
const pickAwards = new Set<number>();
for (const [k, r] of Object.entries(table('Cfg_Award_Json'))) {
  if ([1, 2, 3, 4, 5, 6].some((i) => pickItems.has(n(r[`itemId${i}`]))) || [1, 2, 3].some((i) => pickDrops.has(n(r[`dropId${i}`])))) pickAwards.add(n(k));
}
// Columns that hold award ids and the claim that handles a pick for them (everything else that mentions such an award fails).
const HANDLED: Record<string, string> = {
  'Cfg_ActiveReward_Json.commonAward': 'active.ts claim (request2065 sItemId)',
  'Cfg_Shop_Json.commonAwardIds': 'shop.ts Chosen Summon (request1742 itemId)',
  'Cfg_SignInReward_Json.award': 'signin.ts claim (request2507 selectId)',
  'Cfg_GlobalConfig_Json.extraCheeseAward': 'active.ts takeExtra (request2072 selectItemId)',
};
// Columns whose numbers are not award ids (codes, counts, icons, text keys) and only collide with award ids by value.
const NOT_AWARDS = /awardCode|itemNumAdd|awardCount|awardIcon|_language|Num\d*$|num$/i;
const base = path.resolve('..', 'build', 'extracted', '2.1', 'cfg', 'TextAsset');
const found = new Map<string, Set<string>>();
for (const f of fs.readdirSync(base)) {
  if (['Cfg_Award_Json', 'Cfg_Drop_Json', 'Cfg_Item_Json', 'Cfg_SelectAward_Json'].includes(f)) continue;
  let tb: Record<string, Record<string, unknown>>;
  try { tb = table(f); } catch { continue; }
  for (const [k, r] of Object.entries(tb ?? {})) for (const [c, v] of Object.entries(r ?? {})) {
    if (f === 'Cfg_GlobalConfig_Json' ? !/award|reward/i.test(k) : !/award|reward|item/i.test(c) || NOT_AWARDS.test(c)) continue;
    const vals = Array.isArray(v) ? v.map(n) : typeof v === 'string' ? (v.match(/\d+/g) ?? []).map(Number) : [n(v)];
    if (f === 'Cfg_GlobalConfig_Json' ? !vals.some((x) => pickAwards.has(x)) : !vals.some((x) => pickAwards.has(x) || pickItems.has(x))) continue;
    const key = f === 'Cfg_GlobalConfig_Json' ? `${f}.${k}` : `${f}.${c}`;
    if (!found.has(key)) found.set(key, new Set());
    found.get(key)!.add(k);
  }
}
const checks: [string, boolean][] = [];
for (const [key, rows] of found) checks.push([`${key} (${rows.size} rows) -> ${HANDLED[key] ?? 'NOT HANDLED'}`, !!HANDLED[key]]);

const base2 = loadPlayer(Number(process.argv[2]) || 1000015)!;
const p = structuredClone(base2) as PlayerRecord;
const owned = p.roles[0].rolecfgid;
const opt = Object.values(table('Cfg_SelectAward_Json')).find((x) => n(x.selectId) === n(items[120623]?.para1)
  && n(items[n(x.itemId)]?.para1) === owned);
const madust = [{ itemId: 120623, num: 1 }];
checks.push(['extra reward: rolled Madust without a pick refused', takeExtra(p, madust, 120623) === null]);
const t = opt ? takeExtra(p, madust, n(opt.id)) : null;
checks.push([`extra reward: Madust + pick ${opt?.id} -> ${JSON.stringify(t?.items)}`, !!t && !t.items.some((g) => g.itemId === 120623)]);
checks.push(['extra reward: plain item taken as rolled', takeExtra(p, [{ itemId: 120600, num: 200 }], 120600)?.items[0].itemId === 120600]);
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);
