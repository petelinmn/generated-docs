/**
 * Example: a server on a free port: routing by URL, JSON in and out, size and syntax errors.
 *
 * Module: javascript/21-http-service (basics)
 * Run: node examples/ex01-http-server-basics.js
 */

import http from 'node:http';

async function readJson(req, limit = 100) {
  const chunks = [];
  let size = 0;
  for await (const c of req) {
    size += c.length;
    if (size > limit) throw Object.assign(new Error('too large'), { status: 413 });
    chunks.push(c);
  }
  try { return JSON.parse(Buffer.concat(chunks).toString()); }
  catch { throw Object.assign(new Error('bad json'), { status: 400 }); }
}

const server = http.createServer(async (req, res) => {
  const url = new URL(req.url, 'http://localhost');
  try {
    if (req.method === 'GET' && url.pathname === '/echo') {
      res.writeHead(200, { 'content-type': 'application/json' });
      res.end(JSON.stringify({ text: url.searchParams.get('text') }));
    } else if (req.method === 'POST' && url.pathname === '/sum') {
      const { a, b } = await readJson(req);
      res.writeHead(200, { 'content-type': 'application/json' }).end(JSON.stringify({ sum: a + b }));
    } else {
      res.writeHead(404).end('not found');
    }
  } catch (e) {
    res.writeHead(e.status ?? 500).end(e.message);
  }
});
await new Promise((r) => server.listen(0, '127.0.0.1', r)); // port 0: any free port
const base = `http://127.0.0.1:${server.address().port}`;

const r = await fetch(`${base}/echo?text=hi`);
console.log(r.status, await r.text());
const post = async (body) => (await fetch(`${base}/sum`, { method: 'POST', body })).status;
console.log(await post('{"a":1,"b":2}'), await post('{x'), await post(JSON.stringify({ a: 'x'.repeat(200) })));
console.log((await fetch(`${base}/nope`)).status);

server.closeAllConnections();
await new Promise((r) => server.close(r));
