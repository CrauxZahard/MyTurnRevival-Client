// Profile and small client requests that had no handler.
//   1602 {nickName, isNewHandChangename}  rename: the first one is free, then Cfg_GlobalConfig renamedCost Crystals, once a day.
//                                         The client decides free / paid / blocked from the "changeName" CoolDown in Player.cools
//                                         (count -1 first free, 0 paid, other = already renamed today), see renameCool().
//   1012 {uuid}   account behind a JP SDK link (SdkAccountLinkTipsDialog): RoleBaseInfo, or no role
//   1603 {}       questionnaire: a success makes the client open the dead Chinese survey URL, so it is always "already claimed"
//   2301 {systemID}  feature-unlock animation finished (2.1 has no Cfg_SystemOpen, never sent); 1921 {} friend, dead code
import { purchase } from './admin.ts';
import { on } from './game.ts';
import { globalStr } from './cfg.ts';
import { loadPlayer, savePlayer, addItem, playerViews, type PlayerRecord } from './players.ts';
import { arenaOf } from './arena.ts';
import { dayKey, nextRefresh } from './peak_state.ts';
import { shownName, cleanName } from './names.ts';

const ITEM_CRYSTAL = 120601;
type Renames = PlayerRecord & { renames?: number; renameDay?: string };
/** Display width as the client counts it (CJK = 2). */
const width = (s: string) => [...s].reduce((w, ch) => w + (/[\u2e80-\u9fff\uac00-\ud7af\uf900-\ufaff\uff00-\uffef]/.test(ch) ? 2 : 1), 0);

/** The "changeName" CoolDown for Player.cools / response1602.cd. */
export function renameCool(p: PlayerRecord) {
  const r = p as Renames;
  const count = !r.renames ? -1 : r.renameDay === dayKey() ? 1 : 0;
  return { hour: 24, what: 'changeName', count, nextTime: nextRefresh() };
}

export function rename(p: PlayerRecord, raw: string): { err: number } | { name: string; cost?: Record<string, unknown> } {
  const r = p as Renames;
  const name = cleanName(raw).replace(/[\u0000-\u001f\u007f]/g, '').trim();
  if (!name) return { err: 160201 };
  if (width(name) > (Number(globalStr('maxCharNiceName')) || 16)) return { err: 160202 };
  const first = !r.renames;
  if (!first && r.renameDay === dayKey()) return { err: 160203 };
  const price = first ? 0 : Number(globalStr('renamedCost')) || 100;
  if (price && (p.items.find((i) => i.itemid === ITEM_CRYSTAL)?.itemnum ?? 0) < price) return { err: 145102 };
  const left = price ? addItem(p, ITEM_CRYSTAL, -price) : 0;
  if (price) purchase(p.userId, 'rename', { [ITEM_CRYSTAL]: price });
  p.nickname = name;
  r.renames = (r.renames ?? 0) + 1;
  r.renameDay = dayKey();
  const cost = price ? { originAward: { bagitem: { itemid: ITEM_CRYSTAL, itemnum: price, flashCard: 0 } },
    realAward: { bagitem: { itemid: ITEM_CRYSTAL, itemnum: left, flashCard: 0 } } } : undefined;
  return { name, cost };
}

export function registerProfile() {
  on(1602, (s, req, hdr) => {
    const p = loadPlayer(s.userId);
    if (!p) return s.send(1602, {}, { uid: hdr.uid, errcode: 1 });
    const res = rename(p, String((req as { nickName?: string }).nickName ?? ''));
    if ('err' in res) return s.send(1602, {}, { uid: hdr.uid, errcode: res.err });
    savePlayer(p);
    s.send(1602, { nickName: res.name ? shownName(p.userId, res.name, p) : res.name, cd: renameCool(p), ...(res.cost ? { cost: res.cost } : {}) }, { uid: hdr.uid });
  });

  on(1012, (s, req, hdr) => {
    const key = String((req as { uuid?: string }).uuid ?? '');
    const p = key ? playerViews().find((x) => x.uuid === key || String(x.userId) === key) : undefined;
    const role = p ? { userId: p.userId, level: p.playerLv, userName: shownName(p.userId, p.nickname, p), avatar: p.avatar, cardsLevel: 0, starts: arenaOf(p).stars ?? 0 } : undefined;
    s.send(1012, role ? { role } : {}, { uid: hdr.uid });
  });

  on(1603, (s, _req, hdr) => s.send(1603, {}, { uid: hdr.uid, errcode: 160302 }));
  on(2301, (s, _req, hdr) => s.send(2301, {}, { uid: hdr.uid }));
  on(1921, (s, _req, hdr) => s.send(1921, {}, { uid: hdr.uid }));
}
