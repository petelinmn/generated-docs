/**
 * Example: retries only retryable statuses, with exponential backoff, jitter and Retry-After.
 *
 * Recipe: javascript/fetch-with-retry (advanced)
 * Run: node examples/ex02-backoff-and-retry-after.js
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

const RETRYABLE = new Set([408, 425, 429, 500, 502, 503, 504]);
const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

export async function fetchRetry(url, { attempts = 4, baseMs = 50, init = {} } = {}) {
  const delays = [];
  for (let i = 1; ; i++) {
    let res;
    let wait;
    try {
      res = await fetch(url, { ...init, signal: AbortSignal.timeout(2000) });
    } catch (e) {
      if (i === attempts) throw e; // network error or timeout: retry until the budget is spent
    }
    if (res) {
      if (res.ok || !RETRYABLE.has(res.status) || i === attempts) return { res, delays };
      const ra = Number(res.headers.get('retry-after'));
      // full jitter: random in [0, base * 2^(i-1)]; Retry-After (seconds) wins when present
      wait = ra > 0 ? ra * 1000 : Math.random() * baseMs * 2 ** (i - 1);
      await res.body?.cancel();
    } else wait = Math.random() * baseMs * 2 ** (i - 1);
    delays.push(Math.round(wait));
    await sleep(wait);
  }
}

const a = flaky([503, 503]);
const r1 = await fetchRetry(await a.start());
console.log(r1.res.status, 'calls:', a.calls, 'waits:', r1.delays.length);

const b = flaky([404]);
const r2 = await fetchRetry(await b.start());
console.log(r2.res.status, 'calls:', b.calls, '(404 is permanent: not retried)');

const c = flaky([429], { 'retry-after': '1' });
const t0 = Date.now();
const r3 = await fetchRetry(await c.start());
console.log(r3.res.status, 'waited >= 900 ms:', Date.now() - t0 >= 900);
await Promise.all([a.stop(), b.stop(), c.stop()]);
