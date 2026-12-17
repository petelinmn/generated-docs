/** Solution to exercise 2. */
import http from 'node:http';

let n = 0;
const server = http.createServer((req, res) => {
  if (n++ === 0) return res.writeHead(429, { 'retry-after': '1' }).end();
  res.end('ok');
});
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const url = `http://127.0.0.1:${server.address().port}`;

const t0 = Date.now();
let res = await fetch(url);
if (res.status === 429) {
  await new Promise((r) => setTimeout(r, Number(res.headers.get('retry-after')) * 1000));
  res = await fetch(url);
}
console.log(res.status, Date.now() - t0 >= 900);
server.closeAllConnections();
await new Promise((r) => server.close(r));
