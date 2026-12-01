---
title: "Exercises: joins and subqueries"
lang: en
track: mssql
kind: module
doc: exercises
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: joins and subqueries

🌐 [Русский](exercises.ru.md) · **English**

> Use the data from [basics](basics.en.md) and the `emp` table from [advanced](advanced.en.md).

## 1. 🟢 Customers without orders

**Task:** list the names of customers with no orders.

<details><summary>Hint</summary>

`NOT EXISTS`.

</details>

<details><summary>Solution</summary>

```sql
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
```

</details>

## 2. 🟡 A total for every customer, zero included

<details><summary>Hint</summary>

`LEFT JOIN` and `COALESCE`.

</details>

<details><summary>Solution</summary>

```sql
SELECT c.name, COALESCE(SUM(o.total), 0) AS total
FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
GROUP BY c.id, c.name
ORDER BY total DESC, c.id;
```

</details>

## 3. 🟡 The two latest orders of each customer

<details><summary>Hint</summary>

`OUTER APPLY` with `TOP (2)`.

</details>

<details><summary>Solution</summary>

```sql
SELECT c.name, x.id
FROM customers c
OUTER APPLY (SELECT TOP (2) id FROM orders o WHERE o.customer_id = c.id ORDER BY id DESC) AS x
ORDER BY c.id, x.id DESC;
```

</details>

## 4. 🔴 The path in the employee tree

**Task:** print a path such as `Root/Lead/Dev` for every employee.

<details><summary>Hint</summary>

Column types of the anchor and recursive parts must match, so cast explicitly.

</details>

<details><summary>Solution</summary>

```sql
WITH tree AS (
    SELECT id, CAST(name AS nvarchar(200)) AS path FROM emp WHERE boss IS NULL
    UNION ALL
    SELECT e.id, CAST(CONCAT(t.path, N'/', e.name) AS nvarchar(200))
    FROM emp e JOIN tree t ON e.boss = t.id
)
SELECT path FROM tree ORDER BY path;
```

</details>
