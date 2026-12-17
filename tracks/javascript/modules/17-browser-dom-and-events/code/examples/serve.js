/**
 * Example: a tiny static server with JSON, 404 and slow endpoints for the fetch example.
 *
 * Module: javascript/17-browser-dom-and-events (expert)
 * Run: node examples/serve.js   then open the printed address
 */
import http from 'node:http';
import { readFile } from 'node:fs/promises';
import { fileURLToPath } from 'node:url';

const dir = fileURLToPath(new URL('.', import.meta.url));

export function createServer() {
  return http.createServer(async (req, res) => {
    const url = new URL(req.url, 'http://localhost');
    if (url.pathname === '/json') {
      res.setHeader('content-type', 'application/json');
      res.end(JSON.stringify({ ok: true, n: 1 }));
    } else if (url.pathname === '/slow') {
      setTimeout(() => res.end('{}'), 500);
    } else if (url.pathname === '/' || url.pathname === '/ex03-fetch.html') {
      res.setHeader('content-type', 'text/html; charset=utf-8');
      res.end(await readFile(dir + 'ex03-fetch.html'));
    } else {
      res.statusCode = 404;
      res.end('not found');
    }
  });
}

if (import.meta.main) {
  const server = createServer().listen(Number(process.env.PORT ?? 0), '127.0.0.1', () => {
    console.log(`open http://127.0.0.1:${server.address().port}/`);
  });
}
