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
updated: 2026-12-24
---

# Subqueries and CTEs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [JOIN](../03-joins/basics.en.md), [aggregation](../04-aggregation/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 04](../04-aggregation/basics.en.md) a total was computed in one query but often a condition depends on the result of another query: “above the average”, “has at least one order”. By the end of the module the reader can:

- nest a query in a query: scalar, list (`IN`), existence check (`EXISTS`) and in `FROM`;
- write a correlated subquery that depends on the outer row;
- name steps with `WITH` and walk a hierarchy with a recursive CTE.

## The model: a question inside a question

A **subquery** is a `SELECT` inside another query, like a question whose answer is needed to ask the main one. It may be **scalar** (one value), **list** (one column for `IN`) or **table** (in `FROM`). A **correlated** subquery refers to a column of the outer row so it logically runs for each row. A **CTE** (common table expression, `WITH`) gives a subquery a name and the query reads top to bottom as a sequence of steps. A **recursive CTE** repeats a step on the result of the previous one while rows are found: this is how trees like “employee — manager” are walked.

```mermaid
flowchart TD
  W["WITH dept_avg AS (...)"] --> M["main SELECT uses dept_avg"]
  S["scalar subquery: one value"] --> M
  X["EXISTS (correlated): per outer row"] --> M
  R["WITH RECURSIVE: start + step"] --> M
```

## Preparation

The examples of the module use the tables `depts` (three departments: Eng, Sales, HR) and `emps` (six employees). Ann has no manager and Fay has no department. The script creates the tables and the data; the queries from the sections run in `psql` after it.

```sql
CREATE TABLE depts (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE emps (id int PRIMARY KEY, name text NOT NULL, dept_id int REFERENCES depts(id), manager_id int REFERENCES emps(id), salary int NOT NULL);
INSERT INTO depts VALUES (1, 'Eng'), (2, 'Sales'), (3, 'HR');
INSERT INTO emps VALUES (1, 'Ann', 1, NULL, 300), (2, 'Bob', 1, 1, 200), (3, 'Cid', 1, 2, 150),
                        (4, 'Dee', 2, 1, 180), (5, 'Eve', 2, 4, 120), (6, 'Fay', NULL, 1, 100);
```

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

## A scenario: salaries and reporting lines in a company

The `depts` and `emps` tables describe departments and employees with managers. Three tasks: find those paid above the average of their own department, find departments without employees and build the chain of managers.

```sql
-- 1. Above the average of the own department: a correlated subquery and the same with a CTE
SELECT name FROM emps e
WHERE salary > (SELECT avg(salary) FROM emps x WHERE x.dept_id = e.dept_id) ORDER BY id;

WITH dept_avg AS (SELECT dept_id, avg(salary) AS avg_sal FROM emps GROUP BY dept_id)
SELECT e.name FROM emps e JOIN dept_avg a USING (dept_id) WHERE e.salary > a.avg_sal ORDER BY e.id;

-- 2. Departments without employees: NOT IN meets a NULL (Fay has no department)
SELECT name FROM depts WHERE id NOT IN (SELECT dept_id FROM emps);
SELECT name FROM depts d WHERE NOT EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id);

-- 3. A recursive CTE: the chain of command above Eve
WITH RECURSIVE chain AS (
  SELECT id, name, manager_id, 0 AS level FROM emps WHERE name = 'Eve'
  UNION ALL
  SELECT m.id, m.name, m.manager_id, c.level + 1 FROM emps m JOIN chain c ON m.id = c.manager_id
)
SELECT level, name FROM chain ORDER BY level;
```

