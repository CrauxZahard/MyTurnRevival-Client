// request1611 (buy a collectible), 1612 (flash card on a card) and 1305 (overflow convert) on a throwaway player record.
import { table } from '../src/cfg.ts';
import { buyCollectible, useFlashCard } from '../src/collects.ts';
import { convertOverflow } from '../src/upgrade.ts';
import { grant } from '../src/awards.ts';
import type { PlayerRecord } from '../src/players.ts';
const p = { userId: 1, roles: [{ roleuid: '1_110001', rolecfgid: 110001, rolelv: 1, skin: 1100010, skins: [1100010] }], equips: [],
  items: [{ itemid: 120607, itemnum: 1000 }, { itemid: 120601, itemnum: 100 }, { itemid: 122001, itemnum: 1 }, { itemid: 120201, itemnum: 7 }], lineups: [] } as unknown as PlayerRecord;
const have = (id: number) => p.items.find((i) => i.itemid === id)?.itemnum ?? 0;
const checks: [string, boolean][] = [];
// skins are sold in the shop only: the Collection shows them without selling them
checks.push(['Collection skin refused', 'err' in buyCollectible(p, 120303, 1, 5) && have(120607) === 1000]);
checks.push(['emote 120610 for 500 plumes', !('err' in buyCollectible(p, 120610, 1, 2)) && have(120607) === 500 && have(120610) === 1]);
// a second copy of an owned cosmetic converts (emote 120610: overflowChangeItem x overflowChangeItemNum)
const it = table('Cfg_Item_Json')[120610];
const before = have(Number(it.overflowChangeItem));
const [dup] = grant(p, [{ itemId: 120610, num: 1 }]);
checks.push([`duplicate emote -> ${it.overflowChangeItemNum} x ${it.overflowChangeItem}`, have(120610) === 1 && !!(dup as { convertMsg?: unknown }).convertMsg
  && have(Number(it.overflowChangeItem)) === before + Number(it.overflowChangeItemNum)]);
// a skin of an owned hero: first copy joins role.skins, the second converts
grant(p, [{ itemId: 120303, num: 1 }]);
const g0 = have(120600);
grant(p, [{ itemId: 120303, num: 1 }]);
checks.push(['skin granted then converted', p.roles[0].skins.includes(1100011) && have(120600) === g0 + Number(table('Cfg_Item_Json')[120303].overflowChangeItemNum)]);
checks.push(['card back not on sale yet', 'err' in buyCollectible(p, 121001, 1, 1)]);
// flash card 122001 = Cfg_FlashCard 1001 on hero 110001
checks.push(['flash card on hero', useFlashCard(p, 110001, 122001, 1) && p.roles[0].flashCard === 122001]);
checks.push(['flash card wrong hero refused', !useFlashCard(p, 110002, 122001, 1)]);
checks.push(['base frame', useFlashCard(p, 110001, 0, 1) && p.roles[0].flashCard === 0]);
// overflow: level 1 refused, at max level 7 copies -> gold
checks.push(['overflow below max refused', convertOverflow(p, 120201) === null]);
let lv = 1;
while (Number(table('Cfg_HeroLvUp_Json')[110001 * 100 + lv]?.consumeNum1) >= 0) lv++;
p.roles[0].rolelv = lv;
const gold0 = have(120600);
const rate = Number(table('Cfg_Item_Json')[120201].overflowChangeItemNum);
const c = convertOverflow(p, 120201);
checks.push([`overflow at max lv ${lv}: 7 x ${rate}`, !!c && have(120201) === 0 && have(120600) === gold0 + Math.floor(7 * rate)]);
for (const [name, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', name);
process.exit(checks.every((x) => x[1]) ? 0 : 1);
