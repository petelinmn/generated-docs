---
title: "Exercises: migrations in production"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
status: draft
updated: 2026-12-15
---

# Exercises: migrations in production

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests are in `code/Tests`; run: `dotnet test` in the `code/` folder.

## 1. Columns step by step

Apply the three migrations one after another and print the columns of the `Customers` table after each.

<details><summary>Hint</summary>

`MigrateTo(id)` and `Columns()` of `MigratedDb`.

</details>

<details><summary>Solution</summary>

```csharp
foreach (string id in new[] { Ids.Create, Ids.Expand, Ids.Contract })
{
    db.MigrateTo(id);
    steps.Add(db.Columns());
}
```

Result: `[Id, Name]`, `[Id, Name, FullName]`, `[Id, FullName]`.

</details>

## 2. Checking migrations

Run `MigrationLinter` over the three migrations. Which remark do you get and why only one?

<details><summary>Hint</summary>

`MigrationLinter.CheckAll(new M001_Create(), new M002_AddFullName(), new M003_DropName())`; look for where the migrations contain `DROP`.

</details>

<details><summary>Solution</summary>

```csharp
MigrationLinter.CheckAll(new M001_Create(), new M002_AddFullName(), new M003_DropName());
```

Result: one remark — `Sql: contains DROP, review by hand: ALTER TABLE Customers DROP COLUMN Name`: the removal is written as raw SQL.

</details>

## 3. Batches

How many batches does it take to fill `FullName` in 1000 rows with a batch size of 300?

<details><summary>Hint</summary>

The id ranges step by 300 up to the largest `Id`.

</details>

<details><summary>Solution</summary>

```csharp
BatchExamples.Backfill(1000, 300).batches
```

Result: `4`.

</details>

## 4. What is left to apply

The database is migrated only to `Create`. Which migrations are pending?

<details><summary>Hint</summary>

`context.Database.GetPendingMigrations()`.

</details>

<details><summary>Solution</summary>

```csharp
db.MigrateTo(Ids.Create);
context.Database.GetPendingMigrations().ToArray();
```

Result: `[20260102000000_AddFullName, 20260103000000_DropName]`.

</details>
