---
title: "Упражнения: поиск и временные ряды"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
status: draft
updated: 2026-12-16
---

# Упражнения: поиск и временные ряды

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Срок

Создайте ряд с хранением 30 дней.

<details><summary>Подсказка</summary>

`expireAfterSeconds`.

</details>

<details><summary>Решение</summary>

```javascript
db.createCollection("metrics", { timeseries: { timeField: "at", metaField: "host" }, expireAfterSeconds: 2592000 })
```

</details>

## 2. Максимум

Найдите максимум за каждый час по датчику 1.

<details><summary>Подсказка</summary>

`$max`.

</details>

<details><summary>Решение</summary>

```javascript
db.temps.aggregate([{ $match: { "sensor.id": 1 } }, { $group: { _id: { $dateTrunc: { date: "$at", unit: "hour" } }, max: { $max: "$value" } } }])
```

</details>

## 3. Выбор поиска

Нужен поиск товаров с опечатками. Что выбрать?

<details><summary>Подсказка</summary>

Atlas Search или движок.

</details>

<details><summary>Решение</summary>

Atlas Search (fuzzy) или OpenSearch; встроенный text-индекс опечатки не обрабатывает.

</details>
