---
title: "Exercises: data modeling"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
status: draft
updated: 2026-12-16
---

# Exercises: data modeling

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A blog

Design posts with comments (thousands of them).

<details><summary>Hint</summary>

Subset.

</details>

<details><summary>Solution</summary>

```javascript
// posts: last comments + counter; comments: separate collection with postId index
{ _id: 1, title: "…", lastComments: [/* 3 */], commentCount: 1204 }
```

</details>

## 2. An order

What to embed and what to reference in an order?

<details><summary>Hint</summary>

History against current.

</details>

<details><summary>Solution</summary>

Embed the lines, price and title (history); reference the product and customer by id.

</details>

## 3. Counters

Keep the number and sum of a customer orders.

<details><summary>Hint</summary>

`$inc`.

</details>

<details><summary>Solution</summary>

```javascript
db.customers.updateOne({ _id: 7 }, { $inc: { orders: 1, spent: 30 } })
```

</details>
