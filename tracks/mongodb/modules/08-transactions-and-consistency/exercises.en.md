---
title: "Exercises: transactions and consistency"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
status: draft
updated: 2026-12-16
---

# Exercises: transactions and consistency

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A balance check

Transfer 200 only if there is enough money.

<details><summary>Hint</summary>

A condition in the filter and a result check.

</details>

<details><summary>Solution</summary>

```javascript
const r = accounts.updateOne({ _id: "a", balance: { $gte: 200 } }, { $inc: { balance: -200 } });
if (r.modifiedCount !== 1) { session.abortTransaction(); }
```

</details>

## 2. One document

How to avoid a transaction for a transfer within one customer?

<details><summary>Hint</summary>

The model.

</details>

<details><summary>Solution</summary>

Keep both accounts in the customer document: `{ $inc: { "main": -30, "savings": 30 } }` is atomic.

</details>

## 3. A reliable write

Which parameters to set for a payment?

<details><summary>Hint</summary>

Acknowledgement and journal.

</details>

<details><summary>Solution</summary>

`writeConcern: { w: "majority", j: true }` plus an idempotency key (a unique index).

</details>
