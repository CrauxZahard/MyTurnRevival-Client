// Social system check with two scripted accounts against a running server (follows, profile, Circle, card trade, friendly match).
//   MT_DATA_DIR=<server data dir> MT_TEST_UC=10819 MT_TEST_GAME=10820 npx tsx tools/test_social.ts
// The data dir must be the server's: the test gives both accounts the trade cards directly in their player files.
import net from 'node:net';
import { Lv1Msg, msgType } from '../src/proto.ts';
import { loadPlayer, savePlayer, addItem } from '../src/players.ts';

const host = '127.0.0.1';
const UC = Number(process.env.MT_TEST_UC ?? 10819);
const GAME = Number(process.env.MT_TEST_GAME ?? 10820);
let failures = 0;
const check = (ok: boolean, what: string) => {
  console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
  if (!ok) failures++;
};

async function loginWeb(device: string) {
  const r = await fetch(`http://${host}:${UC}/usercenter/loginWeb`, { method: 'POST', headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ phoneUuid: device, uuid: '', svrId: 1, channel: 'ch_2000', language: 'English' }) });
  return (await r.json()) as { userId: number; loginToken: string };
}

interface Frame { cmd: number; err: number; body: Record<string, unknown> }
class Client {
  sock!: net.Socket;
  frames: Frame[] = [];
  waiters: { cmd: number; pred: (f: Frame) => boolean; res: (f: Frame) => void }[] = [];
  constructor(public userId: number, public name: string) {}
  connect(token: string) {
    return new Promise<Frame>((resolve) => {
      this.sock = net.connect(GAME, host, () => this.send(1002, { pid: 1002, userid: this.userId, logintoken: token, languageStr: 'English', nickName: this.name }));
      let buf = Buffer.alloc(0);
      this.sock.on('data', (c) => {
        buf = Buffer.concat([buf, c]);
        while (buf.length >= 4 && buf.length >= buf.readInt32BE(0)) {
          const len = buf.readInt32BE(0);
          const env = Lv1Msg.toObject(Lv1Msg.decode(buf.subarray(4, len)), { defaults: true }) as { fields: { cmdid: number; errcode: number }; lv2Msg: Uint8Array };
          buf = buf.subarray(len);
          const t = msgType('response', env.fields.cmdid);
          const body = t ? t.toObject(t.decode(env.lv2Msg ?? new Uint8Array()), { longs: Number, defaults: true }) as Record<string, unknown> : {};
          const f = { cmd: env.fields.cmdid, err: env.fields.errcode, body };
          this.frames.push(f);
          this.waiters = this.waiters.filter((w) => (w.cmd === f.cmd && w.pred(f) ? (w.res(f), false) : true));
        }
      });
      this.wait(1002).then(resolve);
    });
  }
  send(cmd: number, body: Record<string, unknown>) {
    const t = msgType('request', cmd)!;
    const env = Lv1Msg.encode(Lv1Msg.fromObject({ fields: { uid: '1', cmdid: cmd }, lv2Msg: t.encode(t.fromObject(body)).finish() })).finish();
    const f = Buffer.alloc(4 + env.length);
    f.writeInt32BE(f.length, 0);
    Buffer.from(env).copy(f, 4);
    this.sock.write(f);
  }
  /** Next frame of `cmd` (matching `pred`) that arrives from now on. */
  wait(cmd: number, pred: (f: Frame) => boolean = () => true, ms = 4000): Promise<Frame> {
    return new Promise((res, rej) => {
      const timer = setTimeout(() => rej(new Error(`${this.name}: timeout waiting for ${cmd}`)), ms);
      this.waiters.push({ cmd, pred, res: (f) => { clearTimeout(timer); res(f); } });
    });
  }
  async req(cmd: number, body: Record<string, unknown>, pred?: (f: Frame) => boolean) {
    const w = this.wait(cmd, pred);
    this.send(cmd, body);
    return w;
  }
}
const any = (a: unknown) => {
  const x = a as { type_url: string; value: Uint8Array };
  const name = x.type_url.split('/').pop()!.replace('Protocol.', '');
  const t = msgType('request', 0) ?? null;
  void t;
  return { name, ...(msgTypeByName(name).toObject(msgTypeByName(name).decode(x.value), { longs: Number, defaults: true }) as Record<string, unknown>) };
};
import { root } from '../src/proto.ts';
const msgTypeByName = (n: string) => root.lookupType(`Protocol.${n}`);

