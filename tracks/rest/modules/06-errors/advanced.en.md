---
title: "06 · Errors: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 06-errors
part: 2
tags: [rest, problem-details, validation, error-handling]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 06 · Errors: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## A catalogue of problem types

`type` is part of the contract. For each type one describes: the URI, `title`, the status code, additional fields and what the client should do. The URI should preferably lead to a page with this description, but a client is not obliged to and should not fetch it while handling.

| `type` | Code | Client action |
|---|---|---|
| `.../validation` | `422` | show the errors at the fields |
| `.../out-of-stock` | `409` | offer a smaller quantity |
| `.../rate-limited` | `429` | wait for `Retry-After` |

A new type is introduced when a client must behave differently. A separate type for every message is useless.

## What may be retried

| Response | Retry unchanged | Condition |
|---|---|---|
| `408`, `429`, `502`, `503`, `504` | usually yes | with a pause; for `POST`, with an idempotency key |
| `500` | with care | unknown whether the action was performed |
| other `4xx` | no | change the request first |

`Retry-After` in a response sets the pause in seconds or as a date.

## What not to reveal

- SQL text, file paths, library versions, stack traces.
- The existence of someone else's object: `404` is often answered instead of `403`.
- What exactly is wrong at login: "wrong login or password", not "no such user".

## Localization

`title` and `detail` are for people; they may be translated by `Accept-Language`. `type` and field codes are not translated. If the client interface words messages itself, the type and data are enough for it.

## One point of conversion

Errors are turned into a response in one place — a top-level handler or middleware. Domain code raises its own exceptions and knows nothing about HTTP. The learning server simplifies this: `Problem` carries the status itself.

```mermaid
flowchart LR
  D["domain code"] -->|"exception"| H["one error handler"] -->|"problem+json"| C["client"]
  F["framework errors: 404, 405, 415"] --> H
```

## Best practices

- Check `type` and `status` in tests, not texts.
- Write `traceId` to the log and to the response.
- Describe errors in OpenAPI along with successful responses.
- Do not change the meaning of an existing `type`.

## Common mistakes

- ❌ `status` in the body differs from the response code → ✅ build both from one value.
- ❌ All errors are `400` → ✅ distinguish `401`, `403`, `404`, `409`, `422`, `429`.
- ❌ A proxy error arrives as HTML and the client crashes → ✅ the client checks `Content-Type`.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457.html)
- [RFC 9110: Retry-After](https://www.rfc-editor.org/rfc/rfc9110.html#name-retry-after)
