// Chosen Summon (Rainbow shop slots 24/25, item 120630/120631 = choice box): buying with a picked card grants that card, an
// invalid pick charges nothing, and boxes bought before the fix are refunded once by mail.
import { getOrCreatePlayer } from '../src/players.ts';
import { buyGeneral, refundChoiceBoxes } from '../src/shop.ts';
import { selectOption } from '../src/awards.ts';
const p = getOrCreatePlayer(990001 + Math.floor(Math.random() * 1000), { uuid: 't', deviceUuid: 't', nickname: 'chosen' });
const have = (id: number) => p.items.find((i) => i.itemid === id)?.itemnum ?? 0;
const PLUME = 120607;
p.items = p.items.filter((i) => i.itemid !== PLUME);
p.items.push({ itemid: PLUME, itemnum: 20000 });
const pick = 120213; // a Silver hero card offered by selectId 103
const ROW = 103002; // what the client really sends: the Cfg_SelectAward row id of that option (request1742.itemId)
console.log('pick valid:', !!selectOption(103, pick), 'row valid:', selectOption(103, ROW)?.itemId === pick);
const bad = buyGeneral(p, 24, 999999);
const afterBad = have(PLUME);
const ok = buyGeneral(p, 24, ROW);
console.log(`invalid pick -> ${bad ? 'bought' : 'refused'}, plumes ${afterBad}; valid pick -> item ${ok?.itemId}, card count ${have(pick)}, box ${have(120630)}, plumes ${have(PLUME)}`);
// an old box from before the fix
p.items.push({ itemid: 120630, itemnum: 1 });
const before = have(PLUME);
refundChoiceBoxes(p);
const mail = (p as any).mails?.[0];
console.log(`refund: box ${have(120630)}, mail "${mail?.title}" with ${JSON.stringify(mail?.attachment)}; plumes in bag unchanged ${have(PLUME) === before}`);
const pass = !bad && afterBad === 20000 && ok?.itemId === pick && have(pick) >= 1 && have(120630) === 0 && have(PLUME) === 17500
  && mail?.attachment?.[0]?.itemId === PLUME && mail.attachment[0].num === 2500;
console.log(pass ? 'OK' : 'FAIL');
process.exit(pass ? 0 : 1);
