---
title: "Fetch with retries: production-ready"
lang: en
track: javascript
kind: recipe
doc: advanced
slug: fetch-with-retry
part: 2
tags: [fetch,retry,backoff,timeout,idempotency,abort-signal]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Fetch with retries: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimal solution](basics.en.md). Version: Node.js 24.15.

## The solution

```js
const RETRY_STATUS = new Set([408, 425, 429, 500, 502, 503, 504]);
const IDEMPOTENT = new Set(["GET", "HEAD", "PUT", "DELETE", "OPTIONS"]);

const sleep = (ms, signal) =>
  new Promise((resolve, reject) => {
    const t = setTimeout(resolve, ms);
    signal?.addEventListener("abort", () => (clearTimeout(t), reject(signal.reason)), { once: true });
  });

function retryAfterMs(res) {
  const h = res.headers.get("retry-after");
  if (!h) return null;
  if (/^\d+$/.test(h)) return Number(h) * 1000;                  // delta-seconds
  const date = Date.parse(h);                                      // HTTP-date
  return Number.isNaN(date) ? null : Math.max(0, date - Date.now());
}

export async function fetchRetry(url, {
  retries = 3, baseMs = 200, maxMs = 5000, timeoutMs = 2000, signal, onRetry = () => {}, ...init
} = {}) {
  const method = (init.method ?? "GET").toUpperCase();
  const canRetry = IDEMPOTENT.has(method) || init.headers?.["idempotency-key"];
  for (let attempt = 0; ; attempt++) {
    const timeout = AbortSignal.timeout(timeoutMs);
    const sig = signal ? AbortSignal.any([signal, timeout]) : timeout;
    let delay, reason;
    try {
      const res = await fetch(url, { ...init, signal: sig });
      if (!RETRY_STATUS.has(res.status)) return res;               // success or a client error: not retried
      if (attempt >= retries || !canRetry) return res;             // out of attempts: hand the response back
      delay = retryAfterMs(res);
      reason = `HTTP ${res.status}`;
      await res.body?.cancel();                                    // free the connection
    } catch (e) {
      if (signal?.aborted) throw e;                                // the caller cancelled: stop at once
      if (attempt >= retries || !canRetry) throw e;
      reason = e.name;
    }
    // full jitter: random value in [0, min(maxMs, baseMs * 2^attempt)]
    delay ??= Math.random() * Math.min(maxMs, baseMs * 2 ** attempt);
    onRetry({ attempt: attempt + 1, reason, delay: Math.round(Math.min(delay, maxMs)) });
    await sleep(Math.min(delay, maxMs), signal);
  }
}
```

```js
import http from "node:http";

// answers with the given statuses in order, then 200
function flaky(statuses, extraHeaders = {}) {
  let n = 0;
  const server = http.createServer((req, res) => {
    const status = statuses[n++] ?? 200;
    res.writeHead(status, status === 200 ? {} : extraHeaders);
    res.end(status === 200 ? "ok" : "fail");
  });
  return {
    get calls() { return n; },
    start: () => new Promise((r) => server.listen(0, "127.0.0.1", () => r(`http://127.0.0.1:${server.address().port}`))),
    stop: () => new Promise((r) => (server.closeAllConnections(), server.close(r))),
  };
}
const RETRY_STATUS = new Set([408, 425, 429, 500, 502, 503, 504]);
const IDEMPOTENT = new Set(["GET", "HEAD", "PUT", "DELETE", "OPTIONS"]);

const sleep = (ms, signal) =>
  new Promise((resolve, reject) => {
    const t = setTimeout(resolve, ms);
    signal?.addEventListener("abort", () => (clearTimeout(t), reject(signal.reason)), { once: true });
  });

function retryAfterMs(res) {
  const h = res.headers.get("retry-after");
  if (!h) return null;
  if (/^\d+$/.test(h)) return Number(h) * 1000;                  // delta-seconds
  const date = Date.parse(h);                                      // HTTP-date
  return Number.isNaN(date) ? null : Math.max(0, date - Date.now());
}

