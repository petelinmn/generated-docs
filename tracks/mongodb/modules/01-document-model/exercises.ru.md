---
title: "Упражнения: документная модель"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
status: draft
updated: 2026-12-16
---

# Упражнения: документная модель

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Документ заказа

Опишите заказ с покупателем и позициями одним документом.

<details><summary>Подсказка</summary>

Вложенный объект и массив.

</details>

<details><summary>Решение</summary>

```javascript
db.orders.insertOne({
  _id: 1,
  customer: { id: 7, name: "Ada" },
  lines: [{ sku: "M-1", qty: 2, price: NumberDecimal("7.50") }],
  status: "new"
})
```

</details>

## 2. Типы

Найдите документы, где `price` хранится не как `decimal`.

<details><summary>Подсказка</summary>

`$type` и `$not`.

</details>

<details><summary>Решение</summary>

```javascript
db.products.find({ price: { $exists: true, $not: { $type: "decimal" } } })
```

</details>

## 3. Null

Найдите только документы без поля `colour`.

<details><summary>Подсказка</summary>

`$exists`.

</details>

<details><summary>Решение</summary>

```javascript
db.products.find({ colour: { $exists: false } })
```

</details>
