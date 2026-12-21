// New accounts per connection (usercenter.ts mayCreateAccount). Usage (from server/): npx tsx tools/test_account_limit.ts
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import assert from 'node:assert/strict';

const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'mt-limit-'));
process.env.MT_DATA_DIR = dir;
process.env.MT_USERCENTER_PORT = '10989';
const { startUsercenter, mayCreateAccount } = await import('../src/usercenter.ts');
const { linkPenumbra } = await import('../src/accounts.ts');
const { newDeviceLinkToken, confirmFor } = await import('../src/linkwindow.ts');

const H = 3_600_000, t0 = 1_800_000_000_000;
const n = (ip: string, count: number, at: number) => Array.from({ length: count }, () => mayCreateAccount(ip, at)).filter(Boolean).length;
assert.equal(n('203.0.113.1', 9, t0), 5, 'five an hour');
assert.equal(n('203.0.113.2', 1, t0), 1, 'another address is not affected');
assert.equal(n('203.0.113.1', 9, t0 + H + 1), 5, 'again after an hour');
assert.equal(n('203.0.113.1', 9, t0 + 2 * H + 2), 5);
assert.equal(n('203.0.113.1', 9, t0 + 3 * H + 3), 0, 'fifteen a day');
assert.equal(n('203.0.113.1', 1, t0 + 25 * H), 1, 'and the next day');
assert.equal(n('2001:db8:1:2::1', 5, t0) + n('2001:db8:1:2:aaaa::9', 5, t0), 5, 'one IPv6 /64 is one connection');
assert.equal(n('2001:db8:1:3::1', 5, t0), 5);
assert.equal(n('192.168.1.20', 50, t0), 50, 'local network: no limit');

// over HTTP, as through the tunnel
startUsercenter();
const login = async (uuid: string, ip: string) => (await (await fetch('http://127.0.0.1:10989/usercenter/loginWeb', { method: 'POST',
  headers: { 'cf-connecting-ip': ip }, body: new URLSearchParams({ data: JSON.stringify({ uuid, phoneUuid: 'x' }) }) })).json()) as { code: number; userId?: number; descc: string; loginToken: string };
const ip = '198.51.100.7';
const ids = [];
for (let i = 0; i < 5; i++) ids.push((await login(`dev${i}`, ip)).userId);
assert.equal(new Set(ids).size, 5);
const no = await login('dev5', ip);
assert.ok(no.code === 20 && no.userId === undefined && no.descc === 'Too many new accounts were created from this connection. Please try again later.', 'the sixth is refused with a text');
const accounts = () => JSON.parse(fs.readFileSync(path.join(dir, 'accounts.json'), 'utf8')) as { devices: Record<string, number> };
assert.equal(Object.keys(accounts().devices).length, 5, 'nothing was created for it');
assert.equal((await login('dev2', ip)).userId, ids[2], 'existing accounts log in as always');
// signing in with Penumbra on the title screen is not a new account
linkPenumbra(77, ids[0]!);
assert.equal(confirmFor({ id: 77, username: 'u' }, newDeviceLinkToken('dev5')).body.result, 160491);
assert.equal((await login('dev5', ip)).userId, ids[0], 'the linked save is playable');
console.log('account limit: all checks passed');
setTimeout(() => process.exit(0), 300);
