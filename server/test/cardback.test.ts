// The card back "Winter Wreath" (tools/content_xmas_cardback.py): its rows and pictures, the shop offers it, and it can be bought once.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';

process.env.MT_DATA_DIR = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-cardback-'));
const { getOrCreatePlayer, addItem } = await import('../src/players.ts');
const { table } = await import('../src/cfg.ts');
const { shopOf, generalShopsMsg, buyGeneral } = await import('../src/shop.ts');

const ITEM = 121017;
const GOLD = 120600;

test('its rows, texts and pictures fit together', () => {
  const item = table('Cfg_Item_Json')[ITEM];
  const back = table('Cfg_CardBack_Json')[Number(item.para1)];
  assert.equal(item.itemType, 14);
  assert.equal(back.activeItem, ITEM);
  for (const key of [item.itemName_language, item.itemDesc_language, back.tips_language]) assert.ok(table('Cfg_Language_Json')[String(key)]?.en, String(key));
  for (const p of [back.cardBack, back.cardLibrary, item.icon]) {
    const file = String(p).replace('Assets/HotRes/SglPic/', '../../content/native/pictures/');
    assert.ok(fs.existsSync(new URL(file, import.meta.url)), String(p));
  }
});

test('the shop offers it for Gold, once', () => {
  const p = getOrCreatePlayer(78, { uuid: 'u', deviceUuid: 'd', nickname: 'Fir' });
  addItem(p, GOLD, 100000);
  const roll = () => {
    delete shopOf(p).general['2'];
    generalShopsMsg(p);
    return shopOf(p).general['2'].slots.find((s) => s.itemId === ITEM);
  };
  let slot = roll();
  for (let i = 0; i < 1000 && !slot; i++) slot = roll();
  assert.ok(slot, 'never offered');
  assert.deepEqual([slot.priceItem, slot.price], [GOLD, 10000]);
  const gold = () => p.items.find((i) => i.itemid === GOLD)!.itemnum;
  const before = gold();
  assert.equal(buyGeneral(p, slot.shopId)?.itemId, ITEM);
  assert.equal(before - gold(), 10000);
  assert.equal(p.items.find((i) => i.itemid === ITEM)?.itemnum, 1);
  assert.equal(buyGeneral(p, slot.shopId), null);
});
