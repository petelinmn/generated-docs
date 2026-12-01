---
title: "Procedures, functions and triggers: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Procedures, functions and triggers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [transactions](../06-transactions/basics.en.md) · **Time:** ~3 h

```sql
CREATE TABLE p (id int IDENTITY PRIMARY KEY, name nvarchar(30), price decimal(10,2));
CREATE TABLE audit (id int, old decimal(10,2), new decimal(10,2));
INSERT p VALUES (N'a', 10), (N'b', 20);
```

## Stored procedure

A named set of statements on the server with parameters, including output ones (`OUTPUT`).

```sql
CREATE OR ALTER PROCEDURE add_product @name nvarchar(30), @price decimal(10,2), @id int OUTPUT AS
BEGIN
    SET NOCOUNT ON;
    IF @price < 0 THROW 50001, 'Price must be non-negative', 1;
    INSERT p VALUES (@name, @price);
    SET @id = SCOPE_IDENTITY();
END
GO
DECLARE @i int;
EXEC add_product N'c', 5, @i OUTPUT;
SELECT @i;   -- 3
```

`SCOPE_IDENTITY()` returns the value created in the current scope, not by a trigger.

## Functions

| Kind | Returns | Use |
|---|---|---|
| scalar | one value | `SELECT dbo.f(x)` |
| inline table-valued (inline TVF) | the result of one `SELECT` | in `FROM`, like a view with parameters |
| multi-statement table-valued | a table filled by code | in `FROM`; harder on the optimizer |

```sql
CREATE FUNCTION dbo.with_tax(@p decimal(10,2)) RETURNS decimal(10,2) AS BEGIN RETURN @p * 1.2 END
GO
CREATE FUNCTION dbo.cheaper(@max decimal(10,2)) RETURNS TABLE
AS RETURN (SELECT id, name, price FROM p WHERE price < @max)
GO
SELECT dbo.with_tax(10);                    -- 12.00
SELECT name FROM dbo.cheaper(15) ORDER BY id;  -- a, c
```

## Beginner mistakes

- ❌ Calling a scalar function without the `dbo.` schema.
- ❌ A forgotten `SET NOCOUNT ON`: extra row-count messages.
- ❌ The `sp_` prefix on your procedures: it names system ones.

## Sources

- [CREATE PROCEDURE](https://learn.microsoft.com/sql/t-sql/statements/create-procedure-transact-sql?view=sql-server-ver16)
- [CREATE FUNCTION](https://learn.microsoft.com/sql/t-sql/statements/create-function-transact-sql?view=sql-server-ver16)

## Related materials

- [PostgreSQL: views and functions](../../../postgresql/modules/07-views-functions/overview.en.md)
