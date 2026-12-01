---
title: "sqlcmd: advanced"
lang: en
track: mssql
kind: library
doc: advanced
slug: sqlcmd
part: 1
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# sqlcmd: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Scripts and the exit code

By default execution continues after an error and the exit code may be 0. With `-b` `sqlcmd` stops and returns 1, which CI needs.

The file `s.sql`:

```sql
SELECT $(n) AS n;
GO
SELECT * FROM missing;
GO
SELECT 2;
```

```bash
sqlcmd -C -I -S localhost -U sa -i s.sql -v n=1; echo $?      # runs SELECT 2 too, exit 0
sqlcmd -C -I -S localhost -U sa -b -i s.sql -v n=1; echo $?   # stops at the error, exit 1
```

`-v` sets the `$(name)` variable. It is textual substitution: do not feed it unchecked input.

## Password off the command line

```bash
SQLCMDPASSWORD='...' sqlcmd -C -S localhost -U sa -Q "SELECT 7"
```

## Output format

```bash
sqlcmd ... -h -1 -W -s "," -o out.csv -Q "SET NOCOUNT ON; SELECT 1, 2"
```

`-h -1` removes headers, `-W` trailing spaces, `-s` sets the separator, `-o` the file. `-W` cannot be combined with `-y` or `-Y`.

## Sources

- [sqlcmd utility](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility)

## Related materials

- [Schema migrations](../../recipes/schema-migrations/overview.en.md)
