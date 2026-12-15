---
title: "Subqueries and CTEs: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 07-subqueries-and-cte
part: 2
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Subqueries and CTEs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [JOIN](../03-joins/basics.en.md), [aggregation](../04-aggregation/basics.en.md) · **Time:** ~2 h

PostgreSQL 17.5, output copied from a run. Tables: `depts(id, name)` — Eng, Sales, HR; `emps(id, name, dept_id, manager_id, salary)` — six employees, Ann has no manager, Fay has no department.

A **subquery** is a `SELECT` inside another query. It can be scalar (one value), list (one column) or table (in `FROM`).

## Scalar subquery

```sql
SELECT name, salary FROM emps WHERE salary > (SELECT avg(salary) FROM emps) ORDER BY salary DESC;
```

```text
 name | salary
------+--------
 Ann  |    300
 Bob  |    200
 Dee  |    180
(3 rows)
```

The subquery `(SELECT avg(salary) FROM emps)` is evaluated once (average 175) and rows are compared with it. In the `SELECT` list a scalar subquery supplies a value per row:

```sql
SELECT name, (SELECT name FROM depts d WHERE d.id = e.dept_id) AS dept FROM emps e ORDER BY id;
```

```text
 name | dept
------+-------
 Ann  | Eng
 Bob  | Eng
 Cid  | Eng
 Dee  | Sales
 Eve  | Sales
 Fay  |
(6 rows)
```

If the subquery returns more than one row where one is needed, it is an error:

```sql
SELECT id, (SELECT id FROM emps) FROM depts;
```

```text
ERROR:  more than one row returned by a subquery used as an expression
```

If it returns none, the result is `NULL`, and `=` against it matches nothing:

```sql
SELECT name FROM emps WHERE dept_id = (SELECT id FROM depts WHERE name = 'Nope');
```

```text
 name
------
(0 rows)
```

## IN

```sql
SELECT name FROM emps WHERE dept_id IN (SELECT id FROM depts WHERE name = 'Eng') ORDER BY id;
```

```text
 name
------
 Ann
 Bob
 Cid
(3 rows)
```

## Correlated subquery

If a subquery refers to a column of the outer query, it is evaluated (logically) per row. Employees paid above the average of their own department:

```sql
SELECT name FROM emps e WHERE salary > (SELECT avg(salary) FROM emps x WHERE x.dept_id = e.dept_id) ORDER BY id;
```

```text
 name
------
 Ann
 Dee
(2 rows)
```

## EXISTS

`EXISTS` checks whether the subquery returned at least one row; what is in its `SELECT` list does not matter:

```sql
SELECT d.name FROM depts d WHERE EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id) ORDER BY d.id;
```

```text
 name
-------
 Eng
 Sales
(2 rows)
```

`NOT EXISTS` finds departments without employees:

```sql
SELECT d.name FROM depts d WHERE NOT EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id);
```

```text
 name
------
 HR
(1 row)
```

## Subquery in FROM

```sql
SELECT dept, n FROM (SELECT d.name AS dept, count(e.id) AS n FROM depts d LEFT JOIN emps e ON e.dept_id = d.id GROUP BY d.name) s WHERE n > 0 ORDER BY dept;
```

```text
 dept  | n
-------+---
 Eng   | 3
 Sales | 2
(2 rows)
```

## WITH (CTE)

A **CTE** (common table expression) names a subquery and makes the query read top to bottom:

```sql
WITH dept_avg AS (SELECT dept_id, avg(salary)::int AS avg_sal FROM emps GROUP BY dept_id)
SELECT e.name, e.salary, a.avg_sal FROM emps e JOIN dept_avg a USING (dept_id) ORDER BY e.id;
```

```text
 name | salary | avg_sal
------+--------+---------
 Ann  |    300 |     217
 Bob  |    200 |     217
 Cid  |    150 |     217
 Dee  |    180 |     150
 Eve  |    120 |     150
(5 rows)
```

Several CTEs separated by commas, later ones can refer to earlier ones:

```sql
WITH hi AS (SELECT * FROM emps WHERE salary >= 150), cnt AS (SELECT dept_id, count(*) AS n FROM hi GROUP BY dept_id)
SELECT d.name, coalesce(c.n,0) AS n FROM depts d LEFT JOIN cnt c ON c.dept_id = d.id ORDER BY d.id;
```

```text
 name  | n
-------+---
 Eng   | 3
 Sales | 1
 HR    | 0
(3 rows)
```

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Subquery Expressions](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: WITH Queries (CTEs)](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: SELECT — LATERAL](https://www.postgresql.org/docs/17/sql-select.html)
