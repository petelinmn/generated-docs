---
title: "Exercises: aggregation pipeline"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
status: draft
updated: 2026-12-16
---

# Exercises: aggregation pipeline

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Top products

Count the quantity sold per sku, descending.

<details><summary>Hint</summary>

`$unwind`, `$group`.

</details>

<details><summary>Solution</summary>

```javascript
db.sales.aggregate([{ $unwind: "$items" }, { $group: { _id: "$items.sku", qty: { $sum: "$items.qty" } } }, { $sort: { qty: -1 } }])
```

</details>

## 2. HAVING

Keep regions with revenue above 1000.

<details><summary>Hint</summary>

`$match` after `$group`.

</details>

<details><summary>Solution</summary>

```javascript
[{ $unwind: "$items" }, { $group: { _id: "$region", revenue: { $sum: { $multiply: ["$items.qty", "$items.price"] } } } }, { $match: { revenue: { $gt: 1000 } } }]
```

</details>

## 3. An index for lookup

What to index for a `$lookup` from posts to authors by `_id`?

<details><summary>Hint</summary>

It exists.

</details>

<details><summary>Solution</summary>

`_id` is always indexed; for matching on another field create an index on it in the joined collection.

</details>
