---
title: "Procedures, functions and triggers: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Procedures, functions and triggers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Error handling

`THROW` raises an error (user numbers start at 50000) or, with no arguments inside `CATCH`, re-raises the original. In `CATCH` you have `ERROR_NUMBER()`, `ERROR_MESSAGE()`, `ERROR_PROCEDURE()`, `ERROR_SEVERITY()`, `ERROR_LINE()`.

```sql
BEGIN TRY
    DECLARE @i int;
    EXEC add_product N'd', -1, @i OUTPUT;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER(), ERROR_MESSAGE(), ERROR_PROCEDURE();  -- 50001, ..., add_product
END CATCH
```

## Table-valued parameters

Pass a set of values in one call:

```sql
CREATE TYPE dbo.id_list AS TABLE (id int PRIMARY KEY);
GO
CREATE PROCEDURE get_many @ids dbo.id_list READONLY AS
    SELECT name FROM p WHERE id IN (SELECT id FROM @ids) ORDER BY id;
GO
DECLARE @l dbo.id_list;
INSERT @l VALUES (1), (3);
EXEC get_many @l;    -- a, c
```

## Triggers

A trigger runs **once per statement**, not per row. Changed rows are in the `inserted` and `deleted` pseudo-tables; write set-based code.

```sql
CREATE TRIGGER trg_price ON p AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    INSERT audit
    SELECT i.id, d.price, i.price FROM inserted i JOIN deleted d ON d.id = i.id
    WHERE d.price <> i.price;
END
GO
UPDATE p SET price = price + 1 WHERE id IN (1, 2);
SELECT * FROM audit ORDER BY id;     -- two rows from one statement
```

The trigger is part of the calling statement's transaction: `THROW` inside it cancels the change.

## SQL injection in dynamic SQL

Do not concatenate values into the query text. Pass parameters through `sp_executesql` and escape object names with `QUOTENAME`.

```sql
DECLARE @in nvarchar(30) = N'a'' OR 1=1 --';

EXEC sp_executesql N'SELECT name FROM p WHERE name = @n', N'@n nvarchar(30)', @n = @in;   -- no rows

DECLARE @bad nvarchar(max) = N'SELECT COUNT(*) FROM p WHERE name = ''' + @in + '''';
EXEC (@bad);                      -- injected: counts every row

SELECT QUOTENAME('a]b');          -- [a]]b]
```

## Sources

- [THROW](https://learn.microsoft.com/sql/t-sql/language-elements/throw-transact-sql?view=sql-server-ver16)
- [sp_executesql](https://learn.microsoft.com/sql/relational-databases/system-stored-procedures/sp-executesql-transact-sql?view=sql-server-ver16)
- [CREATE TRIGGER](https://learn.microsoft.com/sql/t-sql/statements/create-trigger-transact-sql?view=sql-server-ver16)
- [Table-valued parameters](https://learn.microsoft.com/sql/relational-databases/tables/use-table-valued-parameters-database-engine?view=sql-server-ver16)

## Related materials

- [Security](../13-security/overview.en.md)
