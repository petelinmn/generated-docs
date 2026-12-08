---
title: "Queries and aggregations: expert"
lang: en
track: clickhouse
kind: module
doc: expert
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Queries and aggregations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Every thread builds its own [hash table](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.en.md) "key → aggregate states", then the tables are combined. So every aggregate function can do three things: add a row to a state, merge two states and finish a state into a result. The `State` and `Merge` combinators expose this and are the basis of pre-aggregation.

```sql
SELECT uniqMerge(part) AS merged_states,
       sum(finalizeAggregation(part)) AS added_counts
FROM
(
    SELECT uniqState(number) AS part FROM numbers(0, 600)
    UNION ALL
    SELECT uniqState(number) AS part FROM numbers(400, 600)
);
```

```text
┌─merged_states─┬─added_counts─┐
│          1000 │         1200 │
└───────────────┴──────────────┘
```

States merge without counting shared values twice: ranges 0–599 and 400–999 give 1000. Simply adding two finished distinct counts would be wrong.

When the grouping key matches a prefix of the sorting key, aggregation can be streamed with little memory (`optimize_aggregation_in_order`). When memory is short, `max_bytes_before_external_group_by` allows spilling intermediate data to disk.

## Reference

### Aggregate functions by task

| Task | Functions |
|---|---|
| Basic | `count`, `sum`, `min`, `max`, `avg`, `avgWeighted`, `any`, `anyLast` |
| From the best row | `argMin`, `argMax` |
| Distinct | `uniq`, `uniqExact`, `uniqCombined`, `uniqHLL12`, `uniqTheta` |
| Distribution | `quantile*`, `median`, `stddevPop`, `varPop`, `histogram` |
| Collecting | `groupArray`, `groupUniqArray`, `groupArraySorted`, `groupBitmap` |
| Frequent | `topK`, `topKWeighted` |
| Event sequences | `windowFunnel`, `retention`, `sequenceMatch`, `sequenceCount` |
| Maps | `sumMap`, `minMap`, `maxMap` |

### SELECT extensions

| Clause | Purpose |
|---|---|
| `PREWHERE` | filter before reading the other columns |
| `GROUP BY ALL`, `ORDER BY ALL` | all suitable columns |
| `WITH TOTALS`, `ROLLUP`, `CUBE`, `GROUPING SETS` | totals |
| `QUALIFY` | filter on a window |
| `ORDER BY … WITH FILL` | gap filling |
| `LIMIT n BY …`, `LIMIT n WITH TIES` | top per group, equal values |
| `ARRAY JOIN` | array to rows |
| `SAMPLE` | read a share of the data (needs `SAMPLE BY`) |
| `FINAL` | merge rows on the fly |
| `SETTINGS …` | settings for one query |

## Gotchas

### Aggregates skip NULL

```sql
SELECT count() AS rows, count(x) AS not_null, sum(x) AS sum, avg(x) AS avg,
       uniqExact(x) AS distinct_values, arraySort(groupArray(x)) AS collected
FROM values('x Nullable(UInt8)', 1, NULL, 3);
```

```text
┌─rows─┬─not_null─┬─sum─┬─avg─┬─distinct_values─┬─collected─┐
│    3 │        2 │   4 │   2 │               2 │ [1,3]     │
└──────┴──────────┴─────┴─────┴─────────────────┴───────────┘
```

`count()` counts rows, the other functions values only. The average is 2, not 1.33.

### lag on the first row is not NULL

```sql
SELECT number AS value,
       lag(number) OVER (ORDER BY number) AS previous,
       lag(toNullable(number)) OVER (ORDER BY number) AS previous_or_null
FROM numbers(1, 3)
ORDER BY value;
```

```text
┌─value─┬─previous─┬─previous_or_null─┐
│     1 │        0 │             ᴺᵁᴸᴸ │
│     2 │        1 │                1 │
│     3 │        2 │                2 │
└───────┴──────────┴──────────────────┘
```

Outside the window the type default is returned. To tell "no previous row" apart, make the argument `Nullable` or pass your own value as the third argument.

### An average of averages is wrong

