// Battle maps (maps.ts): who sees which map, that one battle keeps one map (reconnect, restart, replay), equipping, the Christmas window
// and the event that awards the map.
import fs from 'node:fs'; import os from 'node:os'; import path from 'node:path';
process.env.MT_DATA_DIR = fs.mkdtempSync(path.join(os.tmpdir(), 'mt_maps_'));
process.env.MT_AI_FIRST = '1';
const { battleMap, equippedMap, isMap, DEFAULT_MAP } = await import('../src/maps.ts');
const { FESTIVE, festiveWindow, seasonMap, schedule, scheduleText } = await import('../src/schedule.ts');
const { refreshLive } = await import('../src/live.ts');
const { table } = await import('../src/cfg.ts');
const { resolveAward, grant } = await import('../src/awards.ts');
let bad = 0;
const ok = (c: unknown, what: string) => { if (!c) bad++; console.log(`${c ? 'ok  ' : 'FAIL'} ${what}`); };
const utc = (s: string) => Date.parse(s + 'Z') / 1000;
const XMAS = 128002;
const P = (map?: number, has = true) => ({ userId: 1, items: has && map ? [{ itemid: map, itemnum: 1 }] : [], myCollects: [121000, 121100, ...(map ? [map] : [])] }) as any;
const summer = utc('2027-07-01T00:00:00'), winter = utc('2027-12-24T00:00:00');

ok(battleMap([P(), P()], summer) === DEFAULT_MAP, 'nobody has a map: the default one');
ok(battleMap([P(), P()], winter) === XMAS, 'nobody has a map at Christmas: the Christmas map');
ok([0, 1].every((i) => Array.from({ length: 50 }, () => battleMap(i ? [P(XMAS), P()] : [P(), P(XMAS)], summer)).every((m) => m === XMAS)), 'one player has a map: always that one, on either side');
ok(equippedMap(P(XMAS, false)) === 0, 'a map that is not owned does not count');
ok(equippedMap(P(DEFAULT_MAP)) === 0 && battleMap([P(DEFAULT_MAP), P(XMAS)], summer) === XMAS, 'Default equipped leaves the map to the other player');
// two different maps: half and half (a second map for the test)
table('Cfg_Item_Json')['128099'] = { ...table('Cfg_Item_Json')['128002'], itemId: 128099 };
const n = Array.from({ length: 4000 }, () => battleMap([P(XMAS), P(128099)], summer)).filter((m) => m === XMAS).length;
ok(n > 1800 && n < 2200, `both have one: half and half (${n} of 4000)`);

const f = FESTIVE[0];
for (const [at, on] of [['2026-12-14T23:59:59', false], ['2026-12-15T00:00:00', true], ['2026-12-31T23:59:59', true], ['2027-01-01T00:00:00', true], ['2027-01-05T23:59:59', true],
  ['2027-01-06T00:00:00', false], ['2031-12-20T00:00:00', true]] as [string, boolean][]) ok((seasonMap(utc(at)) === XMAS) === on, `${at}: Christmas map ${on ? 'on' : 'off'}`);
ok(festiveWindow(f, utc('2027-01-06T00:00:00'))[0] === utc('2027-12-15T00:00:00'), 'after the season the next window is the next year\'s');
const row = schedule(winter).events[21];
ok(row && row.eventId === 21 && Number(row.startDate) <= winter && scheduleText(winter).includes(`e:21:${row.startDate}:${row.endDate}`), 'event 21 runs then and is in the login schedule');
refreshLive(winter);
const ev = table('Cfg_EventConfig_Json')['21'];
const tasks = (ev.taskID as number[]).map((id) => table('Cfg_Task_Json')[id]);
ok(tasks.every((t) => t && resolveAward(Number(t.awardID)).length), 'its tasks and their rewards exist');
const lang = table('Cfg_Language_Json');
const keys = [ev.name_language, ev.titleImage_language, ev.addIcon_language, ev.part1_language, ev.floorImage_language, ev.roleImage_language, ...tasks.map((t) => t.task_name_language),
  ...['128001', '128002'].flatMap((i) => [table('Cfg_Item_Json')[i].itemName_language, table('Cfg_Item_Json')[i].itemDesc_language])] as string[];
ok(keys.every((k) => lang[k]?.en), 'every text and picture key exists' + keys.filter((k) => !lang[k]?.en).join(' '));
ok(table('Cfg_BattleScene_Json')[String(table('Cfg_Item_Json')['128002'].para1)], 'the map item points to a battle scene');

const last = tasks[tasks.length - 1];
const me = P(); me.roles = []; me.equips = [];
const got = grant(me, resolveAward(Number(last.awardID)));
ok(got.length === 1 && me.items.some((i: any) => i.itemid === XMAS && i.itemnum === 1), 'the last task gives the map');
const again = grant(me, resolveAward(Number(last.awardID)));
ok(me.items.find((i: any) => i.itemid === XMAS).itemnum === 1 && again[0].convertMsg && me.items.find((i: any) => i.itemid === 120600)?.itemnum === 2500, 'a second copy (next year) turns into Gold');
ok(isMap(XMAS) && !isMap(121000), 'item types');
console.log(bad ? `${bad} FAILED` : 'all ok');
fs.rmSync(process.env.MT_DATA_DIR!, { recursive: true, force: true });
process.exit(bad ? 1 : 0);