const tag = Date.now();
const la = await loginWeb(`social-A-${tag}`);
const lb = await loginWeb(`social-B-${tag}`);
const A = new Client(la.userId, `Alice${tag % 1000}`);
const B = new Client(lb.userId, `Bob${tag % 1000}`);
await A.connect(la.loginToken);
await B.connect(lb.loginToken);
console.log(`A = ${A.userId}, B = ${B.userId}`);

// ---- search + follow
const found = await A.req(1901, { friendID: B.userId });
check((found.body.friends as { friend: { friendID: number } }[])[0]?.friend.friendID === B.userId, '1901 finds B by id');
const none = await A.req(1901, { friendID: 99999999 });
check(!(none.body.friends as unknown[]).length, '1901 unknown id -> empty list');
const bGetsFan = B.wait(1910, (f) => (f.body.friends as { ty: number }[])[0]?.ty === 2);
const aFollowing = A.wait(1910, (f) => (f.body.friends as { ty: number }[])[0]?.ty === 1);
const r1902 = await A.req(1902, { friendIDs: [B.userId], status: 2 });
check(r1902.err === 0 && r1902.body.status === 0, '1902 follow answered status 0');
const fan = await bGetsFan;
check((fan.body.friends as { opt: number; friend: { friendID: number; followStat: number } }[])[0].friend.friendID === A.userId, 'B gets 1910 ty 2 (new follower A)');
const fol = await aFollowing;
check((fol.body.friends as { friend: { followStat: number } }[])[0].friend.followStat === 1, 'A gets 1910 ty 1 with followStat 1 (I follow)');
let prof = await A.req(1608, { userId: B.userId });
check(prof.body.friendState === 3 && prof.body.attention === true && prof.body.fans === 1, `1608 A->B friendState 3, fans 1 (got ${prof.body.friendState}/${prof.body.fans})`);
await B.req(1902, { friendIDs: [A.userId], status: 2 });
prof = await A.req(1608, { userId: B.userId });
check(prof.body.friendState === 2, '1608 mutual follow -> friendState 2');
const visitors = await B.req(1972, { page: 0, type: 4 });
check((visitors.body.socialBeings as { friendID: number }[]).some((f) => f.friendID === A.userId), '1972 B visitors include A');
const bprof = await B.req(1608, { userId: B.userId });
check(Number(bprof.body.vistors) >= 1, `B's own profile shows visitors ${bprof.body.vistors}`);
const following = await A.req(1972, { page: 0, type: 1 });
check((following.body.socialBeings as { friendID: number; followStat: number }[])[0]?.followStat === 2 && following.body.count === 1, '1972 A following: B mutual');

// ---- Circle
const own = A.wait(1934);
const r1931 = await A.req(1931, { publisherId: A.userId, tweet: 'Hello Circle!', tweetType: 0 });
check(r1931.err === 0, '1931 text post');
const posted = any((await own).body.tweet);
check(posted.name === 'Tweet' && posted.content === 'Hello Circle!', '1934 push carries my Tweet');
const tweetId = String(posted.tweetId);
const bFeed = await B.req(1933, { page: 0, cricleType: 0 });
check((bFeed.body.tweets as unknown[]).map(any).some((t) => t.tweetId === tweetId), '1933 B following feed has A\'s post');
const upd = B.wait(1935, (f) => any(f.body.tweet).tweetId === tweetId);
const c1932 = await B.req(1932, { tweetId, publisherId: A.userId, content: 'Nice!', cricleType: 0 });
check(c1932.err === 0 && c1932.body.tweetId === tweetId, '1932 comment');
const u = any((await upd).body.tweet) as { replys: { reviewerContent: string; nickName: string }[] };
check(u.replys[0]?.reviewerContent === 'Nice!' && u.replys[0].nickName === B.name, '1935 push shows the comment with B\'s name');
const upd2 = B.wait(1935, (f) => (any(f.body.tweet).likes as number[]).includes(B.userId));
await B.req(1939, { userId: A.userId, tweetId, cricleType: 3 });
await upd2;
check(true, '1939 like -> 1935 with B in likes');
const off = await A.req(1933, { page: 0, cricleType: 1 });
check(Number(off.body.count) > 10 && any((off.body.tweets as unknown[])[0]).name === 'OfficeTweet', `1933 Official tab: ${off.body.count} OfficeTweets`);
const mine = await A.req(1933, { page: 0, cricleType: 4 });
check(mine.body.count === 1, '1933 Mine has my post');
const career = loadPlayer(A.userId) as unknown as { career: { counters: Record<string, number> } };
check(career.career?.counters?.['41'] === 1, 'career counter 41 (Circle posts) = 1');

