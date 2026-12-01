---
title: "Секционирование: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 10-partitioning
part: 3
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Секционирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [индексы](../05-indexes/basics.ru.md) · **Время:** ~2 ч

## Зачем

Секционирование делит большую таблицу или индекс на части по значению одного столбца. Главная польза — управление данными: быстро убрать или загрузить целый период. Для ускорения отдельных запросов сначала нужны индексы.

Нужны три объекта: **функция** (границы), **схема** (где лежат секции) и таблица на этой схеме.

```sql
CREATE PARTITION FUNCTION pf_month (date)
    AS RANGE RIGHT FOR VALUES ('2026-01-01', '2026-02-01', '2026-03-01');
CREATE PARTITION SCHEME ps_month AS PARTITION pf_month ALL TO ([PRIMARY]);

CREATE TABLE events (id int IDENTITY, day date NOT NULL, v int,
    CONSTRAINT pk_events PRIMARY KEY (day, id)) ON ps_month(day);

INSERT events (day, v) VALUES ('2025-12-31',1), ('2026-01-01',2), ('2026-01-15',3), ('2026-02-01',4), ('2026-03-05',5);

SELECT partition_number, rows FROM sys.partitions
WHERE object_id = OBJECT_ID('events') AND index_id = 1 ORDER BY partition_number;   -- 1, 2, 1, 1
```

Три границы дают четыре секции.

## LEFT и RIGHT

Определяют, куда попадает само граничное значение. `RANGE RIGHT`: в секцию справа — удобно для дат. `RANGE LEFT` (по умолчанию): в секцию слева.

```sql
SELECT $PARTITION.pf_month('2026-01-01'), $PARTITION.pf_month('2025-12-31');   -- 2, 1
```

## Ошибки новичка

- ❌ Секционировать небольшую таблицу.
- ❌ Ждать ускорения запросов без фильтра по ключу секционирования.

## Источники

- [Partitioned tables and indexes](https://learn.microsoft.com/sql/relational-databases/partitions/partitioned-tables-and-indexes?view=sql-server-ver16)
- [CREATE PARTITION FUNCTION](https://learn.microsoft.com/sql/t-sql/statements/create-partition-function-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [PostgreSQL: секционирование](../../../postgresql/modules/10-partitioning/overview.ru.md)
