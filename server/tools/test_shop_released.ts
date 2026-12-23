// The card / collection / rainbow shops never offer unreleased items (Cfg_Item.beginDate in the future, e.g. Shinobi 120266).
import { loadPlayer } from '../src/players.ts';
import { generalShopsMsg } from '../src/shop.ts';
import { isReleased } from '../src/awards.ts';
const p = structuredClone(loadPlayer(Number(process.argv[2]) || 1000015)!);
let bad = 0, seen = 0;
for (let i = 0; i < 300; i++) {
  (p as unknown as { shop?: { general: Record<string, unknown> } }).shop!.general = {};
  const m = generalShopsMsg(p) as Record<string, { bagItem: { itemid: number } }[]>;
  for (const k of ['cardShops', 'collectionShops', 'rainbowShops']) for (const x of m[k] ?? []) { seen++; if (!isReleased(x.bagItem.itemid)) bad++; }
}
console.log(`${seen} slots rolled, ${bad} unreleased`);
process.exit(bad || !seen ? 1 : 0);
