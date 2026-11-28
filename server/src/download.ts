// Test server stand-in: the live server serves the APK downloads here; the test server does not.
import type http from 'node:http';

export function handleDownload(_req: http.IncomingMessage, res: http.ServerResponse, _name: string) {
  res.writeHead(404).end();
}
