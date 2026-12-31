---
title: "09 · Reliability: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 09-reliability
part: 2
tags: [rest, idempotency, retries, rate-limiting, long-running-operations]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 09 · Reliability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [04 · Methods and status codes](../04-methods-and-status-codes/basics.en.md), [06 · Errors](../06-errors/basics.en.md) · **Time:** ~1 h

## What this module is about

A buyer pressed "Pay", the connection dropped, the app showed a timeout. Was the money taken? Retrying is dangerous, and so is not retrying. The [module on methods](../04-methods-and-status-codes/basics.en.md) showed that `POST` is not idempotent. By the end the reader can make a payment retry safe, limit requests that are too frequent and shape long work.

## Setup

Save the server to `shop.py` and run `python shop.py`:

```python
import json
import threading
import time
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

payments = []
seen = {}  # idempotency key -> (request body, response body or None while running)
exports = {}  # operation id -> number of polls
tokens = {}  # client -> (tokens left, time of last refill)
lock = threading.Lock()
CAPACITY, REFILL_SECONDS = 3, 10


def take_token(client):
    """Token bucket: returns 0 when allowed, else seconds to wait."""
    now = time.monotonic()
    with lock:
        left, since = tokens.get(client, (CAPACITY, now))
        gained = int((now - since) // REFILL_SECONDS)
        if gained:
            left, since = min(CAPACITY, left + gained), since + gained * REFILL_SECONDS
        if left == 0:
            return max(1, round(since + REFILL_SECONDS - now))
        tokens[client] = (left - 1, since)
        return 0


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body, headers=()):
        data = json.dumps(body).encode()
        self.send_response(status)
        media = "application/problem+json" if status >= 400 else "application/json"
        self.send_header("Content-Type", media)
        self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def problem(self, status, title, headers=()):
        self.reply(status, {"title": title, "status": status}, headers)

    def do_POST(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0))).decode()
        if self.path == "/payments":
            self.pay(raw)
        elif self.path == "/exports":
            number = str(len(exports) + 1)
            exports[number] = 0
            self.reply(202, {"status": "running"}, [("Location", "/operations/" + number), ("Retry-After", "1")])
        else:
            self.problem(404, "Not Found")

    def pay(self, raw):
        key = self.headers.get("Idempotency-Key")
        if not key:
            return self.problem(400, "Idempotency-Key is required")
        with lock:  # claim the key before doing the work
            previous = seen.get(key)
            if previous is None:
                seen[key] = (raw, None)
        if previous:
            body, result = previous
            if body != raw:
                return self.problem(422, "Key was used with another request")
            if result is None:
                return self.problem(409, "The first request is still running")
            return self.reply(201, result)
        time.sleep(float(self.headers.get("X-Delay", 0)))  # a slow payment provider
        payment = {"id": len(payments) + 1, **json.loads(raw)}
        payments.append(payment)
        seen[key] = (raw, payment)
        self.reply(201, payment)

    def do_GET(self):
        if self.path == "/payments":
            wait = take_token(self.headers.get("X-Client", "anonymous"))
            if wait:
                return self.problem(429, "Too Many Requests", [("Retry-After", str(wait))])
            return self.reply(200, {"items": payments})
        number = self.path.removeprefix("/operations/")
        if number not in exports:
            return self.problem(404, "Not Found")
        exports[number] += 1
        if exports[number] < 2:
            return self.reply(200, {"status": "running"}, [("Retry-After", "1")])
        self.reply(200, {"status": "succeeded", "result": "/files/" + number + ".csv"})


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The `Server` and `Date` headers are omitted from the outputs.

## The model: a ticket number

Calling a bank a second time, you give the ticket number: the operator finds it and does not open a new one. An **idempotency key** is such a number, which the client makes up in advance, before the first attempt.

```mermaid
flowchart TD
  R["POST with key"] --> Q{"key known?"}
  Q -->|"no"| W["claim key, do the work, store the result"]
  Q -->|"yes, other body"| E["422"]
  Q -->|"yes, still running"| C["409"]
  Q -->|"yes, done"| S["return stored result"]
```

## A payment and its retry

Without a key the training server does not accept a payment:

```bash
curl -i -X POST http://127.0.0.1:8765/payments -d '{"order":17,"amount":1400}'
```

```text
HTTP/1.1 400 Bad Request

{"title": "Idempotency-Key is required", "status": 400}
```

Now with a key, and run the same command once more — as if the response had been lost:

```bash
curl -i -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-1' -d '{"order":17,"amount":1400}'
```

```text
HTTP/1.1 201 Created
Content-Type: application/json
Content-Length: 38

