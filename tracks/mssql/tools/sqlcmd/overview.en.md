---
title: "sqlcmd"
lang: en
track: mssql
kind: library
doc: overview
slug: sqlcmd
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# sqlcmd

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The SQL Server console client for queries and scripts.

## Key ideas

- `-b` for automation.
- `GO` separates batches.
- The two variants differ.

## Minimal example

```bash
sqlcmd -C -S localhost -U sa -Q "SELECT @@VERSION"
```

## When to use and when not

- ✅ Scripts and containers.
- ❌ Visual plan analysis.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | running and switches |
| [2. Advanced](advanced.en.md) | scripts, exit codes |
| [3. Expert](expert.en.md) | gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql sqlcmd level 6` |

## Related materials

- Alongside: [SSMS](../ssms/overview.en.md)
- Prerequisites: [basics](../../modules/01-mssql-basics/overview.en.md)
- [clickhouse-client — the ClickHouse command-line client](../../../clickhouse/tools/clickhouse-client/overview.en.md)
The Redis counterpart: [redis-cli](../../../redis/tools/redis-cli/overview.en.md).
