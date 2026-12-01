---
title: "Partitioning: basics"
lang: en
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

# Partitioning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [indexes](../05-indexes/basics.en.md) · **Time:** ~2 h

## Why

Partitioning splits a large table or index into parts by the value of one column. The main benefit is data management: removing or loading a whole period quickly. To speed individual queries you need indexes first.

Three objects are needed: a **function** (boundaries), a **scheme** (where partitions live) and a table on that scheme.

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

Three boundaries give four partitions.

## LEFT and RIGHT

They decide where the boundary value itself goes. `RANGE RIGHT`: into the partition on the right, convenient for dates. `RANGE LEFT` (the default): into the one on the left.

```sql
SELECT $PARTITION.pf_month('2026-01-01'), $PARTITION.pf_month('2025-12-31');   -- 2, 1
```

## Beginner mistakes

- ❌ Partitioning a small table.
- ❌ Expecting faster queries without a filter on the partitioning key.

## Sources

- [Partitioned tables and indexes](https://learn.microsoft.com/sql/relational-databases/partitions/partitioned-tables-and-indexes?view=sql-server-ver16)
- [CREATE PARTITION FUNCTION](https://learn.microsoft.com/sql/t-sql/statements/create-partition-function-transact-sql?view=sql-server-ver16)

## Related materials

- [PostgreSQL: partitioning](../../../postgresql/modules/10-partitioning/overview.en.md)
