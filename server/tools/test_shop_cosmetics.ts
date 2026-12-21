// Collection shop random cosmetic slot (Cfg_Shop 11): rolls portrait frames, card backs, monuments and (content-dev) Mini
// portraits. Over many rolls for a player without them, every newly released cosmetic shows up, at its price index.
import { getOrCreatePlayer } from '../src/players.ts';
import { generalShopsMsg } from '../src/shop.ts';
import { table } from '../src/cfg.ts';
const n = (v: unknown) => Number(v) || 0;
const p = getOrCreatePlayer(970001 + Math.floor(Math.random() * 10000), { uuid: 't', deviceUuid: 't', nickname: 'cosmetics' });
const want = new Set([120112, 121108, 121112, 120102, 120103, 120108, 120114, 121014, 121015, 121102, 121103, 121116, ...Array.from({ length: 44 }, (_, i) => 126093 + i)]);
const slot = table('Cfg_Shop_Json')[11];
const prices = slot.commonBuyNums as number[];
const seen = new Map<number, number>();
let badPrice = 0;
for (let i = 0; i < 3000; i++) {
  const sh = p as unknown as { shop?: { general: Record<string, unknown> } };
  if (sh.shop) sh.shop.general = {};
  const m = generalShopsMsg(p) as Record<string, { shopId: number; index: number; bagItem: { itemid: number } }[]>;
  for (const x of m.collectionShops ?? []) {
    if (x.shopId !== 11) continue;
    seen.set(x.bagItem.itemid, (seen.get(x.bagItem.itemid) ?? 0) + 1);
    const type = n(table('Cfg_Item_Json')[x.bagItem.itemid]?.itemType);
    if (prices[x.index] !== (type === 14 ? 10000 : 2500)) badPrice++; // card backs 10,000 Gold, the rest 2,500
  }
}
const missing = [...want].filter((id) => !seen.has(id) && table('Cfg_Item_Json')[id]);
const minis = [...seen.keys()].filter((id) => n(table('Cfg_Item_Json')[id]?.itemType) === 17).length;
console.log(`${seen.size} different items rolled in slot 11 (${minis} Mini portraits); not seen: ${missing.join(',') || '-'}; wrong price: ${badPrice}`);
const ok = missing.length === 0 && badPrice === 0;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
