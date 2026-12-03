// Social lists (2.1 "Social" screen: Following / Followers / Opponents / Visitors, Find player) and presence.
// In 2.1 the old friend list became a follow system (SocialModel); "friends" for friendly matches = mutual follows.
//   1901 {friendID}           find a player by id -> response1901.friends[0].friend (empty list = "Nobody by that ID")
//   1902 {friendIDs, status 2} follow; reply status 0 (the client re-dispatches it as a list type), then push 1910
//   1903 {friendID}           unfollow; push 1910 opt 2
//   1904 / 1908               legacy request buttons (accept/refuse, ignore): acknowledged
//   1972 {page, type}         one page of a list; count = list size. type = SocialType + 1: 1 Following, 2 Followers, 3 Opponents, 4 Visitors
//   1975 {userId}             "praise opponent" on the battle-result screen: +1 respect (once per pair and day)
//   1956-1959                 CallUp (recruit-a-friend): hidden in 2.1 (CallUpSwitch 0), answered with empty data
// Pushes: 1910 {friends: FriendOpt{ty = list type, opt 1 add / 2 remove / 3 update, friend}}, 1973 {type} (red dot on a tab),
//   1974 {type, userId} (remove), 1971 {userId, status} (presence, Constant.EnumGameModelType).
// Friend.followStat (viewer's side): 0 none, 1 I follow them, 2 mutual, 3 they follow me. response1608.friendState is reversed:
//   1 they follow me, 3 I follow them (UIProfileInfoView.RefreshSocialState). Client facts: docs/SOCIAL.md.
// Stored in <dataDir>/social/social.json.
import { pstatsOf } from './pstats.ts';
import { on, sessions, sessionOf } from './game.ts';
import { loadPlayer, savePlayer, type PlayerRecord } from './players.ts';
import { globalStr } from './cfg.ts';
import { arenaOf, rankOf, STANDARD } from './arena.ts';
import { battleTypeOf, battleEndHooks } from './battle.ts';
import { event } from './admin.ts';
import { jsonStore, nowSec, tooSoon } from './social_store.ts';
import { shownName } from './names.ts';

interface Entry { id: number; t: number }
interface SocialDb {
  /** userId -> users they follow (id -> since). */
  follows: Record<string, Record<string, number>>;
  /** userId -> their followers (id -> since); the mirror of `follows`. */
  fans: Record<string, Record<string, number>>;
  visitors: Record<string, Entry[]>;
  opponents: Record<string, Entry[]>;
  /** Praise received (response1608.respect) and who praised whom today. */
  respect: Record<string, number>;
  praised: Record<string, string>;
  /** Last time a user was seen online (Friend.offlineTime). */
  lastSeen: Record<string, number>;
}
const store = jsonStore<SocialDb>('social', () => ({ follows: {}, fans: {}, visitors: {}, opponents: {}, respect: {}, praised: {}, lastSeen: {} }));
const db = () => store.get();
const save = () => store.save();

export const FOLLOWING = 1;
export const FOLLOWERS = 2;
export const OPPONENTS = 3;
export const VISITORS = 4;
const PAGE = 20;
const cap = (key: string, d: number) => Number(globalStr(key)) || d;

export const follows = (a: number, b: number) => !!db().follows[a]?.[b];
export const mutual = (a: number, b: number) => follows(a, b) && follows(b, a);
export const followingOf = (id: number) => Object.keys(db().follows[id] ?? {}).map(Number);
export const fansOf = (id: number) => Object.keys(db().fans[id] ?? {}).map(Number);
export const visitorCount = (id: number) => db().visitors[id]?.length ?? 0;

// ------------------------------------------------------------------------------------------------ presence
/** Constant.EnumGameModelType for a user: 0 offline, 20 online, or the battle they are in (1 Standard, 25 Ranked, 3 friendly,
 *  33 trial). The social bar enables "Challenge" when online and not in a battle state, "Watch" in one. */
