---
title: "09 · Reliability"
lang: en
track: rest
kind: module
doc: overview
slug: 09-reliability
part: 2
levels: [1, 2, 3, 4]
tags: [rest, idempotency, retries, rate-limiting, long-running-operations]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 09 · Reliability

🌐 [Русский](overview.ru.md) · **English**

## In short

The network loses responses, and the client does not know whether a request was performed. An API makes a retry safe with an **idempotency key**, protects itself with a **rate limit** (`429` and `Retry-After`), and accepts long work with `202`, exposing its status as a separate resource.

## Key ideas

- A timeout does not mean nothing happened.
- The client creates the key, one per intent, not per attempt.
- The server claims the key before doing the work.
- Retries use a growing pause with random jitter and are not endless.
- A long operation is a resource with a status.

## Minimal example

```text
POST /payments
Idempotency-Key: k-1
```

A retry with the same key returns the earlier payment instead of creating a second one.

## When to use it and when not

- ✅ A key — for a `POST` whose effect is costly to repeat.
- ✅ `202` — when work is longer than a reasonable timeout.
- ❌ No key is needed for `GET`, `PUT` and `DELETE`: they are idempotent by meaning.

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | idempotency key, `429`, `202` |
| [2. Advanced](advanced.en.md) | retries, limit algorithms, key storage |
| [3. Expert](expert.en.md) | pitfalls, IETF drafts, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [04 · Methods and status codes](../04-methods-and-status-codes/overview.en.md), [06 · Errors](../06-errors/overview.en.md)
- At the system level: [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
