---
title: "Subscriptions: expert"
lang: en
track: graphql
kind: module
doc: expert
slug: 08-subscriptions
part: 2
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Subscriptions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Two phases

First `subscribe` creates the source (the root field resolver), then every event is executed as a query over it.

## A specification restriction

A subscription operation may have one root field.

## Gotchas

- A connection token may expire while the subscription lives on.
- A DataLoader in a long subscription gathers a stale cache: create a context per event.
- Proxies cut "silent" connections: a ping is needed.
- The order of events from several sources is not guaranteed.

## Trade-offs

Freshness against the cost of persistent connections.

## Code review

Bad:

```js
orderChanged: (args) => bus.on('order', order => send(order))
```

Comments: not a stream, no filter or unsubscribe, handlers pile up.

Better: an async generator with a filter that ends and releases resources.

## Code review checklist

- Is there unsubscription?
- Is the bus shared between instances?
- Are rights checked per event?
- Is the number of subscriptions limited?

## Interview questions

**1. What is a subscription?**

<details><summary>Answer</summary>

A long-lived operation with a stream of responses.

</details>

**2. Does the specification fix transport?**

<details><summary>Answer</summary>

No.

</details>

**3. SSE versus WebSocket?**

<details><summary>Answer</summary>

One-way HTTP versus two-way.

</details>

**4. Is delivery guaranteed?**

<details><summary>Answer</summary>

No.

</details>

**5. How to scale?**

<details><summary>Answer</summary>

A shared bus.

</details>

**6. How many root fields?**

<details><summary>Answer</summary>

One.

</details>

**7. What on a break?**

<details><summary>Answer</summary>

Reconnect and re-read.

</details>

**8. Where do leaks come from?**

<details><summary>Answer</summary>

Handlers not removed.

</details>

**9. When is polling better?**

<details><summary>Answer</summary>

Rare changes.

</details>

**10. Where to filter?**

<details><summary>Answer</summary>

On the server, ideally by bus topic.

</details>

## Cheat sheet

- A subscription + re-reading state after a break.

## Related materials

- [Microservices](../../../microservices/overview.en.md)

## Sources

- [Spec: Subscription](https://spec.graphql.org/September2025/#sec-Subscription)
