// Live re-dating: keeps the server's own event and Season Pass tables on the rotation (schedule.ts) while it runs.
// The client's dates come from its content build; the server follows the schedule here, whether or not a build has them.
// MT_LIVE_OFFSET (seconds, tests only) shifts the schedule's clock.
import { setOverride } from './cfg.ts';
import { schedule } from './schedule.ts';

/** Bring the server tables up to date with the schedule. */
export function refreshLive(now = Math.floor(Date.now() / 1000) + Number(process.env.MT_LIVE_OFFSET ?? 0)): void {
  const s = schedule(now);
  setOverride('Cfg_EventConfig_Json', s.events);
  setOverride('Cfg_ActiveSeason_Json', s.seasons);
}

/** Check at startup and then every 10 minutes. */
export function startLive() {
  refreshLive();
  setInterval(() => refreshLive(), 10 * 60_000).unref();
}