```sql
SELECT avg(average) AS average_of_averages,
       sum(total) / sum(items) AS real_average
FROM values('average Float64, total UInt32, items UInt32', (10, 10, 1), (20, 180, 9));
```

```text
┌─average_of_averages─┬─real_average─┐
│                  15 │           19 │
└─────────────────────┴──────────────┘
```

Groups of different sizes cannot be averaged equally. Keep the sum and the count, or an `avgState`.

### A threshold after aggregation is HAVING

```sql
SELECT number % 3 AS g, count() AS c
FROM numbers(10)
WHERE number > 0
GROUP BY g
HAVING c > 2
ORDER BY g;
```

```text
┌─g─┬─c─┐
│ 0 │ 3 │
│ 1 │ 3 │
│ 2 │ 3 │
└───┴───┘
```

`WHERE` filters rows before grouping, `HAVING` groups after it. A condition on an aggregate is not allowed in `WHERE`.

## Trade-offs and alternatives

- Accuracy versus memory: `uniqExact` grows with the number of values, `uniq` is bounded.
- Arrays avoid joins, but a whole group must fit in memory.
- Windows are convenient but sort the data; `LIMIT BY` is cheaper for a top per group.
- A frequent heavy report is better pre-aggregated with a [materialized view](../06-materialized-views-and-projections/overview.en.md).

## Interview questions

**1. What is an aggregate function combinator?**

<details><summary>Answer</summary>

A name suffix that changes behaviour: `If`, `Array`, `Distinct`, `OrNull`, `State`, `Merge` and others; they can be combined.

</details>

**2. What are `State` and `Merge` for?**

<details><summary>Answer</summary>

To keep an intermediate state and combine it later: pre-aggregation without losing accuracy.

</details>

**3. Why can daily uniques not be summed into monthly ones?**

<details><summary>Answer</summary>

One user appears on different days; merge `uniqState` states instead.

</details>

**4. What does `argMax` do?**

<details><summary>Answer</summary>

It returns the first argument from the row with the largest second one.

</details>

**5. How does `WHERE` differ from `PREWHERE`?**

<details><summary>Answer</summary>

`PREWHERE` is applied while reading, before the other columns are loaded; ClickHouse usually moves conditions there itself.

</details>

**6. Is `count(DISTINCT x)` exact?**

<details><summary>Answer</summary>

Yes by default: the `count_distinct_implementation` setting is `uniqExact`.

</details>

**7. What does `windowFunnel` return if the steps happened in reverse order?**

<details><summary>Answer</summary>

Only the level reached in order: for example 1 if the next step never followed the first.

</details>

**8. How do you get the top 3 in every group?**

<details><summary>Answer</summary>

`ORDER BY group, value DESC LIMIT 3 BY group`, or `row_number` with `QUALIFY`.

</details>

**9. What does `sum` over a `Nullable` with gaps return?**

<details><summary>Answer</summary>

The sum of the non-null values; `NULL` is skipped.

</details>

**10. How do you fill days without events?**

<details><summary>Answer</summary>

`ORDER BY day WITH FILL`, with `FROM`, `TO`, `STEP` if needed.

</details>

## Cheat sheet

| I want | How |
|---|---|
| Count with a condition | `countIf`, `sumIf` |
| The latest value | `argMax(x, ts)` |
| Top per group | `LIMIT n BY g` |
| Running total | `sum(x) OVER (ORDER BY t)` |
| Missing days | `ORDER BY d WITH FILL` |
| Funnel | `windowFunnel(w)(ts, c1, c2)` |
| Approximate uniques | `uniq(x)` |

## Related materials

- [MergeTree and the primary key](../03-mergetree-and-primary-key/expert.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [ClickHouse: Aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions)
- [ClickHouse: Aggregate function combinators](https://clickhouse.com/docs/sql-reference/aggregate-functions/combinators)
- [ClickHouse: GROUP BY](https://clickhouse.com/docs/sql-reference/statements/select/group-by)
- [ClickHouse: Parametric aggregate functions](https://clickhouse.com/docs/sql-reference/aggregate-functions/parametric-functions)
- [ClickHouse: Window functions](https://clickhouse.com/docs/sql-reference/window-functions)
