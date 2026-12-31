---
title: "09 · Reliability: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 09-reliability
part: 2
tags: [rest, idempotency, retries, rate-limiting, long-running-operations]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 09 · Reliability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Retry rules

| What happened | Retry |
|---|---|
| timeout, broken connection | an idempotent method or a request with a key |
| `429`, `503` | after `Retry-After` |
| `502`, `504` | as for a timeout: the outcome is unknown |
| `400`, `401`, `403`, `404`, `422` | no: fix first |
| `409` for a busy key | later with the same key |

**Exponential backoff with jitter**: a random number from 0 to `base * 2^n`, capped. Jitter keeps a thousand clients from coming back at once. A **retry budget** limits their share, otherwise an overloaded service is finished off by retries. Retries at every layer multiply: three layers with three attempts give 27 requests.

## Storing keys

- A key is bound to a client and an operation, so another client's key cannot return another client's response.
- Recording the key and changing data happen in one transaction; a unique index settles the race.
- The retention period is defined and documented, for example a day.
- A hash is kept for comparing bodies.
- If the work never started (a bad request), the key is released.

A call to an external payment gateway is not part of the transaction. It receives its own idempotency key, and unfinished records are resolved by a background job.

## Limit algorithms

| Algorithm | Property |
|---|---|
| Fixed window | simple; lets a double portion through at window boundaries |
| Sliding window | more precise, more expensive |
| Token bucket | an average rate plus an allowed burst |
| Leaky bucket | smooths the flow |

With several servers the counters live in shared storage, for example Redis, or in a gateway. The `RateLimit` and `RateLimit-Policy` fields that report the remaining quota are still an IETF draft; non-standard `X-RateLimit-*` headers are also common.

`429` means the client exceeded its limit; `503` means the server cannot serve anyone.

## The operation resource

```json
{"status": "failed", "error": {"type": "https://api.tea.example/problems/export-too-large", "title": "Export too large", "status": 422}}
```

- The states are finite and documented: `running`, `succeeded`, `failed`, `cancelled`.
- The `GET` of an operation answers `200` even when the work failed: the status request succeeded.
- Cancellation is `DELETE` or a `cancel` action, if the work allows it.
- The client knows how long the result is kept.

## Best practices

- Every call has a timeout.
- The client keeps the key until it gets a final response.
- Limits are described in the documentation.
- The work queue is bounded; overflow is a fast rejection.

## Common mistakes

- ❌ The key lives in the memory of one of several servers → ✅ shared storage.
- ❌ Checking and inserting the key separately → ✅ one atomic operation.
- ❌ Polling every 100 ms → ✅ respect `Retry-After`.

## Related materials

- [Microservice resilience](../../../microservices/modules/06-resilience/overview.en.md)

## Sources

- [IETF draft: Idempotency-Key](https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/)
- [IETF draft: RateLimit header fields](https://datatracker.ietf.org/doc/draft-ietf-httpapi-ratelimit-headers/)
- [RFC 9110: Retry-After](https://www.rfc-editor.org/rfc/rfc9110.html#name-retry-after)
