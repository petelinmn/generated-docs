---
title: "Fetch with retries: scale and edge cases"
lang: en
track: javascript
kind: recipe
doc: expert
slug: fetch-with-retry
part: 2
tags: [fetch,retry,backoff,timeout,idempotency,abort-signal]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Fetch with retries: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimal](basics.en.md) and [production solution](advanced.en.md). Version: Node.js 24.15.

## Reference

| Element | What it does |
|---|---|
| `res.ok` | `true` for statuses 200–299 |
| `AbortSignal.timeout(ms)` | a signal that fires after `ms`; the error is `TimeoutError` |
| `AbortSignal.any([...])` | combines signals: the first one fires |
| `AbortController.abort(reason)` | manual cancellation with a reason |
| `res.body.cancel()` | discards the response body |
| `Retry-After` | a pause in seconds or an HTTP date |
| Idempotent methods | GET, HEAD, PUT, DELETE, OPTIONS |
| Idempotency key | the `Idempotency-Key` header: the server returns the earlier result for a repeat |
| Statuses to retry | 408, 425, 429, 500, 502, 503, 504 |
| Solution parameters | `retries`, `baseMs`, `maxMs`, `timeoutMs`, `signal`, `onRetry` |

> ⚠️ Check: the `Idempotency-Key` header is not finally standardised: check the documentation of the specific API.

## Scale and limits

- **Retry storm:** with retries on several layers (client → gateway → service) the load multiplies: 3 attempts on each of three layers give up to 27 requests. Retry on one layer.
- **A circuit breaker** stops calls to a clearly failing service for a while and protects it from overload.
- **A retry budget**: limit the share of repeated requests, not only the attempts per request.
- **An overall deadline**: besides the per-attempt timeout set a limit for the whole operation.
- **Observability**: counters of attempts and reasons (`onRetry`) are needed for metrics.

## Gotchas

- **Duplicates on a POST retry:** the client gave up waiting while the server executed the request:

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
// why POST is not retried blindly: the server may have processed the first request
let created = 0;
const server = http.createServer((req, res) => {
  created++;
  setTimeout(() => res.end("created"), 300);                 // slow answer
});
await new Promise((r) => server.listen(0, "127.0.0.1", r));
const url = `http://127.0.0.1:${server.address().port}`;
for (let i = 0; i < 2; i++) {
  try {
    await fetch(url, { method: "POST", signal: AbortSignal.timeout(100) });
  } catch (e) {
    console.log("attempt", i + 1, e.name);
  }
}
await new Promise((r) => setTimeout(r, 50));
console.log("server created:", created);
server.closeAllConnections();
await new Promise((r) => server.close(r));
```

```text
attempt 1 TimeoutError
attempt 2 TimeoutError
server created: 2
```

The client got `TimeoutError` twice while the server executed two requests. A POST may be retried only with an idempotency key.

- **`fetch` does not throw on 5xx**: without a status check a "successful" retry may return an error.
- **An unclosed body** holds the connection: cancel it before a retry.
- **A timeout on the whole body:** `AbortSignal.timeout` limits reading the body as well, not only the headers.
- **A `Retry-After` in the past** gives a negative pause: clamp it at zero.

## Trade-offs and alternatives

- **Your own function** — transparent and dependency-free.
- **Libraries** (`p-retry`, `undici` with interceptors) — ready policies.
- **A service mesh and gateways** — retries outside the application code.

## Interview questions

<details><summary>1. Does `fetch` throw on status 500?</summary>

No: the promise rejects only on network failures and cancellation. HTTP errors must be checked via `res.ok`.

→ [basics](basics.en.md#checking-the-response)

</details>

<details><summary>2. How do you set a request timeout?</summary>

`fetch(url, { signal: AbortSignal.timeout(ms) })`; on expiry a `TimeoutError` is thrown.

→ [basics](basics.en.md#timeout)

</details>

<details><summary>3. Why jitter in retries?</summary>

Without randomness clients that failed together retry together and overload the server again; a random delay spreads them in time.

→ [advanced](advanced.en.md#backoff-with-jitter)

</details>

<details><summary>4. Which statuses are worth retrying?</summary>

Temporary ones: 408, 425, 429, 500, 502, 503, 504. A retry will not fix client errors (400, 401, 404).

→ [advanced](advanced.en.md#what-to-retry)

</details>

<details><summary>5. What is `Retry-After`?</summary>

A header in which the server tells the pause: a number of seconds or an HTTP date. The client should follow it.

→ [advanced](advanced.en.md#retry-after)

</details>

<details><summary>6. Why can't POST be retried blindly?</summary>

The first request may have succeeded while the response was lost: a retry creates a duplicate. An idempotency key is needed.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>7. Why `res.body.cancel()` before a retry?</summary>

An unused body holds the connection; cancelling releases it.

→ [advanced](advanced.en.md#what-to-retry)

</details>

<details><summary>8. How do you combine a user cancel and a timeout?</summary>

`AbortSignal.any([userSignal, AbortSignal.timeout(ms)])`.

→ [advanced](advanced.en.md#cancellation)

</details>

<details><summary>9. What is a retry storm?</summary>

A cascade of retries on different layers that multiplies load on an already overloaded service. A cap on attempts, backoff and a circuit breaker help.

→ [expert](expert.en.md#scale-and-limits)

</details>

<details><summary>10. When does a retry hurt?</summary>

On permanent errors, on non-idempotent operations and on an overloaded server without backoff.

→ [expert](expert.en.md#scale-and-limits)

</details>


## Related materials

- [Advanced level](advanced.en.md)
- [Python: tenacity](../../../python/libraries/tenacity/overview.en.md)
- [C#: Polly](../../../csharp/libraries/polly/overview.en.md)

## Sources

- [MDN: Response.ok](https://developer.mozilla.org/en-US/docs/Web/API/Response/ok)
- [MDN: AbortSignal](https://developer.mozilla.org/en-US/docs/Web/API/AbortSignal)
- [RFC 9110: idempotent methods](https://www.rfc-editor.org/rfc/rfc9110#name-idempotent-methods)
