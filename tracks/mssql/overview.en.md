---
title: "Microsoft SQL Server"
lang: en
track: mssql
kind: track
doc: overview
slug: mssql
tags: [mssql, sql-server, t-sql, relational-database, transactions, indexes]
versions: "SQL Server 2022 (16.x)"
default_level: 4
status: draft
updated: 2026-12-01
---

# Microsoft SQL Server

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Microsoft SQL Server is a relational database with the T-SQL language, ACID transactions, a query optimizer and rich administration tooling. It runs on Windows and Linux, and Azure SQL is its cloud form. It is a common choice for .NET backends. The track goes from the first query to plans, locking and operations.

**Prerequisites:** SQL knowledge is not required; you need Docker and a command line. If you know [PostgreSQL](../postgresql/overview.en.md), watch for the differences.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Server | SQL Server 2022 in Docker: `mcr.microsoft.com/mssql/server:2022-latest` |
| Client | `sqlcmd` inside the container, SSMS or VS Code |
| Module code | at levels 5–6: `code/` with a .NET solution, `Microsoft.Data.SqlClient` and xUnit v3 |
| Run module tests | `dotnet test` in `code/`; tests that need a server are skipped without `localhost:1433` |

```bash
docker run -d --name learn-mssql -e ACCEPT_EULA=Y -e MSSQL_PID=Developer \
  -e 'MSSQL_SA_PASSWORD=Learn_Passw0rd!' -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
docker exec -it learn-mssql /opt/mssql-tools18/bin/sqlcmd -C -I -S localhost -U sa -P 'Learn_Passw0rd!'
```

> `ACCEPT_EULA=Y` means you accept Microsoft's license agreement; the Developer edition is not for production. The password and port are for a disposable local lab only. `-C` trusts the self-signed certificate, `-I` turns `QUOTED_IDENTIFIER` on.

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). The default detail level is **4** (theory and self-check).

### Part 1. Fundamentals

- [01 · SQL Server basics](modules/01-mssql-basics/overview.en.md) — instance, databases, schemas, `sqlcmd`, batches and `GO`
- [02 · T-SQL queries](modules/02-tsql-queries/overview.en.md) — `SELECT`, `TOP`, paging, `NULL`, aggregates, windows
- [03 · Data modeling and DDL](modules/03-data-modeling-ddl/overview.en.md) — types, keys, constraints, schema changes
- [04 · Joins and subqueries](modules/04-joins-and-subqueries/overview.en.md) — JOIN, APPLY, CTE, EXISTS

### Part 2. Advanced topics

- [05 · Indexes](modules/05-indexes/overview.en.md) — clustered and nonclustered, covering, filtered, columnstore
- [06 · Transactions and locking](modules/06-transactions/overview.en.md) — isolation levels, RCSI, locks, deadlocks
- [07 · Procedures, functions and triggers](modules/07-programmability/overview.en.md) — T-SQL programming, error handling
- [08 · JSON and XML](modules/08-json-xml/overview.en.md) — `OPENJSON`, `FOR JSON`, indexing JSON
- [09 · Performance and query plans](modules/09-performance-plans/overview.en.md) — plans, statistics, parameter sniffing, Query Store

### Part 3. Expert topics

- [10 · Partitioning](modules/10-partitioning/overview.en.md) — partition functions and schemes, switch
- [11 · High availability](modules/11-high-availability/overview.en.md) — Always On, replication, log shipping
- [12 · Backups and recovery](modules/12-backups-and-recovery/overview.en.md) — recovery models, point-in-time restore
- [13 · Security](modules/13-security/overview.en.md) — logins, users, roles, RLS, encryption
- [14 · Operations](modules/14-operations/overview.en.md) — configuration, DMVs, tempdb, maintenance

## Libraries and tools

- [Microsoft.Data.SqlClient](libraries/sqlclient/overview.en.md) — .NET driver
- [Dapper](libraries/dapper/overview.en.md) — micro-ORM
- [sqlcmd](tools/sqlcmd/overview.en.md) — console client
- [SSMS](tools/ssms/overview.en.md) — graphical administration

## Recipes

- [Pagination](recipes/pagination/overview.en.md)
- [Race-free upsert](recipes/upsert/overview.en.md)
- [Schema migrations](recipes/schema-migrations/overview.en.md)
- [A job queue in a table](recipes/job-queue/overview.en.md)

## Projects

- [Order service](projects/order-service/overview.en.md) — schema, transactions, query plans

## Related tracks

- [PostgreSQL](../postgresql/overview.en.md) — another relational database
- [C# / .NET](../csharp/overview.en.md) — EF Core and data access
- [Database internals](../databases-internals/overview.en.md) — pages, WAL, MVCC, replication and sharding from the inside

## Sources

- [SQL Server documentation](https://learn.microsoft.com/sql/sql-server/?view=sql-server-ver16)
- [Run SQL Server Linux containers](https://learn.microsoft.com/sql/linux/quickstart-install-connect-docker?view=sql-server-ver16)
- [Transact-SQL reference](https://learn.microsoft.com/sql/t-sql/language-reference?view=sql-server-ver16)
