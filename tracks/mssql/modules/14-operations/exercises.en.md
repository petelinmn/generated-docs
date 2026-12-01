---
title: "Exercises: operations"
lang: en
track: mssql
kind: module
doc: exercises
slug: 14-operations
part: 3
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: operations

🌐 [Русский](exercises.ru.md) · **English**

> On the learning container, in any test database.

## 1. 🟢 Check the database

<details><summary>Hint</summary>

`DBCC CHECKDB` without informational messages.

</details>

<details><summary>Solution</summary>

```sql
DBCC CHECKDB WITH NO_INFOMSGS;
SELECT 'checked';
```

</details>

## 2. 🟡 Table sizes

**Task:** rank tables by used pages.

<details><summary>Hint</summary>

`sys.dm_db_partition_stats`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE big (id int PRIMARY KEY, pad char(1000) DEFAULT 'x');
INSERT big (id) SELECT value FROM GENERATE_SERIES(1, 500);

SELECT OBJECT_NAME(p.object_id) AS table_name, SUM(p.used_page_count) AS pages
FROM sys.dm_db_partition_stats p
JOIN sys.tables t ON t.object_id = p.object_id
GROUP BY p.object_id
ORDER BY pages DESC;
```

</details>

## 3. 🟡 Find an open transaction

<details><summary>Hint</summary>

`sys.dm_tran_session_transactions`.

</details>

<details><summary>Solution</summary>

```sql
BEGIN TRAN;
CREATE TABLE tmp (id int);
SELECT s.session_id, s.login_name
FROM sys.dm_tran_session_transactions t
JOIN sys.dm_exec_sessions s ON s.session_id = t.session_id;
ROLLBACK;
```

</details>
