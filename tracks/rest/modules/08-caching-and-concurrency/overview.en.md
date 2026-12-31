---
title: "08 · Caching and concurrency"
lang: en
track: rest
kind: module
doc: overview
slug: 08-caching-and-concurrency
part: 2
levels: [1, 2, 3, 4]
tags: [rest, http-caching, etag, conditional-requests, optimistic-locking]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 08 · Caching and concurrency

🌐 [Русский](overview.ru.md) · **English**

## In short

`ETag` is a version mark of a representation. With it a client asks "has it changed?" and gets `304` without a body, and on writing says "change it only if it is still this version" and does not overwrite someone else's edit. `Cache-Control` allows not asking at all while the copy is fresh.

## Key ideas

- A fresh copy is used without a request, a stale one is revalidated.
- `If-None-Match` saves traffic on reads.
- `If-Match` protects against a **lost update**.
- A mismatch is `412`, a missing required condition is `428`.
- Check and write on the server are one indivisible action.

## Minimal example

```text
PUT /products/1
If-Match: "5c4e55cb"

HTTP/1.1 412 Precondition Failed
```

## When to use it and when not

- ✅ Caching — for resources read often and changed rarely.
- ✅ `If-Match` — where several clients edit one resource.
- ❌ Stock levels or balances must not be cached for long.

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | freshness, `304`, `If-Match`, `412` |
| [2. Advanced](advanced.en.md) | directives, `Vary`, invalidation, locks |
| [3. Expert](expert.en.md) | strong and weak tags, pitfalls |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- Prerequisites: [02 · REST constraints](../02-rest-constraints/overview.en.md), [07 · Collections](../07-collections/overview.en.md)
- At the system level: [Caching](../../../system-design/modules/03-caching/overview.en.md)
