---
title: "Exercises: Subscriptions"
lang: en
track: graphql
kind: module
doc: exercises
slug: 08-subscriptions
part: 2
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: Subscriptions

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Another end

**Task:** end the stream on `CANCELLED` too.

**Expected result:** the loop exits.

<details><summary>Hint</summary>

The `return` condition.

</details>

<details><summary>Solution</summary>

```js
if (['DELIVERED', 'CANCELLED'].includes(order.status)) return;
```

</details>

## 2. 🟡 Two subscribers

**Task:** subscribe twice and count handlers.

**Expected result:** 2 during, 0 after.

<details><summary>Hint</summary>

`bus.listenerCount`.

</details>

<details><summary>Solution</summary>

Create two streams with `subscribe`, read both with `Promise.all`; the counter is 2 while reading and 0 after the `DELIVERED` event.

</details>

## 3. 🔴 Topics

**Task:** publish to the topic `order:<id>`.

**Expected result:** no filter needed.

<details><summary>Hint</summary>

The event name.

</details>

<details><summary>Solution</summary>

```js
for await (const [order] of on(bus, `order:${id}`)) {
  yield { orderChanged: order };
  if (order.status === 'DELIVERED') return;
}
// publisher: bus.emit(`order:${order.id}`, order)
```

</details>
