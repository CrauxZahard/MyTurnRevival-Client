// Where the website's visitors come from: website/js/site.js posts
//   POST /usercenter/visit {kind: "visit" | "download", ref, host}
// once per arrival from outside (kind visit) and per click on a download button (kind download). ref = ?ref= / ?utm_source= of the
// link (for posts in apps that send no referrer: https://myturn.eclip5e.com/?ref=discord), host = the referring site.
// Only counts per day and source are kept (<dataDir>/social/referrals.json): no address, no cookie, no page history.
// Shown in the admin page's statistics (admin.ts stats).
import { jsonStore } from './social_store.ts';

export interface SourceCount { visits: number; downloads: number }
type Days = Record<string, Record<string, SourceCount>>;
const store = jsonStore<{ days: Days }>('referrals', () => ({ days: {} }));

const KEEP_DAYS = 400;
/** Different sources kept per day; more (someone posting made-up names) are counted as "other". */
const MAX_SOURCES = 100;
const PER_MINUTE = 20;

/** Several addresses of one site -> one name. Hosts not listed show as they are, without www. / m. */
const SITES: [RegExp, string][] = [
  [/(^|\.)google(\.[a-z]{2,3}){1,2}$|^com\.google\.android\.googlequicksearchbox$/, 'google'],
  [/(^|\.)(youtube\.com|youtu\.be)$|^com\.google\.android\.youtube$/, 'youtube'],
  [/(^|\.)(discord\.com|discordapp\.com|discord\.gg)$|^com\.discord$/, 'discord'],
  [/(^|\.)(reddit\.com|redd\.it)$|^com\.reddit\.frontpage$/, 'reddit'],
  [/(^|\.)(facebook\.com|fb\.com|fb\.me|messenger\.com)$|^com\.facebook\./, 'facebook'],
  [/(^|\.)(t\.co|twitter\.com|x\.com)$|^com\.twitter\.android$/, 'x / twitter'],
  [/(^|\.)instagram\.com$|^com\.instagram\.android$/, 'instagram'],
  [/(^|\.)tiktok\.com$/, 'tiktok'],
  [/(^|\.)(bilibili\.com|b23\.tv)$/, 'bilibili'],
  [/(^|\.)github\.com$/, 'github'],
  [/(^|\.)bing\.com$/, 'bing'],
];

/** The source a visit is counted under. */
export function sourceOf(ref: unknown, host: unknown): string {
  const clean = (s: unknown) => String(s ?? '').trim().toLowerCase();
  const tag = clean(ref).replace(/[^\p{L}\p{N}._ -]/gu, '').slice(0, 40).trim();
  if (tag) return `ref: ${tag}`;
  const h = clean(host).replace(/\.$/, '');
  if (!h) return 'direct / unknown';
  if (h.length > 80 || !/^[a-z0-9-]+(\.[a-z0-9-]+)+$/.test(h)) return 'other';
  return SITES.find(([re]) => re.test(h))?.[1] ?? h.replace(/^(www|m)\./, '');
}

let hits = new Map<string, number>();
let minute = 0;
/** POST /usercenter/visit. `ip` is only used to stop floods (in memory, one minute). */
export function visit(req: Record<string, unknown>, ip: string, now = Date.now()): { code: number } {
  const m = Math.floor(now / 60_000);
  if (m !== minute) { minute = m; hits = new Map(); }
  const k = (hits.get(ip) ?? 0) + 1;
  hits.set(ip, k);
  if (k > PER_MINUTE || (req.kind !== 'visit' && req.kind !== 'download')) return { code: 1 };
  const { days } = store.get();
  const today = new Date(now).toISOString().slice(0, 10);
  if (!days[today]) {
    days[today] = {};
    const oldest = new Date(now - KEEP_DAYS * 86_400_000).toISOString().slice(0, 10);
    for (const d of Object.keys(days)) if (d < oldest) delete days[d];
  }
  const day = days[today];
  let src = sourceOf(req.ref, req.host);
  if (!Object.hasOwn(day, src) && Object.keys(day).length >= MAX_SOURCES) src = 'other';
  const c = Object.hasOwn(day, src) ? day[src] : (day[src] = { visits: 0, downloads: 0 });
  if (req.kind === 'visit') c.visits++; else c.downloads++;
  store.save();
  return { code: 0 };
}

/** Sources of the last `n` days (UTC, today included), most visits first, and the visits per day. */
export function referrals(n: number, now = Date.now()) {
  const from = new Date(now - (n - 1) * 86_400_000).toISOString().slice(0, 10);
  const total = new Map<string, SourceCount>();
  const perDay: Record<string, number> = {};
  for (const [d, day] of Object.entries(store.get().days)) {
    if (d < from) continue;
    for (const [src, c] of Object.entries(day)) {
      const t = total.get(src) ?? { visits: 0, downloads: 0 };
      t.visits += c.visits;
      t.downloads += c.downloads;
      total.set(src, t);
      perDay[d] = (perDay[d] ?? 0) + c.visits;
    }
  }
  return { sources: [...total].map(([source, c]) => ({ source, ...c })).sort((a, b) => b.visits - a.visits || b.downloads - a.downloads), perDay };
}