// ---- card trade across rarities (rules: Gold:Silver:Bronze = 1:3:6): A offers 1x gold card X for 3x silver card Y; B accepts;
// A collects. B must already own an X to receive it (the client only enables "Trade" then).
const { table } = await import('../src/cfg.ts');
const ofRare = (r: number) => Object.values(table('Cfg_Item_Json')).filter((i) => Number(i.itemType) === 3 && Number(table('Cfg_Hero_Json')[Number(i.para1)]?.rare) === r
  && Number(table('Cfg_Hero_Json')[Number(i.para1)]?.active) === 1 && Number(i.beginDate || 0) < Date.now() / 1000).map((i) => Number(i.itemId));
const X = ofRare(3)[0], Y = ofRare(2)[0];
A.sock.destroy(); B.sock.destroy();
await new Promise((r) => setTimeout(r, 300));
const pa = loadPlayer(A.userId)!; addItem(pa, X, 1); savePlayer(pa);
const pb = loadPlayer(B.userId)!; addItem(pb, Y, 3); addItem(pb, X, 1); savePlayer(pb);
const la2 = await loginWeb(`social-A-${tag}`);
const lb2 = await loginWeb(`social-B-${tag}`);
await A.connect(la2.loginToken);
await B.connect(lb2.loginToken);
const xBefore = loadPlayer(A.userId)!.items.find((i) => i.itemid === X)!.itemnum;
const offerPush = A.wait(1934, (f) => any(f.body.tweet).name === 'SwapInfo');
const r1940 = await A.req(1940, { swapOutItemId: X, swapInItemId: Y });
check(r1940.err === 0, `1940 offer ${X} for ${Y} (err ${r1940.err})`);
const swapId = String(any((await offerPush).body.tweet).tweetId);
check(loadPlayer(A.userId)!.items.find((i) => i.itemid === X)!.itemnum === xBefore - 1, 'the offered gold copy is held');
const again = await A.req(1940, { swapOutItemId: X, swapInItemId: Y });
check(again.err !== 0, 'second open offer refused');
const world = await B.req(1933, { page: 0, cricleType: 3 });
check((world.body.tweets as unknown[]).map(any).some((t) => t.tweetId === swapId), 'B sees the offer in World');
const r1941 = await B.req(1941, { tweetId: swapId });
check(r1941.err === 0 && (r1941.body.items2 as { originAward: { bagitem: { itemid: number } } }[])[0]?.originAward.bagitem.itemid === X, '1941 B accepts, receives X');
const r1942 = await A.req(1942, {});
check(String(r1942.body.tweetId) === swapId && (r1942.body.items as { realAward: { bagitem: { itemid: number } } }[])[0]?.realAward.bagitem.itemid === Y, '1942 A collects Y');
check((loadPlayer(A.userId)!.items.find((i) => i.itemid === Y)?.itemnum ?? 0) >= 3, 'A owns the 3 silver Y copies');
check((loadPlayer(B.userId)!.items.find((i) => i.itemid === Y)?.itemnum ?? 0) === 0, 'B gave its 3 silver Y copies');

