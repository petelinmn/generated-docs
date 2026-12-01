---
title: "Exercises: T-SQL queries"
lang: en
track: mssql
kind: module
doc: exercises
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Exercises: T-SQL queries

🌐 [Русский](exercises.ru.md) · **English**

> In an empty database create the table and data from [basics](basics.en.md), then solve.

## 0. Data

```sql
CREATE TABLE orders (id int PRIMARY KEY, customer nvarchar(50) NOT NULL, status varchar(20) NOT NULL, total decimal(10,2) NOT NULL, discount decimal(10,2) NULL);
INSERT INTO orders VALUES (1,N'ann','paid',30,NULL),(2,N'bob','new',20,5),(3,N'ann','paid',50,0),(4,N'cat','new',20,NULL),(5,N'bob','canceled',70,NULL);
```

## 1. 🟢 Totals without canceled

**Task:** order totals per customer excluding canceled, descending.

<details><summary>Solution</summary>

```sql
SELECT customer, SUM(total) AS total FROM orders
WHERE status <> 'canceled' GROUP BY customer ORDER BY total DESC;
```

`ann` 80, then `bob` and `cat` with 20.

</details>

## 2. 🟡 The largest order of each

**Task:** one most expensive order per customer.

<details><summary>Hint</summary>

`ROW_NUMBER` in a CTE.

</details>

<details><summary>Solution</summary>

```sql
WITH ranked AS (
    SELECT id, customer, total, ROW_NUMBER() OVER (PARTITION BY customer ORDER BY total DESC, id) AS rn
    FROM orders)
SELECT id, customer, total FROM ranked WHERE rn = 1 ORDER BY customer;
```

</details>

## 3. 🟡 Share of the total

**Task:** each order's percentage of the grand total.

<details><summary>Solution</summary>

```sql
SELECT id, CAST(100.0 * total / SUM(total) OVER () AS decimal(5,1)) AS percent_of_all
FROM orders ORDER BY id;
```

</details>
