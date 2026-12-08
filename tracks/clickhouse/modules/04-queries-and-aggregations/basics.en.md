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
updated: 2026-12-08
---

# Queries and aggregations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** SQL: `SELECT`, `GROUP BY`; [ClickHouse basics](../01-clickhouse-basics/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [ClickHouse basics](../01-clickhouse-basics/basics.en.md)

## Sources

- [ClickHouse: Aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions)
- [ClickHouse: Aggregate function combinators](https://clickhouse.com/docs/sql-reference/aggregate-functions/combinators)
- [ClickHouse: GROUP BY](https://clickhouse.com/docs/sql-reference/statements/select/group-by)