// ---- friendly match: A invites B (type 3 fair), B accepts, decks, battle, A surrenders -> 1920 to both
const invited = B.wait(1913, (f) => f.body.status === 1);
await A.req(1911, { friendID: B.userId, status: 1, batteType: 3 });
const inv = await invited;
check((inv.body.friend as { friendID: number }).friendID === A.userId && inv.body.battleType === 3, 'B gets 1913 invite from A');
const a7 = A.wait(1913, (f) => f.body.status === 7);
const b7 = B.wait(1913, (f) => f.body.status === 7);
await B.req(1912, { friendID: A.userId, status: 1, batteType: 3 });
await Promise.all([a7, b7]);
check(true, 'both get 1913 status 7 (choose deck)');
const a9 = A.wait(1913, (f) => f.body.status === 9);
const a1111 = A.wait(1111, () => true, 6000);
const b1111 = B.wait(1111, () => true, 6000);
await A.req(1914, { ty: 1, lupIdx: 0, friendId: B.userId, iType: 3 });
await B.req(1914, { ty: 1, lupIdx: 0, friendId: A.userId, iType: 3 });
await a9;
const [s1, s2] = await Promise.all([a1111, b1111]);
check(s1.body.battleType === 3 && s2.body.battleId === s1.body.battleId, `battle ${s1.body.battleId} type 3 started for both`);
const lv = (s1.body.teams as { cells: { lv: number }[] }[])[0]?.cells?.[0]?.lv;
check(lv === 10, `fair match levels heroes to 10 (got ${lv})`);
const r1 = A.wait(1920, () => true, 8000);
const r2 = B.wait(1920, () => true, 8000);
A.send(1605, { ty: 1 });
B.send(1605, { ty: 1 });
await new Promise((r) => setTimeout(r, 2500));
// both keep their opening hands (DiscardEvent with nothing), so the hands are dealt
const discard = (root.lookupType('Protocol.DiscardEvent'));
for (const X of [A, B]) X.send(1112, { clntevents: [{ type_url: 'type.googleapis.com/Protocol.DiscardEvent', value: discard.encode(discard.fromObject({ cardids: [] })).finish() }] });
await new Promise((r) => setTimeout(r, 1500));
// a spectator (C watches A): the client draws the watched player's hand face up, so it gets A's real cards and B's masked (1000)
const lc = await loginWeb(`social-C-${tag}`);
const C = new Client(lc.userId, `Cid${tag % 1000}`);
await C.connect(lc.loginToken);
const c1111 = C.wait(1111, () => true, 6000);
await C.req(1130, { requserid: C.userId, lookuserid: A.userId, ty: 1, name: C.name });
const w = await c1111;
type WTeam = { teamid: string; nowskills: { cardid: number }[] };
const wt = w.body.teams as WTeam[];
const ta = wt.find((t) => t.teamid === String(A.userId)), tb = wt.find((t) => t.teamid === String(B.userId));
check(w.body.reconnect === 3 && !!ta?.nowskills.length && ta.nowskills.every((c) => c.cardid !== 1000),
  `spectator gets the watched player's hand (${ta?.nowskills.map((c) => c.cardid).join(',')})`);
check(!!tb?.nowskills.length && tb.nowskills.every((c) => c.cardid === 1000), 'spectator gets the other hand masked');
A.send(1113, { op: 1 });
const [ra, rb] = await Promise.all([r1, r2]);
check(ra.body.battleResult === 2 && rb.body.battleResult === 1 && ra.body.endType === 2, '1920 result: A lost (surrender), B won');
const opp = await A.req(1972, { page: 0, type: 3 });
check((opp.body.socialBeings as { friendID: number }[]).some((f) => f.friendID === B.userId), '1972 A opponents include B');

// ---- unfollow
const gone = B.wait(1910, (f) => (f.body.friends as { ty: number; opt: number }[])[0]?.opt === 2);
await A.req(1903, { friendID: B.userId });
await gone;
prof = await A.req(1608, { userId: B.userId });
check(prof.body.friendState === 1, '1903 unfollow -> friendState 1 (they still follow me)');

console.log(failures ? `${failures} check(s) failed` : 'all social checks passed');
A.sock.destroy();
B.sock.destroy();
C.sock.destroy();
process.exit(failures ? 1 : 0);
