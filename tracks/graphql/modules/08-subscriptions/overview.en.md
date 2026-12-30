---
title: "Subscriptions"
lang: en
track: graphql
kind: module
doc: overview
slug: 08-subscriptions
part: 2
levels: [1, 2, 3, 4]
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Subscriptions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A subscription is a long-lived operation: the client describes fields once and the server sends a response per event.

## Key ideas

- The event source is an asynchronous stream.
- Every message has the shape of an ordinary response.
- The transport is chosen separately: WebSocket or SSE.
- A subscriber must be releasable.

## Minimal example

```graphql
subscription {
  orderChanged(id: "1") { status }
}
```

## When you need it

- ✅ Order status, chat, notifications.
- ❌ Data changing once a day: polling is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the subscription operation, an event stream, filtering, unsubscribing |
| [2. Advanced](advanced.en.md) | transports, scaling |
| [3. Expert](expert.en.md) | loss and ordering, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn graphql 08-subscriptions level 5` |
| 6. Tests | not generated yet — `/learn graphql 08-subscriptions level 6` |

## Related materials

- Before: [03](../03-queries-and-mutations/overview.en.md)
- Next: [09 · Caching](../09-caching-and-performance/overview.en.md)
- [Web platform](../../../web-platform/overview.en.md), [Redis](../../../redis/overview.en.md), [Kafka](../../../kafka/overview.en.md)
