/** Solution to exercise 3. */
import http from 'node:http';

let hits = 0;
const server = http.createServer((req, res) => res.writeHead(++hits === 2 ? 200 : 503).end());
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const url = `http://127.0.0.1:${server.address().port}`;

async function post(headers) {
  hits = 0;
  let res = await fetch(url, { method: 'POST', headers });
  if (res.status === 503 && headers['idempotency-key']) res = await fetch(url, { method: 'POST', headers });
  return hits;
}
console.log(await post({}), await post({ 'idempotency-key': 'k1' }));
server.closeAllConnections();
await new Promise((r) => server.close(r));
