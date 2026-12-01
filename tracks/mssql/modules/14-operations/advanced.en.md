---
title: "Operations: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 14-operations
part: 3
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Operations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## DMVs: what is happening now

Dynamic management views show the server's state.

```sql
-- running requests and who blocks whom
SELECT session_id, status, command, wait_type, wait_time, blocking_session_id
FROM sys.dm_exec_requests
WHERE session_id > 50;

-- open transactions of sessions
SELECT session_id, transaction_id FROM sys.dm_tran_session_transactions;

-- the most expensive cached queries by reads
SELECT TOP (3) q.total_logical_reads, q.execution_count, t.text
FROM sys.dm_exec_query_stats q
CROSS APPLY sys.dm_exec_sql_text(q.sql_handle) t
ORDER BY q.total_logical_reads DESC;
```

Many DMVs accumulate since server start and are lost on restart.

## tempdb

The shared temporary database: temporary tables, sorts, row versions. It is re-created at every start. Several equally sized files reduce contention on allocation pages; setup usually creates as many as there are processors, up to eight.

```sql
SELECT COUNT(*) FROM tempdb.sys.database_files WHERE type_desc = 'ROWS';   -- 8 on a 12-CPU host
SELECT cpu_count FROM sys.dm_os_sys_info;
```

## Error log

```sql
EXEC xp_readerrorlog 0, 1, N'SQL Server is now ready';
```

## Sources

- [Dynamic management views](https://learn.microsoft.com/sql/relational-databases/system-dynamic-management-views/system-dynamic-management-views?view=sql-server-ver16)
- [tempdb database](https://learn.microsoft.com/sql/relational-databases/databases/tempdb-database?view=sql-server-ver16)

## Related materials

- [Performance](../09-performance-plans/overview.en.md)
