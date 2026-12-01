---
title: "SQL Server basics: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# SQL Server basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** Docker, a command line · **Time:** ~2 h

## Why it matters

SQL Server keeps data in tables, checks it with constraints and runs queries written in T-SQL, Microsoft's dialect of SQL.

## How it is organized

| Level | What it is |
|---|---|
| instance | a running server |
| database | an isolated set of objects with its own log |
| schema | a namespace inside a database, `dbo` by default |
| object | table, view, procedure |

System databases: `master`, `model` (the template for new ones), `msdb`, `tempdb`.

## Run and connect

The container and the connect command are in the [track environment](../../overview.en.md#environment). Create the `shop` database and switch to it:

```sql
CREATE DATABASE shop;
GO
USE shop;
GO
SELECT DB_NAME() AS db, SUSER_SNAME() AS login_name, USER_NAME() AS user_name, SCHEMA_NAME() AS default_schema;
```

```text
db    login_name  user_name  default_schema
shop  sa          dbo        dbo
```

`GO` is not a T-SQL statement but a **batch** separator understood by the client (`sqlcmd`, SSMS). A batch is sent to the server as a whole.

## A schema and a table

```sql
CREATE SCHEMA app;
GO
CREATE TABLE app.users (
    id int IDENTITY(1,1) PRIMARY KEY,
    name nvarchar(100) NOT NULL,
    created_at datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
INSERT INTO app.users (name) VALUES (N'Ada'), (N'Linus');
SELECT id, name FROM app.users ORDER BY id;
```

```text
id  name
1   Ada
2   Linus
```

- `IDENTITY(1,1)` is an auto number: seed and step.
- `nvarchar` stores Unicode; write its string literals as `N'...'`.
- Name tables with their schema: `app.users`.

Without the schema the table is not found, because your default schema is `dbo`:

```sql
SELECT * FROM users;
```

```text
Msg 208, Level 16, State 1
Invalid object name 'users'.
```

## Handy sqlcmd

| Option or command | Purpose |
|---|---|
| `-S`, `-U`, `-P`, `-d` | server, login, password, database |
| `-i file.sql`, `-Q "..."` | run a file or a query and exit |
| `-b` | non-zero exit code on error |
| `-I` | `SET QUOTED_IDENTIFIER ON` |
| `-C` | trust the server certificate |
| `-W` | strip padding spaces |
| `QUIT` | leave interactive mode |

## Beginner mistakes

- ❌ Writing `'text'` into `nvarchar` without `N` → ✅ `N'text'`: otherwise characters outside the code page become `?`.
- ❌ Treating `GO` as SQL in application code → ✅ the driver does not understand it.
- ❌ Working in `master` → ✅ your own database and `USE`.

## Related materials

- [PostgreSQL basics](../../../postgresql/modules/01-postgresql-basics/overview.en.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)

## Sources

- [sqlcmd utility](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility?view=sql-server-ver16)
- [CREATE SCHEMA](https://learn.microsoft.com/sql/t-sql/statements/create-schema-transact-sql?view=sql-server-ver16)
