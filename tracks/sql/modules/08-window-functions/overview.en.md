---
title: "Window functions"
lang: en
track: sql
kind: module
doc: overview
slug: 08-window-functions
part: 2
levels: [1, 2, 3, 4]
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Window functions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A window function computes a value over a set of related rows (a window) without collapsing them. Running totals, ranks, top-N per group, comparison with the previous row, moving averages and shares of a total — without self-joins and correlated subqueries. What matters is the partitioning (`PARTITION BY`), the order (`ORDER BY`) and the window frame.

## Key ideas

- `OVER (...)` makes a function a window one; rows are not collapsed.
- `PARTITION BY` splits into independent groups, `ORDER BY` sets the order inside.
- `row_number`, `rank`, `dense_rank` differ in tie handling.
- `lag`/`lead` look at neighboring rows.
- The default frame with `ORDER BY` is `RANGE ... CURRENT ROW`: equal keys are counted together.
- Window functions are not allowed in `WHERE`: wrap in a subquery.
- `FILTER` and `DISTINCT ON` are handy PostgreSQL additions.

## Minimal example

```sql
SELECT day, amount, sum(amount) OVER (ORDER BY day) AS running FROM sales WHERE region = 'EU' ORDER BY day;
```

```text
    day     | amount | running
------------+--------+---------
 2026-01-01 |    100 |     100
 2026-01-02 |    200 |     300
 2026-01-03 |    200 |     500
 2026-01-04 |     50 |     550
(4 rows)
```

## When to use and when not to

- ✅ Running totals, ranks, top-N per group, differences from the previous row.
- ✅ When you need both detail and aggregate in one row.
- ❌ When `GROUP BY` suffices: a window is costlier.
- ❌ For "first row of a group" on huge tables without an index for the sort.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `OVER`, `PARTITION BY`, ranks, `lag`/`lead`, running total |
| [2. Advanced](advanced.en.md) | `ROWS`/`RANGE`/`GROUPS` frames, `last_value`, moving windows, `FILTER` |
| [3. Expert](expert.en.md) | `DISTINCT ON`, the `WindowAgg` plan, no `QUALIFY` |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: subqueries and CTEs](../07-subqueries-and-cte/overview.en.md)
- [Next module: set operations and conditionals](../09-set-operations-and-conditionals/overview.en.md)
- [Aggregation](../04-aggregation/overview.en.md)
- [Advanced queries](../14-advanced-queries/overview.en.md)
- [ClickHouse](../../../clickhouse/overview.en.md)
- [Track glossary](../../glossary.en.md)
