/**
 * Example: a middleware-style handler chain with timing, error mapping and a health endpoint.
 *
 * Module: javascript/21-http-service (expert)
 * Run: node examples/ex03-request-pipeline.js
 */

import http from 'node:http';

const compose = (...mws) => (req, res) => {
  let i = 0;
  const next = async () => { const mw = mws[i++]; if (mw) await mw(req, res, next); };
  return next();
};
const timing = async (req, res, next) => {
  const t0 = performance.now();
  res.on('finish', () => console.log(`${req.method} ${req.url} -> ${res.statusCode} (${(performance.now() - t0).toFixed(0)} ms)`));
  await next();
};
const errors = async (req, res, next) => {
  try { await next(); } catch (e) { res.writeHead(e.status ?? 500, { 'content-type': 'application/json' }).end(JSON.stringify({ error: e.message })); }
};
const routes = async (req, res) => {
  if (req.url === '/health') return void res.writeHead(200).end('ok');
  if (req.url === '/boom') throw Object.assign(new Error('boom'), { status: 502 });
  res.writeHead(404).end('not found');
};

const server = http.createServer(compose(timing, errors, routes));
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const base = `http://127.0.0.1:${server.address().port}`;
for (const path of ['/health', '/boom', '/missing']) await (await fetch(base + path)).text();
server.closeAllConnections();
await new Promise((r) => server.close(r));
