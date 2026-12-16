---
title: "Упражнения: индексы"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
status: draft
updated: 2026-12-16
---

# Упражнения: индексы

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Индекс под запрос

Предложите индекс для `find({status}).sort({total:-1})`.

<details><summary>Подсказка</summary>

E затем S.

</details>

<details><summary>Решение</summary>

```javascript
db.orders.createIndex({ status: 1, total: -1 })
```

</details>

## 2. Покрытие

Сделайте покрывающим запрос `find({status:"new"}, {_id:0, user:1})`.

<details><summary>Подсказка</summary>

Оба поля в индексе.

</details>

<details><summary>Решение</summary>

```javascript
db.orders.createIndex({ status: 1, user: 1 })
```

</details>

## 3. Лишний индекс

Есть `{a:1}` и `{a:1,b:1}`. Что убрать?

<details><summary>Подсказка</summary>

Префикс.

</details>

<details><summary>Решение</summary>

Обычно `{a:1}`: составной заменяет его по префиксу (если у первого нет особых свойств, например unique).

</details>
