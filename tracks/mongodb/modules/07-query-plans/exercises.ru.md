---
title: "Упражнения: планы запросов"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
status: draft
updated: 2026-12-16
---

# Упражнения: планы запросов

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Диагноз

keys 10000, returned 3. Что вероятно?

<details><summary>Подсказка</summary>

Порядок полей.

</details>

<details><summary>Решение</summary>

Индекс начинается с неселективного поля или диапазона; перестройте по ESR.

</details>

## 2. Сортировка

Уберите `SORT` из `find({city:"c1"}).sort({total:1})`.

<details><summary>Подсказка</summary>

Составной индекс.

</details>

<details><summary>Решение</summary>

```javascript
db.orders.createIndex({ city: 1, total: 1 })
```

</details>

## 3. Профиль

Найдите самые долгие запросы из `system.profile`.

<details><summary>Подсказка</summary>

Сортировка по `millis`.

</details>

<details><summary>Решение</summary>

```javascript
db.system.profile.find().sort({ millis: -1 }).limit(5)
```

</details>
