// Cross-device check against a running dev server (npx tsx tools/test_devices.ts):
//   1. Device B is linked to device A's account (the state a Penumbra link code leaves behind).
//   2. Both devices log in with plain loginWeb + TCP login, no code: both get A's account.
//   3. The later login closes the earlier session (one live session per account).
import net from 'node:net';
import { Lv1Msg, msgType } from '../src/proto.ts';
import { deviceAccount, moveDevice } from '../src/accounts.ts';

const host = '127.0.0.1';
async function loginWeb(device: string) {
  const r = await fetch(`http://${host}:10819/usercenter/loginWeb`, { method: 'POST', headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ phoneUuid: device, uuid: '', svrId: 1, channel: 'ch_2000', language: 'English' }) });
  return (await r.json()) as { userId: number; loginToken: string };
}
function frame(cmdid: number, body: Record<string, unknown>) {
  const t = msgType('request', cmdid)!;
  const env = Lv1Msg.encode(Lv1Msg.fromObject({ fields: { uid: '1', cmdid }, lv2Msg: t.encode(t.fromObject(body)).finish() })).finish();
  const f = Buffer.alloc(4 + env.length);
  f.writeInt32BE(f.length, 0);
  Buffer.from(env).copy(f, 4);
  return f;
}
function tcpLogin(userId: number, token: string): Promise<{ sock: net.Socket; errcode: number; closed: Promise<void> }> {
  return new Promise((resolve) => {
    const sock = net.connect(10820, host, () => sock.write(frame(1002, { pid: 1002, userid: userId, logintoken: token, languageStr: 'English' })));
    const closed = new Promise<void>((r) => sock.on('close', () => r()));
    let buf = Buffer.alloc(0);
    sock.on('data', (c) => {
      buf = Buffer.concat([buf, c]);
      while (buf.length >= 4 && buf.length >= buf.readInt32BE(0)) {
        const len = buf.readInt32BE(0);
        const env = Lv1Msg.toObject(Lv1Msg.decode(buf.subarray(4, len)), { defaults: true }) as { fields: { cmdid: number; errcode: number } };
        buf = buf.subarray(len);
        if (env.fields.cmdid === 1002) resolve({ sock, errcode: env.fields.errcode, closed });
      }
    });
  });
}

const A = `devtest-A-${Date.now()}`;
const B = `devtest-B-${Date.now()}`;
const a = await loginWeb(A);
const bGuest = await loginWeb(B);
console.log(`device A -> user ${a.userId}; device B starts as guest ${bGuest.userId}`);
moveDevice(B, deviceAccount(A)); // what a redeemed link code does (link.ts)
const b = await loginWeb(B);
console.log(`after linking, device B -> user ${b.userId} (same account: ${b.userId === a.userId}), no code needed`);
const s1 = await tcpLogin(a.userId, a.loginToken);
console.log(`device A TCP login errcode ${s1.errcode}`);
const s2 = await tcpLogin(b.userId, b.loginToken);
console.log(`device B TCP login errcode ${s2.errcode}`);
const kicked = await Promise.race([s1.closed.then(() => true), new Promise<boolean>((r) => setTimeout(() => r(false), 3000))]);
console.log(`device A session closed by B's login: ${kicked}`);
const again = await tcpLogin(a.userId, a.loginToken); // device A's automatic reconnect with its old token
console.log(`device A reconnect with its old token: errcode ${again.errcode} (160497 = signed in on another device)`);
const stillB = await Promise.race([s2.closed.then(() => false), new Promise<boolean>((r) => setTimeout(() => r(true), 1500))]);
console.log(`device B still connected: ${stillB}`);
const b2 = await loginWeb(B);
console.log(`next start of device B -> user ${b2.userId}, instant (no code)`);
s2.sock.destroy();
process.exit(kicked && stillB && again.errcode === 160497 && b.userId === a.userId && b2.userId === a.userId ? 0 : 1);
