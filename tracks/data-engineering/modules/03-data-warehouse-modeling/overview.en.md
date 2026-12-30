---
title: "Warehouse modeling"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 03-data-warehouse-modeling
part: 1
levels: [1, 2, 3, 4]
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Warehouse modeling

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An application database is built to write fast and without contradictions. A warehouse is built to answer questions clearly and fast. The main technique is to separate numbers (facts) from descriptions (dimensions) and to remember the history of descriptions.

## Key ideas

- Grain first: what one fact row means.
- A star is easier to query than a normalized schema.
- SCD keeps what an object was at the moment of the event.
- A wrong join silently multiplies sums.

## Minimal example

```sql
SELECT d.city, sum(f.amount)
FROM fact_sales f JOIN dim_customer d USING (customer_key)
GROUP BY d.city;
```

## When you need it

- ✅ Reporting from several sources with history.
- ❌ A few tables and one consumer — views will do.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | facts and dimensions, grain, the star, SCD |
| [2. Advanced](advanced.en.md) | kinds of facts, snowflake, conformed dimensions |
| [3. Expert](expert.en.md) | Data Vault, late dimensions, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 03-data-warehouse-modeling level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 03-data-warehouse-modeling level 6` |

## Related materials

- Before: [01 · Data pipelines](../01-data-pipelines/overview.en.md)
- Next: [04 · Loading strategies](../04-loading-strategies/overview.en.md), [06 · dbt](../06-transformations-with-dbt/overview.en.md)
- [SQL](../../../sql/overview.en.md)