```text
-- 1. Above the average of the own department: a correlated subquery and the same with a CTE
SELECT name FROM emps e
WHERE salary > (SELECT avg(salary) FROM emps x WHERE x.dept_id = e.dept_id) ORDER BY id;
 name 
------
 Ann
 Dee
(2 rows)

WITH dept_avg AS (SELECT dept_id, avg(salary) AS avg_sal FROM emps GROUP BY dept_id)
SELECT e.name FROM emps e JOIN dept_avg a USING (dept_id) WHERE e.salary > a.avg_sal ORDER BY e.id;
 name 
------
 Ann
 Dee
(2 rows)

-- 2. Departments without employees: NOT IN meets a NULL (Fay has no department)
SELECT name FROM depts WHERE id NOT IN (SELECT dept_id FROM emps);
 name 
------
(0 rows)

SELECT name FROM depts d WHERE NOT EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id);
 name 
------
 HR
(1 row)

-- 3. A recursive CTE: the chain of command above Eve
WITH RECURSIVE chain AS (
  SELECT id, name, manager_id, 0 AS level FROM emps WHERE name = 'Eve'
  UNION ALL
  SELECT m.id, m.name, m.manager_id, c.level + 1 FROM emps m JOIN chain c ON m.id = c.manager_id
)
SELECT level, name FROM chain ORDER BY level;
 level | name 
-------+------
     0 | Eve
     1 | Dee
     2 | Ann
(3 rows)
```

### Walkthrough

- Query 1: the correlated subquery and the CTE gave the same result: Ann and Dee are above the average of their departments. Fay got into neither: she has no department and `NULL` equals nothing. The CTE reads top to bottom: first the averages by department then the comparison.
- Query 2: `NOT IN` returned an empty result because among the subquery values there is a `NULL` (Fay's department); `NOT EXISTS` correctly found the `HR` department. This is the same trap as in [module 01](../01-relational-model/basics.en.md).
- Query 3: the recursive CTE starts with Eve and at each step adds the manager of the previous row until `manager_id` becomes `NULL`: level 0 is Eve, 1 is Dee, 2 is Ann. The part before `UNION ALL` is the start and the part after is the step.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| compare a value with an aggregate (above the average) | a scalar subquery | two queries with the number moved into the application |
| “compare each row with its group” | a correlated subquery or CTE + join | a nested loop in the application |
| is there at least one related row / none | `EXISTS` / `NOT EXISTS` | `IN` / `NOT IN` with a possible `NULL` |
| a complex query made of steps | `WITH` | deeply nested subqueries |
| a hierarchy of unknown depth (org chart, categories) | `WITH RECURSIVE` | a fixed number of self joins |
| the result of a subquery is needed several times | a CTE or a temporary table | the same subquery in several places |

Comparison with analogues: Subqueries and joins are often interchangeable: the optimiser can turn `IN`/`EXISTS` into a semi-join ([query plans](../11-query-plans/basics.en.md)) and a correlated subquery into a join. Before PostgreSQL 12 a CTE was always computed separately; now a `WITH` that is used once is inlined into the query unless a materialised result is required. There are alternative models for hierarchies ([schema design](../13-schema-design/basics.en.md)); graph walking is in the [module on advanced queries](../14-advanced-queries/basics.en.md). Recursion is close in meaning to recursive functions in [algorithms](../../../algorithms/overview.en.md).

## Try it yourself

1. What does query 2 of the scenario return if Fay is given the `HR` department?
2. How does a scalar subquery differ from a correlated one?
3. What happens in a recursive CTE without a stop condition (Ann's `manager_id` is not `NULL` but refers to Eve)?

<details>
<summary>Answers</summary>

1. Both variants return an empty result: there are no departments without employees and `NOT IN` no longer meets `NULL`.
2. A scalar subquery is evaluated once and returns one value; a correlated one refers to columns of the outer row and logically runs for each.
3. A cycle appears: Eve → Dee → Ann → Eve → … The query would compute endlessly until it hits resource limits; cycles are guarded against with `UNION` instead of `UNION ALL` or a level counter.

</details>

## Summary

- A subquery is a `SELECT` inside a query: scalar, list, table.
- A correlated subquery depends on the outer row; `EXISTS` checks for the presence of rows.
- `NOT EXISTS` is more reliable than `NOT IN` if the subquery may contain `NULL`.
- `WITH` names the steps of a query; a recursive CTE consists of a start, `UNION ALL` and a step.
- Subqueries and joins are often equivalent and the optimiser makes the choice.

**Next:** queries can compare a row with a group but do not show the total next to the row itself. Window functions do that: [module 08](../08-window-functions/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Subquery Expressions](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: WITH Queries (CTEs)](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: SELECT — LATERAL](https://www.postgresql.org/docs/17/sql-select.html)
