---
title: "Queries and aggregations: basics"
lang: en
track: clickhouse
kind: module
doc: basics
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-24
---

# Queries and aggregations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** SQL: `SELECT`, `GROUP BY`; [ClickHouse basics](../01-clickhouse-basics/basics.en.md) · **Time:** ~1 h

## What this module is about

The tables from [module 03](../03-mergetree-and-primary-key/basics.en.md) are read with SQL queries but in ClickHouse they are richer than usual: there are functions absent in other databases. By the end of the module the reader can:

- group and compute aggregates including conditional (`sumIf`) and approximate (`uniq`, `quantile`) ones;
- take a value “from the best row” with `argMax` and a top-N per group with `LIMIT BY`;
- build intervals with gap filling and running totals.

## The model: an aggregate with a suffix

An **aggregate function** folds many values of a group into one (`sum`, `count`). The analogy is vote counting: ballots are sorted by polling station and each station gives one number. In ClickHouse a **combinator**, a suffix, changes the behaviour of a function: `If` adds a condition, `Distinct` removes repeats, `OrNull` returns `NULL` for an empty set. On big data an exact answer is often expensive so there are **approximate** functions (`uniq`, `quantile`): they use fixed memory and are wrong by fractions of a percent.

```mermaid
flowchart LR
  R["rows"] --> G["GROUP BY keys"]
  G --> A["aggregate function + combinator"]
  A --> T["one row per group"]
  T --> L["LIMIT n BY / WITH FILL / window"]
```

## Preparation

A ClickHouse 26.8 server and `clickhouse-client` from the [track overview](../../overview.en.md) are needed. The examples run in a separate database; the blocks of one document go in order and use tables created earlier.

## Grouping

The data of this module is a small sales table:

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

SELECT city, count() AS sales, sum(qty) AS items, sum(qty * price) AS revenue
FROM sales
GROUP BY city
ORDER BY city;
```

```text
┌─city─┬─sales─┬─items─┬─revenue─┐
│ Oslo │     4 │    15 │   133.5 │
│ Riga │     2 │     2 │      51 │
└──────┴───────┴───────┴─────────┘
```

`GROUP BY ALL` groups by all non-aggregated columns, so the list need not be repeated:

```sql
SELECT city, product, sum(qty) AS items
FROM sales
GROUP BY ALL
ORDER BY city, product;
```

```text
┌─city─┬─product─┬─items─┐
│ Oslo │ bag     │     2 │
│ Oslo │ mug     │     3 │
│ Oslo │ pen     │    10 │
│ Riga │ bag     │     1 │
│ Riga │ mug     │     1 │
└──────┴─────────┴───────┘
```

## Combinators

A suffix changes the behaviour of any aggregate function:

| Suffix | Effect | Example |
|---|---|---|
| `If` | counts rows matching a condition | `sumIf(qty, city = 'Oslo')` |
| `Distinct` | distinct values only | `sumDistinct(qty)` |
| `Array` | aggregates array elements | `sumArray(sizes)` |
| `OrNull` | `NULL` for an empty set | `avgOrNull(qty)` |
| `State`, `Merge` | store and finish an intermediate state | `uniqState`, `uniqMerge` |

```sql
SELECT sumIf(qty, city = 'Oslo') AS oslo_items,
       countIf(price > 10) AS expensive_sales,
       uniqExact(product) AS products,
       sumDistinct(qty) AS distinct_quantities,
       maxIfOrNull(qty, city = 'Bern') AS bern_max
FROM sales;
```

```text
┌─oslo_items─┬─expensive_sales─┬─products─┬─distinct_quantities─┬─bern_max─┐
│         15 │               5 │        3 │                  13 │     ᴺᵁᴸᴸ │
└────────────┴─────────────────┴──────────┴─────────────────────┴──────────┘
```

Combinators stack: `maxIfOrNull` is a conditional maximum that gives `NULL` when no row matches.

## A value from the best row

`argMax(a, b)` returns `a` from the row with the largest `b`, `argMin` from the smallest. The typical "latest state of a user" task needs no join:

```sql
SELECT city,
       argMax(product, day) AS last_product,
       max(day) AS last_day,
       argMin(price, price) AS cheapest
FROM sales
WHERE product != 'bag'
GROUP BY city
ORDER BY city;
```

```text
┌─city─┬─last_product─┬───last_day─┬─cheapest─┐
│ Oslo │ pen          │ 2026-12-02 │      1.2 │
│ Riga │ mug          │ 2026-12-01 │       11 │
└──────┴──────────────┴────────────┴──────────┘
```

## Totals and tops

`WITH TOTALS` adds a grand total row, `ROLLUP` subtotals per level, `LIMIT n BY` the first `n` rows of each group.

```sql
SELECT city, sum(qty) AS items
FROM sales
GROUP BY city WITH TOTALS
ORDER BY city;

SELECT city, product, sum(qty) AS items
FROM sales
GROUP BY ROLLUP(city, product)
ORDER BY city, product;
```

```text
┌─city─┬─items─┐
│ Oslo │    15 │
│ Riga │     2 │
└──────┴───────┘

