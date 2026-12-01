---
title: "Schema migrations: production-ready"
lang: en
track: mssql
kind: recipe
doc: advanced
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Schema migrations: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Expand, migrate, contract

So old and new application versions work together:

1. **Expand:** add the new (a column, a table) without breaking the old.
2. **Migrate:** the application writes to both places; data moves in batches.
3. **Contract:** remove the old when nobody uses it.

## Two DDL traps

A new column cannot be used in the same batch: the batch is compiled as a whole. Separate with `GO`.


```sql
CREATE TABLE jobs (id int);
INSERT jobs VALUES (1);
GO
ALTER TABLE jobs ADD priority int NOT NULL CONSTRAINT df_prio DEFAULT 0;
GO
SELECT COUNT(*) FROM jobs WHERE priority = 0;   -- 1
```

A column with a default constraint cannot be dropped while it exists (errors 5074, 4922):


```sql
ALTER TABLE jobs DROP CONSTRAINT df_prio;
ALTER TABLE jobs DROP COLUMN priority;
```

Name constraints yourself, otherwise the script must look up a generated name.

## Backfilling in batches


```sql
DECLARE @rows int = 1;
WHILE @rows > 0
BEGIN
    UPDATE TOP (1000) jobs SET id = id WHERE id < 0;   -- the condition selects rows not yet migrated
    SET @rows = @@ROWCOUNT;
END
```

## Sources

- [ALTER TABLE](https://learn.microsoft.com/sql/t-sql/statements/alter-table-transact-sql?view=sql-server-ver16)

## Related materials

- [Locking](../../modules/06-transactions/overview.en.md)
