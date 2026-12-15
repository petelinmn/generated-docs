---
title: "Exercises: migrations"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 06-migrations
part: 1
tags: [ef-core, migrations]
status: draft
updated: 2026-12-15
---

# Exercises: migrations

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. Apply up to a migration

Apply the database up to the migration with a given name and return the list of applied names.

<details><summary>Hint</summary>

`GetMigrations()` + `IMigrator.Migrate(id)`.

</details>

<details><summary>Solution</summary>

```csharp
string target = context.Database.GetMigrations().Single(m => m.EndsWith("_" + name));
context.GetService<IMigrator>().Migrate(target);
return context.Database.GetAppliedMigrations().Select(m => m[(m.IndexOf('_') + 1)..]).ToArray();
```

For `AddViews`: `["Initial", "AddViews"]`.

</details>

## 2. What is still pending

Apply only the first migration and return the names of the remaining ones.

<details><summary>Hint</summary>

`GetPendingMigrations()` after `Migrate(first)`.

</details>

<details><summary>Solution</summary>

```csharp
context.GetService<IMigrator>().Migrate(context.Database.GetMigrations().First());
return context.Database.GetPendingMigrations().Select(m => m[(m.IndexOf('_') + 1)..]).ToArray();
```

Result: `["AddViews", "BackfillViews"]`.

</details>

## 3. A startup check

Write a check that throws `InvalidOperationException` if the database has pending migrations.

<details><summary>Hint</summary>

Compare `GetPendingMigrations()` with an empty list.

</details>

<details><summary>Solution</summary>

```csharp
string[] pending = context.Database.GetPendingMigrations().ToArray();
if (pending.Length > 0)
{
    throw new InvalidOperationException($"{pending.Length} migration(s) pending");
}
```

On a new database the message is `3 migration(s) pending`.

</details>

## 4. Roll back one step

Apply all migrations, roll back the last one and return the number of applied ones left.

<details><summary>Hint</summary>

The rollback target is the second-to-last applied migration.

</details>

<details><summary>Solution</summary>

```csharp
context.Database.Migrate();
string[] applied = context.Database.GetAppliedMigrations().ToArray();
context.GetService<IMigrator>().Migrate(applied[^2]);
return context.Database.GetAppliedMigrations().Count();
```

Result: `2`.

</details>
