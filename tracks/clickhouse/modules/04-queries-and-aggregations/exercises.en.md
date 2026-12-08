---
title: "Exercises: queries and aggregations"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Exercises: queries and aggregations

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A report in one query

**Task:** Using the sales table of the module, print for every day: revenue, the number of mugs sold and the most expensive product sold that day.

**Expected result:**

```text
┌────────day─┬─revenue─┬─mugs─┬─most_expensive─┐
│ 2026-12-01 │      36 │    3 │ mug            │
│ 2026-12-02 │    24.5 │    1 │ mug            │
│ 2026-12-04 │     124 │    0 │ bag            │
└────────────┴─────────┴──────┴────────────────┘
```

<details><summary>Hint</summary>

`sumIf` and `argMax(product, price)`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE sales
(
    day     Date,
    city    LowCardinality(String),
    product LowCardinality(String),
    qty     UInt16,
    price   Decimal(10, 2)
)
ENGINE = MergeTree
ORDER BY (city, day);

INSERT INTO sales VALUES
    ('2026-12-01', 'Oslo', 'mug', 2, 12.50),
    ('2026-12-01', 'Riga', 'mug', 1, 11.00),
    ('2026-12-02', 'Oslo', 'pen', 10, 1.20),
    ('2026-12-02', 'Oslo', 'mug', 1, 12.50),
    ('2026-12-04', 'Riga', 'bag', 1, 40.00),
    ('2026-12-04', 'Oslo', 'bag', 2, 42.00);

SELECT day,
       sum(qty * price) AS revenue,
       sumIf(qty, product = 'mug') AS mugs,
       argMax(product, price) AS most_expensive
FROM sales
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─revenue─┬─mugs─┬─most_expensive─┐
│ 2026-12-01 │      36 │    3 │ mug            │
│ 2026-12-02 │    24.5 │    1 │ mug            │
│ 2026-12-04 │     124 │    0 │ bag            │
└────────────┴─────────┴──────┴────────────────┘
```

All three figures are computed in a single pass over the data.

</details>

## 2. 🟡 Shares of a total

**Task:** Print revenue per city and the share of each city in the total revenue as a percentage (one decimal).

**Expected result:**

```text
┌─city─┬─revenue─┬─share─┐
│ Oslo │   133.5 │  72.4 │
│ Riga │      51 │  27.6 │
└──────┴─────────┴───────┘
```

<details><summary>Hint</summary>

A window without `ORDER BY`, `sum(revenue) OVER ()`, puts the grand total next to every row.

</details>

<details><summary>Solution</summary>

```sql
SELECT city,
       sum(qty * price) AS revenue,
       round(100 * toFloat64(revenue) / toFloat64(sum(revenue) OVER ()), 1) AS share
FROM sales
GROUP BY city
ORDER BY revenue DESC;
```

```text
┌─city─┬─revenue─┬─share─┐
│ Oslo │   133.5 │  72.4 │
│ Riga │      51 │  27.6 │
└──────┴─────────┴───────┘
```

The window function runs after grouping, so it works on the computed sums.

</details>

## 3. 🔴 A funnel per day

**Task:** Using the events of the module, count per day how many users viewed the product and how many of them added it to the cart within an hour.

**Expected result:**

```text
┌────────day─┬─viewed─┬─added─┐
│ 2026-12-01 │      2 │     1 │
│ 2026-12-02 │      1 │     1 │
└────────────┴────────┴───────┘
```

<details><summary>Hint</summary>

First `windowFunnel` per (day, user), then `countIf(level >= 1)` and `countIf(level >= 2)`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE steps (user_id UInt32, ts DateTime('UTC'), event LowCardinality(String))
ENGINE = MergeTree ORDER BY (user_id, ts);

INSERT INTO steps VALUES
    (1, '2026-12-01 10:00:00', 'view'), (1, '2026-12-01 10:05:00', 'cart'),
    (1, '2026-12-01 10:09:00', 'buy'),
    (2, '2026-12-01 11:00:00', 'view'), (2, '2026-12-01 15:00:00', 'cart'),
    (3, '2026-12-01 12:00:00', 'cart'),
    (4, '2026-12-02 09:00:00', 'view'), (4, '2026-12-02 09:01:00', 'cart');

SELECT day, countIf(level >= 1) AS viewed, countIf(level >= 2) AS added
FROM
(
    SELECT toDate(ts) AS day, user_id,
           windowFunnel(3600)(ts, event = 'view', event = 'cart') AS level
    FROM steps
    GROUP BY day, user_id
)
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─viewed─┬─added─┐
│ 2026-12-01 │      2 │     1 │
│ 2026-12-02 │      1 │     1 │
└────────────┴────────┴───────┘
```

Grouping by day makes the funnel daily: a chain crossing midnight is broken.

</details>
