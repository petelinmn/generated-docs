---
title: "Migrations in production"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 18-migrations-in-production
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Migrations in production

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In development a migration is applied with `dotnet ef database update`. In production other things matter: how to apply schema changes without stopping the application, how to review them before the release and what to do when something goes wrong. The module covers the ways to apply (script, bundle, `Migrate` at startup), the **expand/contract** scheme for renames without downtime, filling big tables in batches and automatic checks of migrations for destructive operations.

## Key ideas

- **Do not run `Migrate()` from every application replica:** use a migration bundle for automation, an SQL script when a DBA must review.
- **The schema changes before the code and after it:** during a rollout the old and new versions run together, the schema must fit both.
- **Expand/contract:** add the new (expand), move the data and the application, remove the old (contract) only when the old version is gone.
- **`Down` does not bring data back,** only the shape: rolling forward with a corrective migration is more reliable.
- **Fill big tables in batches:** short locks, restartability, measurability.
- **Check migrations automatically:** CI finds `DropColumn`, `DropTable`, `RenameColumn` and raw SQL with `DROP`.
- **Provider capabilities differ:** SQLite has no idempotent scripts and cannot rebuild a table without a model.

## Minimal example

```csharp
// Expand: nullable column + copy; the old release keeps working.
migrationBuilder.AddColumn<string>(name: "FullName", table: "Customers", nullable: true);
migrationBuilder.Sql("UPDATE Customers SET FullName = Name");
// Contract (a later release): migrationBuilder.DropColumn("Name", "Customers");
```

## When to use and when not to

- ✅ Any rollout with several replicas or without a downtime window: expand/contract.
- ✅ Large tables: filling in batches as a separate step.
- ✅ Any destructive change: review the script and check in CI.
- ❌ `Migrate()` at the start of every replica in production.
- ❌ Renaming a property without editing the migration: EF Core creates `DropColumn` and `AddColumn`, the data is lost.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | ways to apply: script, bundle, `Migrate`; the status and the script between migrations |
| [2. Advanced](advanced.en.md) | expand/contract over three releases, filling in batches, checking migrations |
| [3. Expert](expert.en.md) | `Down` and data loss, provider limits, locks and transactions, gotchas, interview questions, checklist |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Previous module: [Patterns and architecture](../17-patterns-and-architecture/overview.en.md)
- Migration basics: [Migrations](../06-migrations/overview.en.md)
- [Transactions](../10-transactions/overview.en.md), [Concurrency](../09-concurrency/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)
- [Track glossary](../../glossary.en.md)
