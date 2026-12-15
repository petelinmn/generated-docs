---
title: "Subqueries and CTEs: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 07-subqueries-and-cte
part: 2
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Subqueries and CTEs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## NOT IN and NULL

A trap familiar from [module 01](../01-relational-model/basics.en.md): if the subquery of `NOT IN` returned at least one `NULL`, the result is empty:

```sql
SELECT d.name FROM depts d WHERE d.id NOT IN (SELECT dept_id FROM emps);
```

```text
 name
------
(0 rows)
```

An `IS NOT NULL` filter in the subquery or `NOT EXISTS` solves it:

```sql
SELECT d.name FROM depts d WHERE d.id NOT IN (SELECT dept_id FROM emps WHERE dept_id IS NOT NULL);
```

```text
 name
------
 HR
(1 row)
```

## ANY and ALL

`> ALL (...)` — greater than every value, `= ANY (...)` — the same as `IN`:

```sql
SELECT name, salary FROM emps WHERE salary > ALL (SELECT salary FROM emps WHERE dept_id = 2) ORDER BY id;
```

```text
 name | salary
------+--------
 Ann  |    300
 Bob  |    200
(2 rows)
```

```sql
SELECT name FROM emps WHERE salary = ANY (SELECT max(salary) FROM emps GROUP BY dept_id) ORDER BY id;
```

```text
 name
------
 Ann
 Dee
 Fay
(3 rows)
```

Fay is in the result: the group with `dept_id IS NULL` is a group too, its maximum is 100.

## Recursive CTEs

A recursive CTE consists of an **anchor** (initial rows) and a **recursive part** that refers to the CTE itself; the parts are joined by `UNION ALL` (or `UNION` — removing duplicates). Execution proceeds in iterations until the recursive part returns zero rows.

Number generation:

```sql
WITH RECURSIVE nums(n) AS (SELECT 1 UNION ALL SELECT n + 1 FROM nums WHERE n < 5) SELECT n FROM nums;
```

```text
 n
---
 1
 2
 3
 4
 5
(5 rows)
```

Walking the employee hierarchy with depth and path:

```sql
WITH RECURSIVE tree AS (
  SELECT id, name, manager_id, 0 AS depth, name::text AS path FROM emps WHERE manager_id IS NULL
  UNION ALL
  SELECT e.id, e.name, e.manager_id, t.depth + 1, t.path || ' > ' || e.name
  FROM emps e JOIN tree t ON e.manager_id = t.id
)
SELECT repeat('  ', depth) || name AS org, path FROM tree ORDER BY path;
```

```text
   org   |      path
---------+-----------------
 Ann     | Ann
   Bob   | Ann > Bob
     Cid | Ann > Bob > Cid
   Dee   | Ann > Dee
     Eve | Ann > Dee > Eve
   Fay   | Ann > Fay
(6 rows)
```

### Cycles

If the data contains a cycle, recursion never ends. Make Ann a subordinate of Cid and run the walk with a time limit:

```sql
UPDATE emps SET manager_id = 3 WHERE id = 1;
```

```sql
SET statement_timeout = '500ms';
WITH RECURSIVE tree AS (
  SELECT id, manager_id, 0 AS depth FROM emps WHERE id = 1
  UNION ALL
  SELECT e.id, e.manager_id, t.depth + 1 FROM emps e JOIN tree t ON e.manager_id = t.id
)
SELECT count(*) FROM tree;
```

```text
ERROR:  canceling statement due to statement timeout
```

The standard solution is the `CYCLE` clause (PostgreSQL 14+): it marks a row whose key has already appeared on the path:

```sql
WITH RECURSIVE tree AS (
  SELECT id, name, manager_id FROM emps WHERE id = 1
  UNION ALL
  SELECT e.id, e.name, e.manager_id FROM emps e JOIN tree t ON e.manager_id = t.id
) CYCLE id SET is_cycle USING path
SELECT id, name, is_cycle FROM tree ORDER BY is_cycle, id;
```

```text
 id | name | is_cycle
----+------+----------
  1 | Ann  | f
  2 | Bob  | f
  3 | Cid  | f
  4 | Dee  | f
  5 | Eve  | f
  6 | Fay  | f
  1 | Ann  | t
(7 rows)
```

Row `Ann` appeared twice, the second is marked `is_cycle = t` and the walk stopped there. Restore the data:

```sql
UPDATE emps SET manager_id = NULL WHERE id = 1;
```

## MATERIALIZED and NOT MATERIALIZED

A side-effect-free, non-recursive CTE referenced once is inlined into the main query by PostgreSQL. Hints control this. With `MATERIALIZED` the `id = 3` filter is applied to the CTE result:

```sql
EXPLAIN (COSTS OFF) WITH x AS MATERIALIZED (SELECT * FROM emps WHERE salary > 100) SELECT * FROM x WHERE id = 3;
```

```text
            QUERY PLAN
----------------------------------
 CTE Scan on x
   Filter: (id = 3)
   CTE x
     ->  Seq Scan on emps
           Filter: (salary > 100)
(5 rows)
```

With `NOT MATERIALIZED` the condition is pushed inside, and the primary key index is used:

```sql
EXPLAIN (COSTS OFF) WITH x AS NOT MATERIALIZED (SELECT * FROM emps WHERE salary > 100) SELECT * FROM x WHERE id = 3;
```

```text
             QUERY PLAN
------------------------------------
 Index Scan using emps_pkey on emps
   Index Cond: (id = 3)
   Filter: (salary > 100)
(3 rows)
```

## Data-modifying CTEs

`INSERT`/`UPDATE`/`DELETE` ... `RETURNING` inside `WITH` lets you move rows in one statement: delete Fay and insert into `depts`.

```sql
WITH del AS (DELETE FROM emps WHERE id = 6 RETURNING *) INSERT INTO depts SELECT id + 100, name FROM del RETURNING *;
```

```text
 id  | name
-----+------
 106 | Fay
(1 row)
```

## LATERAL

A subquery with `LATERAL` in `FROM` may refer to columns of tables to its left. The top earner of each department:

```sql
SELECT d.name, top.name AS top_earner, top.salary FROM depts d LEFT JOIN LATERAL (SELECT name, salary FROM emps e WHERE e.dept_id = d.id ORDER BY salary DESC LIMIT 1) top ON true ORDER BY d.id;
```

```text
 name  | top_earner | salary
-------+------------+--------
 Eng   | Ann        |    300
 Sales | Dee        |    180
 HR    |            |
(3 rows)
```

Department HR without employees is kept with `NULL`s: that is how `LEFT JOIN LATERAL ... ON true` works.

## Generators

`generate_series` is a table-returning function; it often replaces a recursive CTE for numbers and dates:

```sql
SELECT g AS n, g*g AS sq FROM generate_series(1,4) AS g;
```

```text
 n | sq
---+----
 1 |  1
 2 |  4
 3 |  9
 4 | 16
(4 rows)
```

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Subquery Expressions](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: WITH Queries (CTEs)](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: SELECT — LATERAL](https://www.postgresql.org/docs/17/sql-select.html)