Totals:
┌─city─┬─items─┐
│      │    17 │
└──────┴───────┘
┌─city─┬─product─┬─items─┐
│      │         │    17 │
│ Oslo │         │    15 │
│ Oslo │ bag     │     2 │
│ Oslo │ mug     │     3 │
│ Oslo │ pen     │    10 │
│ Riga │         │     2 │
│ Riga │ bag     │     1 │
│ Riga │ mug     │     1 │
└──────┴─────────┴───────┘
```

In subtotal rows the keys take default values (an empty string), not `NULL`; the `group_by_use_nulls = 1` setting changes that.

## Beginner mistakes

- Writing `sum(CASE WHEN … THEN … ELSE 0 END)` instead of `sumIf`.
- Self-joining a table for the latest record instead of using `argMax`.
- Taking a subtotal row for a group with an empty name.
- Selecting a column that is neither in `GROUP BY` nor aggregated.

## A scenario: page view reports

The table `views` has 200,000 page views over three days. Reports: users per day (exact and approximate), delays per page with quantiles, the two most popular pages of each day, 6-hour intervals with gap filling and a running total with a window function.

```sql
CREATE TABLE views (ts DateTime, page LowCardinality(String), user_id UInt32, ms UInt32)
ENGINE = MergeTree ORDER BY (toDate(ts), page);

INSERT INTO views
SELECT toDateTime('2026-12-01 00:00:00') + (number * 7) % 259200,
       ['/home', '/price', '/docs', '/blog'][1 + (number % 3 = 0) + (number % 11 = 0) * 2],
       cityHash64(number) % 300000,
       50 + (number * 37) % 400
FROM numbers(200000);

SELECT toDate(ts) AS day, count() AS views, uniqExact(user_id) AS users_exact, uniq(user_id) AS users_approx
FROM views
GROUP BY day
ORDER BY day;

SELECT page, round(avg(ms)) AS avg_ms, quantile(0.5)(ms) AS p50, quantile(0.95)(ms) AS p95
FROM views
GROUP BY page
ORDER BY page;

SELECT toDate(ts) AS day, page, count() AS views
FROM views
GROUP BY day, page
ORDER BY day, views DESC
LIMIT 2 BY day;

SELECT toStartOfInterval(ts, INTERVAL 6 HOUR) AS slot, count() AS views
FROM views
WHERE toDate(ts) = '2026-12-02' AND toHour(ts) NOT BETWEEN 6 AND 11
GROUP BY slot
ORDER BY slot WITH FILL STEP toIntervalHour(6);

SELECT day, views, sum(views) OVER (ORDER BY day) AS running_total
FROM (SELECT toDate(ts) AS day, count() AS views FROM views GROUP BY day)
ORDER BY day;
```

```text
CREATE TABLE views (ts DateTime, page LowCardinality(String), user_id UInt32, ms UInt32)
ENGINE = MergeTree ORDER BY (toDate(ts), page);

INSERT INTO views
SELECT toDateTime('2026-12-01 00:00:00') + (number * 7) % 259200,
       ['/home', '/price', '/docs', '/blog'][1 + (number % 3 = 0) + (number % 11 = 0) * 2],
       cityHash64(number) % 300000,
       50 + (number * 37) % 400
FROM numbers(200000);

SELECT toDate(ts) AS day, count() AS views, uniqExact(user_id) AS users_exact, uniq(user_id) AS users_approx
FROM views
GROUP BY day
ORDER BY day;
   ┌────────day─┬─views─┬─users_exact─┬─users_approx─┐
1. │ 2026-12-01 │ 74057 │       65580 │        65478 │
2. │ 2026-12-02 │ 64228 │       57800 │        57800 │
3. │ 2026-12-03 │ 61715 │       55860 │        55859 │
   └────────────┴───────┴─────────────┴──────────────┘

SELECT page, round(avg(ms)) AS avg_ms, quantile(0.5)(ms) AS p50, quantile(0.95)(ms) AS p95
FROM views
GROUP BY page
ORDER BY page;
   ┌─page───┬─avg_ms─┬─p50─┬───────────────p95─┐
1. │ /blog  │    249 │ 249 │               429 │
2. │ /docs  │    249 │ 250 │               429 │
3. │ /home  │    250 │ 252 │ 428.4499999999998 │
4. │ /price │    250 │ 251 │               430 │
   └────────┴────────┴─────┴───────────────────┘

SELECT toDate(ts) AS day, page, count() AS views
FROM views
GROUP BY day, page
ORDER BY day, views DESC
LIMIT 2 BY day;
   ┌────────day─┬─page───┬─views─┐
1. │ 2026-12-01 │ /home  │ 44882 │
2. │ 2026-12-01 │ /price │ 22441 │
3. │ 2026-12-02 │ /home  │ 38926 │
4. │ 2026-12-02 │ /price │ 19464 │
5. │ 2026-12-03 │ /home  │ 37404 │
6. │ 2026-12-03 │ /price │ 18701 │
   └────────────┴────────┴───────┘

