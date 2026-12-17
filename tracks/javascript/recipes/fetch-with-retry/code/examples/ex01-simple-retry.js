/**
 * Example: a flaky local server and the simplest retry loop with a per-attempt timeout.
 *
 * Recipe: javascript/fetch-with-retry (basics)
 * Run: node examples/ex01-simple-retry.js
 */

import http from 'node:http';

// answers with the given statuses in order, then 200
export function flaky(statuses, extraHeaders = {}) {
  let n = 0;
  const server = http.createServer((req, res) => {
    const status = statuses[n++] ?? 200;
    res.writeHead(status, status === 200 ? {} : extraHeaders);
    res.end(status === 200 ? 'ok' : 'fail');
  });
  return {
    get calls() { return n; },
    start: () => new Promise((r) => server.listen(0, '127.0.0.1', () => r(`http://127.0.0.1:${server.address().port}`))),
    stop: () => new Promise((r) => (server.closeAllConnections(), server.close(r))),
  };
}

async function fetchRetry(url, attempts = 3) {
  let lastError;
  for (let i = 1; i <= attempts; i++) {
    try {
      const res = await fetch(url, { signal: AbortSignal.timeout(2000) });
      if (res.ok) return res;
      lastError = new Error(`HTTP ${res.status}`);
    } catch (e) {
      lastError = e;
    }
  }
  throw lastError;
}

const s = flaky([500, 503]);
const base = await s.start();
const res = await fetchRetry(base);
console.log(res.status, await res.text(), 'calls:', s.calls);

const dead = flaky([500, 500, 500, 500]);
const base2 = await dead.start();
try {
  await fetchRetry(base2);
} catch (e) {
  console.log(e.message, 'calls:', dead.calls);
}
await s.stop();
await dead.stop();
