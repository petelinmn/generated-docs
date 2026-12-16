---
title: "Упражнения: моделирование данных"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
status: draft
updated: 2026-12-16
---

# Упражнения: моделирование данных

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Блог

Спроектируйте статьи с комментариями (их тысячи).

<details><summary>Подсказка</summary>

Subset.

</details>

<details><summary>Решение</summary>

```javascript
// posts: last comments + counter; comments: separate collection with postId index
{ _id: 1, title: "…", lastComments: [/* 3 */], commentCount: 1204 }
```

</details>

## 2. Заказ

Что вложить и на что ссылаться в заказе?

<details><summary>Подсказка</summary>

История против текущего.

</details>

<details><summary>Решение</summary>

Позиции, цену и название вложить (история); на товар и покупателя ссылаться по id.

</details>

## 3. Счётчики

Ведите число и сумму заказов покупателя.

<details><summary>Подсказка</summary>

`$inc`.

</details>

<details><summary>Решение</summary>

```javascript
db.customers.updateOne({ _id: 7 }, { $inc: { orders: 1, spent: 30 } })
```

</details>
