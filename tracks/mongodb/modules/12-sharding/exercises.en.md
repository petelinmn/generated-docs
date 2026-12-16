---
title: "Exercises: sharding"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
status: draft
updated: 2026-12-16
---

# Exercises: sharding

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A key for orders

Choose a key for orders read by customer.

<details><summary>Hint</summary>

Cardinality and queries.

</details>

<details><summary>Solution</summary>

`{ customerId: "hashed" }` or `{ customerId: 1, _id: 1 }`: queries are targeted, inserts of different customers spread.

</details>

## 2. A check

How to make sure a query is targeted?

<details><summary>Hint</summary>

explain.

</details>

<details><summary>Solution</summary>

```javascript
db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.stage  // SINGLE_SHARD
```

</details>

## 3. A hot shard

The key is `{createdAt:1}`. What to change?

<details><summary>Hint</summary>

Monotonicity.

</details>

<details><summary>Solution</summary>

A compound key with a spreading prefix such as `{ customerId: 1, createdAt: 1 }`, or hashed.

</details>
