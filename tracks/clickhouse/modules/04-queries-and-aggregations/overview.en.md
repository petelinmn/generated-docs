---
title: "Queries and aggregations"
lang: en
track: clickhouse
kind: module
doc: overview
slug: 04-queries-and-aggregations
part: 1
levels: [1, 2, 3, 4]
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2027-01-02
---

# Queries and aggregations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

ClickHouse analytical SQL is ordinary `SELECT` and `GROUP BY` plus what people pick it for: hundreds of aggregate functions, combinator suffixes (`If`, `Array`, `OrNull`, `State`), approximate counting in bounded memory, array functions and funnels. The module teaches building a report in one query and shows where behaviour differs from standard SQL.

## Key ideas

- Combinators are appended to the name: `sumIf`, `uniqArray`, `avgOrNull`.
- `argMax(value, key)` takes a value from the "best" row without a subquery.
- Approximate functions trade accuracy for memory and speed.
- Arrays let you process a sequence of events within one row.
- `WITH FILL`, `LIMIT BY`, `WITH TOTALS` replace the usual workarounds.

## Minimal example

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

SELECT city,
       sum(qty * price) AS revenue,
       sumIf(qty, product = 'mug') AS mugs,
       argMax(product, qty * price) AS biggest_sale
FROM sales
GROUP BY city
ORDER BY revenue DESC;
```

```text
┌─city─┬─revenue─┬─mugs─┬─biggest_sale─┐
│ Oslo │   133.5 │    3 │ bag          │
│ Riga │      51 │    1 │ bag          │
└──────┴─────────┴──────┴──────────────┘
```

## When to use and when not

- ✅ Reports, dashboards, funnels, retention over events.
- ✅ Approximate counting when a percent of error changes no decision.
- ❌ Approximate functions in billing and reconciliation.
- ❌ Relying on the order of values in `groupArray` without sorting explicitly.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | grouping, combinators, `argMax`, totals |
| [2. Advanced](advanced.en.md) | windows, arrays, funnels, `WITH FILL`, approximate functions |
| [3. Expert](expert.en.md) | how aggregation runs, reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn clickhouse 04-queries-and-aggregations level 5` |
| 6. Tests | not generated yet — `/learn clickhouse 04-queries-and-aggregations level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [ClickHouse basics](../01-clickhouse-basics/overview.en.md), [data types](../02-data-types-and-schema/overview.en.md)
- Next: [05 · Loading data](../05-inserting-data/overview.en.md)
- [SQL queries in PostgreSQL](../../../postgresql/modules/02-sql-queries/overview.en.md), the standard foundation
- [OpenSearch aggregations](../../../opensearch/modules/04-aggregations/overview.en.md): analytics in a search engine
- [Recipe: product analytics in ClickHouse](../../recipes/product-analytics/overview.en.md)
