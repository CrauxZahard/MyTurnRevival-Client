// Season Pass levels whose reward is a choice box (120630 "choose a Silver hero", levels 31/41/51): the pass sends the pick as
// request2065 itemId (UIWarOrderRewardItem.SelectOptionalCards); the picked hero comes instead of the box. No pick = refused.
// The one-time repair swaps a box left in the bag for its Chosen Summon price.
import { loadPlayer, type PlayerRecord } from '../src/players.ts';
import { claimForTest, currentSeason } from '../src/active.ts';
import { refundPassChoiceBoxes } from '../src/shop.ts';
import { table } from '../src/cfg.ts';
const base = loadPlayer(Number(process.argv[2]) || 1000015)!;
const fresh = () => {
  const p = structuredClone(base) as PlayerRecord & { active?: { claimed: string[] }; passBoxRefund?: number; mails?: unknown[] };
  const ch = p.items.find((i) => i.itemid === 120603);
  if (ch) ch.itemnum = 30000; else p.items.push({ itemid: 120603, itemnum: 30000 });
  if (p.active) p.active.claimed = [];
  return p;
};
const row = Object.values(table('Cfg_ActiveReward_Json')).find((r) => Number(r.season) === currentSeason() && Number(r.activeLv) === 31 && Number(r.awardType) === 1)!;
const options = Object.values(table('Cfg_SelectAward_Json')).filter((x) => Number(x.selectId) === 103 && !Number(x.needOwnItem));
const checks: [string, boolean][] = [];
checks.push([`level 31 reward is award ${row.commonAward}`, Number(row.commonAward) === 400]);
let p = fresh();
checks.push(['claim without a pick refused', claimForTest(p, 31, 1) === null]);
const opt = options[0];
const r = claimForTest(p, 31, 1, Number(opt.id));
checks.push([`pick row ${opt.id} gives item ${opt.itemId}`, !!r && r.items.length === 1 && r.items[0].itemId === Number(opt.itemId)]);
checks.push(['no box in the bag', !p.items.some((i) => i.itemid === 120630 && i.itemnum > 0)]);
checks.push(['claimed once', claimForTest(p, 31, 1, Number(opt.id)) === null]);
p = fresh();
checks.push(['invalid pick refused', claimForTest(p, 31, 1, 999999) === null]);
// repair
p = fresh();
delete p.passBoxRefund;
p.items.push({ itemid: 120630, itemnum: 2 });
const plumes = p.items.find((i) => i.itemid === 120607)?.itemnum ?? 0;
const mails = (p.mails ?? []).length;
refundPassChoiceBoxes(p);
checks.push(['repair: box gone', !p.items.some((i) => i.itemid === 120630)]);
checks.push(['repair: one mail', (p.mails ?? []).length === mails + 1]);
console.log('  mail', JSON.stringify((p.mails as unknown[])?.[0]).slice(0, 300), 'plumes in bag', plumes, '->', p.items.find((i) => i.itemid === 120607)?.itemnum ?? 0);
refundPassChoiceBoxes(p);
checks.push(['repair runs once', (p.mails ?? []).length === mails + 1]);
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);
