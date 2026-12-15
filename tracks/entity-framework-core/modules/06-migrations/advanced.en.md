---
title: "Migrations: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 06-migrations
part: 1
tags: [ef-core, migrations, script, bundle, data-migration]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Migrations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Code: [Ex03_Scripts.cs](code/Examples/Ex03_Scripts.cs), [Ex02_Migrate.cs](code/Examples/Ex02_Migrate.cs).

## SQL scripts

```bash
dotnet ef migrations script
```

The script for SQLite (an excerpt):

```sql
CREATE TABLE "Posts" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Posts" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL
);
...
ALTER TABLE "Posts" ADD "Views" INTEGER NOT NULL DEFAULT 0;
```

Each migration is wrapped in a transaction and adds a row to `__EFMigrationsHistory`. From code — `IMigrator.GenerateScript()`. The script goes to the database administrator for review. A range: `migrations script <from> <to>`.

An **idempotent** script (`--idempotent`) checks the history before each step and is safe to run again, but **SQLite does not support it**: `NotSupportedException` (checked, both with the command and with `GenerateScript(Idempotent)`). On SQL Server and PostgreSQL it is available.

## Bundles

```bash
dotnet ef migrations bundle --force
# Building bundle... Done. Migrations Bundle: ...\efbundle.exe
```

A bundle is a self-contained executable: it applies migrations without needing the SDK or the sources. The connection string is passed with the `--connection` argument. Handy for delivery pipelines.

## Data migrations

A migration is code, so `Up` can run SQL:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.Sql("UPDATE \"Posts\" SET \"Views\" = length(\"Title\")");
}
```

In the example the rows `hello` and `hi`, added before the migration, got `Views` 5 and 2 (checked). `Down` is left empty: the data cannot be restored — say so in a comment.

## Teamwork

- Migrations live in the repository, and so does the model snapshot; merge conflicts in the snapshot are solved by recreating the migration: `migrations remove`, merge, `migrations add`.
- Do not change applied migrations: for colleagues and in production they are already in the history.
- A CI check: `dotnet ef migrations has-pending-model-changes` fails if the model changed without a migration. From code — `Database.HasPendingModelChanges()`.
- One sequence of migrations per context; several contexts — `--context`.

## EnsureCreated versus Migrate

`EnsureCreated()` creates the schema from the model and **writes no history**: `(historyExists: false, postsExists: true)`. A later `Migrate()` fails with `SqliteException` because the tables already exist. Pick one way for the whole life of the database.

## Common mistakes

- ❌ `Migrate()` in tests and `EnsureCreated()` in production → ✅ the other way round or the same.
- ❌ Applying a `migrations bundle` without checking the script on a copy → ✅ run on a staging environment first.
- ❌ Big data migrations in one transaction on a huge table → ✅ [module 18](../../overview.en.md#part-3-expert-topics).

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [expert](expert.en.md)
- [C# · EF Core, advanced theory](../../../csharp/modules/15-ef-core/advanced.en.md)

## Sources

- [Applying Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Managing Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
- [Custom Migrations Operations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/operations)
