---
title: "Exercises: joins and dictionaries"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Exercises: joins and dictionaries

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Customers without orders

**Task:** Given `customers (id, name)` and `orders (customer_id, total)`, print every customer with the sum of their orders, including those who ordered nothing.

**Expected result:**

```text
┌─name─┬─total─┐
│ Ann  │    12 │
│ Bob  │     0 │
└──────┴───────┘
```

<details><summary>Hint</summary>

Aggregate orders in a subquery, then `LEFT JOIN`: the default zero is just what you need.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE customers (id UInt32, name String) ENGINE = MergeTree ORDER BY id;
CREATE TABLE orders (customer_id UInt32, total UInt32) ENGINE = MergeTree ORDER BY customer_id;
INSERT INTO customers VALUES (1, 'Ann'), (2, 'Bob');
INSERT INTO orders VALUES (1, 5), (1, 7);

SELECT c.name, s.total
FROM customers AS c
LEFT JOIN (
    SELECT customer_id, sum(total) AS total FROM orders GROUP BY customer_id
) AS s ON s.customer_id = c.id
ORDER BY c.name;
```

```text
┌─name─┬─total─┐
│ Ann  │    12 │
│ Bob  │     0 │
└──────┴───────┘
```

Aggregating before the join shrinks the right side and rules out row duplication.

</details>

## 2. 🟡 The tariff at call time

**Task:** Tariffs change over time. Compute the cost of each call at the tariff in effect when it started.

**Expected result:**

```text
┌─id─┬─cost─┐
│  1 │   20 │
│  2 │   30 │
└────┴──────┘
```

<details><summary>Hint</summary>

An `ASOF JOIN` on time; an equality key is required, so use the zone column.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE tariffs (zone String, since DateTime('UTC'), price UInt32)
ENGINE = MergeTree ORDER BY (zone, since);
CREATE TABLE calls (id UInt32, zone String, started DateTime('UTC'), minutes UInt32)
ENGINE = MergeTree ORDER BY id;
INSERT INTO tariffs VALUES ('eu', '2026-01-01 00:00:00', 2), ('eu', '2026-07-01 00:00:00', 3);
INSERT INTO calls VALUES (1, 'eu', '2026-03-01 10:00:00', 10), (2, 'eu', '2026-08-01 10:00:00', 10);

SELECT c.id, c.minutes * t.price AS cost
FROM calls AS c
ASOF INNER JOIN tariffs AS t ON c.zone = t.zone AND c.started >= t.since
ORDER BY c.id;
```

```text
┌─id─┬─cost─┐
│  1 │   20 │
│  2 │   30 │
└────┴──────┘
```

`INNER` would drop calls older than the first tariff; with `LEFT` they would stay with price 0: choose deliberately.

</details>

## 3. 🔴 Enrichment on insert

**Task:** Make the orders table receive the country from a dictionary along with `customer_id`.

**Expected result:**

```text
┌─customer_id─┬─country─┬─total─┐
│           1 │ NO      │    10 │
│           2 │ IT      │    20 │
│           3 │ ??      │    30 │
└─────────────┴─────────┴───────┘
```

<details><summary>Hint</summary>

A column with `DEFAULT dictGet(…)` or a materialized view.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE users (id UInt64, country String) ENGINE = MergeTree ORDER BY id;
INSERT INTO users VALUES (1, 'NO'), (2, 'IT');
CREATE DICTIONARY user_country (id UInt64, country String DEFAULT '??')
PRIMARY KEY id SOURCE(CLICKHOUSE(TABLE 'users')) LAYOUT(HASHED()) LIFETIME(0);

CREATE TABLE raw (customer_id UInt64, total UInt32) ENGINE = Null;
CREATE TABLE enriched (customer_id UInt64, country LowCardinality(String), total UInt32)
ENGINE = MergeTree ORDER BY (country, customer_id);
CREATE MATERIALIZED VIEW enriched_mv TO enriched AS
SELECT customer_id, dictGet('user_country', 'country', customer_id) AS country, total
FROM raw;

INSERT INTO raw VALUES (1, 10), (2, 20), (3, 30);
SELECT * FROM enriched ORDER BY customer_id;
```

```text
┌─customer_id─┬─country─┬─total─┐
│           1 │ NO      │    10 │
│           2 │ IT      │    20 │
│           3 │ ??      │    30 │
└─────────────┴─────────┴───────┘
```

The `Null` engine stores nothing and only serves as the entry point of the view. The unknown user is marked `??`.

</details>
