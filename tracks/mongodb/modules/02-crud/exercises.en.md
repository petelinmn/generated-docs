---
title: "Exercises: cRUD"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
status: draft
updated: 2026-12-16
---

# Exercises: cRUD

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Tags

Add a tag without repeats and remove another.

<details><summary>Hint</summary>

`$addToSet`, `$pull`.

</details>

<details><summary>Solution</summary>

```javascript
db.users.updateOne({ _id: 1 }, { $addToSet: { tags: "vip" } })
db.users.updateOne({ _id: 1 }, { $pull: { tags: "admin" } })
```

</details>

## 2. A counter

Count page views, creating the document on the first hit.

<details><summary>Hint</summary>

Upsert and `$inc`.

</details>

<details><summary>Solution</summary>

```javascript
db.views.updateOne({ _id: "/home" }, { $inc: { n: 1 } }, { upsert: true })
```

</details>

## 3. A money transfer

Why do two `updateOne` calls not guarantee "all or nothing"?

<details><summary>Hint</summary>

Atomicity is per document.

</details>

<details><summary>Solution</summary>

A failure between them leaves a debit without a credit. A transaction is needed, or one document with both balances.

</details>
