---
title: "Migrations: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 06-migrations
part: 1
tags: [ef-core, migrations, dotnet-ef, history]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Migrations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [modeling](../02-modeling-basics/basics.en.md). Code: [Blog.cs](code/Examples/Blog.cs), [Migrations/](code/Examples/Migrations/), [Ex02_Migrate.cs](code/Examples/Ex02_Migrate.cs).

## The dotnet ef tool

`dotnet ef` is a separate global or local tool (`dotnet tool install dotnet-ef`). The project it runs from needs the package `Microsoft.EntityFrameworkCore.Design`, and the project itself must be executable (or `--startup-project` given). A design-time context can be described with a factory `IDesignTimeDbContextFactory<T>` — as in [Blog.cs](code/Examples/Blog.cs).

## Creating a migration

The model first had `Post { Id, Title }`, then got `Views`:

```bash
dotnet ef migrations add Initial
dotnet ef migrations add AddViews
```

The `AddViews` migration created by the tool:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.AddColumn<int>(name: "Views", table: "Posts", type: "INTEGER", nullable: false, defaultValue: 0);
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropColumn(name: "Views", table: "Posts");
}
```

The file name starts with a timestamp (`20261215105724_AddViews`): migrations are ordered by it. Next to it lie `*.Designer.cs` and `BlogContextModelSnapshot.cs` — the model snapshot after the last migration.

## Applying and listing

```bash
dotnet ef migrations list
# 20261215105722_Initial (Pending)
# 20261215105724_AddViews (Pending)
# 20261215105727_BackfillViews (Pending)

dotnet ef database update
# Applying migration '20261215105724_AddViews'. ...
```

The same from code:

```csharp
context.Database.GetPendingMigrations();   // 3 before Migrate, 0 after
context.Database.Migrate();                // applies everything pending
context.Database.GetAppliedMigrations();   // 3
```

Result of a run: `(3, 0, 3)`.

## The history

The `__EFMigrationsHistory` table holds a row per migration (`MigrationId`, `ProductVersion`): `Initial`, `AddViews`, `BackfillViews`. EF Core decides what is already applied from it.

## Rolling back

```bash
dotnet ef database update 20261215105722_Initial
# Reverting migration '20261215105727_BackfillViews'.
# Reverting migration '20261215105724_AddViews'.
```

In code: `IMigrator.Migrate(target)`; the target `"0"` rolls everything back and drops the tables. After rolling back to `Initial`, `Posts` has the columns `Id`, `Title`; after `Migrate()` again — `Id`, `Title`, `Views` again.

## Common mistakes

- ❌ Editing an applied migration → ✅ create a new one.
- ❌ Deleting a migration file by hand → ✅ `dotnet ef migrations remove` (for an unapplied one).
- ❌ Forgetting that `Down` must be written and tested → ✅ it is generated automatically only for structural operations.

> The `dotnet ef` commands were run in a separate executable scaffold project; the migrations were copied to `code/Examples/Migrations`.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.en.md)

## Sources

- [Migrations overview](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [EF Core tools reference (.NET CLI)](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)
