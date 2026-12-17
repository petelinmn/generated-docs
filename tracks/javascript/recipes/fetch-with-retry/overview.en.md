---
title: "Recipe: fetch with retries"
lang: en
track: javascript
kind: recipe
doc: overview
slug: fetch-with-retry
part: 2
levels: [1, 2, 3, 4, 5]
tags: [fetch,retry,backoff,timeout,idempotency,abort-signal]
versions: "Node.js 24"
status: draft
updated: 2026-12-17
---

# Recipe: fetch with retries

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a reliable HTTP request from Node.js — status checking, a timeout, retries with exponential backoff and `Retry-After` support.

## In short

The network is unreliable: a server may answer 503, a connection may break. `fetch` does not throw on HTTP errors and without a timeout it may wait forever. So the request is wrapped: check `res.ok`, set a timeout, retry temporary failures with a growing random pause and do not retry what is dangerous to repeat.

## Key ideas

- `fetch` rejects only on a network error, the status must be checked by you.
- A timeout is `AbortSignal.timeout(ms)`.
- Retry temporary errors (5xx, 429) and only idempotent requests.
- Exponential backoff with jitter spreads retries in time.
- The server's `Retry-After` outranks your own pause.
- User cancellation interrupts both the request and the wait.
- The number of attempts is limited.

## Minimal solution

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

## When to use and when not

| Situation | Solution |
|---|---|
| Calling an external API with temporary failures | retries with backoff |
| A non-idempotent operation without a key | do not retry |
| A permanent error (404, 401) | do not retry |
| Many services and a shared policy | a library or a service mesh |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a minimal solution: checking `res.ok`, a timeout, a simple retry |
| [2. Advanced theory](advanced.en.md) | production-ready: backoff with jitter, `Retry-After`, idempotency, cancellation, tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript recipes/fetch-with-retry level 6` |

## Related materials

- [12 · Promises and async/await](../../modules/12-promises-and-async-await/overview.en.md)
- [21 · An HTTP service on Node.js](../../modules/21-http-service/overview.en.md)
- Analogues: [Python: tenacity](../../../python/libraries/tenacity/overview.en.md), [C#: Polly](../../../csharp/libraries/polly/overview.en.md), [C#: a resilient HTTP client](../../../csharp/recipes/http-client-resilience/overview.en.md)
