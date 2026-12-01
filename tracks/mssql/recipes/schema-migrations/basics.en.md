---
title: "Schema migrations: minimal solution"
lang: en
track: mssql
kind: recipe
doc: basics
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Schema migrations: minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DDL](../../modules/03-data-modeling-ddl/basics.en.md), [transactions](../../modules/06-transactions/basics.en.md)

## The idea

Every schema change is a numbered script in the repository; a version table remembers the applied ones.


```sql
CREATE TABLE schema_version (version int PRIMARY KEY, applied_at datetime2 NOT NULL DEFAULT SYSUTCDATETIME());
```
```sql
SET XACT_ABORT ON;
BEGIN TRAN;
EXEC sp_getapplock @Resource = 'migrations', @LockMode = 'Exclusive';
IF NOT EXISTS (SELECT 1 FROM schema_version WHERE version = 1)
BEGIN
    CREATE TABLE customers (id int IDENTITY PRIMARY KEY, name nvarchar(100) NOT NULL);
    INSERT schema_version (version) VALUES (1);
    PRINT 'applied 1';
END
ELSE PRINT 'skipped 1';
COMMIT;
```

A second run prints `skipped 1`. `sp_getapplock` stops two application instances from migrating at once. Many DDL statements roll back with the transaction.

## Sources

- [sp_getapplock](https://learn.microsoft.com/sql/relational-databases/system-stored-procedures/sp-getapplock-transact-sql?view=sql-server-ver16)

## Related materials

- [EF Core and migrations](../../../csharp/modules/15-ef-core/overview.en.md)
