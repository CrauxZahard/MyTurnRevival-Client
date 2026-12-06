// APK and Windows downloads: GET /usercenter/download/<name>.apk (or .zip: the Windows game, the port) streams the file from MT_DOWNLOAD_DIR (the website's download folder,
// mounted read-only; Apache refuses that folder itself, website/download/.htaccess), so the admin switch really stops
// downloads. Range requests are answered (download managers resume big files). Off -> 403 with the admin's message.
// The website asks POST /usercenter/downloadState (account.ts) whether to show the button.
import fs from 'node:fs';
import path from 'node:path';
import type http from 'node:http';
import { log } from './log.ts';
import { downloadsState, event } from './admin.ts';

const DIR = process.env.MT_DOWNLOAD_DIR ?? path.resolve('download');
const NAME = /^[A-Za-z0-9._-]+\.(apk|zip)$/;

export function handleDownload(req: http.IncomingMessage, res: http.ServerResponse, name: string) {
  const st = downloadsState();
  if (!st.on) {
    log.http(`download ${name} refused: downloads are off`);
    res.writeHead(403, { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' })
      .end(st.message || 'Downloads are paused right now. Please try again later.');
    return;
  }
  const file = path.join(DIR, name);
  let size = 0;
  try {
    if (!NAME.test(name)) throw new Error('bad name');
    size = fs.statSync(file).size;
  } catch {
    res.writeHead(404, { 'Content-Type': 'text/plain; charset=utf-8', 'Cache-Control': 'no-store' }).end('Not found.');
    return;
  }
  const head = {
    'Content-Type': name.endsWith('.zip') ? 'application/zip' : 'application/vnd.android.package-archive',
    'Content-Disposition': `attachment; filename="${name}"`,
    'Accept-Ranges': 'bytes',
    'Cache-Control': 'no-store', // never from Cloudflare's cache: the switch must apply at once
  };
  const m = /^bytes=(\d*)-(\d*)$/.exec(String(req.headers.range ?? ''));
  let start = 0;
  let end = size - 1;
  if (m && (m[1] || m[2])) {
    start = m[1] ? Number(m[1]) : Math.max(0, size - Number(m[2]));
    end = m[1] && m[2] ? Math.min(Number(m[2]), size - 1) : size - 1;
    if (start > end || start >= size) {
      res.writeHead(416, { 'Content-Range': `bytes */${size}` }).end();
      return;
    }
    res.writeHead(206, { ...head, 'Content-Length': end - start + 1, 'Content-Range': `bytes ${start}-${end}/${size}` });
  } else {
    res.writeHead(200, { ...head, 'Content-Length': size });
    event('download', 0, { file: name });
  }
  if (req.method === 'HEAD') return res.end();
  fs.createReadStream(file, { start, end }).pipe(res);
}
