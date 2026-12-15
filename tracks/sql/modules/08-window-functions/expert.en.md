---
title: "Window functions: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Window functions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Execution.** Window functions are computed after `WHERE`, `GROUP BY` and `HAVING` but before `DISTINCT`, `ORDER BY` and `LIMIT`. So they are not allowed in `WHERE`, while aggregates can be used inside them (`sum(sum(x)) OVER ()` after `GROUP BY`).

**WindowAgg.** The planner sorts input rows by `PARTITION BY` + `ORDER BY` (or uses a suitable index) and passes them to a `WindowAgg` node that walks a partition and maintains the frame. Windows with identical `PARTITION BY`/`ORDER BY` are computed in one pass; windows with different keys by several nodes with separate sorts.

**Frame.** `ROWS` works on physical rows, `RANGE` on key values (offsets are allowed only with a single sort key of numeric, date/time or interval type), `GROUPS` on groups of equal values. A frame can be restricted with `EXCLUDE CURRENT ROW | GROUP | TIES | NO OTHERS`.

**Ranks.** `rank` and `dense_rank` depend only on the window `ORDER BY`; `row_number` with equal keys is nondeterministic without extra sort keys.

## Reference

| Function | What it computes | Note |
|---|---|---|
| `row_number()` | row number | arbitrary on equal keys |
| `rank()` / `dense_rank()` | rank with / without gaps | depend on `ORDER BY` |
| `ntile(n)` | bucket number | |
| `lag(x,n,def)` / `lead(...)` | value n rows back / forward | `NULL` or `def` at the edge |
| `first_value` / `last_value` / `nth_value` | frame values | `last_value` — mind the frame |
| `percent_rank`, `cume_dist` | relative position | |
| `sum`/`avg`/`count`/... `OVER` | aggregate over the frame | `FILTER` allowed |
| frame | `ROWS`/`RANGE`/`GROUPS` `BETWEEN ... AND ...` | default is `RANGE` up to the current row |

## Gotchas

### Gotcha 1. `last_value` returns the current row

With the default frame `last_default` repeated `amount` (verified); you need `ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING`.

### Gotcha 2. Running total with equal keys

By default `RANGE`: both rows with value 200 got 550 (verified); for a row-by-row total use `ROWS` and a unique key.

### Gotcha 3. A window in `WHERE`

Error "window functions are not allowed in WHERE" (verified): wrap in a subquery.

### Gotcha 4. `row_number` and ties

For two sales of 200 the order of numbers 1 and 2 is not guaranteed; add `, id` to `ORDER BY` (done in T1).

### Gotcha 5. `rank` and gaps

After a tie for first the next rank is 3, not 2 (verified); for "top-N distinct values" use `dense_rank`.

### Gotcha 6. No `QUALIFY`

In PostgreSQL 17 it is a syntax error (verified); write a subquery.

## Code review checklist

- [ ] `row_number` has a unique tie-breaker key in `ORDER BY`.
- [ ] The window frame is explicit when `last_value`, moving windows or running totals with possibly equal keys are used.
- [ ] Filtering by a window function is done via a subquery or CTE.
- [ ] Identical windows are declared via `WINDOW` and reused.
- [ ] The window's sort is covered by an index if the table is large.
- [ ] A window is not used where `GROUP BY` suffices.

## Interview questions

**1. How does a window function differ from an aggregate with `GROUP BY`?**

<details><summary>Answer</summary>

It does not collapse rows: the value is computed over the window and attached to each row.

</details>

**2. (Trick) (Trick) Why can't you write `WHERE rank() OVER (...) = 1`?**

<details><summary>Answer</summary>

Windows are computed after `WHERE`; a subquery/CTE is needed (error verified).

</details>

**3. Difference between `rank`, `dense_rank` and `row_number`?**

<details><summary>Answer</summary>

`rank` — gaps after a tie, `dense_rank` — no gaps, `row_number` — always a unique number.

</details>

**4. (Trick) (Trick) What does `last_value(x) OVER (ORDER BY d)` return?**

<details><summary>Answer</summary>

The value of the current row (or its peers): the default frame ends at the current row.

</details>

**5. What is the default frame?**

<details><summary>Answer</summary>

Without `ORDER BY` — the whole partition; with `ORDER BY` — `RANGE BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW`.

</details>

**6. How does `ROWS` differ from `RANGE`?**

<details><summary>Answer</summary>

`ROWS` counts physical rows, `RANGE` counts key values and includes equal ones (peers).

</details>

**7. How to get top-N per group?**

<details><summary>Answer</summary>

`row_number() OVER (PARTITION BY g ORDER BY ...)` in a subquery + filter; in PostgreSQL also `LATERAL` or `DISTINCT ON` (N=1).

</details>

**8. (Trick) (Trick) What does `lag(x)` return for the first row?**

<details><summary>Answer</summary>

`NULL` unless a default is given (verified).

</details>

**9. When does a window require a sort?**

<details><summary>Answer</summary>

When `PARTITION BY`/`ORDER BY` is needed and input rows are not sorted; an index on the keys can remove it.

</details>

**10. What does `FILTER (WHERE ...)` do?**

<details><summary>Answer</summary>

Restricts the rows an aggregate counts; replaces `CASE` inside an aggregate.

</details>

**11. (Trick) (Trick) Does PostgreSQL have `QUALIFY`?**

<details><summary>Answer</summary>

No (verified: syntax error); use a subquery.

</details>

## Cheat sheet

```text
OVER (PARTITION BY … ORDER BY … ROWS …)   not in WHERE
row_number | rank (gaps) | dense_rank   lag/lead
last_value: widen the frame   RANGE: peers counted together
DISTINCT ON (PG)   FILTER (WHERE …)
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Window Functions (tutorial)](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: Window Function Calls](https://www.postgresql.org/docs/17/sql-expressions.html#SYNTAX-WINDOW-FUNCTIONS)
- [PostgreSQL: Window Functions (reference)](https://www.postgresql.org/docs/17/functions-window.html)
