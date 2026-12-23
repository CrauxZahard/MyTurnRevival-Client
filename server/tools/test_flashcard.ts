// Card frames (1612 useFlashCard; live report 2026-12-06: "equipping card frames shows Unknown Error", 1000017). Battle-item
// frames name the item's card (Cfg_FlashCard cardId 109801), the player holds the bag item (120471, para1 109801): accepted with
// either id as the target and stored under the bag item. Hero and gear frames as before; a frame for a card not owned is refused.
//   npx tsx tools/test_flashcard.ts
const { useFlashCard } = await import('../src/collects.ts');
const mk = () => ({
  roles: [{ roleuid: 'r1', rolecfgid: 110007, rolelv: 1, skin: 0, skins: [] }],
  equips: [{ equipId: 109970, equipLv: 1 }],
  items: [{ itemid: 122007, itemnum: 1 }, { itemid: 122092, itemnum: 1 }, { itemid: 122148, itemnum: 1 }, { itemid: 120471, itemnum: 22 }, { itemid: 120505, itemnum: 1 }, { itemid: 122128, itemnum: 1 }],
}) as any;
const checks: [string, boolean][] = [];
let p = mk();
checks.push(['hero frame (110007, 122007)', useFlashCard(p, 110007, 122007, 1) && p.roles[0].flashCard === 122007]);
checks.push(['gear frame (109970, 122092)', useFlashCard(p, 109970, 122092, 2) && p.equips[0].flashCard === 122092]);
checks.push(['item frame by card id (109801, 122148) -> stored under 120471', useFlashCard(p, 109801, 122148, 3) && p.flashCards?.[120471] === 122148]);
p = mk();
checks.push(['item frame by bag item id (120471, 122148)', useFlashCard(p, 120471, 122148, 3) && p.flashCards?.[120471] === 122148]);
checks.push(['item frame off again (120471, 0)', useFlashCard(p, 120471, 0, 3) && p.flashCards?.[120471] === 0]);
checks.push(['frame naming the bag item (Anger Spirit 120505, 122128)', useFlashCard(p, 120505, 122128, 3) && p.flashCards?.[120505] === 122128]);
p = mk();
checks.push(['frame naming the bag item, target the card (109945, 122128)', useFlashCard(p, 109945, 122128, 3) && p.flashCards?.[120505] === 122128]);
checks.push(['Anger Spirit frame refused on Merry\'s Clay', !useFlashCard(mk(), 120471, 122128, 3)]);
p = mk(); p.items = p.items.filter((i: any) => i.itemid !== 120471);
checks.push(['item frame refused without the item', !useFlashCard(p, 109801, 122148, 3)]);
checks.push(['frame for another card refused (gear frame on a hero)', !useFlashCard(mk(), 110007, 122092, 1)]);
// Merry's Clay is gear (equip 109801, bag item 120471) whose frames say cardType 3: on a player who owns the gear the frame goes
// on the gear (the client reads gear frames from Protocol.Equip at login; kept in flashCards it vanished on relogin, 2026-12-14)
const { equipsOf } = await import('../src/players.ts');
const withGear = () => { const q = mk(); q.equips.push({ equipId: 109801, equipLv: 1 }); return q; };
for (const t of [120471, 109801]) {
  p = withGear();
  checks.push([`Merry's Clay frame via ${t} goes on gear 109801`, useFlashCard(p, t, 122148, 3) && p.equips[1].flashCard === 122148 && !p.flashCards?.[120471]
    && equipsOf(p).find((e: any) => e.equipId === 109801)?.flashCard === 122148]);
}
p = withGear(); p.flashCards = { 120471: 122148 };
checks.push(['frame saved the old way (flashCards[120471]) shows on the gear at login', equipsOf(p).find((e: any) => e.equipId === 109801)?.flashCard === 122148]);
checks.push(['taking it off clears the old place too', useFlashCard(p, 109801, 0, 3) && p.equips[1].flashCard === 0 && p.flashCards[120471] === undefined
  && equipsOf(p).find((e: any) => e.equipId === 109801)?.flashCard === 0]);
p = withGear(); p.items = p.items.filter((i: any) => i.itemid !== 120471);
checks.push(['gear frame works without the bag item', useFlashCard(p, 109801, 122148, 3) && p.equips[1].flashCard === 122148]);
checks.push(['Anger Spirit frame refused on Merry\'s Clay gear', !useFlashCard(withGear(), 109801, 122128, 3)]);
checks.push(['Anger Spirit still stored as an item frame with gear around', useFlashCard(p = withGear(), 120505, 122128, 3) && p.flashCards?.[120505] === 122128]);
for (const [x, ok] of checks) console.log(ok ? 'ok  ' : 'FAIL', x);
process.exit(checks.every((c) => c[1]) ? 0 : 1);
