---
title: "Warehouse modeling: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 03-data-warehouse-modeling
part: 1
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Warehouse modeling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Kinds of fact tables

| Kind | A row | Example |
|---|---|---|
| transaction | an event | a sale |
| periodic snapshot | a state for a period | stock at the end of a day |
| accumulating snapshot | a life cycle | an order: paid, shipped, delivered |

## Additivity

Sales amount adds up over any dimensions; stock does not over time; ratios (average basket) do not add at all — keep the numerator and denominator.

## Special dimensions

Conformed — one for all processes; degenerate — the order number right in the fact; junk — a set of flags; role-playing — order date and delivery date.

## Many-to-many

An order with several promotions goes through a bridge table, with weights so as not to double sums.

## Best practices

- An "unknown" row in every dimension.
- Half-open intervals for validity periods.
- Readable names instead of codes.

## Common mistakes

- ❌ Joining two fact tables directly: aggregate each first.

## Related materials

- [dbt: snapshots](../06-transformations-with-dbt/overview.en.md)

## Sources

- [Kimball: Fact table types](https://www.kimballgroup.com/2008/11/fact-tables/)
- [dbt: Snapshots](https://docs.getdbt.com/docs/build/snapshots)
