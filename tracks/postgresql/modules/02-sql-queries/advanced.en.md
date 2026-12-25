---
title: "SQL queries: advanced theory"
lang: en
track: postgresql
kind: module
doc: advanced
slug: 02-sql-queries
part: 1
tags: [null, distinct, case, unions, window-functions]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# SQL queries: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [fundamentals](basics.en.md) and the same `orders` table.

## NULL and three-valued logic

A condition can be true, false or unknown; `WHERE` passes true only.

| Expression | Result |
|---|---|
| `NULL = NULL` | NULL |
| `NULL IS NOT DISTINCT FROM NULL` | true |
| `1 NOT IN (2, NULL)` | NULL |
| `TRUE OR NULL` | true |
| `FALSE AND NULL` | false |
| `'a' \|\| NULL` | NULL |
| `concat('a', NULL, 'b')` | `ab` |

`coalesce(x, 0)` returns the first non-`NULL` value, `nullif(a, b)` returns `NULL` when the values are equal (handy against division by zero).

When sorting, `NULL` counts as larger than any value: last in ascending order, first in descending order.

```sql
SELECT id, amount FROM orders ORDER BY amount DESC, id;
-- 4 NULL | 5 90.00 | 6 90.00 | 2 40.00 | 1 25.00 | 3 10.00
SELECT id, amount FROM orders ORDER BY amount DESC NULLS LAST, id;
-- 5 | 6 | 2 | 1 | 3 | 4
```

## DISTINCT and DISTINCT ON

`DISTINCT` removes duplicate result rows. `DISTINCT ON (expressions)` is a PostgreSQL extension: it keeps the first row of each group according to `ORDER BY`, which must start with the same expressions.

```sql
SELECT DISTINCT ON (customer) customer, id, amount
FROM orders ORDER BY customer, amount DESC NULLS LAST, id;
-- Ada 2 40.00 | Grace 5 90.00 | Linus 3 10.00
```

## CASE and FILTER

```sql
SELECT id, CASE WHEN amount IS NULL THEN 'unknown'
                WHEN amount >= 50   THEN 'big'
                ELSE 'small' END AS size
FROM orders ORDER BY id;
-- small, small, small, unknown, big, big

SELECT status, count(*), count(*) FILTER (WHERE amount >= 40) AS big
FROM orders GROUP BY status ORDER BY status;
-- canceled 1 1 | new 2 0 | paid 3 2
```

## Set operations

| Operation | Result |
|---|---|
| `UNION` | rows from both, no duplicates |
| `UNION ALL` | everything |
| `INTERSECT` | common rows |
| `EXCEPT` | in the first, not in the second |

```sql
SELECT customer FROM orders WHERE status = 'paid'
EXCEPT     SELECT customer FROM orders WHERE status = 'canceled';   -- Ada
SELECT customer FROM orders WHERE status = 'paid'
EXCEPT ALL SELECT customer FROM orders WHERE status = 'canceled';   -- Ada, Ada
```

Both sides must have the same number of columns of compatible types.

## Window functions

An aggregate with `OVER` does not collapse rows: each one stays and gets a value computed over its window.

```sql
SELECT id, customer, amount,
       sum(amount)  OVER (PARTITION BY customer ORDER BY id) AS running,
       row_number() OVER (PARTITION BY customer ORDER BY id) AS n
FROM orders ORDER BY customer, id;
```

```text
 id | customer | amount | running | n
----+----------+--------+---------+---
  1 | Ada      |  25.00 |   25.00 | 1
  2 | Ada      |  40.00 |   65.00 | 2
  5 | Grace    |  90.00 |   90.00 | 1
  6 | Grace    |  90.00 |  180.00 | 2
  3 | Linus    |  10.00 |   10.00 | 1
  4 | Linus    |        |   10.00 | 2
```

`rank` leaves gaps after ties (1, 1, 3), `dense_rank` does not (1, 1, 2), `row_number` always tells rows apart. `lag` and `lead` read neighbouring rows of the window.

## Patterns: LIKE and regular expressions

In `LIKE` the `_` sign means any single character and `%` any string. To search for them literally a backslash is needed, otherwise a search for `a_b` also finds `axb`. POSIX regular expressions use the `~` (case-sensitive) and `~*` (case-insensitive) operators:

```sql
SELECT 'a_b' LIKE 'a_b' AS self, 'axb' LIKE 'a_b' AS any_char, 'axb' LIKE 'a\_b' AS escaped;   -- t | t | f
SELECT customer FROM orders WHERE customer ~* '^(a|g)' GROUP BY customer ORDER BY 1;            -- Ada, Grace
```

User text is escaped before it is put into a `LIKE` pattern: otherwise a `%` in the input becomes "everything".

## Dates: half-open intervals

`BETWEEN` includes both bounds, and a date without time compared with a `timestamp` means midnight. Everything that happened on January 31 after 00:00 falls out of "January":

```sql
SELECT TIMESTAMP '2026-01-31 15:00' BETWEEN '2026-01-01' AND '2026-01-31' AS between_,
       TIMESTAMP '2026-01-31 15:00' >= '2026-01-01'
   AND TIMESTAMP '2026-01-31 15:00' <  '2026-02-01' AS half_open;                              -- f | t
```

The reliable form is "not earlier than the start, strictly earlier than the start of the next period": `>= start AND < end`.

### Periods without rows

`GROUP BY` does not create a group for a month with no orders. `generate_series` builds the calendar, and orders are joined to it:

```sql
SELECT m::date AS month, count(o.id) AS orders, coalesce(sum(o.amount),0) AS revenue
FROM generate_series(DATE '2026-01-01', DATE '2026-04-01', INTERVAL '1 month') AS m
LEFT JOIN orders o ON o.created >= m AND o.created < m + INTERVAL '1 month' AND o.status = 'paid'
GROUP BY m ORDER BY m;
```

```text
   month    | orders | revenue
------------+--------+---------
 2026-01-01 |      2 |   65.00
 2026-02-01 |      1 |   90.00
 2026-03-01 |      0 |       0
 2026-04-01 |      0 |       0
```

`count(o.id)`, not `count(*)`: an empty month still has one calendar row, and `count(*)` would give `1`. The status condition is in `ON`: in `WHERE` it would drop the empty months.

## Keyset pagination over several columns

If the order is defined by two columns, "the rows after the last one" is written as a row comparison:

```sql
SELECT id, created FROM orders
WHERE (created, id) > (DATE '2026-02-01', 3)
ORDER BY created, id LIMIT 2;
-- 4 2026-02-03 | 5 2026-02-10
```

It is shorter and more precise than `created > d OR (created = d AND id > n)`, and matches one composite [index](../05-indexes/overview.en.md) on `(created, id)`.

## Frequent mistakes

- ❌ `ORDER BY amount DESC` expecting the largest amount first while `NULL`s exist → ✅ `NULLS LAST`.
- ❌ `UNION` where duplicates are impossible or wanted → ✅ `UNION ALL`.
- ❌ `DISTINCT` to hide duplicates from a join → ✅ find why rows multiply.
- ❌ Filtering on a window function in `WHERE` → ✅ a subquery or CTE.

## Related materials

- [Expert theory](expert.en.md)
- [09 · Performance and EXPLAIN](../09-performance-explain/overview.en.md)

## Sources

- [PostgreSQL 17: sorting rows](https://www.postgresql.org/docs/17/queries-order.html)
- [PostgreSQL 17: combining queries](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL 17: window functions tutorial](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL 17: conditional expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL 17: pattern matching](https://www.postgresql.org/docs/17/functions-matching.html)
