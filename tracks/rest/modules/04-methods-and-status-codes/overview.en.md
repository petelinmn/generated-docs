---
title: "04 · Methods and status codes"
lang: en
track: rest
kind: module
doc: overview
slug: 04-methods-and-status-codes
part: 1
levels: [1, 2, 3, 4]
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 04 · Methods and status codes

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Once resources and addresses are chosen, two questions remain for every operation: which method calls it and which code answers. The method decides whether the request can be repeated and what it must contain, the code decides what the client does next. Changes are the hardest part: `PUT` replaces a resource as a whole, `PATCH` only what is named.

## Key ideas

- `PUT` sends the complete new state; repeating it changes nothing.
- `PATCH` sends changes; their format is set by the content type.
- JSON Merge Patch is simple: a field is replaced, `null` removes it.
- `PUT` to a new address may create a resource: then `201`.
- A code is chosen by what the client should do next.
- Data has to be validated both on replacement and on partial change.

## Minimal example

```text
PATCH /products/1 HTTP/1.1
Content-Type: application/merge-patch+json

{"price": 500, "note": null}
```

## When to use and when not

- ✅ `PUT` — the client knows the address and the whole state.
- ✅ `PATCH` — the resource is large, a part of it changes.
- ❌ `PATCH` instead of a command with its own rules ("pay") — a subresource is better.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `PUT`, `PATCH`, `DELETE`, choosing a code |
| [2. Advanced](advanced.en.md) | `If-Match`, `202`, arrays, JSON Patch |
| [3. Expert](expert.en.md) | the Merge Patch algorithm, gotchas, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [01 · HTTP for APIs](../01-http-basics/overview.en.md), [03 · Resources and URIs](../03-resource-modeling/overview.en.md)
- Next: [05 · Representations](../05-representations/overview.en.md)
