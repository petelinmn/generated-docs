---
title: "Exercises: the document model"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
status: draft
updated: 2026-12-16
---

# Exercises: the document model

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. An order document

Describe an order with a customer and lines as one document.

<details><summary>Hint</summary>

A nested object and an array.

</details>

<details><summary>Solution</summary>

```javascript
db.orders.insertOne({
  _id: 1,
  customer: { id: 7, name: "Ada" },
  lines: [{ sku: "M-1", qty: 2, price: NumberDecimal("7.50") }],
  status: "new"
})
```

</details>

## 2. Types

Find documents where `price` is not stored as `decimal`.

<details><summary>Hint</summary>

`$type` and `$not`.

</details>

<details><summary>Solution</summary>

```javascript
db.products.find({ price: { $exists: true, $not: { $type: "decimal" } } })
```

</details>

## 3. Null

Find only the documents without the `colour` field.

<details><summary>Hint</summary>

`$exists`.

</details>

<details><summary>Solution</summary>

```javascript
db.products.find({ colour: { $exists: false } })
```

</details>
