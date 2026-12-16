---
title: "Упражнения: aggregation pipeline"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 06-aggregation
part: 2
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
status: draft
updated: 2026-12-16
---

# Упражнения: aggregation pipeline

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Топ товаров

Посчитайте проданное количество по sku по убыванию.

<details><summary>Подсказка</summary>

`$unwind`, `$group`.

</details>

<details><summary>Решение</summary>

```javascript
db.sales.aggregate([{ $unwind: "$items" }, { $group: { _id: "$items.sku", qty: { $sum: "$items.qty" } } }, { $sort: { qty: -1 } }])
```

</details>

## 2. HAVING

Оставьте регионы с выручкой больше 1000.

<details><summary>Подсказка</summary>

`$match` после `$group`.

</details>

<details><summary>Решение</summary>

```javascript
[{ $unwind: "$items" }, { $group: { _id: "$region", revenue: { $sum: { $multiply: ["$items.qty", "$items.price"] } } } }, { $match: { revenue: { $gt: 1000 } } }]
```

</details>

## 3. Индекс для lookup

Что индексировать для `$lookup` из posts в authors по `_id`?

<details><summary>Подсказка</summary>

Уже есть.

</details>

<details><summary>Решение</summary>

`_id` индексирован всегда; для поиска по другому полю создайте индекс на нём в присоединяемой коллекции.

</details>
