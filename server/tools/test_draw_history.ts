// Summon history paging: the client (UIDrawCardRecordsLayer) asks for 50 records per request and shows them 10 per screen page;
// with 10 per request, screen pages 2-5 came up empty. 73 draws on one banner: request 0 -> 50, request 1 -> 23, other banner apart.
import { historyPage, shopOf } from '../src/shop.ts';
import type { PlayerRecord } from '../src/players.ts';
const p = {} as PlayerRecord;
const recs = shopOf(p).records;
for (let i = 0; i < 73; i++) recs.push({ itemid: 1000 + i, itemnum: 1, isUp: false, drawTime: i, isNew: false, poolType: 2 });
for (let i = 0; i < 5; i++) recs.push({ itemid: 2000 + i, itemnum: 1, isUp: false, drawTime: i, isNew: false, poolType: 3 });
const a = historyPage(p, 2, 0), b = historyPage(p, 2, 1), c = historyPage(p, 3, 0);
console.log(`banner 2: count ${a.count}, page 0 ${a.drawCardRecords.length}, page 1 ${b.drawCardRecords.length} (first ${b.drawCardRecords[0]?.cardItem.itemid}); banner 3: ${c.count}`);
const ok = a.count === 73 && a.drawCardRecords.length === 50 && b.drawCardRecords.length === 23 && b.drawCardRecords[0].cardItem.itemid === 1050 && c.count === 5;
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
