---
title: "SQL queries: expert theory"
lang: en
track: postgresql
kind: module
doc: expert
slug: 02-sql-queries
part: 1
tags: [query-lifecycle, planner, logical-order, null, window-functions]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# SQL queries: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [advanced theory](advanced.en.md) and the same `orders` table.

## Under the hood

A query is parsed, rewritten (views and rules are expanded), planned and executed. Its meaning is defined by the logical processing order:

```mermaid
flowchart LR
    F[FROM / JOIN] --> W[WHERE] --> G[GROUP BY] --> H[HAVING] --> Wn[window] --> S[SELECT] --> D[DISTINCT] --> U[UNION ...] --> O[ORDER BY] --> L[LIMIT]
```

Physically the planner may act differently as long as the result is the same:

```sql
EXPLAIN (COSTS OFF)
SELECT customer, sum(amount) FROM orders WHERE status='paid' GROUP BY customer ORDER BY 2;
```

```text
 Sort
   Sort Key: (sum(amount))
   ->  GroupAggregate
         Group Key: customer
         ->  Sort
               Sort Key: customer
               ->  Seq Scan on orders
                     Filter: (status = 'paid'::text)
```

The plan depends on data volume and statistics.

## Ordered aggregates

The order of values inside an aggregate is set within its parentheses and does not depend on the `ORDER BY` of the query:

```sql
SELECT customer,
       string_agg(id::text, ',' ORDER BY amount DESC NULLS LAST, id) AS ids,
       array_agg(status ORDER BY id) AS statuses
FROM orders GROUP BY customer ORDER BY customer;
```

```text
 customer | ids |    statuses
----------+-----+-----------------
 Ada      | 2,1 | {paid,paid}
 Grace    | 5,6 | {paid,canceled}
 Linus    | 3,4 | {new,new}
```

Median, percentiles and mode are aggregates with `WITHIN GROUP`:

```sql
SELECT round(avg(amount),2) AS avg,
       percentile_cont(0.5) WITHIN GROUP (ORDER BY amount) AS median,
       percentile_disc(0.5) WITHIN GROUP (ORDER BY amount) AS median_disc,
       mode() WITHIN GROUP (ORDER BY amount) AS mode
FROM orders;
-- 51.00 | 40 | 40.00 | 90.00
```

`percentile_cont` interpolates between neighboring values and returns `double precision` (or `interval`), `percentile_disc` picks an existing value of the original type. Both skip `NULL`. The average `51.00` is above the median because of two large orders.

## Reference

| Clause | Variants |
|---|---|
| `SELECT` | `*`, expressions, `AS`, `DISTINCT`, `DISTINCT ON (...)` |
| `FROM` | tables, subqueries, functions, `VALUES`, [joins](../04-joins-and-subqueries/overview.en.md), `LATERAL`, `TABLESAMPLE` |
| `GROUP BY` | expressions, column numbers, `ROLLUP`, `CUBE`, `GROUPING SETS` |
| `WINDOW` | named windows |
| `ORDER BY` | `ASC`, `DESC`, `NULLS FIRST`, `NULLS LAST`, output column number or name |
| limiting | `LIMIT`, `OFFSET`, `FETCH FIRST n ROWS ONLY \| WITH TIES` |
| locking | `FOR UPDATE`, `FOR SHARE` ([transactions](../06-transactions/overview.en.md)) |

`WITH TIES` also returns every row equal to the last one on the sort key:

```sql
SELECT id, amount FROM orders ORDER BY amount DESC NULLS LAST FETCH FIRST 1 ROWS WITH TIES;
-- 5 90.00 | 6 90.00
```

### ROLLUP

```sql
SELECT customer, sum(amount) FROM orders GROUP BY ROLLUP (customer) ORDER BY customer NULLS LAST;
-- Ada 65.00 | Grace 180.00 | Linus 10.00 | NULL 255.00
```

The `NULL` row is the grand total. The `GROUPING()` function tells it apart from a real `NULL` in the data.

### GROUPING SETS and CUBE

`GROUPING SETS` lists the grouping sets explicitly, `ROLLUP (a, b)` gives `(a, b)`, `(a)`, `()`, and `CUBE (a, b)` gives every combination.

```sql
SELECT status, customer, count(*) FROM orders
GROUP BY GROUPING SETS ((status), (customer), ());
```

### Window frame

| Part | Variants |
|---|---|
| mode | `ROWS` (by rows), `RANGE` (by values), `GROUPS` (by peer groups) |
| bounds | `UNBOUNDED PRECEDING`, `n PRECEDING`, `CURRENT ROW`, `n FOLLOWING`, `UNBOUNDED FOLLOWING` |
| exclusion | `EXCLUDE CURRENT ROW`, `EXCLUDE GROUP`, `EXCLUDE TIES`, `EXCLUDE NO OTHERS` |

```sql
SELECT id, sum(amount) OVER (ORDER BY id ROWS BETWEEN 1 PRECEDING AND CURRENT ROW) FROM orders;
```

### WITH

`WITH name AS (SELECT ...)` names a subquery; see [04](../04-joins-and-subqueries/overview.en.md).

### Grouping by the primary key

If `GROUP BY` contains the table's primary key, its other columns may be selected without an aggregate:

