// Hot-update CDN: serves dist/res/<version>/... read-only and logs every request (to learn and verify what the client fetches).
// In production nginx/Cloudflare can serve the same directory; this is the dev server.
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { config } from './config.ts';
import { log } from './log.ts';
import { liveRoot } from './live.ts';

export function startCdn() {
  const root = path.resolve(config.cdnRoot);
  const server = http.createServer((req, res) => {
    let rel: string;
    try {
      rel = decodeURIComponent(new URL(req.url ?? '/', 'http://x').pathname);
    } catch {
      res.writeHead(400).end();
      return;
    }
    if (!rel.startsWith('/res/')) {
      res.writeHead(404).end();
      log.http(`CDN ${req.method} ${rel} -> 404 (outside /res/)`);
      return;
    }
    let file = path.resolve(root, '.' + rel.slice('/res'.length));
    if (!file.startsWith(root + path.sep)) {
      res.writeHead(403).end();
      return;
    }
    // re-dated config and its file list (live.ts) come first
    const live = path.resolve(liveRoot(), '.' + rel.slice('/res'.length));
    if (live.startsWith(path.resolve(liveRoot()) + path.sep) && fs.existsSync(live)) file = live;
    fs.stat(file, (err, st) => {
      if (err || !st.isFile()) {
        log.http(`CDN ${req.method} ${rel} -> 404`);
        res.writeHead(404).end();
        return;
      }
      log.http(`CDN ${req.method} ${rel} -> 200 (${st.size} B)`);
      // the file list and the config change in place (live.ts): never cached by Cloudflare or the client's HTTP stack
      const fresh = /updateFiles$|resversion\.txt$|cfg\.bundle$/.test(rel);
      res.writeHead(200, { 'Content-Length': st.size, 'Content-Type': 'application/octet-stream', ...(fresh ? { 'Cache-Control': 'no-cache' } : {}) });
      if (req.method === 'HEAD') return res.end();
      fs.createReadStream(file).pipe(res);
    });
  });
  server.listen(config.cdnPort, () => log.info(`cdn listening on :${config.cdnPort} serving ${root}`));
  return server;
}
