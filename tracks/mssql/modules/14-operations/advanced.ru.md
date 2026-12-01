---
title: "Эксплуатация: продвинутая теория"
lang: ru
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

# Эксплуатация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## DMV: что происходит сейчас

Динамические административные представления (dynamic management views) показывают состояние сервера.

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

Данные многих DMV накапливаются с запуска сервера и теряются при перезапуске.

## tempdb

Общая временная база: временные таблицы, сортировки, версии строк. Создаётся заново при каждом запуске. Несколько файлов одинакового размера снижают конкуренцию за служебные страницы; установщик обычно создаёт их по числу процессоров, но не больше восьми.

```sql
SELECT COUNT(*) FROM tempdb.sys.database_files WHERE type_desc = 'ROWS';   -- 8 on a 12-CPU host
SELECT cpu_count FROM sys.dm_os_sys_info;
```

## Журнал ошибок

```sql
EXEC xp_readerrorlog 0, 1, N'SQL Server is now ready';
```

## Источники

- [Dynamic management views](https://learn.microsoft.com/sql/relational-databases/system-dynamic-management-views/system-dynamic-management-views?view=sql-server-ver16)
- [tempdb database](https://learn.microsoft.com/sql/relational-databases/databases/tempdb-database?view=sql-server-ver16)

## Связанные материалы

- [Производительность](../09-performance-plans/overview.ru.md)
