---
title: "Exercises: query plans"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
status: draft
updated: 2026-12-16
---

# Exercises: query plans

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A diagnosis

keys 10000, returned 3. What is likely?

<details><summary>Hint</summary>

Field order.

</details>

<details><summary>Solution</summary>

The index starts with a non-selective field or a range; rebuild it by ESR.

</details>

## 2. Sorting

Remove `SORT` from `find({city:"c1"}).sort({total:1})`.

<details><summary>Hint</summary>

A compound index.

</details>

<details><summary>Solution</summary>

```javascript
db.orders.createIndex({ city: 1, total: 1 })
```

</details>

## 3. A profile

Find the longest queries in `system.profile`.

<details><summary>Hint</summary>

Sort by `millis`.

</details>

<details><summary>Solution</summary>

```javascript
db.system.profile.find().sort({ millis: -1 }).limit(5)
```

</details>