```sql
SELECT id, customer, count(*) FROM orders GROUP BY id;         -- works
SELECT customer, amount FROM orders GROUP BY customer;
-- ERROR:  column "orders.amount" must appear in the GROUP BY clause or be used in an aggregate function
```

## Gotchas

### An alias is not visible everywhere

```sql
SELECT id, amount*2 AS d FROM orders WHERE d > 10;   -- ERROR:  column "d" does not exist
SELECT amount*2 AS d FROM orders ORDER BY d;         -- works
SELECT amount*2 AS d FROM orders ORDER BY d+1;       -- ERROR:  column "d" does not exist
```

`WHERE` runs before `SELECT`. `ORDER BY` understands an output name only on its own, not inside an expression.

### The default window frame merges ties

```sql
SELECT id, amount,
       sum(amount) OVER (ORDER BY amount) AS range_sum,
       sum(amount) OVER (ORDER BY amount, id ROWS UNBOUNDED PRECEDING) AS rows_sum
FROM orders WHERE amount IS NOT NULL ORDER BY amount, id;
```

```text
 id | amount | range_sum | rows_sum
----+--------+-----------+----------
  3 |  10.00 |     10.00 |    10.00
  1 |  25.00 |     35.00 |    35.00
  2 |  40.00 |     75.00 |    75.00
  5 |  90.00 |    255.00 |   165.00
  6 |  90.00 |    255.00 |   255.00
```

With `ORDER BY` the default frame is `RANGE UNBOUNDED PRECEDING`: up to the current row including all its peers. For the same reason `last_value(id) OVER (ORDER BY id)` returns the current row's `id`, not the last one of the partition.

### Aggregates over an empty set

```sql
SELECT sum(amount), count(*), count(amount) FROM orders WHERE false;
-- NULL | 0 | 0
```

### Integer division

```sql
SELECT 7/2, 7/2.0;   -- 3 | 3.5000000000000000
```

### No window functions in WHERE

```sql
SELECT id FROM orders WHERE row_number() OVER () = 1;
-- ERROR:  window functions are not allowed in WHERE
```

## Trade-offs and alternatives

| Task | Options |
|---|---|
| first row per group | `DISTINCT ON` (short, PostgreSQL only); `row_number()` in a subquery (portable, easy to take N) |
| several conditional counters | `FILTER`; `sum(CASE ...)` is more portable |
| pagination | `OFFSET` gives any page; keyset gives stable speed, next/previous only |

## Interview questions

**1. `WHERE` versus `HAVING`?**

<details><summary>Answer</summary>

`WHERE` filters rows before grouping, `HAVING` filters groups after it.

</details>

**2. What is the logical processing order?**

<details><summary>Answer</summary>

`FROM`, `WHERE`, `GROUP BY`, `HAVING`, window functions, `SELECT`, `DISTINCT`, set operations, `ORDER BY`, `LIMIT`.

</details>

**3. `count(*)` versus `count(col)`?**

<details><summary>Answer</summary>

The first counts rows, the second skips `NULL`.

</details>

**4. What is `sum` of an empty set?**

<details><summary>Answer</summary>

`NULL`; use `coalesce(sum(x), 0)`. `count` gives 0.

</details>

**5. Trick: why is the running total the same on two adjacent rows?**

<details><summary>Answer</summary>

The sort keys are equal and the `RANGE` frame includes all peers. Use `ROWS` and an unambiguous order.

</details>

**6. How do you get each customer's most expensive order?**

<details><summary>Answer</summary>

`DISTINCT ON (customer)` with `ORDER BY customer, amount DESC NULLS LAST`, or `row_number()` filtered outside.

</details>

**7. Why is a far `OFFSET` page slow?**

<details><summary>Answer</summary>

The skipped rows are still computed.

</details>

**8. `rank`, `dense_rank`, `row_number`?**

<details><summary>Answer</summary>

1,1,3; 1,1,2; 1,2,3.

</details>

**9. `EXCEPT` versus `EXCEPT ALL`?**

<details><summary>Answer</summary>

`EXCEPT` removes duplicates, `ALL` subtracts by number of occurrences.

</details>

**10. Trick: can you select a non-aggregated column missing from `GROUP BY`?**

<details><summary>Answer</summary>

Yes, when grouping by the primary key of its table.

</details>

**11. Where do `NULL`s go with `ORDER BY x DESC`?**

<details><summary>Answer</summary>

First; change it with `NULLS LAST`.

</details>

## Code review checklist

- A query with `LIMIT` has an `ORDER BY` that is unambiguous down to the last row.
- Time filters are written as half-open intervals.
- `NOT IN` does not receive a subquery that can return `NULL`: such a query returns no rows.
- User values are passed as parameters, and are additionally escaped in `LIKE`.
- There is no `SELECT *` where code depends on the set and order of columns.
- `DISTINCT` does not hide row multiplication by a join.

## Related materials

- [Quiz](quiz.en.md) and [exercises](exercises.en.md)
- [05 · Indexes](../05-indexes/overview.en.md)

## Sources

- [PostgreSQL 17: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL 17: table expressions, grouping sets](https://www.postgresql.org/docs/17/queries-table-expressions.html)
- [PostgreSQL 17: window function calls](https://www.postgresql.org/docs/17/sql-expressions.html)
- [PostgreSQL 17: aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