export function presence(userId: number): number {
  if (!sessionOf(userId)) return 0;
  const bt = battleTypeOf(userId);
  if (!bt) return 20;
  if (bt === 5) return 1;
  if (bt === 7) return 25;
  if (bt === 9) return 33;
  if (bt === 15) return 38;
  return 3;
}

/** Protocol.Friend for `target`, as `viewer` sees it. */
export function friendMsg(viewer: number, target: PlayerRecord | number): Record<string, unknown> {
  const p = typeof target === 'number' ? loadPlayer(target) : target;
  if (!p) return { friendID: Number(target) || 0 };
  const iFollow = follows(viewer, p.userId);
  const theyFollow = follows(p.userId, viewer);
  const status = presence(p.userId);
  return {
    friendID: p.userId, name: shownName(p.userId, p.nickname, p), sign: p.signature ?? '', lv: p.playerLv, avatarID: p.avatar,
    arenaRank: rankOf(p, STANDARD).rank ?? 0, stars: arenaOf(p).stars ?? 0, score: rankOf(p, STANDARD).score ?? 0,
    status, offlineTime: status ? 0 : db().lastSeen[p.userId] ?? Math.floor((p.createdAt ?? 0) / 1000),
    attention: iFollow, followStat: iFollow && theyFollow ? 2 : iFollow ? 1 : theyFollow ? 3 : 0,
    // activeState > 0 = the Season Pass mug next to the name (PlayerNameModel.SavePlayerNameData: battlePassFlag); every account
    // has the Limited Set
    friendCount: fansOf(p.userId).length, activeState: 1,
  };
}

const push = (userId: number, cmd: number, body: Record<string, unknown>) => sessionOf(userId)?.send(cmd, body);
const opt = (to: number, ty: number, o: number, about: number) => push(to, 1910, { friends: [{ ty, opt: o, friend: friendMsg(to, about) }] });

/** Presence changes (login, logout, battles) go to everyone who has the user in a list: 1971 {userId, status}. */
const lastStatus = new Map<number, number>();
let lastSeenSaved = 0;
const onlineSecs = new Map<number, number>();
function presenceTick() {
  const ids = new Set<number>([...lastStatus.keys(), ...[...sessions].map((s) => s.userId).filter(Boolean)]);
  // "Last online": online players are stamped every tick (saved at most once a minute), so a server restart (deploy) no longer
  // loses it; before, it was only written on an online -> offline change and fell back to the account's creation date.
  let stamped = false;
  for (const id of ids) {
    if (presence(id)) {
      db().lastSeen[id] = nowSec();
      stamped = true;
      // Profile > Career "Play time" (minutes): 5 s per tick, a minute is written to the save when it is full
      const secs = (onlineSecs.get(id) ?? 0) + 5;
      if (secs >= 60) {
        const p = loadPlayer(id);
        if (p) { pstatsOf(p).minutes++; savePlayer(p); }
        onlineSecs.set(id, secs - 60);
      } else onlineSecs.set(id, secs);
    }
  }
  if (stamped && Date.now() - lastSeenSaved > 60_000) {
    lastSeenSaved = Date.now();
    save();
  }
  for (const id of ids) {
    const st = presence(id);
    const before = lastStatus.get(id) ?? 0;
    if (st === before) continue;
    if (st) lastStatus.set(id, st); else lastStatus.delete(id);
    if (!st) { db().lastSeen[id] = nowSec(); save(); }
    for (const other of new Set([...fansOf(id), ...followingOf(id)])) push(other, 1971, { userId: id, status: st });
  }
}

// ------------------------------------------------------------------------------------------------ lists
function addEntry(list: Record<string, Entry[]>, owner: number, id: number, max: number) {
  const l = (list[owner] ??= []).filter((e) => e.id !== id);
  l.unshift({ id, t: nowSec() });
  list[owner] = l.slice(0, max);
}

