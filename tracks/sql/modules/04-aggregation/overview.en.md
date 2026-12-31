---
title: "Aggregation"
lang: en
track: sql
kind: module
doc: overview
slug: 04-aggregation
part: 1
levels: [1, 2, 3, 4]
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Aggregation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Aggregate functions collapse many rows into one value: `count`, `sum`, `avg`, `min`, `max`. `GROUP BY` does so per group, `HAVING` filters groups, `FILTER` sets a condition inside an aggregate, and `ROLLUP`/`CUBE`/`GROUPING SETS` compute several subtotal levels in one pass. The key is understanding behavior with `NULL` and the order `WHERE` → `GROUP BY` → `HAVING`.

## Key ideas

- Aggregates ignore `NULL`, except `count(*)`.
- `GROUP BY` splits rows into groups; the select list may hold only grouping columns and aggregates.
- `WHERE` filters rows before grouping, `HAVING` filters groups after.
- `FILTER (WHERE ...)` is a conditional aggregate; it replaces a bulky `CASE`.
- Without `GROUP BY` an aggregate always returns one row, even over an empty set.
- `ROLLUP`, `CUBE`, `GROUPING SETS` give totals and subtotals.
- `string_agg`, `array_agg`, `percentile_cont` collect values and compute statistics.

## Minimal example

```sql
SELECT region, count(*) AS n FROM sales GROUP BY region ORDER BY region;
```

```text
 region | n
--------+---
 east   | 2
 north  | 3
 south  | 3
(3 rows)
```

## When to use and when not to

- ✅ Reports: sums, counts, averages by dimensions (region, month).
- ✅ Pivot tables via `FILTER` and totals via `ROLLUP`.
- ❌ Aggregating in the application what the database computes.
- ❌ `avg` over a column with `NULL` without realizing they are skipped.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | aggregates, `GROUP BY`, `HAVING` |
| [2. Advanced](advanced.en.md) | `FILTER`, `DISTINCT`, `NULL`, `string_agg` |
| [3. Expert](expert.en.md) | `ROLLUP`/`CUBE`/`GROUPING SETS`, statistics, gotchas |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: joins](../03-joins/overview.en.md)
- [Next module: data modification](../05-data-modification/overview.en.md)
- [Window functions](../08-window-functions/overview.en.md)
- [ClickHouse: aggregations](../../../clickhouse/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [06 · Grouping (pandas)](../../../pandas/modules/06-groupby/overview.en.md)
