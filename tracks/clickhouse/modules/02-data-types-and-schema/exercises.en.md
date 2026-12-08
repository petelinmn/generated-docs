---
title: "Exercises: data types and schema"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Exercises: data types and schema

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Pick the types

**Task:** Create a `readings` table for sensor data: time (UTC), sensor number (up to 50,000), location (about 20 values), temperature with two decimals. Insert two rows and print the column types from `system.columns`.

**Expected result:**

```text
┌─name────────┬─type───────────────────┐
│ ts          │ DateTime('UTC')        │
│ sensor      │ UInt16                 │
│ place       │ LowCardinality(String) │
│ temperature │ Decimal(5, 2)          │
└─────────────┴────────────────────────┘
```

<details><summary>Hint</summary>

50,000 fits into `UInt16`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE readings
(
    ts          DateTime('UTC'),
    sensor      UInt16,
    place       LowCardinality(String),
    temperature Decimal(5, 2)
)
ENGINE = MergeTree
ORDER BY (sensor, ts);

INSERT INTO readings VALUES
    ('2026-12-08 10:00:00', 1, 'hall', 21.50),
    ('2026-12-08 10:01:00', 2, 'roof', -3.25);

SELECT name, type FROM system.columns
WHERE database = currentDatabase() AND table = 'readings'
ORDER BY position;
```

```text
┌─name────────┬─type───────────────────┐
│ ts          │ DateTime('UTC')        │
│ sensor      │ UInt16                 │
│ place       │ LowCardinality(String) │
│ temperature │ Decimal(5, 2)          │
└─────────────┴────────────────────────┘
```

`Decimal(5, 2)` holds values up to ±999.99.

</details>

## 2. 🟡 Labels and attributes

**Task:** For a products table with `tags Array(String)` and `attrs Map(String, String)` count how many products carry each tag and how many of those are red (`attrs['color'] = 'red'`).

**Expected result:**

```text
┌─tag─────┬─products─┬─red─┐
│ gift    │        2 │   1 │
│ kitchen │        2 │   1 │
└─────────┴──────────┴─────┘
```

<details><summary>Hint</summary>

`arrayJoin(tags)` in `SELECT` unfolds rows, then an ordinary `GROUP BY`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE products (name String, tags Array(String), attrs Map(String, String))
ENGINE = MergeTree ORDER BY name;

INSERT INTO products VALUES
    ('mug', ['kitchen', 'gift'], {'color': 'red'}),
    ('pan', ['kitchen'], {'color': 'black'}),
    ('card', ['gift'], {});

SELECT arrayJoin(tags) AS tag,
       count() AS products,
       countIf(attrs['color'] = 'red') AS red
FROM products
GROUP BY tag
ORDER BY tag;
```

```text
┌─tag─────┬─products─┬─red─┐
│ gift    │        2 │   1 │
│ kitchen │        2 │   1 │
└─────────┴──────────┴─────┘
```

For a product without a colour `attrs['color']` is an empty string, so it does not count as red.

</details>

## 3. 🔴 Compare codecs

**Task:** Load a million timestamps one second apart into two columns: without a codec and with `CODEC(DoubleDelta, ZSTD)`. Check that the second is more than 100 times smaller than the first.

**Expected result:**

```text
┌─more_than_100_times─┐
│                   1 │
└─────────────────────┘
```

<details><summary>Hint</summary>

`data_compressed_bytes` from `system.columns`; `maxIf(...) / maxIf(...)` gives the ratio in one query.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE clock
(
    id    UInt32,
    plain DateTime('UTC'),
    packed DateTime('UTC') CODEC(DoubleDelta, ZSTD)
)
ENGINE = MergeTree ORDER BY id;

INSERT INTO clock
SELECT number, toDateTime('2026-01-01 00:00:00', 'UTC') + number AS t, t
FROM numbers(1000000);

OPTIMIZE TABLE clock FINAL;

SELECT maxIf(data_compressed_bytes, name = 'plain')
       / maxIf(data_compressed_bytes, name = 'packed') > 100 AS more_than_100_times
FROM system.columns
WHERE database = currentDatabase() AND table = 'clock';
```

```text
┌─more_than_100_times─┐
│                   1 │
└─────────────────────┘
```

Time series with a constant step are the ideal case: the second differences are zero.

</details>
