---
title: "Exercises: indexes"
lang: en
track: mssql
kind: module
doc: exercises
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: indexes

🌐 [Русский](exercises.ru.md) · **English**

> Use the test bed from [basics](basics.en.md).

## 1. 🟢 Find and cover

**Task:** speed up `SELECT created, amount FROM sales WHERE customer_id = 7` without visiting the clustered index.

<details><summary>Hint</summary>

A key plus `INCLUDE`.

</details>

<details><summary>Solution</summary>

```sql
CREATE INDEX ix_cust_cover ON sales (customer_id) INCLUDE (created, amount);
SET STATISTICS IO ON;
SELECT created, amount FROM sales WHERE customer_id = 7;
SET STATISTICS IO OFF;
```

</details>

## 2. 🟡 Rewrite for a seek

**Task:** rewrite `WHERE YEAR(created) = 2025 AND MONTH(created) = 3`.

<details><summary>Hint</summary>

A half-open date range.

</details>

<details><summary>Solution</summary>

```sql
CREATE INDEX ix_created ON sales (created);
SELECT COUNT(*) FROM sales WHERE created >= '20250301' AND created < '20250401';
```

</details>

## 3. 🟡 An index for open rows only

<details><summary>Hint</summary>

`WHERE` in `CREATE INDEX`.

</details>

<details><summary>Solution</summary>

```sql
CREATE INDEX ix_open_customer ON sales (customer_id) INCLUDE (amount) WHERE status = 'open';
SELECT customer_id, SUM(amount) FROM sales WHERE status = 'open' GROUP BY customer_id;
```

</details>

## 4. 🔴 Find the unused

**Task:** list the table's nonclustered indexes with their seek and update counts.

<details><summary>Hint</summary>

`sys.indexes` and `sys.dm_db_index_usage_stats`.

</details>

<details><summary>Solution</summary>

```sql
SELECT i.name, COALESCE(s.user_seeks, 0) AS seeks, COALESCE(s.user_updates, 0) AS updates
FROM sys.indexes i
LEFT JOIN sys.dm_db_index_usage_stats s
  ON s.object_id = i.object_id AND s.index_id = i.index_id AND s.database_id = DB_ID()
WHERE i.object_id = OBJECT_ID('sales') AND i.type_desc = 'NONCLUSTERED';
```

Usage statistics reset when the server restarts: draw conclusions only after a sufficient period.

</details>
