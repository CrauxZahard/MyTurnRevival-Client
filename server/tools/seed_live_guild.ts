// Dev: fill a local guild with players copied from live, to see the guild screens with real names, portraits and ranks.
// Usage (from server/, with the local server stopped: it keeps players and guilds in memory and would overwrite them):
//   npx tsx tools/seed_live_guild.ts <profiles.json> [--circle <circle.json>] [--me <local userId>] [--skip a,b] [--apply a,b]
// profiles.json: [{userId, nickname, playerLv, avatar, signature, lastLoginDate, loginDays, arena, lastSeen}] (public profile
// fields only, see docs/LOG.md 2026-11-29 for how it was pulled). Live ids map to 1100000 + (id - 1000000), so they never meet
// local accounts. Every copied player joins the guild of --me (default 1000015) except the --apply names, who apply; the first
// two become officers. Weekly / monthly points are spread so the monthly chest fills (and --me can claim it). --circle: their
// live text posts become guild board posts (with likes among them). Running it again updates the same players.
import fs from 'node:fs';
import { getOrCreatePlayer, savePlayer, loadPlayer, type PlayerRecord } from '../src/players.ts';
import * as G from '../src/guild.ts';
import { jsonStore, nowSec } from '../src/social_store.ts';

const args = process.argv.slice(2);
const opt = (name: string, def = '') => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : def; };
const file = args[0];
if (!file || file.startsWith('--')) throw new Error('usage: seed_live_guild.ts <profiles.json> [--circle f] [--me id] [--skip a,b] [--apply a,b]');
const list = (s: string) => s.split(',').map((x) => x.trim().toLowerCase()).filter(Boolean);
const skip = new Set(list(opt('--skip', 'cloudbot,smoke304')));
const apply = new Set(list(opt('--apply', 'forddarkwing')));
const meId = Number(opt('--me', '1000015'));
const localId = (live: number) => 1100000 + (live - 1000000);

interface Profile {
  userId: number; nickname: string; playerLv: number; avatar: string; signature?: string; lastLoginDate?: string;
  loginDays?: number; arena?: unknown; lastSeen?: number;
}
const profiles = (JSON.parse(fs.readFileSync(file, 'utf-8')) as Profile[]).filter((p) => !skip.has(p.nickname.toLowerCase()));

const me = loadPlayer(meId);
if (!me) throw new Error(`no local player ${meId}`);
const g = G.guildOf(me);
if (!g) throw new Error(`player ${meId} is in no guild`);
console.log(`guild ${g.id} "${g.name}"`);

// players
const seeded: PlayerRecord[] = [];
for (const pr of profiles) {
  const uid = localId(pr.userId);
  const p = getOrCreatePlayer(uid, { uuid: 'seed', deviceUuid: 'seed', nickname: pr.nickname });
  p.nickname = pr.nickname;
  p.playerLv = pr.playerLv || 1;
  p.avatar = pr.avatar || p.avatar;
  p.signature = pr.signature ?? '';
  p.lastLoginDate = pr.lastLoginDate ?? p.lastLoginDate;
  p.loginDays = pr.loginDays ?? p.loginDays;
  const extra = p as PlayerRecord & { arena?: unknown; lastSeen?: number };
  if (pr.arena) extra.arena = pr.arena;
  extra.lastSeen = pr.lastSeen || nowSec() - 3600 * (2 + seeded.length * 5);
  savePlayer(p);
  seeded.push(p);
}

// membership: join (or apply), officers
let officers = 0;
for (const p of seeded) {
  const inGuild = G.guildOf(p);
  if (inGuild && inGuild.id !== g.id) G.leaveGuild(p);
  if (apply.has(p.nickname.toLowerCase())) {
    if (!G.guildOf(p)) {
      const mode = g.joinMode;
      g.joinMode = 1; // by application, for this one call
      const r = G.joinGuild(p, g.id);
      g.joinMode = mode;
      console.log(`  ${p.nickname}: applied ${r.err || 'ok'}`);
    }
    continue;
  }
  if (!G.guildOf(p)) {
    const r = G.joinGuild(p, g.id);
    if (r.err) { console.log(`  ${p.nickname}: join failed (${r.err})`); continue; }
  }
  if (officers < 2 && (g.members[String(p.userId)]?.role ?? 0) < 1) {
    const r = G.memberAction(me, p.userId, 1);
    if (!r.err) officers++;
  } else if ((g.members[String(p.userId)]?.role ?? 0) >= 1) officers++;
  savePlayer(p);
  console.log(`  ${p.nickname}: member (local id ${p.userId}, Lv ${p.playerLv})`);
}

// points: spread over the members (more for higher levels), enough to fill the monthly chest
const members = seeded.filter((p) => g.members[String(p.userId)]);
const month = () => (g.chests.month ?? []).at(-1);
const need = Math.max(0, (month()?.target ?? 0) - (month()?.cheese ?? 0));
const weights = members.map((p, i) => 2 + p.playerLv + (i % 3));
const total = weights.reduce((a, b) => a + b, 0);
members.forEach((p, i) => {
  const already = month()?.by[String(p.userId)] ?? 0;
  const share = Math.ceil(((need + 120) * weights[i]) / total / 10) * 10;
  if (already < share) G.addCheese(g, p.userId, share - already);
});
const m = month();
console.log(`monthly chest ${m?.cheese}/${m?.target}${m?.fullAt ? ' (full)' : ''}`);
G.saveGuilds();
for (const p of seeded) savePlayer(p);

// guild board: their live text posts
const circleFile = opt('--circle');
if (circleFile) {
  interface Tw { id: string; type: number; uid: number; t: number; text: string; likes: number[]; replys: unknown[]; nextReply: number; guild?: number; removed?: boolean }
  const live = (JSON.parse(fs.readFileSync(circleFile, 'utf-8')) as { tweets: Tw[] }).tweets;
  const store = jsonStore<{ nextId: number; tweets: Tw[] }>('circle', () => ({ nextId: 1, tweets: [] }));
  const db = store.get();
  const byLive = new Map(profiles.map((p) => [p.userId, localId(p.userId)]));
  const memberIds = new Set(Object.keys(g.members).map(Number));
  // a post copied before is kept (same author, text and time), so running this again adds nothing twice
  const have = new Set(db.tweets.filter((t) => t.guild === g.id).map((t) => `${t.uid}|${t.t}|${t.text}`));
  let added = 0;
  for (const t of live) {
    const uid = byLive.get(t.uid);
    if (t.removed || t.type !== 0 || !uid || !memberIds.has(uid) || !t.text) continue;
    const key = `${uid}|${t.t}|${t.text}`;
    if (have.has(key)) continue;
    const likes = (t.likes ?? []).map((u) => byLive.get(u)).filter((u): u is number => !!u && memberIds.has(u));
    db.tweets.push({ id: String(db.nextId++), type: 0, uid, t: t.t, text: t.text, likes, replys: [], nextReply: 1, guild: g.id });
    added++;
  }
  db.tweets.sort((a, b) => a.t - b.t);
  store.save();
  console.log(`guild board: ${added} posts added`);
}