/** A profile view (1608) of someone else: the viewer goes to the top of their Visitors list. */
export function recordVisit(viewer: number, owner: number) {
  if (!viewer || viewer === owner || !loadPlayer(owner)) return;
  const known = db().visitors[owner]?.[0]?.id === viewer;
  addEntry(db().visitors, owner, viewer, cap('visitorMaxNumber', 2000));
  save();
  if (!known) {
    opt(owner, VISITORS, 1, viewer);
    push(owner, 1973, { type: VISITORS, social: friendMsg(owner, viewer) });
  }
}

/** response1608 social fields for `viewer` looking at `owner`. */
export function profileSocial(viewer: number, owner: number) {
  const iFollow = follows(viewer, owner);
  const theyFollow = follows(owner, viewer);
  return {
    vistors: visitorCount(owner), fans: fansOf(owner).length, attention: iFollow, respect: db().respect[owner] ?? 0,
    friendState: iFollow && theyFollow ? 2 : iFollow ? 3 : theyFollow ? 1 : 0,
  };
}

function listOf(userId: number, type: number): number[] {
  const byTime = (m: Record<string, number> = {}) => Object.entries(m).sort((a, b) => b[1] - a[1]).map(([id]) => Number(id));
  if (type === FOLLOWING) return byTime(db().follows[userId]);
  if (type === FOLLOWERS) return byTime(db().fans[userId]);
  if (type === OPPONENTS) return (db().opponents[userId] ?? []).map((e) => e.id);
  if (type === VISITORS) return (db().visitors[userId] ?? []).map((e) => e.id);
  return [];
}

export function follow(me: number, target: number): 'ok' | 'self' | 'unknown' | 'full' | 'already' {
  if (me === target) return 'self';
  if (!loadPlayer(target)) return 'unknown';
  if (follows(me, target)) return 'already';
  if (followingOf(me).length >= cap('followMaxNumber', 2000) || fansOf(target).length >= cap('fansMaxNumber', 2000)) return 'full';
  const t = nowSec();
  (db().follows[me] ??= {})[target] = t;
  (db().fans[target] ??= {})[me] = t;
  save();
  event('follow', me, { target });
  opt(me, FOLLOWING, 1, target);
  opt(target, FOLLOWERS, 1, me);
  push(target, 1973, { type: FOLLOWERS, social: friendMsg(target, me) });
  // the relationship shown in the other lists changed too (e.g. "Followers" entry becomes mutual)
  if (follows(target, me)) opt(me, FOLLOWERS, 3, target);
  return 'ok';
}

export function unfollow(me: number, target: number): boolean {
  if (!follows(me, target)) return false;
  delete db().follows[me][target];
  delete db().fans[target]?.[me];
  save();
  opt(me, FOLLOWING, 2, target);
  opt(target, FOLLOWERS, 2, me);
  if (follows(target, me)) opt(me, FOLLOWERS, 3, target);
  return true;
}

/** After a PvP battle between two humans each goes to the other's Opponents list. */
function onBattleEnd(info: { teams: { userId: number }[] }) {
  const ids = info.teams.map((t) => t.userId).filter(Boolean);
  if (ids.length !== 2) return;
  for (const [a, b] of [[ids[0], ids[1]], [ids[1], ids[0]]]) {
    addEntry(db().opponents, a, b, Number(globalStr('friendNumberOfRecentBattles')) * 10 || 100);
    opt(a, OPPONENTS, 1, b);
  }
  save();
}

/** Admin: a player's lists. */
export function socialSummary(userId: number) {
  return { following: followingOf(userId), followers: fansOf(userId), visitors: visitorCount(userId), respect: db().respect[userId] ?? 0 };
}

