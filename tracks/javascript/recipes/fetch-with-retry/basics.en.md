---
title: "Fetch with retries: minimal"
lang: en
track: javascript
kind: recipe
doc: basics
slug: fetch-with-retry
part: 2
tags: [fetch,retry,backoff,timeout,idempotency,abort-signal]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Fetch with retries: minimal

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Version: Node.js 24.15 (`fetch` from undici). The test "flaky" server answers with the given statuses in order, then 200; it starts on a free loopback port.

## Checking the response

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
const s = flaky([500]);
const base = await s.start();
const res = await fetch(base);
console.log(res.status, res.ok);            // fetch does not throw on HTTP errors
try {
  await fetch("http://127.0.0.1:1");        // nothing listens on port 1
} catch (e) {
  console.log(e.name, e.message);          // only network failures throw
}
await s.stop();
```

```text
500 false
TypeError fetch failed
```

`fetch` returned a response with status 500 without an exception, and an exception (`TypeError: fetch failed`) is thrown only on a network failure.

## Timeout

```js
import http from "node:http";
const server = http.createServer(() => {});               // never answers
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const url = `http://127.0.0.1:${server.address().port}`;
try {
  await fetch(url, { signal: AbortSignal.timeout(100) });
} catch (e) {
  console.log(e.name, e.message);
}
server.closeAllConnections();
await new Promise((r) => server.close(r));
```

```text
TimeoutError The operation was aborted due to timeout
```

Without `signal` a request to a hung server never completes.

## A simple retry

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
console.log(res.status, await res.text(), "calls:", s.calls);

const dead = flaky([500, 500, 500, 500]);
const base2 = await dead.start();
try {
  await fetchRetry(base2);
} catch (e) {
  console.log(e.message, "calls:", dead.calls);
}
await s.stop(); await dead.stop();
```

```text
200 ok calls: 3
HTTP 500 calls: 3
```

This is the minimum: up to three attempts, the error of the last attempt is rethrown. But it retries everything, without pauses and ignoring the kind of request — fixed at the [advanced level](advanced.en.md).

## Related materials

- [Advanced level](advanced.en.md)
- [12 · Promises and async/await](../../modules/12-promises-and-async-await/overview.en.md)

## Sources

- [MDN: fetch()](https://developer.mozilla.org/en-US/docs/Web/API/Window/fetch)
- [MDN: AbortSignal.timeout()](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal/timeout_static)
- [Node.js: fetch](https://nodejs.org/api/globals.html#fetch)
