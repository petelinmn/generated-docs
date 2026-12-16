---
title: "Exercises: indexes"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
status: draft
updated: 2026-12-16
---

# Exercises: indexes

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. An index for a query

Suggest an index for `find({status}).sort({total:-1})`.

<details><summary>Hint</summary>

E then S.

</details>

<details><summary>Solution</summary>

```javascript
db.orders.createIndex({ status: 1, total: -1 })
```

</details>

## 2. Covering

Make `find({status:"new"}, {_id:0, user:1})` covered.

<details><summary>Hint</summary>

Both fields in the index.

</details>

<details><summary>Solution</summary>

```javascript
db.orders.createIndex({ status: 1, user: 1 })
```

</details>

## 3. An extra index

There are `{a:1}` and `{a:1,b:1}`. What to remove?

<details><summary>Hint</summary>

A prefix.

</details>

<details><summary>Solution</summary>

Usually `{a:1}`: the compound one replaces it by prefix (unless the first has special properties such as unique).

</details>
