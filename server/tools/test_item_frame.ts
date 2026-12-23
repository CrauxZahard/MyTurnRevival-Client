// A battle item's frame survives a bag update: a second Merry's Clay (120471, frame 122148 on the first) turns into its overflow
// item, and the award's realAward for 120471 carried frame 0, which took the gold frame off on the client (CardModel.ParseItemCard;
// live report 2026-12-12, player 1000017). Every realAward of a framed bag item now carries its frame.
// Usage: npx tsx tools/test_item_frame.ts
import { grant } from '../src/awards.ts';
import type { PlayerRecord } from '../src/players.ts';

let ok = true;
const check = (what: string, cond: boolean) => { console.log(`${cond ? 'ok  ' : 'FAIL'} ${what}`); ok &&= cond; };
type Bag = { bagitem?: { itemid: number; itemnum: number; flashCard: number } };
type Msg = { realAward?: Bag; convertMsg?: { realAward?: Bag } };

const p = { userId: 1, roles: [], equips: [], lineups: [], items: [{ itemid: 120471, itemnum: 1 }, { itemid: 122148, itemnum: 1 }],
  flashCards: { 120471: 122148 } } as unknown as PlayerRecord;
const msgs = grant(p, [{ itemId: 120471, num: 1 }]) as Msg[];
const reals = msgs.flatMap((m) => [m.realAward?.bagitem, m.convertMsg?.realAward?.bagitem]).filter((b) => b?.itemid === 120471);
check(`second Merry's Clay: ${reals.length} bag update(s) for it, frames ${reals.map((b) => b!.flashCard)}`,
  reals.length > 0 && reals.every((b) => b!.flashCard === 122148));
const q = { userId: 2, roles: [], equips: [], lineups: [], items: [] } as unknown as PlayerRecord;
const first = (grant(q, [{ itemId: 120471, num: 1 }]) as Msg[]).map((m) => m.realAward?.bagitem).find((b) => b?.itemid === 120471);
check(`an unframed item still reports frame 0 (${first?.flashCard})`, first?.flashCard === 0);
console.log(ok ? 'OK' : 'FAIL');
process.exit(ok ? 0 : 1);
