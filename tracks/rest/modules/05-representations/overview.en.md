---
title: "05 · Representations"
lang: en
track: rest
kind: module
doc: overview
slug: 05-representations
part: 1
levels: [1, 2, 3, 4]
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 05 · Representations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A client does not receive the resource itself — it receives its **representation**: a set of bytes in a certain format. One order can be returned as JSON or CSV, and the parties agree on the format with headers. Inside JSON there are traps of its own: large numbers, money, dates and the difference between "the field is absent" and `null`.

## Key ideas

- `Content-Type` names the body format, `Accept` the desired response format.
- No suitable format — `406`.
- A response depending on `Accept` declares `Vary: Accept`.
- Large identifiers are sent as strings.
- Money is not a binary fraction: minor units or a string, and always with a currency.
- A point in time is an RFC 3339 string with a time zone.
- Field names and the rules for `null` are the same across the API.

## Minimal example

```text
GET /orders/1 HTTP/1.1
Accept: application/json

{"id": "9007199254740993", "createdAt": "2026-12-31T09:30:00Z",
 "total": {"amount": "1290.00", "currency": "RUB"}, "comment": null}
```

## When to use and when not

- ✅ Format negotiation — when clients really have different needs: JSON for an application, CSV for an export.
- ❌ Do not support XML "just in case": every format has to be tested.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `Accept`, `406`, numbers, money, dates in JSON |
| [2. Advanced](advanced.en.md) | `q`, compression, language, response envelopes, schemas |
| [3. Expert](expert.en.md) | choosing a format by the rules, JSON gotchas, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [04 · Methods and status codes](../04-methods-and-status-codes/overview.en.md)
- A binary format with a contract: [gRPC and Protocol Buffers](../../../grpc-and-protobuf/overview.en.md)
- Next: [06 · Errors](../06-errors/overview.en.md)
