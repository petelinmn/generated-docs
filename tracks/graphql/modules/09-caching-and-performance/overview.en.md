---
title: "Caching and performance"
lang: en
track: graphql
kind: module
doc: overview
slug: 09-caching-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Caching and performance

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A single `POST` address defeats ordinary HTTP caching, so caching happens at several levels and queries are sent by hash.

## Key ideas

- Parsing and validation can be cached by text.
- A persisted query sends a hash instead of text.
- A client caches objects by type and `id`.
- Measure first, optimise second.

## Minimal example

```json
{ "extensions": { "persistedQuery": { "version": 1, "sha256Hash": "…" } } }
```

## When you need it

- ✅ Noticeable load and repeating queries.
- ❌ Caching before measuring and without invalidation rules.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | cache levels, a parse cache, persisted queries |
| [2. Advanced](advanced.en.md) | HTTP GET and CDN, client cache |
| [3. Expert](expert.en.md) | invalidation, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 09-caching-and-performance level 5` |
| 6. Tests | not generated yet — `/learn graphql 09-caching-and-performance level 6` |

## Related materials

- Before: [05](../05-n-plus-one-and-dataloader/overview.en.md)
- Next: [10 · Federation](../10-federation-and-evolution/overview.en.md)
- [Redis](../../../redis/overview.en.md), [Web platform](../../../web-platform/overview.en.md)