SELECT toStartOfInterval(ts, INTERVAL 6 HOUR) AS slot, count() AS views
FROM views
WHERE toDate(ts) = '2026-12-02' AND toHour(ts) NOT BETWEEN 6 AND 11
GROUP BY slot
ORDER BY slot WITH FILL STEP toIntervalHour(6);
   ┌────────────────slot─┬─views─┐
1. │ 2026-12-02 00:00:00 │ 17943 │
2. │ 2026-12-02 06:00:00 │     0 │
3. │ 2026-12-02 12:00:00 │ 15429 │
4. │ 2026-12-02 18:00:00 │ 15428 │
   └─────────────────────┴───────┘

SELECT day, views, sum(views) OVER (ORDER BY day) AS running_total
FROM (SELECT toDate(ts) AS day, count() AS views FROM views GROUP BY day)
ORDER BY day;
   ┌────────day─┬─views─┬─running_total─┐
1. │ 2026-12-01 │ 74057 │         74057 │
2. │ 2026-12-02 │ 64228 │        138285 │
3. │ 2026-12-03 │ 61715 │        200000 │
   └────────────┴───────┴───────────────┘
```

### Walkthrough

- `uniqExact` counts exactly, `uniq` approximately with little memory: for the first day 65,580 against 65,478 (a difference of about 0.15 %). For reports where such an error is acceptable `uniq` is faster and cheaper.
- `quantile(0.5)` and `quantile(0.95)` give the median and the 95th percentile of the delay; they are approximate too so the tail has values like `428.4499…`.
- `LIMIT 2 BY day` keeps two rows per day: together with `ORDER BY day, views DESC` it gives the two most popular pages of a day (`/home` and `/price`).
- In the interval query hours 6–11 are cut by the condition but `WITH FILL STEP toIntervalHour(6)` added the row `06:00:00` with zero: a chart gets no “holes”.
- The window function `sum(views) OVER (ORDER BY day)` computes a running total: after the third day it equals 200,000, all the rows of the table.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| the exact number of unique values | `uniqExact` | `uniq`: approximate |
| unique values for a dashboard over billions of rows | `uniq` | `uniqExact`: more memory |
| conditional counting in one pass | `countIf`, `sumIf` | several queries or `CASE` |
| the latest value per user | `argMax(value, ts)` | a self-join of the table |
| top-N in each group | `LIMIT n BY` | a window function with a row number (slower) |
| a chart with gaps | `WITH FILL` | building a calendar by hand |

Comparison with analogues: Compared with [PostgreSQL](../../../postgresql/overview.en.md) ClickHouse has more aggregates and approximate variants and no `FILTER (WHERE …)`: the `If` combinator replaces it. Window functions exist in both databases but ClickHouse copes better with aggregation of large volumes. Approximate counting of unique values is also known as HyperLogLog in [Redis](../../../redis/overview.en.md) and [OpenSearch](../../../opensearch/overview.en.md); in ClickHouse `uniq` uses another algorithm (adaptive hash sampling) and HyperLogLog is available as `uniqHLL12`; the [documentation](https://clickhouse.com/docs/sql-reference/aggregate-functions) lists the other functions.

> ⚠️ Verify: PostgreSQL has the `FILTER (WHERE …)` syntax; the accuracy of `uniq` in other ClickHouse versions was not checked.

## Try it yourself

1. How does `uniq` differ from `uniqExact` in result and cost?
2. What does `LIMIT 2 BY day` do in a query with `ORDER BY day, views DESC`?
3. Why is `WITH FILL` needed in the interval query?

<details>
<summary>Answers</summary>

1. `uniq` is approximate and uses little memory, `uniqExact` is exact and costlier; in the scenario 65,478 against 65,580.
2. It keeps the first two rows of each day: the two most popular pages (scenario).
3. It adds the missing intervals with zeros so that the series is continuous (scenario: the row `06:00:00`).

</details>

## Summary

- Aggregates are extended with combinators: `If`, `Distinct`, `OrNull`, `State`/`Merge`.
- Approximate functions (`uniq`, `quantile`) are faster and cheaper than exact ones.
- `argMax`/`argMin` replace a self-join when looking for a value from the best row.
- `LIMIT n BY`, `WITH TOTALS`, `ROLLUP` and `WITH FILL` solve typical report tasks.
- A column outside `GROUP BY` must be aggregated.

**Next:** how data gets into a table quickly and without tiny parts is in [module 05](../05-inserting-data/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [ClickHouse basics](../01-clickhouse-basics/basics.en.md)

## Sources

- [ClickHouse: Aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions)
- [ClickHouse: Aggregate function combinators](https://clickhouse.com/docs/sql-reference/aggregate-functions/combinators)
- [ClickHouse: GROUP BY](https://clickhouse.com/docs/sql-reference/statements/select/group-by)
