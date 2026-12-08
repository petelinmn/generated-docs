---
title: "Queries and aggregations: advanced"
lang: en
track: clickhouse
kind: module
doc: advanced
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Queries and aggregations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Window functions

A window computes a value over neighbouring rows without collapsing them. A running total and the change versus the previous day:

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
       sum(qty) AS items,
       sum(items) OVER (ORDER BY day) AS running,
       items - lag(items, 1, items) OVER (ORDER BY day) AS change
FROM sales
GROUP BY day
ORDER BY day;
```

```text
┌────────day─┬─items─┬─running─┬─change─┐
│ 2026-12-01 │     3 │       3 │      0 │
│ 2026-12-02 │    11 │      14 │      8 │
│ 2026-12-04 │     3 │      17 │     -8 │
└────────────┴───────┴─────────┴────────┘
```

`QUALIFY` filters on a window result without a subquery:

```sql
SELECT city, product, qty,
       row_number() OVER (PARTITION BY city ORDER BY qty DESC, product) AS place
FROM sales
QUALIFY place = 1
ORDER BY city;
```

```text
┌─city─┬─product─┬─qty─┬─place─┐
│ Oslo │ pen     │  10 │     1 │
│ Riga │ bag     │   1 │     1 │
└──────┴─────────┴─────┴───────┘
```

## Gaps in time

There are no sales on 3 December, and on a chart the days would look adjacent. `WITH FILL` adds the missing rows:

```sql
SELECT day, sum(qty) AS items
FROM sales
GROUP BY day
ORDER BY day WITH FILL STEP 1;
```

```text
┌────────day─┬─items─┐
│ 2026-12-01 │     3 │
│ 2026-12-02 │    11 │
│ 2026-12-03 │     0 │
│ 2026-12-04 │     3 │
└────────────┴───────┘
```

## Arrays

`groupArray` collects the values of a group into an array, and higher-order functions process it: `arrayMap`, `arrayFilter`, `arraySum`, `arraySort`, `arrayDifference`. The element order of `groupArray` is not guaranteed, so sort explicitly.

```sql
CREATE TABLE steps (user_id UInt32, ts DateTime('UTC'), event LowCardinality(String))
ENGINE = MergeTree ORDER BY (user_id, ts);

INSERT INTO steps VALUES
    (1, '2026-12-01 10:00:00', 'view'), (1, '2026-12-01 10:05:00', 'cart'),
    (1, '2026-12-01 10:09:00', 'buy'),
    (2, '2026-12-01 11:00:00', 'view'), (2, '2026-12-01 15:00:00', 'cart'),
    (3, '2026-12-01 12:00:00', 'cart'),
    (4, '2026-12-02 09:00:00', 'view'), (4, '2026-12-02 09:01:00', 'cart');

SELECT user_id,
       arraySort(groupArray((ts, event))) AS ordered,
       arrayMap(pair -> pair.2, ordered) AS path
FROM steps
WHERE user_id <= 2
GROUP BY user_id
ORDER BY user_id;
```

```text
┌─user_id─┬─ordered───────────────────────────────────────────────────────────────────────────────────────┬─path──────────────────┐
│       1 │ [('2026-12-01 10:00:00','view'),('2026-12-01 10:05:00','cart'),('2026-12-01 10:09:00','buy')] │ ['view','cart','buy'] │
│       2 │ [('2026-12-01 11:00:00','view'),('2026-12-01 15:00:00','cart')]                               │ ['view','cart']       │
└─────────┴───────────────────────────────────────────────────────────────────────────────────────────────┴───────────────────────┘
```

The reverse operation is `ARRAY JOIN`, which unfolds an array into rows:

```sql
SELECT name, position, tag
FROM (SELECT 'mug' AS name, ['kitchen', 'gift'] AS tags)
ARRAY JOIN tags AS tag, arrayEnumerate(tags) AS position
ORDER BY position;
```

```text
┌─name─┬─position─┬─tag─────┐
│ mug  │        1 │ kitchen │
│ mug  │        2 │ gift    │
└──────┴──────────┴─────────┘
```

## A funnel

`windowFunnel(window_in_seconds)(time, step1, step2, …)` returns for each user how far they got through the steps in order, within the window from the first step.

```sql
SELECT level, count() AS users
FROM
(
    SELECT user_id,
           windowFunnel(3600)(ts, event = 'view', event = 'cart', event = 'buy') AS level
    FROM steps
    GROUP BY user_id
)
GROUP BY level
ORDER BY level;
```

```text
┌─level─┬─users─┐
│     0 │     1 │
│     1 │     1 │
│     2 │     1 │
│     3 │     1 │
└───────┴───────┘
```

User 2 added to the cart four hours later, outside the window, so they stayed at level 1. User 3 never viewed the product: level 0.

## Exact or approximate

| Task | Exact | Approximate |
|---|---|---|
| Distinct values | `uniqExact` | `uniq`, `uniqCombined`, `uniqHLL12` |
| Quantile | `quantileExact` | `quantile`, `quantileTDigest` |
| Frequent values | `GROUP BY` and `LIMIT` | `topK` |

```sql
SELECT uniqExact(number) AS exact,
       uniq(number) AS approximate,
       round(100 * abs(approximate - exact) / exact, 2) AS error_percent
FROM numbers(1000000);
```

```text
┌───exact─┬─approximate─┬─error_percent─┐
│ 1000000 │     1001943 │          0.19 │
└─────────┴─────────────┴───────────────┘
```

`quantile` uses a random sample of fixed size, so its result may change between runs; `count(DISTINCT x)` is exact by default (`uniqExact`).

## Best practices

- Aggregate as early as possible and apply window functions to grouped data.
- Use exact functions and `Decimal` for money.
- Filter by key columns so as not to read too much.
- Sort arrays explicitly.
- Name computed columns differently from the source ones.

## Common mistakes

- Treating `uniq` as exact.
- Running `groupArray` over a whole large table and exhausting memory.
- Forgetting that `windowFunnel` measures the window from the first step, not between adjacent ones.
- Expecting `NULL` from `lag` on the first row.

## Comparison with other tracks

| Task | ClickHouse | PostgreSQL |
|---|---|---|
| Conditional aggregate | `sumIf` | `sum(…) FILTER (WHERE …)` |
| Value from the best row | `argMax` | `DISTINCT ON` or a window |
| Fill gaps | `WITH FILL` | `generate_series` and `LEFT JOIN` |
| N rows per group | `LIMIT n BY` | a window and a subquery |

## Related materials

- Next: [expert theory](expert.en.md)
- [OpenSearch aggregations](../../../opensearch/modules/04-aggregations/advanced.en.md)

## Sources

- [ClickHouse: Window functions](https://clickhouse.com/docs/sql-reference/window-functions)
- [ClickHouse: ORDER BY and WITH FILL](https://clickhouse.com/docs/sql-reference/statements/select/order-by)
- [ClickHouse: Array functions](https://clickhouse.com/docs/sql-reference/functions/array-functions)
- [ClickHouse: Parametric aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions)
- [ClickHouse: Aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions)
