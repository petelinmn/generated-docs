/**
 * Example: shutdown that lets in-flight requests finish and then refuses new ones.
 *
 * Module: javascript/21-http-service (advanced)
 * Run: node examples/ex02-graceful-shutdown.js
 */

import http from 'node:http';

const server = http.createServer((req, res) => setTimeout(() => res.end('slow ok'), 100));
await new Promise((r) => server.listen(0, '127.0.0.1', r));
const base = `http://127.0.0.1:${server.address().port}`;

const pending = fetch(`${base}/slow`).then((r) => r.text());
await new Promise((r) => setTimeout(r, 20)); // the request is now in flight
const closed = new Promise((r) => server.close(r)); // stops accepting, waits for active requests
server.closeIdleConnections(); // keep-alive sockets without a request must not delay the shutdown
console.log(await pending);
await closed;
try { await fetch(base); } catch { console.log('refused'); }
