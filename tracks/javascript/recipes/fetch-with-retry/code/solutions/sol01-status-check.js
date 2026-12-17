/** Solution to exercise 1. */
import http from 'node:http';

async function getJson(url) {
  const res = await fetch(url, { signal: AbortSignal.timeout(2000) });
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  return res.json();
}

const server = http.createServer((req, res) => {
  if (req.url === '/bad') return res.writeHead(500).end();
  res.writeHead(200, { 'content-type': 'application/json' }).end('{"a":1}');
});
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const base = `http://127.0.0.1:${server.address().port}`;
console.log(await getJson(`${base}/good`));
await getJson(`${base}/bad`).catch((e) => console.log(e.message));
server.closeAllConnections();
await new Promise((r) => server.close(r));
