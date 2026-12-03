// Card comments (hero / card detail page, "Comments" tab). The page asks for the list (4005) as soon as it opens and shows a
// loading icon until the answer arrives, so without this module the page could not be left again.
//   4000 {cardId, comment} publish (one comment per player and card)   4001 {cardId, comment} edit my comment
//   4002 {cardId} delete my comment   4003 {cardId} my comment   4004 {cardId, commentId, operation} like (true) / unlike
//   4005 {cardId, cardType, pageIndex} one page of comments, most liked first; count = total
// Stored in <dataDir>/comments.json. Moderators/admins can remove any comment from the admin page (removeComment).
import fs from 'node:fs';
import path from 'node:path';
import { on } from './game.ts';
import { config } from './config.ts';
import { loadPlayer, savePlayer } from './players.ts';
import { taskProgress } from './tasks.ts';
import { cardsOf } from './cards.ts';
import { event } from './admin.ts';
import { shownName } from './names.ts';

interface CommentRec { commentId: number; userId: number; comment: string; publishTime: number; editTime: number; likes: number[] }
interface Store { nextId: number; cards: Record<string, CommentRec[]> }

const FILE = path.join(config.dataDir, 'comments.json');
const PAGE = 20;
const MAX_LEN = 200;
const MIN_GAP_MS = 10_000; // per player, between publishing/editing
let store: Store | null = null;
const lastWrite = new Map<number, number>();

function db(): Store {
  if (!store) {
    try { store = JSON.parse(fs.readFileSync(FILE, 'utf-8')) as Store; } catch { store = { nextId: 1, cards: {} }; }
  }
  return store;
}
function save() {
  const tmp = `${FILE}.tmp`;
  fs.writeFileSync(tmp, JSON.stringify(db()));
  fs.renameSync(tmp, FILE);
}
/** Profile > Career: likes on the player's card comments, and card-comment likes the player gave. */
export function commentStatsOf(uid: number) {
  let received = 0, given = 0;
  for (const list of Object.values(db().cards)) for (const c of list) {
    if (c.userId === uid) received += c.likes.filter((x) => x !== uid).length;
    if (c.likes.includes(uid)) given++;
  }
  return { received, given };
}
const listOf = (cardId: number) => (db().cards[String(cardId)] ??= []);
const now = () => Math.floor(Date.now() / 1000);
/** Trim, drop control characters, cap the length. Empty = rejected. */
const clean = (s: unknown) => String(s ?? '').replace(/[\u0000-\u001f\u007f]/g, ' ').trim().slice(0, MAX_LEN);

function msg(c: CommentRec, cardId: number, viewer: number) {
  const p = loadPlayer(c.userId);
  return {
    commentId: c.commentId, name: p ? shownName(p.userId, p.nickname, p) : '', avatar: p?.avatar ?? '', star: p ? cardsOf(p)[String(cardId)]?.star ?? 0 : 0,
    comment: c.comment, publishTime: c.publishTime, editTime: c.editTime, likes: c.likes.length, isLike: c.likes.includes(viewer),
  };
}

export function listComments(cardId?: number) {
  return Object.entries(db().cards).filter(([id]) => cardId === undefined || Number(id) === cardId)
    .flatMap(([id, list]) => list.map((c) => ({ cardId: Number(id), ...c, likes: c.likes.length })));
}

export function removeComment(commentId: number): boolean {
  for (const list of Object.values(db().cards)) {
    const i = list.findIndex((c) => c.commentId === commentId);
    if (i >= 0) { list.splice(i, 1); save(); return true; }
  }
  return false;
}

export function registerComments() {
  on(4005, (s, req, hdr) => {
    const r = req as { cardId?: number; cardType?: number; pageIndex?: number };
    const cardId = Number(r.cardId) || 0;
    const page = Math.max(0, Number(r.pageIndex) || 0);
    const list = [...listOf(cardId)].sort((a, b) => b.likes.length - a.likes.length || b.publishTime - a.publishTime);
    s.send(4005, { cardId, cardType: Number(r.cardType) || 0, pageIndex: page, count: list.length,
      cardComments: list.slice(page * PAGE, page * PAGE + PAGE).map((c) => msg(c, cardId, s.userId)) }, { uid: hdr.uid });
  });
  on(4003, (s, req, hdr) => {
    const cardId = Number((req as { cardId?: number }).cardId) || 0;
    const mine = listOf(cardId).find((c) => c.userId === s.userId);
    s.send(4003, { cardId, ...(mine ? { cardComment: msg(mine, cardId, s.userId) } : {}) }, { uid: hdr.uid });
  });
  const write = (pid: 4000 | 4001) => on(pid, (s, req, hdr) => {
    const r = req as { cardId?: number; comment?: string };
    const cardId = Number(r.cardId) || 0;
    const text = clean(r.comment);
    const t = Date.now();
    const fail = () => s.send(pid, { cardId }, { uid: hdr.uid, errcode: 1 });
    if (!cardId || !text || t - (lastWrite.get(s.userId) ?? 0) < MIN_GAP_MS) return fail();
    const list = listOf(cardId);
    let mine = list.find((c) => c.userId === s.userId);
    if (mine) { mine.comment = text; mine.editTime = now(); } else {
      mine = { commentId: db().nextId++, userId: s.userId, comment: text, publishTime: now(), editTime: 0, likes: [] };
      list.push(mine);
      const p = loadPlayer(s.userId);
      if (p) { taskProgress(p, 20, 1); savePlayer(p); } // post N card comments
    }
    lastWrite.set(s.userId, t);
    save();
    event('comment', s.userId, { cardId, commentId: mine.commentId, text });
    s.send(pid, { cardId, cardComment: msg(mine, cardId, s.userId) }, { uid: hdr.uid });
  });
  write(4000);
  write(4001);
  on(4002, (s, req, hdr) => {
    const cardId = Number((req as { cardId?: number }).cardId) || 0;
    const list = listOf(cardId);
    const i = list.findIndex((c) => c.userId === s.userId);
    if (i >= 0) { list.splice(i, 1); save(); }
    s.send(4002, { cardId }, { uid: hdr.uid });
  });
  on(4004, (s, req, hdr) => {
    const r = req as { cardId?: number; commentId?: number; operation?: boolean };
    const cardId = Number(r.cardId) || 0;
    const c = listOf(cardId).find((x) => x.commentId === Number(r.commentId));
    if (c) {
      const fresh = !!r.operation && !c.likes.includes(s.userId);
      c.likes = c.likes.filter((u) => u !== s.userId);
      if (r.operation) c.likes.push(s.userId);
      save();
      const me = fresh && c.userId !== s.userId ? loadPlayer(s.userId) : null;
      if (me) { taskProgress(me, 24, 1); savePlayer(me); } // "give N likes"
    }
    s.send(4004, { cardId, commentId: Number(r.commentId) || 0, operation: !!r.operation }, { uid: hdr.uid, ...(c ? {} : { errcode: 1 }) });
  });
}
