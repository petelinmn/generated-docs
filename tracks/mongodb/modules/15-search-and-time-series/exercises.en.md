---
title: "Exercises: search and time series"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
status: draft
updated: 2026-12-16
---

# Exercises: search and time series

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Retention

Create a series kept for 30 days.

<details><summary>Hint</summary>

`expireAfterSeconds`.

</details>

<details><summary>Solution</summary>

```javascript
db.createCollection("metrics", { timeseries: { timeField: "at", metaField: "host" }, expireAfterSeconds: 2592000 })
```

</details>

## 2. Maximum

Find the maximum of every hour for sensor 1.

<details><summary>Hint</summary>

`$max`.

</details>

<details><summary>Solution</summary>

```javascript
db.temps.aggregate([{ $match: { "sensor.id": 1 } }, { $group: { _id: { $dateTrunc: { date: "$at", unit: "hour" } }, max: { $max: "$value" } } }])
```

</details>

## 3. Choosing a search

Product search with typos is needed. What to pick?

<details><summary>Hint</summary>

Atlas Search or an engine.

</details>

<details><summary>Solution</summary>

Atlas Search (fuzzy) or OpenSearch; the built-in text index does not handle typos.

</details>
