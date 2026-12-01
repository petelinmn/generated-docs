---
title: "SQL Server basics: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# SQL Server basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

We continue in the `shop` database.

## Batches and variables

A variable lives until the end of its batch:

```sql
DECLARE @x int = 1;
GO
SELECT @x;
```

```text
Msg 137, Level 15, State 2
Must declare the scalar variable "@x".
```

## Scripts and exit codes

Without `-b`, `sqlcmd` exits with 0 even after an error:

```bash
S="/opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P Learn_Passw0rd!"
$S -Q "SELECT 1/0"; echo $?       # Msg 8134 ... Divide by zero error encountered.  -> 0
$S -b -Q "SELECT 1/0"; echo $?    # the same message  -> 1
```

For CI and migrations always use `-b`.

## Connection encryption

`sqlcmd` from `mssql-tools18` encrypts and verifies the certificate. Without `-C`, a lab with a self-signed certificate fails with `certificate verify failed`. Production needs a trusted certificate, not `-C`.

## Case and spaces

String comparison follows the **collation**. This server's default is `SQL_Latin1_General_CP1_CI_AS`: `CI` means case-insensitive.

```sql
SELECT 'case' AS v WHERE 'abc' = 'ABC';
SELECT 'trail' AS v WHERE 'a' = 'a   ';
SELECT LEN('ab   ') AS len, DATALENGTH('ab   ') AS bytes, DATALENGTH(N'ab') AS nbytes;
```

```text
v
case

v
trail

len  bytes  nbytes
2    5      4
```

Under `=` trailing spaces make no difference, `LEN` does not count them, and `DATALENGTH` shows bytes.

## Identity and rollback

An `IDENTITY` value issued in a rolled back transaction is not reused:

```sql
BEGIN TRAN;
INSERT INTO app.users (name) VALUES (N'ghost');
ROLLBACK;
INSERT INTO app.users (name) VALUES (N'Grace');
SELECT id, name FROM app.users ORDER BY id;
```

```text
id  name
1   Ada
2   Linus
4   Grace
```

Never rely on gapless numbers.

## Finding things

```sql
SELECT name, compatibility_level, recovery_model_desc FROM sys.databases WHERE name IN ('master', 'model', 'shop') ORDER BY name;
SELECT s.name AS schema_name, t.name AS table_name FROM sys.tables t JOIN sys.schemas s ON s.schema_id = t.schema_id;
```

The `sys.*` catalog views are the main way to inspect objects; the standard `INFORMATION_SCHEMA` exists too. A new database inherits properties from `model`: here compatibility level 160 (SQL Server 2022) and the `FULL` recovery model.

## Best practices

- Always use two-part names.
- An explicit column list rather than `SELECT *` in application code.
- `SET NOCOUNT ON` in scripts and procedures suppresses row count messages.

## Common mistakes

- ❌ The application as `sa` → ✅ a dedicated least-privileged login.
- ❌ `FULL` recovery without log backups → ✅ the log keeps growing.

## Related materials

- [Data modeling and DDL](../03-data-modeling-ddl/overview.en.md)

## Sources

- [Collation and Unicode support](https://learn.microsoft.com/sql/relational-databases/collations/collation-and-unicode-support?view=sql-server-ver16)
- [model database](https://learn.microsoft.com/sql/relational-databases/databases/model-database?view=sql-server-ver16)
