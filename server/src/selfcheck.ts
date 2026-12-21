// Tries this version of the server before it goes live (deploy/release.sh prepare): a whole server on a copy of the live saves
// (/live, read-only), then what every player does: log in, open the shop, play a battle. Exit code 0 = fine.
//   MT_DATA_DIR=<empty folder> npx tsx src/selfcheck.ts [<live data folder>]
import fs from 'node:fs';
import net from 'node:net';
import path from 'node:path';

const live = process.argv[2] ?? '/live';
const data = process.env.MT_DATA_DIR;
if (!data || (fs.existsSync(data) && fs.readdirSync(data).length)) throw new Error('MT_DATA_DIR must be an empty folder');
const copy = (f: string) => { if (fs.existsSync(path.join(live, f))) fs.cpSync(path.join(live, f), path.join(data, f), { recursive: true }); };
fs.mkdirSync(path.join(data, 'battles'), { recursive: true });
['accounts.json', 'players', 'social', 'battles/cfg'].forEach(copy);
const running = fs.existsSync(path.join(live, 'battles')) ? fs.readdirSync(path.join(live, 'battles')).filter((f) => f.endsWith('.json')) : [];
running.forEach((f) => copy(`battles/${f}`));
process.env.MT_ADMIN_PORT = '0';

const problems: string[] = [];
const check = (what: string, ok: unknown) => {
  console.log(`${ok ? 'ok  ' : 'FAIL'} ${what}`);
  if (!ok) problems.push(what);
};
process.on('uncaughtException', (e) => check(`no crash (${e.message})`, false));
setTimeout(() => { console.log('FAIL not done after 90 seconds'); process.exit(1); }, 90_000);

await import('./index.ts');
const { config } = await import('./config.ts');
const { allPlayers, toPlayerMessage } = await import('./players.ts');
const { withDefaults, Lv1Msg, msgType } = await import('./proto.ts');
const { listBattles } = await import('./battle.ts');

const saves = fs.existsSync(path.join(data, 'players')) ? fs.readdirSync(path.join(data, 'players')).filter((f) => /^\d+\.json$/.test(f)).length : 0;
let fine = 0;
for (const p of allPlayers()) {
  try {
    withDefaults('Protocol.Player', toPlayerMessage(p, config.serverId, 'English', ''));
    fine++;
  } catch (e) {
    console.log(`     save ${p.userId}: ${(e as Error).message}`);
  }
}
check(`every save can log in (${fine} of ${saves})`, fine === saves);
check(`running battles come back (${listBattles().length} of ${running.length})`, listBattles().length === running.length);

const login = await (await fetch(`http://127.0.0.1:${config.usercenterPort}/usercenter/loginWeb`, { method: 'POST', headers: { 'content-type': 'application/json' },
  body: JSON.stringify({ uuid: 'selfcheck', phoneUuid: 'selfcheck', language: 'English' }) })).json() as { code: number; userId: number; loginToken: string };
check('a new player gets an account', login.code === 1 && login.userId);

type Msg = { cmd: number; err: number; body: Record<string, any> };
const inbox: Msg[] = [];
let wake = () => {};
const sock = net.connect(config.gamePort, '127.0.0.1');
sock.on('error', (e) => check(`game connection (${e.message})`, false));
let buf = Buffer.alloc(0);
sock.on('data', (chunk) => {
  buf = Buffer.concat([buf, chunk]);
  while (buf.length >= 4 && buf.length >= buf.readInt32BE(0)) {
    const len = buf.readInt32BE(0);
    const env = Lv1Msg.decode(buf.subarray(4, len)) as unknown as { fields: { cmdid: number; errcode?: number }; lv2Msg: Uint8Array };
    buf = buf.subarray(len);
    const t = msgType('response', env.fields.cmdid);
    inbox.push({ cmd: env.fields.cmdid, err: env.fields.errcode ?? 0,
      body: t && env.lv2Msg?.length ? t.toObject(t.decode(env.lv2Msg), { longs: String }) as Record<string, any> : {} });
    wake();
  }
});
let uid = 1;
function send(cmdid: number, body: object) {
  const t = msgType('request', cmdid)!;
  const env = Lv1Msg.encode(Lv1Msg.fromObject({ fields: { uid: uid++, cmdid, tm: Math.floor(Date.now() / 1000) },
    lv2Msg: t.encode(t.fromObject(body)).finish() })).finish();
  const f = Buffer.alloc(4 + env.length);
  f.writeInt32BE(f.length, 0);
  Buffer.from(env).copy(f, 4);
  sock.write(f);
}
/** The next such message (15 seconds at most); the ones before it are dropped. */
async function answer(cmd: number, ok: (m: Msg) => boolean = () => true): Promise<Msg | null> {
  for (const end = Date.now() + 15_000; Date.now() < end;) {
    const i = inbox.findIndex((m) => m.cmd === cmd && ok(m));
    if (i >= 0) return inbox.splice(0, i + 1).at(-1)!;
    await new Promise<void>((r) => { wake = r; setTimeout(r, 500); });
  }
  return null;
}
const has = (text: string) => (m: Msg) => JSON.stringify(m.body).includes(text);

send(1002, { userid: login.userId, logintoken: login.loginToken, languageStr: 'English', nickName: 'Check' });
const me = await answer(1002);
check('login', me && !me.err && me.body.pyr);
send(1711, {});
const shop = await answer(1711);
check('the shop opens', shop && !shop.err);
send(1501, { ty: 9, cfgid: 110001, skinId: 0 });
check('a battle starts', (await answer(1111))?.body.teams?.length === 2);
send(1605, { ty: 1 });
check('the first turn begins', await answer(1112, has('TurnEvent')));
send(1505, { itemId: 109913 });
check('a card reaches the hand', await answer(1112, has('CardGroupEvent')));
send(1113, { op: 1 });
check('the battle ends', await answer(1444));
sock.destroy();
console.log(problems.length ? `selfcheck: ${problems.length} problem(s)` : 'selfcheck: fine');
process.exit(problems.length ? 1 : 0);
