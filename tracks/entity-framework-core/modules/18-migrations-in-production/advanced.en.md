---
title: "Migrations in production: advanced"
lang: en
track: entity-framework-core
kind: module
doc: advanced
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Migrations in production: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Code: [Ex01_ExpandContract.cs](code/Examples/Ex01_ExpandContract.cs), [Ex02_BatchesAndLinter.cs](code/Examples/Ex02_BatchesAndLinter.cs).

## Why you cannot just rename

During a rollout two versions of the application run for a while: old and new. If a migration renamed a column, one of them breaks. Besides, renaming a property makes EF Core produce the pair `DropColumn` + `AddColumn`, and applied as is the column data is lost (so says the page "Managing migrations"; the fix is `RenameColumn` or the scheme below).

## Expand/contract over three releases

Renaming `Name` to `FullName` is split into steps, each compatible with the previous code version:

1. **Expand (migration).** Add `FullName` as `NULL` and copy the data: `AddColumn(nullable: true)` + `Sql("UPDATE Customers SET FullName = Name")`. The old release notices nothing.
2. **Bridge (application release).** The new code writes both columns (`Name` and `FullName`).
3. **Second backfill.** Rows that the old release wrote after the migration are completed: `ExecuteUpdate(s => s.SetProperty(c => c.FullName, c => c.Name))` for `FullName IS NULL`.
4. **Switch (application release).** The code reads and writes only `FullName`.
5. **Contract (migration).** Remove `Name` when the old version is no longer in any replica.

Verified on three contexts of one database:

```text
after expand:          Id | Name | FullName
old release sees:      Ada | Linus | Grace   (Name)
new release sees:      Ada | Linus | Grace   (FullName, after the second backfill)
after contract:        Id | FullName
```

If contract runs too early, the old release fails: `SQLite Error 1: 'no such column: c.Name'.`

## Filling big tables in batches

A single `UPDATE` over millions of rows holds locks and bloats the log. Split the backfill into id ranges and run it as a separate step:

```csharp
for (int from = 0; from < maxId; from += batchSize)
{
    int low = from, high = from + batchSize;
    context.Customers.Where(c => c.Id > low && c.Id <= high && c.FullName == null)
        .ExecuteUpdate(s => s.SetProperty(c => c.FullName, c => c.Name));
}
```

Verified: `1000` rows with a batch of `300` — `4` batches, `0` rows with an empty `FullName`. The condition `FullName == null` makes the step idempotent: an interrupted backfill can be restarted. Fill in batches outside the migration (as a separate job): a long migration holds the migration lock and a transaction.

## Checking migrations automatically

A migration is a list of operations (`migration.UpOperations`), which can be checked in CI before the release:

```csharp
foreach (MigrationOperation operation in migration.UpOperations)
{
    switch (operation)
    {
        case DropTableOperation drop: warnings.Add($"DropTable {drop.Name}: data is lost"); break;
        case DropColumnOperation drop: warnings.Add($"DropColumn {drop.Table}.{drop.Name}: ..."); break;
        case SqlOperation sql when sql.Sql.Contains("DROP ", StringComparison.OrdinalIgnoreCase): ... break;
    }
}
```

Verified: `Create` and `AddFullName` give no remarks, `DropName` gives one: `Sql: contains DROP, review by hand: ALTER TABLE Customers DROP COLUMN Name`. Raw SQL has to be scanned separately: a check by operation types alone will not see it. To check that "the model has not drifted from the migrations" the documentation suggests `dotnet ef migrations has-pending-model-changes`.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Raw SQL](../12-raw-sql/advanced.en.md), [performance](../13-performance/advanced.en.md).
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md).

## Sources

- [Managing migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
- [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
