// Madust pass rewards (Cosmic Madust x6 at pass level 6): claiming with a hero pick gives that hero's copies (option itemNum x 6 /
// dustNumOfGoldCard), not the Madust; a hero the player does not own is refused; the one-time repair takes back Madust that an
// earlier claim put in the bag and makes the level claimable again.
import { table } from '../src/cfg.ts';
import { currentSeason, ITEM_CHEESE, repairDustClaims } from '../src/active.ts';
import type { PlayerRecord } from '../src/players.ts';
const active = await import('../src/active.ts');
const claim = (active as unknown as { claimForTest: (p: PlayerRecord, lv: number, t: number, pick?: number) => { dustItemId?: number } | null }).claimForTest;

const season = currentSeason();
const row = Object.values(table('Cfg_ActiveReward_Json')).find((r) => Number(r.season) === season && Number(r.awardType) === 1
  && String(r.awardIcon).includes('MagicDust'))!;
const lv = Number(row.activeLv);
const need = Number(Object.values(table('Cfg_ActiveLevel_Json')).find((r) => Number(r.activeLv) === lv)!.needActiveExp);
const SQUIRE_ROW = 113044; // Cfg_SelectAward 113: Squire card 120201 x6 per 6 Madust
const mk = () => ({ userId: 1, roles: [{ roleuid: '1_110001', rolecfgid: 110001, rolelv: 1, skin: 1100010, skins: [] }], equips: [], lineups: [],
  items: [{ itemid: ITEM_CHEESE, itemnum: need }] }) as unknown as PlayerRecord;
const have = (p: PlayerRecord, id: number) => p.items.find((i) => i.itemid === id)?.itemnum ?? 0;
const checks: [string, boolean][] = [];

const p = mk();
const res = claim(p, lv, 1, SQUIRE_ROW);
checks.push([`season ${season} lv ${lv}: pick Squire -> Squire copies ${have(p, 120201)}, Madust ${have(p, 120615)}, reply itemId ${res?.dustItemId}`,
  have(p, 120201) === 6 && have(p, 120615) === 0 && res?.dustItemId === 120615]);
const q = mk();
checks.push(['a hero not owned (Warlord 113002) is refused', claim(q, lv, 1, 113002) === null && have(q, 120615) === 0]);
// old claim: Madust in the bag -> repair
const r = mk();
checks.push(['claim without a pick refused (Madust never lands in the bag)', claim(r, lv, 1) === null && have(r, 120615) === 0]);
// what such a claim did before 2026-11-28: the level taken, the Madust in the bag
(r as unknown as { active: { month: string; claimed: string[]; week: string; weekCheese: number } }).active.claimed.push(`${lv}:1`);
r.items.push({ itemid: 120615, itemnum: 6 });
const before = have(r, 120615);
const undone = repairDustClaims(r);
const again = claim(r, lv, 1, SQUIRE_ROW);
checks.push([`repair: Madust ${before} -> ${have(r, 120615)}, ${undone} level reopened, reclaimed -> Squire ${have(r, 120201)}`,
  before === 6 && have(r, 120615) === 0 && undone === 1 && !!again && have(r, 120201) === 6]);
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);
