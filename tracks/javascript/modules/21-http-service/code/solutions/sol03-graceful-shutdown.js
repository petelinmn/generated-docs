/** Solution to exercise 3. */
import http from 'node:http';
const server = http.createServer((req, res) => setTimeout(() => res.end('slow ok'), 100));
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const base = `http://127.0.0.1:${server.address().port}`;
const pending = fetch(`${base}/slow`).then((r) => r.text());
await new Promise((r) => setTimeout(r, 20));
const closed = new Promise((r) => server.close(r));
server.closeIdleConnections();
console.log(await pending);
await closed;
try {
  await fetch(base);
} catch {
  console.log('refused');
}
