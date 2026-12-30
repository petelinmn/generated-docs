---
title: "Exercises: Queries and mutations"
lang: en
track: graphql
kind: module
doc: exercises
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: Queries and mutations

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A default variable

**Task:** query an order with `$id: ID! = "1"`.

**Expected result:** without variables order 1 arrives.

<details><summary>Hint</summary>

A value in the declaration.

</details>

<details><summary>Solution</summary>

The default is written in the declaration; without variables the query uses it:

```graphql
query ($id: ID! = "1") { order(id: $id) { item } }
```

</details>

## 2. 🟡 Cancellation

**Task:** add `cancelOrder(id: ID!): OrderPayload!`.

**Expected result:** for a missing one — `userErrors`.

<details><summary>Hint</summary>

`orders.delete`.

</details>

<details><summary>Solution</summary>

```js
cancelOrder: ({ id }) => {
  const order = orders.get(id);
  if (!order) return { order: null, userErrors: [{ field: 'id', message: 'no such order' }] };
  orders.delete(id);
  return { order, userErrors: [] };
},
```

</details>

## 3. 🔴 An idempotent order

**Task:** do not create a second order on a retry with the same key.

**Expected result:** the same `id`.

<details><summary>Hint</summary>

A `Map` key → result.

</details>

<details><summary>Solution</summary>

```js
const done = new Map();

// input OrderInput { item: String! quantity: Int! = 1 key: String! }
placeOrder: ({ input }) => {
  if (done.has(input.key)) return done.get(input.key);
  const order = { id: String(orders.size + 1), ...input };
  orders.set(order.id, order);
  const result = { order, userErrors: [] };
  done.set(input.key, result);
  return result;
},
```

</details>