{"id": 1, "order": 17, "amount": 1400}
```

Both times the payment with `id` 1 arrives: the second time the server returned the stored response and took no money. `k-1` is used for brevity; a real client generates a random UUID and saves it together with the order.

The same key with another amount is no longer a retry:

```bash
curl -i -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-1' -d '{"order":17,"amount":9900}'
```

```text
HTTP/1.1 422 Unprocessable Content

{"title": "Key was used with another request", "status": 422}
```

## A retry while the first is still running

The `X-Delay` header of the training server imitates a slow payment gateway:

```bash
curl -s -o /dev/null -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-2' -H 'X-Delay: 2' -d '{"order":18,"amount":500}' &
sleep 0.5
curl -i -X POST http://127.0.0.1:8765/payments -H 'Idempotency-Key: k-2' -d '{"order":18,"amount":500}'
```

```text
HTTP/1.1 409 Conflict

{"title": "The first request is still running", "status": 409}
```

The key is claimed **before** the work starts, inside `lock`. If it were recorded after the payment, two simultaneous requests would both pass the check.

## A rate limit

A client stuck in a loop can bring an API down. **Rate limiting** answers excess requests with `429`. The server gives each client three requests and returns one every 10 seconds. Run this four times in a row:

```bash
curl -i http://127.0.0.1:8765/payments -H 'X-Client: app'
```

The first three responses are `200`, the fourth:

```text
HTTP/1.1 429 Too Many Requests
Content-Type: application/problem+json
Content-Length: 45
Retry-After: 10

{"title": "Too Many Requests", "status": 429}
```

`Retry-After` says after how many seconds to try again. The client `other` gets `200` at the same moment: counters are separate. `X-Client` is a simplification; a real API tells clients apart by a verified [identity](../../../identity/overview.en.md), not by a header anyone can invent.

## A long operation

Exporting a report takes minutes — there is no point keeping the connection open:

```bash
curl -i -X POST http://127.0.0.1:8765/exports
curl -i http://127.0.0.1:8765/operations/1
curl -i http://127.0.0.1:8765/operations/1
```

```text
HTTP/1.1 202 Accepted
Location: /operations/1
Retry-After: 1

{"status": "running"}
```

```text
{"status": "running"}
{"status": "succeeded", "result": "/files/1.csv"}
```

`202 Accepted` means "accepted, not yet done". `Location` points to the **operation** resource that the client polls. The training server considers the work finished from the second poll.

## When to use what

| Technique | Fits | Alternative |
|---|---|---|
| Idempotency key | payments, orders, emails | `PUT` to an address chosen by the client |
| `429` + `Retry-After` | protection from bursts and greedy clients | a queue that rejects on overflow |
| `202` + polling | minutes and hours | a [webhook](../13-events-and-webhooks/basics.en.md) on completion |
| An ordinary synchronous response | fractions of a second | — |

## Try it yourself

<details>
<summary>Restart the server and repeat the payment with k-1. What happens?</summary>

A new payment is created: keys live in process memory. A real API keeps them in a database.

</details>

<details>
<summary>Wait 10 seconds after 429 and request twice.</summary>

The first request passes, the second gets `429` again: one allowed request came back.

</details>

<details>
<summary>Request /operations/99.</summary>

`404`: there is no such operation.

</details>

## Beginner mistakes

- ❌ A new key for every attempt → ✅ one per intent.
- ❌ Retrying at once and endlessly → ✅ a pause, jitter, a bound.
- ❌ `200` and a response five minutes later → ✅ `202` and a status.
- ❌ `429` without `Retry-After` → ✅ say when to come back.

## Summary

- After a timeout the outcome is unknown.
- A key makes `POST` safe to retry; the server claims it in advance.
- The same key with another body is an error.
- `429` limits the rate, `202` separates accepting work from doing it.

**Next:** the server trusts the `X-Client` header and gives all payments to anyone. Authentication and access to other people's objects are in module [10 · Security](../10-security/basics.en.md).

## Related materials

- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/basics.en.md)

## Sources

- [IETF draft: Idempotency-Key](https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/)
- [RFC 6585: 429 Too Many Requests](https://www.rfc-editor.org/rfc/rfc6585.html#section-4)
- [RFC 9110: 202 Accepted](https://www.rfc-editor.org/rfc/rfc9110.html#name-202-accepted)