export function registerSocial() {
  battleEndHooks.push(onBattleEnd);
  setInterval(presenceTick, 5000).unref();

  on(1901, (s, req, hdr) => {
    const id = Number((req as { friendID?: number }).friendID) || 0;
    const p = id ? loadPlayer(id) : null;
    s.send(1901, { friends: p ? [{ ty: 0, opt: 0, friend: friendMsg(s.userId, p) }] : [] }, { uid: hdr.uid });
  });
  on(1902, (s, req, hdr) => {
    const ids = ((req as { friendIDs?: number[] }).friendIDs ?? []).map(Number).slice(0, 10);
    if (tooSoon(s.userId, 'follow', 500)) return s.send(1902, { status: 0, noticeParams: '' }, { uid: hdr.uid, errcode: 1 });
    const res = ids.map((id) => follow(s.userId, id));
    const ok = res.some((r) => r === 'ok' || r === 'already');
    s.send(1902, { status: 0, noticeParams: '' }, { uid: hdr.uid, ...(ok ? {} : { errcode: 1 }) });
  });
  on(1903, (s, req, hdr) => {
    unfollow(s.userId, Number((req as { friendID?: number }).friendID) || 0);
    s.send(1903, {}, { uid: hdr.uid });
  });
  // legacy friend-request buttons: there are no requests any more (following needs no approval)
  on(1904, (s, _req, hdr) => s.send(1904, {}, { uid: hdr.uid }));
  // "Ignore": drop the user from my Opponents and Visitors lists
  on(1908, (s, req, hdr) => {
    const id = Number((req as { friendID?: number }).friendID) || 0;
    for (const [list, ty] of [[db().opponents, OPPONENTS], [db().visitors, VISITORS]] as const) {
      const l = list[s.userId];
      if (l?.some((e) => e.id === id)) {
        list[s.userId] = l.filter((e) => e.id !== id);
        s.send(1974, { type: ty, userId: id });
      }
    }
    save();
    s.send(1908, {}, { uid: hdr.uid });
  });
  on(1972, (s, req, hdr) => {
    const r = req as { page?: number; type?: number };
    const page = Math.max(0, Number(r.page) || 0);
    const type = Number(r.type) || FOLLOWING;
    const ids = listOf(s.userId, type);
    s.send(1972, { page, count: ids.length, type,
      socialBeings: ids.slice(page * PAGE, page * PAGE + PAGE).map((id) => friendMsg(s.userId, id)) }, { uid: hdr.uid });
  });
  on(1975, (s, req, hdr) => {
    const id = Number((req as { userId?: number }).userId) || 0;
    const p = loadPlayer(id);
    if (!p || id === s.userId) return s.send(1975, {}, { uid: hdr.uid, errcode: 1 });
    const key = `${s.userId}>${id}`;
    const today = new Date().toISOString().slice(0, 10);
    if (db().praised[key] !== today) {
      db().praised[key] = today;
      db().respect[id] = (db().respect[id] ?? 0) + 1;
      save();
    }
    s.send(1975, { social: friendMsg(s.userId, p) }, { uid: hdr.uid });
  });
  // "Peak" button on a social entry: there is no response1915 message; an empty answer releases the caller.
  on(1915, (s, _req, hdr) => s.send(1915, {}, { uid: hdr.uid }));
  // CallUp (recruit a friend) is switched off in the 2.1 config (CallUpSwitch 0) and has no entry point: empty data.
  on(1956, (s, _req, hdr) => s.send(1956, { downs: [], callUpAwards: [1, 2, 3].map((awardId) => ({ awardId, awardState: 0 })) }, { uid: hdr.uid }));
  on(1957, (s, _req, hdr) => {
    s.send(1960, { msgKey: 2, msgParams: '' }); // "Player not found"
    s.send(1957, { isUp: true }, { uid: hdr.uid, errcode: 1 });
  });
  on(1958, (s, req, hdr) => s.send(1958, { awardId: Number((req as { awardId?: number }).awardId) || 0, items: [] }, { uid: hdr.uid, errcode: 1 }));
  on(1959, (s, req, hdr) => s.send(1959, { userId: Number((req as { userId?: number }).userId) || 0, bindState: 3, isUp: false }, { uid: hdr.uid }));
}
