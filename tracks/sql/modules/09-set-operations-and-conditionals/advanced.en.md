---
title: "Set operations and conditional expressions: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Set operations and conditional expressions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## ALL variants and multiplicities

`INTERSECT ALL` and `EXCEPT ALL` account for the number of repeats: for intersection the minimum count is taken, for difference — subtraction:

```sql
SELECT v FROM a INTERSECT ALL SELECT v FROM b ORDER BY v;
```

```text
 v
---
 2
 3

(3 rows)
```

`2` occurs twice in `a` and once in `b`: in `INTERSECT ALL` it is once. For `EXCEPT ALL`:

```sql
SELECT v FROM a EXCEPT ALL SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
(2 rows)
```

`2` remains once: 2 − 1 = 1.

## Operator precedence

`INTERSECT` binds tighter than `UNION` and `EXCEPT`. The query `a UNION b INTERSECT 3` reads as `a UNION (b INTERSECT 3)`:

```sql
SELECT v FROM a UNION SELECT v FROM b INTERSECT SELECT 3 ORDER BY v;
```

```text
 v
---
 1
 2
 3

(4 rows)
```

Parentheses change the meaning:

```sql
(SELECT v FROM a UNION SELECT v FROM b) INTERSECT SELECT 3 ORDER BY v;
```

```text
 v
---
 3
(1 row)
```

## ORDER BY and LIMIT in parts

`ORDER BY` and `LIMIT` apply to the whole result. To apply them to a part, wrap it in parentheses. Note that with `ORDER BY v DESC` `NULL` comes **first**, so `LIMIT 2` from `b` yielded `NULL` and `4`:

```sql
(SELECT v FROM a ORDER BY v LIMIT 2) UNION ALL (SELECT v FROM b ORDER BY v DESC LIMIT 2);
```

```text
 v
---
 1
 2

 4
(4 rows)
```

## VALUES

`VALUES` is an inline table of values:

```sql
SELECT * FROM (VALUES (1,'one'),(2,'two')) AS t(n, name);
```

```text
 n | name
---+------
 1 | one
 2 | two
(2 rows)
```

## NOT IN, EXCEPT and NULL

`NOT IN` with `NULL` in the subquery gives nothing, while `EXCEPT` compares `NULL`s as equal:

```sql
SELECT v FROM a WHERE v NOT IN (SELECT v FROM b);
```

```text
 v
---
(0 rows)
```

```sql
SELECT v FROM a EXCEPT SELECT v FROM b;
```

```text
 v
---
 1
(1 row)
```

The difference: `EXCEPT` also removes duplicates, `NOT IN` does not. For "absent from another table" without side effects use `NOT EXISTS` ([module 07](../07-subqueries-and-cte/advanced.en.md)).

## CASE and COALESCE gotchas

`CASE` evaluates branches lazily, so an expression that would fail in a branch not taken is safe:

```sql
SELECT CASE WHEN true THEN 1 ELSE 1/0 END AS lazy;
```

```text
 lazy
------
    1
(1 row)
```

`COALESCE` also stops at the first non-`NULL`:

```sql
SELECT coalesce(NULL, NULL) AS all_null, coalesce(NULL, 'x', (1/0)::text) AS stop;
```

```text
 all_null | stop
----------+------
          | x
(1 row)
```

Without `ELSE` an unmatched condition gives `NULL`:

```sql
SELECT CASE WHEN false THEN 1 END AS no_else;
```

```text
 no_else
---------

(1 row)
```

A condition with `NULL` falls through to `ELSE`: order 5 has `status = NULL`, `status <> 'paid'` is `NULL` (not true), and it landed in "paid":

```sql
SELECT id, CASE WHEN status <> 'paid' THEN 'not paid' ELSE 'paid' END AS c FROM orders ORDER BY id;
```

```text
 id |    c
----+----------
  1 | not paid
  2 | paid
  3 | paid
  4 | not paid
  5 | paid
(5 rows)
```

The right check is `IS DISTINCT FROM`:

```sql
SELECT id, status IS NULL AS no_status, status IS DISTINCT FROM 'paid' AS not_paid FROM orders ORDER BY id;
```

```text
 id | no_status | not_paid
----+-----------+----------
  1 | f         | t
  2 | f         | f
  3 | f         | f
  4 | f         | t
  5 | t         | t
(5 rows)
```

## greatest and least

In PostgreSQL they ignore `NULL` (verified; other DBMSs behave differently, see [module 15](../15-dialects/basics.en.md)):

```sql
SELECT greatest(1, NULL, 3) AS g, least(1, NULL, 3) AS l, greatest(NULL::int, NULL) AS gn;
```

```text
 g | l | gn
---+---+----
 3 | 1 |
(1 row)
```

## Logic with NULL

```sql
SELECT true AND NULL AS a, false AND NULL AS b, true OR NULL AS c, false OR NULL AS d, NOT NULL::boolean AS e;
```

```text
 a | b | c | d | e
---+---+---+---+---
   | f | t |   |
(1 row)
```

`false AND NULL` is false, `true OR NULL` is true; everything else is `NULL`.

```sql
SELECT id, total BETWEEN 40 AND 100 AS in_range FROM orders ORDER BY id;
```

```text
 id | in_range
----+----------
  1 | t
  2 | f
  3 | t
  4 | t
  5 | f
(5 rows)
```

## Plans

`UNION` needs duplicate removal (`HashAggregate`), `UNION ALL` is just `Append`:

```sql
EXPLAIN (COSTS OFF) SELECT v FROM a UNION SELECT v FROM b;
```

```text
        QUERY PLAN
---------------------------
 HashAggregate
   Group Key: a.v
   ->  Append
         ->  Seq Scan on a
         ->  Seq Scan on b
(5 rows)
```

```sql
EXPLAIN (COSTS OFF) SELECT v FROM a UNION ALL SELECT v FROM b;
```

```text
     QUERY PLAN
---------------------
 Append
   ->  Seq Scan on a
   ->  Seq Scan on b
(3 rows)
```

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Combining Queries (UNION, INTERSECT, EXCEPT)](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL: Conditional Expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL: UNION, CASE, and Related Constructs (type resolution)](https://www.postgresql.org/docs/17/typeconv-union-case.html)
