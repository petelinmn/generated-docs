---
title: "Set operations and conditional expressions: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Set operations and conditional expressions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SELECT](../02-select/basics.en.md), [NULL](../01-relational-model/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, output copied from a run. Tables `a(v)` = 1, 2, 2, 3, `NULL` and `b(v)` = 2, 3, 3, 4, `NULL`; `orders(id, status, total, discount, note)` — 5 orders, some with `NULL` in `status`, `discount` and `note`.

## UNION, UNION ALL

`UNION` combines results and removes duplicates, `UNION ALL` keeps everything:

```sql
SELECT v FROM a UNION SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
 3
 4

(5 rows)
```

The `UNION` result is 5 rows: 1, 2, 3, 4 and one `NULL` (duplicate `2`s, `3`s and both `NULL`s collapsed).

```sql
SELECT v FROM a UNION ALL SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
 2
 2
 3
 3
 3
 4


(10 rows)
```

`UNION ALL` returned all 10 rows and is faster because it does not look for duplicates. Use it when duplicates are impossible or wanted.

## INTERSECT and EXCEPT

```sql
SELECT v FROM a INTERSECT SELECT v FROM b ORDER BY v;
```

```text
 v
---
 2
 3

(3 rows)
```

`INTERSECT` — rows present in both; `NULL`s are treated as equal when comparing sets, so `NULL` is in the result (3 rows: 2, 3, `NULL`).

```sql
SELECT v FROM a EXCEPT SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
(1 row)
```

`EXCEPT` — rows of the first set absent from the second: only `1` remains. The operation is asymmetric:

```sql
SELECT v FROM b EXCEPT SELECT v FROM a ORDER BY v;
```

```text
 v
---
 4
(1 row)
```

## Rules

Sets must match in column count and type compatibility; column names come from the first query:

```sql
SELECT 1 AS x, 2 AS y UNION SELECT 3;
```

```text
ERROR:  each UNION query must have the same number of columns
LINE 1: SELECT 1 AS x, 2 AS y UNION SELECT 3;
                                           ^
```

```sql
SELECT 1 AS x UNION SELECT 'a';
```

```text
ERROR:  invalid input syntax for type integer: "a"
LINE 1: SELECT 1 AS x UNION SELECT 'a';
                                   ^
```

Types are coerced to a common one (`int` and `numeric` gave `numeric`):

```sql
SELECT 1 AS x UNION SELECT 2.5 ORDER BY x;
```

```text
  x
-----
   1
 2.5
(2 rows)
```

## CASE

`CASE WHEN ... THEN ... ELSE ... END` is a conditional expression (not a control-flow statement):

```sql
SELECT id, total, CASE WHEN total >= 200 THEN 'big' WHEN total >= 50 THEN 'mid' ELSE 'small' END AS size FROM orders ORDER BY id;
```

```text
 id | total  | size
----+--------+-------
  1 | 100.00 | mid
  2 | 250.00 | big
  3 |  40.00 | small
  4 |  80.00 | mid
  5 |  10.00 | small
(5 rows)
```

The simple form `CASE expression WHEN value ...`; without `ELSE` the result is `NULL`:

```sql
SELECT id, status, CASE status WHEN 'paid' THEN 1 WHEN 'new' THEN 0 END AS code FROM orders ORDER BY id;
```

```text
 id |  status   | code
----+-----------+------
  1 | new       |    0
  2 | paid      |    1
  3 | paid      |    1
  4 | cancelled |
  5 |           |
(5 rows)
```

Conditional aggregate: `CASE` inside `sum` or `FILTER`:

```sql
SELECT count(*) FILTER (WHERE status = 'paid') AS paid, sum(CASE WHEN status = 'paid' THEN total ELSE 0 END) AS paid_total, sum(CASE WHEN status = 'new' THEN total END) AS new_total FROM orders;
```

```text
 paid | paid_total | new_total
------+------------+-----------
    2 |     290.00 |    100.00
(1 row)
```

## COALESCE and NULLIF

`COALESCE(a, b, ...)` returns the first non-`NULL`:

```sql
SELECT id, discount, coalesce(discount, 0) AS d0, total - coalesce(discount, 0) AS net FROM orders ORDER BY id;
```

```text
 id | discount |  d0   |  net
----+----------+-------+--------
  1 |          |     0 | 100.00
  2 |    25.00 | 25.00 | 225.00
  3 |     0.00 |  0.00 |  40.00
  4 |          |     0 |  80.00
  5 |     5.00 |  5.00 |   5.00
(5 rows)
```

`NULLIF(a, b)` returns `NULL` if `a = b`: handy for turning "empty" values into `NULL` and guarding against division by zero:

```sql
SELECT id, coalesce(NULLIF(note, ''), '(none)') AS note FROM orders ORDER BY id;
```

```text
 id |  note
----+--------
  1 | (none)
  2 | (none)
  3 | gift
  4 | dup
  5 | (none)
(5 rows)
```

```sql
SELECT NULLIF(5, 5) AS same, NULLIF(5, 6) AS diff, 10 / NULLIF(0, 0) AS safe;
```

```text
 same | diff | safe
------+------+------
      |    5 |
(1 row)
```

Without protection division by zero is an error:

```sql
SELECT 10 / 0;
```

```text
ERROR:  division by zero
```

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Combining Queries (UNION, INTERSECT, EXCEPT)](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL: Conditional Expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL: UNION, CASE, and Related Constructs (type resolution)](https://www.postgresql.org/docs/17/typeconv-union-case.html)
