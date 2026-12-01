---
title: "sqlcmd: basics"
lang: en
track: mssql
kind: library
doc: basics
slug: sqlcmd
part: 1
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# sqlcmd: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

`sqlcmd` is a console client. There are two variants: ODBC-based (part of SQL Server tools and the `mssql-tools` package) and Go-based (`go-sqlcmd`). The examples were checked with the ODBC variant from the learning container.

## Running

```bash
docker exec -it learn-mssql /opt/mssql-tools18/bin/sqlcmd -C -I -S localhost -U sa -P 'Learn_Passw0rd!'
```

| Switch | Purpose |
|---|---|
| `-S` | server |
| `-U`, `-P` | login and password |
| `-d` | database |
| `-C` | trust the server certificate |
| `-I` | `SET QUOTED_IDENTIFIER ON` (the ODBC variant defaults to `OFF`) |
| `-Q` | run a query and exit |
| `-i` | run a file |

In interactive mode `GO` sends a batch and `exit` leaves.

## Sources

- [sqlcmd utility](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility)

## Related materials

- [SQL Server basics](../../modules/01-mssql-basics/overview.en.md)