async function fetchRetry(url, {
  retries = 3, baseMs = 200, maxMs = 5000, timeoutMs = 2000, signal, onRetry = () => {}, ...init
} = {}) {
  const method = (init.method ?? "GET").toUpperCase();
  const canRetry = IDEMPOTENT.has(method) || init.headers?.["idempotency-key"];
  for (let attempt = 0; ; attempt++) {
    const timeout = AbortSignal.timeout(timeoutMs);
    const sig = signal ? AbortSignal.any([signal, timeout]) : timeout;
    let delay, reason;
    try {
      const res = await fetch(url, { ...init, signal: sig });
      if (!RETRY_STATUS.has(res.status)) return res;               // success or a client error: not retried
      if (attempt >= retries || !canRetry) return res;             // out of attempts: hand the response back
      delay = retryAfterMs(res);
      reason = `HTTP ${res.status}`;
      await res.body?.cancel();                                    // free the connection
    } catch (e) {
      if (signal?.aborted) throw e;                                // the caller cancelled: stop at once
      if (attempt >= retries || !canRetry) throw e;
      reason = e.name;
    }
    // full jitter: random value in [0, min(maxMs, baseMs * 2^attempt)]
    delay ??= Math.random() * Math.min(maxMs, baseMs * 2 ** attempt);
    onRetry({ attempt: attempt + 1, reason, delay: Math.round(Math.min(delay, maxMs)) });
    await sleep(Math.min(delay, maxMs), signal);
  }
}

const log = [];
const s = flaky([503, 429, 200], { "retry-after": "0" });
const base = await s.start();
const res = await fetchRetry(base, { baseMs: 10, onRetry: (r) => log.push(`${r.reason} -> retry ${r.attempt}`) });
console.log(res.status, await res.text(), log, "calls:", s.calls);
await s.stop();

// 404 is a client error: no retry
const nf = flaky([404]);
const b2 = await nf.start();
console.log((await fetchRetry(b2)).status, "calls:", nf.calls);
await nf.stop();

// POST without an idempotency key: no retry
const po = flaky([503]);
const b3 = await po.start();
console.log((await fetchRetry(b3, { method: "POST", body: "x" })).status, "calls:", po.calls);
await po.stop();
```

```text
200 ok [ 'HTTP 503 -> retry 1', 'HTTP 429 -> retry 2' ] calls: 3
404 calls: 1
503 calls: 1
```

The result: 503 and 429 were retried, the third time 200; 404 is not retried; a POST without a key is not retried.

## What to retry

Retry temporary errors: 408, 425, 429, 500, 502, 503, 504 and network failures and timeouts. A retry will not fix client errors (400, 401, 403, 404). The body of a failed response is cancelled (`res.body.cancel()`) to release the connection. The method must be idempotent (GET, HEAD, PUT, DELETE, OPTIONS) or the request carries an idempotency key.

## Backoff with jitter

```js
// the upper bound of the random delay doubles with each attempt up to a cap
const bound = (attempt, baseMs = 200, maxMs = 5000) => Math.min(maxMs, baseMs * 2 ** attempt);
console.log([0, 1, 2, 3, 4, 5, 6].map((a) => bound(a)));
```

```text
[
   200,  400,  800,
  1600, 3200, 5000,
  5000
]
```

The upper bound of the random pause doubles with each attempt up to a cap. "Full jitter" takes a random value from 0 to that bound: clients that failed together do not retry together.

## Retry-After

```js
function retryAfterMs(h, now = Date.parse("2026-01-01T00:00:00Z")) {
  if (/^\d+$/.test(h)) return Number(h) * 1000;
  const date = Date.parse(h);
  return Number.isNaN(date) ? null : Math.max(0, date - now);
}
console.log(retryAfterMs("3"));
console.log(retryAfterMs("Thu, 01 Jan 2026 00:00:10 GMT"));
console.log(retryAfterMs("garbage"));
```

```text
3000
10000
null
```

The header holds a number of seconds or an HTTP date. If it is present, the server asks for exactly that pause; it is limited by the `maxMs` cap.

## Cancellation

```js
import http from "node:http";

// answers with the given statuses in order, then 200
function flaky(statuses, extraHeaders = {}) {
  let n = 0;
  const server = http.createServer((req, res) => {
    const status = statuses[n++] ?? 200;
    res.writeHead(status, status === 200 ? {} : extraHeaders);
    res.end(status === 200 ? "ok" : "fail");
  });
  return {
    get calls() { return n; },
    start: () => new Promise((r) => server.listen(0, "127.0.0.1", () => r(`http://127.0.0.1:${server.address().port}`))),
    stop: () => new Promise((r) => (server.closeAllConnections(), server.close(r))),
  };
}
const RETRY_STATUS = new Set([408, 425, 429, 500, 502, 503, 504]);
const IDEMPOTENT = new Set(["GET", "HEAD", "PUT", "DELETE", "OPTIONS"]);

const sleep = (ms, signal) =>
  new Promise((resolve, reject) => {
    const t = setTimeout(resolve, ms);
    signal?.addEventListener("abort", () => (clearTimeout(t), reject(signal.reason)), { once: true });
  });

