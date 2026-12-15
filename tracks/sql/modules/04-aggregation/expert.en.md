---
title: "Aggregation: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 04-aggregation
part: 1
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Aggregation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Execution.** Aggregation is a separate step: rows after `WHERE` are grouped (hash aggregation or sort), aggregates are computed for each group, then `HAVING` applies. Plans: `HashAggregate`, `GroupAggregate` (over sorted input), `MixedAggregate` for `ROLLUP`/`GROUPING SETS`.

**NULL.** All aggregates except `count(*)` skip `NULL`; `sum`/`avg` over a set without non-empty values give `NULL`, `count` gives 0. `GROUP BY` treats all `NULL`s as one group.

**Functional dependency.** If grouping is by a primary key, you can select the table's other columns without an aggregate (PostgreSQL knows they depend on the key).

**DISTINCT aggregates.** `count(DISTINCT x)` needs sorting or hashing of values inside the group — costlier than a plain `count`.

**Ordered-set aggregates.** `percentile_cont`, `percentile_disc`, `mode` use `WITHIN GROUP (ORDER BY ...)`; `percentile_cont` interpolates (median 3.5 for 8 values).

**Precision.** `sum` over `numeric` is exact, over `float8` it accumulates rounding errors; for money use `numeric`.

## Reference

| Function | Purpose | `NULL` |
|---|---|---|
| `count(*)` | number of rows | counts all |
| `count(x)` | non-empty values | skips |
| `sum`, `avg` | sum, average | skip; empty → `NULL` |
| `min`, `max` | extremes | skip |
| `string_agg`, `array_agg` | collecting values | `NULL` kept in an array |
| `bool_and`, `bool_or` | logical | skip |
| `percentile_cont` | interpolated percentile | `WITHIN GROUP` |
| `mode` | most frequent | `WITHIN GROUP` |
| `FILTER (WHERE)` | an aggregate condition | — |
| `GROUPING()` | total-row flag | 1 = aggregated column |

## Gotchas

### Gotcha 1. A column outside GROUP BY

Error `must appear in the GROUP BY clause or be used in an aggregate function` (verified).

### Gotcha 2. An aggregate over an empty set

Without `GROUP BY` it returns a row with `NULL`, with `GROUP BY` — zero rows (verified).

### Gotcha 3. `avg` skips `NULL`

0.1167 versus 0.04375 with `COALESCE` (verified).

### Gotcha 4. `count(*)` and `count(x)`

8 and 3 in the example (verified).

### Gotcha 5. `NULL` in `ROLLUP` totals

A total `NULL` is indistinguishable from a real one without `GROUPING()`.

### Gotcha 6. `HAVING` instead of `WHERE`

A filter on a non-aggregated column is better in `WHERE`: fewer rows to group.

## Code review checklist

- [ ] Row filters are in `WHERE`, aggregate filters in `HAVING`.
- [ ] `numeric` is used for money, not `float`.
- [ ] `NULL` in aggregates is handled deliberately (`COALESCE`).
- [ ] `ROLLUP` totals are distinguished by `GROUPING()`, not `NULL`.
- [ ] Aggregates after joins are not inflated by row multiplication.
- [ ] Heavy `count(DISTINCT)` is justified.

## Interview questions

**1. How does `count(*)` differ from `count(col)`?**

<details><summary>Answer</summary>

`count(*)` counts rows, `count(col)` — non-empty values (8 and 3, verified).

</details>

**2. (Trick) (Trick) What does `sum(qty)` return over an empty set without `GROUP BY`?**

<details><summary>Answer</summary>

One row with the value `NULL` (verified).

</details>

**3. And with `GROUP BY` over an empty set?**

<details><summary>Answer</summary>

Zero rows (verified).

</details>

**4. What is the difference between `WHERE` and `HAVING`?**

<details><summary>Answer</summary>

`WHERE` — rows before grouping, `HAVING` — groups after.

</details>

**5. (Trick) (Trick) Why is `avg(discount)` not the sum divided by 8?**

<details><summary>Answer</summary>

The aggregate skips `NULL`: it divides by the number of non-empty values (3).

</details>

**6. What does `FILTER (WHERE ...)` do?**

<details><summary>Answer</summary>

Applies the aggregate only to rows meeting the condition.

</details>

**7. What does `ROLLUP (a, b)` give?**

<details><summary>Answer</summary>

Totals by `(a,b)`, `(a)` and a grand total.

</details>

**8. (Trick) (Trick) How to tell a total `NULL` in `ROLLUP` from a real one?**

<details><summary>Answer</summary>

With the `GROUPING()` function.

</details>

**9. What is `WITHIN GROUP` for?**

<details><summary>Answer</summary>

For ordered-set aggregates: `percentile_cont`, `mode`.

</details>

**10. Why `numeric` rather than `float8` for money?**

<details><summary>Answer</summary>

`numeric` is exact; `float8` accumulates rounding errors.

</details>

## Cheat sheet

```text
count(*) all rows, count(x) non-empty
WHERE before groups, HAVING after
FILTER (WHERE …)   ROLLUP/CUBE/GROUPING SETS + GROUPING()
empty set: no GROUP BY → 1 NULL row; with it → 0
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Aggregate Functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [PostgreSQL: GROUPING SETS, CUBE, and ROLLUP](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-GROUPING-SETS)
- [PostgreSQL: Aggregate Expressions](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-AGGREGATES)
