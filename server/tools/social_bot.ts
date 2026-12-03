// Scripted second player for checking the social screens in the emulator (npx tsx tools/social_bot.ts <targetUserId>).
// Logs in as "Rival Bot", follows the target, posts in the Circle, comments on the target's posts, offers a card trade the
// target can accept (the target is given the wanted copies), accepts friendly-match invites and plays them by surrendering
// after BOT_SURRENDER_SECS. Touch <BOT_CTL>/invite to make the bot invite the target to a fair friendly match.
// Env: MT_DATA_DIR (the server's data dir), MT_TEST_UC / MT_TEST_GAME (ports), BOT_CTL (control folder).
import fs from 'node:fs';
import path from 'node:path';
import net from 'node:net';
import { Lv1Msg, msgType, root } from '../src/proto.ts';
import { loadPlayer, savePlayer, addItem } from '../src/players.ts';
import { table } from '../src/cfg.ts';

const target = Number(process.argv[2]);
const host = '127.0.0.1';
const UC = Number(process.env.MT_TEST_UC ?? 10819);
const GAME = Number(process.env.MT_TEST_GAME ?? 10820);
const CTL = process.env.BOT_CTL ?? '.';
const SURRENDER = Number(process.env.BOT_SURRENDER_SECS ?? 25);
const say = (s: string) => console.log(`${new Date().toISOString().slice(11, 19)} bot: ${s}`);

const r = await fetch(`http://${host}:${UC}/usercenter/loginWeb`, { method: 'POST', headers: { 'content-type': 'application/json' },
  body: JSON.stringify({ phoneUuid: 'social-bot-device', uuid: '', svrId: 1, channel: 'ch_2000', language: 'English' }) });
const login = (await r.json()) as { userId: number; loginToken: string };
const me = login.userId;

const sock = net.connect(GAME, host);
function send(cmd: number, body: Record<string, unknown>) {
  const t = msgType('request', cmd)!;
  const env = Lv1Msg.encode(Lv1Msg.fromObject({ fields: { uid: '1', cmdid: cmd }, lv2Msg: t.encode(t.fromObject(body)).finish() })).finish();
  const f = Buffer.alloc(4 + env.length);
  f.writeInt32BE(f.length, 0);
  Buffer.from(env).copy(f, 4);
  sock.write(f);
}
const unany = (a: { type_url: string; value: Uint8Array }) => {
  const t = root.lookupType(a.type_url.split('/').pop()!);
  return { kind: t.name, ...(t.toObject(t.decode(a.value), { longs: Number }) as Record<string, unknown>) };
};

let battleId = '';
async function onFrame(cmd: number, err: number, body: Record<string, unknown>) {
  if (cmd === 1002) return start();
  if ([1001, 1010, 1112, 1616, 2506].includes(cmd)) return;
  say(`<- ${cmd}${err ? ` err ${err}` : ''} ${JSON.stringify(body, (k, v) => (k === 'value' ? undefined : v)).slice(0, 160)}`);
  if (cmd === 1913) {
    const st = Number(body.status);
    const from = Number((body.friend as { friendID?: number })?.friendID);
    if (st === 1) { say('invite received: accepting'); setTimeout(() => send(1912, { friendID: from, status: 1, batteType: body.battleType }), 1500); }
    if (st === 7) { say('choose deck: deck 0'); setTimeout(() => send(1914, { ty: 1, lupIdx: 0, friendId: target, iType: body.battleType }), 1500); }
  }
  if (cmd === 1111 && body.battleId && body.battleId !== battleId) {
    battleId = String(body.battleId);
    say(`battle ${battleId} started; surrendering in ${SURRENDER} s`);
    setTimeout(() => send(1605, { ty: 1 }), 1000);
    setTimeout(() => send(1113, { op: 1 }), SURRENDER * 1000);
  }
  if (cmd === 1934 || cmd === 1935) {
    const t = unany(body.tweet as never);
    say(`  ${t.kind} ${t.tweetId} by ${t.publisherId}: ${String(t.content ?? '')}`);
    if (cmd === 1934 && Number(t.publisherId) === target && t.kind === 'Tweet') {
      setTimeout(() => send(1932, { tweetId: t.tweetId, publisherId: target, content: 'Nice post! (bot)', cricleType: 3 }), 2000);
      setTimeout(() => send(1939, { userId: target, tweetId: t.tweetId, cricleType: 3 }), 4000);
    }
  }
}

function start() {
  say(`logged in as ${me}, target ${target}`);
  send(1902, { friendIDs: [target], status: 2 }); // follow
  setTimeout(() => send(1931, { publisherId: me, tweet: 'Hello from the Rival Bot! Anyone up for a friendly match?', tweetType: 0 }), 1500);
  // card trade: the bot offers 6x bronze card X for 6x bronze card Y; the target gets 6x Y so it can accept
  const bronze = Object.values(table('Cfg_Item_Json')).filter((i) => Number(i.itemType) === 3
    && Number(table('Cfg_Hero_Json')[Number(i.para1)]?.rare) === 1 && Number(table('Cfg_Hero_Json')[Number(i.para1)]?.active) === 1)
    .map((i) => Number(i.itemId));
  const [X, Y] = [bronze[2], bronze[3]];
  const bp = loadPlayer(me)!;
  if ((bp.items.find((i) => i.itemid === X)?.itemnum ?? 0) < 6) { addItem(bp, X, 6); savePlayer(bp); }
  const tp = loadPlayer(target);
  if (tp && (tp.items.find((i) => i.itemid === Y)?.itemnum ?? 0) < 6) { addItem(tp, Y, 6); savePlayer(tp); say(`gave target 6x ${Y}`); }
  setTimeout(() => send(1940, { swapOutItemId: X, swapInItemId: Y }), 3000);
  setInterval(() => send(1001, { pid: 1001 }), 20000);
  setInterval(() => {
    const f = path.join(CTL, 'invite');
    if (fs.existsSync(f)) {
      fs.rmSync(f);
      say('inviting target to a fair friendly match');
      send(1911, { friendID: target, status: 1, batteType: 3 });
    }
  }, 1000);
}

let buf = Buffer.alloc(0);
sock.on('connect', () => send(1002, { pid: 1002, userid: me, logintoken: login.loginToken, languageStr: 'English', nickName: 'Rival Bot' }));
sock.on('data', (c) => {
  buf = Buffer.concat([buf, c]);
  while (buf.length >= 4 && buf.length >= buf.readInt32BE(0)) {
    const len = buf.readInt32BE(0);
    const env = Lv1Msg.toObject(Lv1Msg.decode(buf.subarray(4, len)), { defaults: true }) as { fields: { cmdid: number; errcode: number }; lv2Msg: Uint8Array };
    buf = buf.subarray(len);
    const t = msgType('response', env.fields.cmdid);
    const body = t ? (t.toObject(t.decode(env.lv2Msg ?? new Uint8Array()), { longs: Number, defaults: true }) as Record<string, unknown>) : {};
    void onFrame(env.fields.cmdid, env.fields.errcode, body);
  }
});
sock.on('close', () => { say('disconnected'); process.exit(0); });
