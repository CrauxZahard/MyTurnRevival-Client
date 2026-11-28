// M4 daily sign-in (Cfg_SignInReward; Base.signData at login, request2505 to claim; behind signInAwardSwitch).
//   Section 1 is the first week (7 days), section 2 then repeats. One claim per calendar day (UTC); the next claim is the next
//   day of the section, without needing consecutive days. SignStats = {signId (today's / next row), isSign (claimed today), section}.
import { on } from './game.ts';
import { root } from './proto.ts';
import { table } from './cfg.ts';
import { loadPlayer, savePlayer, type PlayerRecord } from './players.ts';
import { resolveAward, selectOption, grant } from './awards.ts';
import { commonActivities, claimEventTask, isCommonEvent } from './events.ts';
import { magicLimbecMsg, claimGlowspar, GLOWSPAR_EVENT, GLOWSPAR_TASK } from './glowspar.ts';

const n = (v: unknown) => Number(v) || 0;
const today = () => new Date().toISOString().slice(0, 10);

interface SignState {
  section: number;
  day: number; // days claimed in the section
  last: string; // date of the last claim
}

function stateOf(p: PlayerRecord): SignState {
  const r = p as PlayerRecord & { signIn?: SignState };
  r.signIn ??= { section: 1, day: 0, last: '' };
  return r.signIn;
}

const rows = (section: number) => Object.values(table('Cfg_SignInReward_Json')).filter((r) => n(r.section) === section)
  .sort((a, b) => n(a.signInDays) - n(b.signInDays));

/** The row to claim next (or the one claimed today). */
function current(p: PlayerRecord) {
  const st = stateOf(p);
  const signed = st.last === today();
  let section = st.section;
  let day = signed ? st.day : st.day + 1;
  if (!signed && day > rows(section).length) {
    section = 2; // after the first week (and after every week of section 2) the repeating section 2 starts over
    day = 1;
  }
  return { row: rows(section)[day - 1], section, day, signed };
}

/** Base.signData */
export function signDataMsg(p: PlayerRecord) {
  const c = current(p);
  return { signId: n(c.row?.id), isSign: c.signed, section: c.section };
}

/** response2506 {activitys: eventId -> Any}. Keys are Cfg_EventConfig ids (ActivityModel.CreateActivityItem): event 1 "Daily
 *  Greeting" (eventType 1) is the sign-in, SignStats -> ParseSignActivity; event 2 Glowspar Extraction = MagicLimbec (glowspar.ts).
 *  The lobby banner (UIActivityTaskShow) is built only from this response, so it is also pushed at login. */
export function activitiesMsg(p: PlayerRecord) {
  const any = (type: string, body: Record<string, unknown>) => {
    const t = root.lookupType(`Protocol.${type}`);
    return { type_url: `type.googleapis.com/Protocol.${type}`, value: t.encode(t.fromObject(body)).finish() };
  };
  const common = Object.fromEntries(Object.entries(commonActivities(p)).map(([id, body]) => [id, any('CommonActivity', body)]));
  return { activitys: { ...common, 1: any('SignStats', signDataMsg(p)), [GLOWSPAR_EVENT]: any('MagicLimbec', magicLimbecMsg(p)) } };
}

export function registerSignIn() {
  // request2506 (UIMainActiveDialog on enter): the open activities.
  on(2506, (s, _req, hdr) => {
    const p = loadPlayer(s.userId);
    s.send(2506, p ? activitiesMsg(p) : { activitys: {} }, { uid: hdr.uid, errcode: p ? 0 : 1 });
    if (p) savePlayer(p);
  });
  // request2505 {signId, itemId}: claim today's reward (itemId = the pick for a choice reward).
  on(2505, (s, req, hdr) => {
    const r = req as { signId?: number; itemId?: number };
    const p = loadPlayer(s.userId);
    const awards = p ? claim(p, n(r.signId), n(r.itemId)) : null;
    if (!p || !awards) return s.send(2505, { signData: p ? signDataMsg(p) : {}, awards: [] }, { uid: hdr.uid, errcode: 1 });
    s.send(2505, { signData: signDataMsg(p), awards, magicItemId: 0, showAwards: [] }, { uid: hdr.uid });
  });
  // request2507 {activityId, taskId, selectId}: what the Daily Greeting page (UISignItem.OnClickAward, taskId 0) sends. OnRsp2507
  // only works for task activities: it looks the task up in the activity's task list (ActivityModel.GetActivityTaskAwardId /
  // ParseActivityAwardState), which the sign-in activity does not have -> NullReferenceException. So the sign-in claim is answered
  // with a response2505 push (OnRsp2505: ShowSignAward + sign data refresh) and a fresh 2506 for the page and lobby banner.
  on(2507, (s, req, hdr) => {
    const r = req as { activityId?: number; taskId?: number; selectId?: number };
    const p = loadPlayer(s.userId);
    if (p && n(r.activityId) === GLOWSPAR_EVENT) {
      // Glowspar's daily claim is a real task activity: OnRsp2507 finds task 306002 and marks it claimed.
      const awards = claimGlowspar(p);
      if (!awards) return s.send(2507, { activityId: GLOWSPAR_EVENT, taskId: GLOWSPAR_TASK }, { uid: hdr.uid, errcode: 1 });
      savePlayer(p);
      s.send(2507, { activityId: GLOWSPAR_EVENT, taskId: GLOWSPAR_TASK, awardsResult: { awards } }, { uid: hdr.uid });
      return s.send(2506, activitiesMsg(p));
    }
    if (p && isCommonEvent(n(r.activityId))) {
      const awards = claimEventTask(p, n(r.activityId), n(r.taskId), n(r.selectId));
      if (!awards) return s.send(2507, { activityId: n(r.activityId), taskId: n(r.taskId) }, { uid: hdr.uid, errcode: 1 });
      savePlayer(p);
      s.send(2507, { activityId: n(r.activityId), taskId: n(r.taskId), awardsResult: { awards } }, { uid: hdr.uid });
      return s.send(2506, activitiesMsg(p));
    }
    if (!p || n(r.activityId) !== 1) return s.send(2507, { activityId: n(r.activityId), taskId: n(r.taskId) }, { uid: hdr.uid, errcode: 1 });
    const awards = claim(p, 0, n(r.selectId));
    s.send(2505, { signData: signDataMsg(p), awards: awards ?? [], magicItemId: 0, showAwards: [] }, { errcode: awards ? 0 : 1 });
    s.send(2506, activitiesMsg(p));
  });
}

/** Claim today's sign-in row; null when already claimed (or signId is not today's). */
function claim(p: PlayerRecord, signId: number, pickId: number) {
  const c = current(p);
  if (!c.row || c.signed || (signId && signId !== n(c.row.id))) return null;
  const items = resolveAward(n(c.row.award));
  const pick = pickId ? selectOption(n(c.row.award), pickId) : null;
  if (pick) items.push(pick);
  Object.assign(stateOf(p), { section: c.section, day: c.day, last: today() });
  const awards = grant(p, items);
  savePlayer(p);
  return awards;
}
