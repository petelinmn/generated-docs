---
title: "Entity Framework Core"
lang: en
track: entity-framework-core
kind: track
doc: overview
slug: entity-framework-core
tags: [entity-framework-core, orm, dotnet, linq]
versions: "EF Core, .NET 11"
default_level: 6
status: draft
updated: 2026-12-28
---

# Entity Framework Core

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Entity Framework Core (EF Core) is an ORM for .NET: it maps C# classes to relational tables, translates LINQ queries to SQL, tracks changes to objects and saves them transactionally. The track goes from the first `DbContext` to migrations in production, internals and testing code that uses a database.

**Prerequisites:** [C#](../csharp/overview.en.md), SQL basics ([PostgreSQL](../postgresql/overview.en.md) or [SQL Server](../mssql/overview.en.md)); for web examples, [ASP.NET Core](../aspnet-core/overview.en.md).

Unfamiliar terms are explained in the [glossary](glossary.en.md): on the site they are highlighted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| SDK | the .NET 11 SDK |
| Database providers | SQLite (in-memory) for examples and tests; PostgreSQL and SQL Server in containers |
| Migrations tool | `dotnet ef` (the `dotnet-ef` package) |
| Module code | `code/`: a `Code.slnx` solution as in the C# track |
| Run all module tests | `dotnet test` in `code/` |

## Roadmap

Modules are generated at detail level **6** by default (theory, self-check, runnable examples and tests), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · ORM and DbContext](modules/01-orm-and-dbcontext/overview.en.md) — what an ORM is, `DbContext` and `DbSet`, providers, the first query
- [02 · Modelling basics](modules/02-modeling-basics/overview.en.md) — entities, keys, properties, conventions, Fluent API and attributes
- [03 · Querying with LINQ](modules/03-querying-with-linq/overview.en.md) — filters, projections, ordering, how LINQ becomes SQL
- [04 · Saving data](modules/04-saving-data/overview.en.md) — `Add`, `Update`, `Remove`, `SaveChanges`, `ExecuteUpdate` and `ExecuteDelete`
- [05 · Relationships](modules/05-relationships/overview.en.md) — one-to-one, one-to-many, many-to-many, foreign keys, cascades
- [06 · Migrations](modules/06-migrations/overview.en.md) — creating and applying, rollback, bundles, working in a team

### Part 2. Advanced topics

- [07 · Loading related data](modules/07-loading-related-data/overview.en.md) — `Include`, explicit and lazy loading, split queries, the N+1 problem
- [08 · Change tracking](modules/08-change-tracking/overview.en.md) — entity states, snapshots, `AsNoTracking`, disconnected entities
- [09 · Concurrency](modules/09-concurrency/overview.en.md) — optimistic concurrency, concurrency tokens, conflict resolution
- [10 · Transactions](modules/10-transactions/overview.en.md) — explicit transactions, execution strategies, isolation levels
- [11 · Advanced modelling](modules/11-advanced-modeling/overview.en.md) — owned types, TPH/TPT/TPC, value conversions, JSON columns, global filters
- [12 · Raw SQL](modules/12-raw-sql/overview.en.md) — `FromSql`, `SqlQuery`, stored procedures, views, database functions
- [13 · Performance](modules/13-performance/overview.en.md) — compiled queries, batching, context pooling, analysing generated SQL

### Part 3. Expert topics

- [14 · Testing code that uses EF Core](modules/14-testing/overview.en.md) — SQLite in-memory, Testcontainers, why not the InMemory provider
- [15 · Internals](modules/15-internals/overview.en.md) — the query pipeline, expression trees, the query cache, `ChangeTracker`
- [16 · Interceptors and auditing](modules/16-interceptors-and-auditing/overview.en.md) — interceptors, events, auditing, soft delete, multitenancy
- [17 · Patterns and architecture](modules/17-patterns-and-architecture/overview.en.md) — are repositories and Unit of Work needed, DDD aggregates, CQRS, Dapper alongside
- [18 · Migrations in production](modules/18-migrations-in-production/overview.en.md) — zero downtime, expand/contract, large tables

## Code review

[Code review tasks](code-review/overview.en.md): changes from PRs with planted problems, topics mixed.

## Related tracks

- [SQLAlchemy](../sqlalchemy/overview.en.md) — the same in Python
- [C#](../csharp/overview.en.md) — the language and LINQ
- [ASP.NET Core](../aspnet-core/overview.en.md) — the web layer, injecting `DbContext`
- [PostgreSQL](../postgresql/overview.en.md) — the server, indexes, query plans
- [Microsoft SQL Server](../mssql/overview.en.md) — the server and T-SQL
- [SQL](../sql/overview.en.md) — the query language LINQ is translated to
- [Testing](../testing/overview.en.md) — general testing approaches
- [03 · ORM mapping (SQLAlchemy)](../sqlalchemy/modules/03-orm-mapping/overview.en.md)

## Sources

- [EF Core documentation](https://learn.microsoft.com/en-us/ef/core/)
- [Entity Framework Core source code](https://github.com/dotnet/efcore)
