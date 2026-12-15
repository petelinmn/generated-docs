---
title: "Migrations in production: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Migrations in production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [migration basics](../06-migrations/basics.en.md). Code: [Schema.cs](code/Examples/Schema.cs), [Ex01_ExpandContract.cs](code/Examples/Ex01_ExpandContract.cs).

## What sets production apart

In development the schema is updated with `dotnet ef database update` from a developer machine. In production that is not enough: the database is changed not by a person with a laptop but by a release pipeline; the change must be reviewed beforehand; several replicas of the application may run at once; a mistake must be fixable.

## Ways to apply migrations

According to the EF Core documentation (the page "Applying migrations"):

| Way | When | Command or call |
|---|---|---|
| A migration bundle | automated deployment | `dotnet ef migrations bundle --output artifacts/efbundle`, run `efbundle --connection "..."` |
| An SQL script | review, editing or handing to a DBA is needed | `dotnet ef migrations script --idempotent --output artifacts/migrations.sql` |
| `dotnet ef database update` | development | not suited for managing production |
| `Migrate()` at application startup | prototypes; in production — carefully | `context.Database.Migrate()` |

The documentation directly advises not to run migrations from the entry point of every replica and to apply them with a separate identity that has schema permissions, not with the application's own account. A script can be built between two migrations: `dotnet ef migrations script AddNewTables AddAuditTable`; if `from` is newer than `to`, the result is a rollback script.

## A script between two migrations

The `IMigrator` service does the same. The script between the migrations `Create` and `DropName` from the examples (the transactions and the `__EFMigrationsHistory` records are generated):

```text
BEGIN TRANSACTION;
ALTER TABLE "Customers" ADD "FullName" TEXT NULL;
UPDATE Customers SET FullName = Name
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260102000000_AddFullName', '11.0.0');
COMMIT;
BEGIN TRANSACTION;
ALTER TABLE Customers DROP COLUMN Name
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260103000000_DropName', '11.0.0');
COMMIT;
```

Every migration is wrapped in its own transaction (empty lines and comments are dropped). A person reads such a script before the release.

## Which migrations are applied

```csharp
context.Database.GetAppliedMigrations();   // Create, AddFullName
context.Database.GetPendingMigrations();   // DropName
```

Verified on a database migrated to `AddFullName`: `20260101000000_Create` and `20260102000000_AddFullName` are applied, `20260103000000_DropName` is pending.

## Capabilities depend on the provider

SQLite does not support an idempotent script (one that checks `__EFMigrationsHistory` for what is already applied): the call `GenerateScript(..., MigrationsSqlGenerationOptions.Idempotent)` throws `NotSupportedException` with the message `Generating idempotent scripts for migrations is not currently supported for SQLite`. Other providers have their own capabilities, see the provider documentation. So checking migrations on SQLite alone does not replace checking on the target server (see [testing](../14-testing/basics.en.md)).

## Related materials

- [Advanced level](advanced.en.md): expand/contract and filling in batches.
- [Migrations](../06-migrations/basics.en.md), [transactions](../10-transactions/basics.en.md).
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md).

## Sources

- [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Managing migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
