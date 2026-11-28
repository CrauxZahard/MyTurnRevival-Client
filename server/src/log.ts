const ts = () => new Date().toISOString().slice(11, 23);
export const log = {
  info: (m: string) => console.log(`${ts()} [info] ${m}`),
  warn: (m: string) => console.warn(`${ts()} [warn] ${m}`),
  http: (m: string) => console.log(`${ts()} [http] ${m}`),
  game: (m: string) => console.log(`${ts()} [game] ${m}`),
};