function retryAfterMs(res) {
  const h = res.headers.get("retry-after");
  if (!h) return null;
  if (/^\d+$/.test(h)) return Number(h) * 1000;                  // delta-seconds
  const date = Date.parse(h);                                      // HTTP-date
  return Number.isNaN(date) ? null : Math.max(0, date - Date.now());
}

async function fetchRetry(url, {
  retries = 3, baseMs = 200, maxMs = 5000, timeoutMs = 2000, signal, onRetry = () => {}, ...init
} = {}) {
  const method = (init.method ?? "GET").toUpperCase();
  const canRetry = IDEMPOTENT.has(method) || init.headers?.["idempotency-key"];
  for (let attempt = 0; ; attempt++) {
    const timeout = AbortSignal.timeout(timeoutMs);
    const sig = signal ? AbortSignal.any([signal, timeout]) : timeout;
    let delay, reason;
    try {
      const res = await fetch(url, { ...init, signal: sig });
      if (!RETRY_STATUS.has(res.status)) return res;               // success or a client error: not retried
      if (attempt >= retries || !canRetry) return res;             // out of attempts: hand the response back
      delay = retryAfterMs(res);
      reason = `HTTP ${res.status}`;
      await res.body?.cancel();                                    // free the connection
    } catch (e) {
      if (signal?.aborted) throw e;                                // the caller cancelled: stop at once
      if (attempt >= retries || !canRetry) throw e;
      reason = e.name;
    }
    // full jitter: random value in [0, min(maxMs, baseMs * 2^attempt)]
    delay ??= Math.random() * Math.min(maxMs, baseMs * 2 ** attempt);
    onRetry({ attempt: attempt + 1, reason, delay: Math.round(Math.min(delay, maxMs)) });
    await sleep(Math.min(delay, maxMs), signal);
  }
}

const s = flaky([503, 503, 503, 503]);
const base = await s.start();
const ac = new AbortController();
setTimeout(() => ac.abort(new Error("user cancelled")), 150);
try {
  await fetchRetry(base, { signal: ac.signal, baseMs: 1000, retries: 5 });
} catch (e) {
  console.log(e.message, "calls:", s.calls);
}
await s.stop();
```

```text
user cancelled calls: 1
```

`AbortSignal.any` combines the user's cancel with the timeout of each attempt; cancelling interrupts both the request and the wait between attempts.

## Tests

```js
import { test } from "node:test";
import assert from "node:assert/strict";
import http from "node:http";
import { fetchRetry } from "./fetch-retry.mjs";

function flaky(statuses) {
  let n = 0;
  const server = http.createServer((req, res) => {
    const status = statuses[n++] ?? 200;
    res.writeHead(status).end("x");
  });
  return { server, get calls() { return n; } };
}

async function listen(server) {
  await new Promise((r) => server.listen(0, "127.0.0.1", r));
  return `http://127.0.0.1:${server.address().port}`;
}

test("retries 503 and then succeeds", async (t) => {
  const f = flaky([503, 503]);
  const base = await listen(f.server);
  t.after(() => (f.server.closeAllConnections(), f.server.close()));
  const res = await fetchRetry(base, { baseMs: 1 });
  assert.equal(res.status, 200);
  assert.equal(f.calls, 3);
});

test("does not retry 404", async (t) => {
  const f = flaky([404]);
  const base = await listen(f.server);
  t.after(() => (f.server.closeAllConnections(), f.server.close()));
  assert.equal((await fetchRetry(base)).status, 404);
  assert.equal(f.calls, 1);
});

test("returns the last response when attempts run out", async (t) => {
  const f = flaky([500, 500, 500, 500, 500]);
  const base = await listen(f.server);
  t.after(() => (f.server.closeAllConnections(), f.server.close()));
  const res = await fetchRetry(base, { retries: 2, baseMs: 1 });
  assert.equal(res.status, 500);
  assert.equal(f.calls, 3);
});
```

```console
$ node --test fetch-retry.test.mjs
✔ retries 503 and then succeeds
✔ does not retry 404
✔ returns the last response when attempts run out
ℹ tests 3
ℹ pass 3
ℹ fail 0
```

## Related materials

- [Basics](basics.en.md) · [Scale and edge cases](expert.en.md)
- [15 · Testing](../../modules/15-testing/overview.en.md)
- [Python: tenacity](../../../python/libraries/tenacity/overview.en.md)

## Sources

- [MDN: AbortSignal.any()](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal/any_static)
- [MDN: Retry-After](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Retry-After)
- [AWS: Exponential Backoff And Jitter](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
