---
title: "Производительность и планы: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Производительность и планы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Parameter sniffing

План процедуры строится под значения параметров первого вызова и переиспользуется. На перекошенных данных это заметно.

> Для чистоты опыта оптимизация, чувствительная к параметрам (Parameter Sensitive Plan, 2022), выключена.

```sql
ALTER DATABASE SCOPED CONFIGURATION SET PARAMETER_SENSITIVE_PLAN_OPTIMIZATION = OFF;
GO
CREATE PROCEDURE by_grp @g int AS SELECT MAX(pad) FROM t WHERE grp = @g;
GO
SET STATISTICS IO ON;
EXEC by_grp 55000;   -- 5 logical reads
EXEC by_grp 1;       -- 150089: the seek plan reused for 50000 rows
GO
EXEC sp_recompile 'by_grp';
GO
EXEC by_grp 1;       -- 1629: compiled for 1, a scan
EXEC by_grp 55000;   -- 1629: the scan reused for one row
```

## Что можно сделать

| Приём | Эффект | Цена |
|---|---|---|
| `OPTION (RECOMPILE)` | план под текущие значения | компиляция каждый раз |
| `OPTION (OPTIMIZE FOR (...))` | план под выбранное значение | другим может не подойти |
| подходящий покрывающий индекс | один план хорош для всех | место и запись |
| PSP (уровень совместимости 160) | несколько вариантов плана для одного запроса | помогает не во всех случаях |
| подсказки Query Store | исправить без изменения кода | нужно сопровождать |

## Статистика

Описывает распределение значений. По умолчанию создаётся и обновляется автоматически.

```sql
SELECT s.name, p.rows, p.rows_sampled, p.modification_counter
FROM sys.stats s
CROSS APPLY sys.dm_db_stats_properties(s.object_id, s.stats_id) p
WHERE s.object_id = OBJECT_ID('t');

DBCC SHOW_STATISTICS ('t', 'ix_grp') WITH STAT_HEADER;
```

## Query Store

Хранит историю запросов, планов и показателей внутри базы; позволяет найти «подорожавший» запрос и принудительно вернуть прежний план. В SQL Server 2022 включён по умолчанию для новых баз.

```sql
SELECT actual_state_desc FROM sys.database_query_store_options;   -- READ_WRITE
```

## Источники

- [Parameter Sensitive Plan optimization](https://learn.microsoft.com/sql/relational-databases/performance/parameter-sensitive-plan-optimization?view=sql-server-ver16)
- [Query Store](https://learn.microsoft.com/sql/relational-databases/performance/monitoring-performance-by-using-the-query-store?view=sql-server-ver16)

## Связанные материалы

- [Процедуры](../07-programmability/overview.ru.md)
