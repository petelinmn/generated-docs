/** Solution to exercise 1. */
import http from 'node:http';
const server = http.createServer((req, res) => {
  const url = new URL(req.url, 'http://localhost');
  res.writeHead(200, { 'content-type': 'application/json' });
  res.end(JSON.stringify({ text: url.searchParams.get('text') }));
});
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const r = await fetch(`http://127.0.0.1:${server.address().port}/echo?text=hi`);
console.log(r.status, await r.text());
server.closeAllConnections();
await new Promise((r) => server.close(r));
