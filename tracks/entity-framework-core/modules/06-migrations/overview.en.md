---
title: "Migrations"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 06-migrations
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, migrations, schema, dotnet-ef, bundle]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Migrations

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A migration is a versioned change to the database schema written as code: `Up` applies it, `Down` reverts it. EF Core compares the model with the last snapshot (`ModelSnapshot`) and creates a migration for the difference. Applied migrations are stored in the `__EFMigrationsHistory` table.

## Key ideas

- **`dotnet ef migrations add <Name>`** creates three files: the migration, its `Designer` and the updated model snapshot.
- **`dotnet ef database update [target]`** applies pending migrations or moves the database to the given one (backwards too).
- **The history** is the table `__EFMigrationsHistory`: one row per migration.
- **Migrations are code:** `Up` may call `migrationBuilder.Sql(...)`, which makes a data migration.
- **A script and a bundle:** `migrations script` produces SQL for review, `migrations bundle` a self-contained executable for deployment.
- **`EnsureCreated` and `Migrate` are incompatible:** the first creates no history, and `Migrate` fails after it.
- **Model drift:** `HasPendingModelChanges()` and `migrations has-pending-model-changes` show that the model changed without a migration.

## Minimal example

```bash
dotnet ef migrations add Initial
dotnet ef database update
```

```csharp
using BlogContext context = db.CreateContext();
context.Database.Migrate();   // applies everything that is pending
```

## When to use and when not

- ✅ Any database whose schema evolves together with the code.
- ✅ In a team: migrations live in the repository next to the code.
- ❌ `Migrate()` at application start in multi-instance production: races and permissions — see [module 18](../../overview.en.md#part-3-expert-topics).
- ❌ One-off prototypes and tests: `EnsureCreated` is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | creating, applying, rolling back, the history |
| [2. Advanced](advanced.en.md) | scripts, bundles, data migrations, teamwork |
| [3. Expert](expert.en.md) | the model snapshot, how `Migrator` works, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` (with ready migrations) and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [07 · Loading related data](../07-loading-related-data/overview.en.md)
- Previous module: [Relationships](../05-relationships/overview.en.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/overview.en.md) — the short version of the topic
- [SQL](../../../sql/overview.en.md) — the DDL that migrations generate
- [Migrations in production](../18-migrations-in-production/overview.en.md): expand/contract, bundles, scripts
- [Track glossary](../../glossary.en.md)
- [08 · Alembic migrations (SQLAlchemy)](../../../sqlalchemy/modules/08-alembic/overview.en.md)
