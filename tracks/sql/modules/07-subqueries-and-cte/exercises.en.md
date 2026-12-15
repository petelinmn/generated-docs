---
title: "Exercises: subqueries and CTEs"
lang: en
track: sql
kind: module
doc: exercises
slug: 07-subqueries-and-cte
part: 2
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
status: draft
updated: 2026-12-15
---

# Exercises: subqueries and CTEs

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Above average

Find employees paid above the company average.

<details><summary>Hint</summary>

A scalar subquery with `avg`.

</details>

<details><summary>Solution</summary>

`SELECT name FROM emps WHERE salary > (SELECT avg(salary) FROM emps);`

</details>

## 2. Empty departments

Find departments without employees without `NOT IN`.

<details><summary>Hint</summary>

`NOT EXISTS`.

</details>

<details><summary>Solution</summary>

`SELECT name FROM depts d WHERE NOT EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id);`

</details>

## 3. Chain of managers

For Eve, list all her managers up the chain.

<details><summary>Hint</summary>

Recursion upward: anchor is Eve, step joins by `manager_id`.

</details>

<details><summary>Solution</summary>

`WITH RECURSIVE up AS (SELECT id, name, manager_id FROM emps WHERE name='Eve' UNION ALL SELECT e.id, e.name, e.manager_id FROM emps e JOIN up ON e.id = up.manager_id) SELECT name FROM up WHERE name <> 'Eve';`

</details>

## 4. Top 2 per department

List the two top earners of each department.

<details><summary>Hint</summary>

`LATERAL` with `ORDER BY ... LIMIT 2`.

</details>

<details><summary>Solution</summary>

`SELECT d.name, t.name, t.salary FROM depts d CROSS JOIN LATERAL (SELECT name, salary FROM emps e WHERE e.dept_id=d.id ORDER BY salary DESC LIMIT 2) t;`

</details>
