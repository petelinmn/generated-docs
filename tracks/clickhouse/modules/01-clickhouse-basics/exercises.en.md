---
title: "Exercises: clickHouse basics"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Exercises: clickHouse basics

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 The first report

**Task:** Create an `orders` table (day, city, total), insert the six rows from the solution and print the number of orders and the revenue per city, ordered by revenue descending.

**Expected result:**

```text
┌─city─┬─orders─┬─revenue─┐
│ Bern │      2 │     205 │
│ Oslo │      2 │     130 │
│ Riga │      2 │      70 │
└──────┴────────┴─────────┘
```

<details><summary>Hint</summary>

Choose the table `ORDER BY` from the columns used in filters: here city and day.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE orders (day Date, city LowCardinality(String), total UInt32)
ENGINE = MergeTree ORDER BY (city, day);

INSERT INTO orders VALUES
    ('2026-12-01', 'Oslo', 60), ('2026-12-01', 'Riga', 40), ('2026-12-02', 'Oslo', 70),
    ('2026-12-02', 'Bern', 200), ('2026-12-03', 'Riga', 30), ('2026-12-03', 'Bern', 5);

SELECT city, count() AS orders, sum(total) AS revenue
FROM orders
GROUP BY city
ORDER BY revenue DESC;
```

```text
┌─city─┬─orders─┬─revenue─┐
│ Bern │      2 │     205 │
│ Oslo │      2 │     130 │
│ Riga │      2 │      70 │
└──────┴────────┴─────────┘
```

`LowCardinality` suits a column with few distinct values, more in the next module.

</details>

## 2. 🟡 Conversion per day

**Task:** Generate 300,000 events over three days (100,000 per day) where every 10th on day one, every 20th on day two and every 25th on day three is a purchase. Print purchases and their percentage per day.

**Expected result:**

```text
┌────────day─┬─purchases─┬─percent─┐
│ 2026-12-01 │     10000 │      10 │
│ 2026-12-02 │      5000 │       5 │
│ 2026-12-03 │      4000 │       4 │
└────────────┴───────────┴─────────┘
```

<details><summary>Hint</summary>

The day is `intDiv(number, 100000)`, the divisor an element of `[10, 20, 25]` (array indices start at 1).

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE clicks (day Date, bought Bool)
ENGINE = MergeTree ORDER BY day;

INSERT INTO clicks
SELECT toDate('2026-12-01') + intDiv(number, 100000),
       number % [10, 20, 25][intDiv(number, 100000) + 1] = 0
FROM numbers(300000);

SELECT day, countIf(bought) AS purchases, round(100 * purchases / count(), 1) AS percent
FROM clicks
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─purchases─┬─percent─┐
│ 2026-12-01 │     10000 │      10 │
│ 2026-12-02 │      5000 │       5 │
│ 2026-12-03 │      4000 │       4 │
└────────────┴───────────┴─────────┘
```

Conditional aggregates compute the numerator and denominator in a single pass.

</details>

## 3. 🔴 Top of each group

**Task:** Using the `orders` table from the first exercise, print the single largest order of every city: city, day, total.

**Expected result:**

```text
┌─city─┬────────day─┬─total─┐
│ Bern │ 2026-12-02 │   200 │
│ Oslo │ 2026-12-02 │    70 │
│ Riga │ 2026-12-01 │    40 │
└──────┴────────────┴───────┘
```

<details><summary>Hint</summary>

ClickHouse has `LIMIT n BY columns`.

</details>

<details><summary>Solution</summary>

```sql
SELECT city, day, total
FROM orders
ORDER BY city, total DESC
LIMIT 1 BY city;
```

```text
┌─city─┬────────day─┬─total─┐
│ Bern │ 2026-12-02 │   200 │
│ Oslo │ 2026-12-02 │    70 │
│ Riga │ 2026-12-01 │    40 │
└──────┴────────────┴───────┘
```

`LIMIT BY` keeps the first `n` rows of each group after sorting, no window functions needed.

</details>
