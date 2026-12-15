---
title: "Migrations in production: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Migrations in production: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Schema.cs](code/Examples/Schema.cs), [Ex01_ExpandContract.cs](code/Examples/Ex01_ExpandContract.cs).

## Under the hood

**How EF Core finds migrations.** A migration is a class derived from `Migration` with the attributes `[DbContext(typeof(...))]` and `[Migration("id")]`; the identifier is a timestamp and a name, and sorting sets the order. The applied identifiers are stored in the table `__EFMigrationsHistory`. `IMigrator.Migrate(target)` compares the list with the history and runs `Up` of the missing migrations or `Down` of the extra ones.

**`Down` brings back the shape, not the data.** Verified: after `Contract` a rollback to `AddFullName` created the column `Name` again, but the value `Ada` did not come back — the column holds an empty string (`[""]` instead of `["Ada"]`). The documentation advises implementing `Down` only when the original values can be restored, and preferring a corrective migration forward. A bundle rollback runs `Down` of every migration newer than the target and "may result in data loss".

**Transactions.** According to the documentation EF Core wraps each migration in its own transaction; for a command that must not run in a transaction `migrationBuilder.Sql` has a `suppressTransaction: true` parameter. The script above shows this: `BEGIN TRANSACTION … COMMIT;` for each migration. Explicitly wrapping `MigrateAsync` in a transaction is not supported; in EF Core 9 all pending migrations ran in a single transaction, and in EF Core 10 this was reverted.

**The migration lock.** Starting with EF Core 9, `Migrate`/`MigrateAsync` (as well as `dotnet ef database update` and bundles) take a database-wide lock before applying, so that two replicas do not apply migrations at once. SQL scripts are not protected by the lock. The lock is held for the whole execution of the migration, including seeding; in SQLite it is implemented with a table that can be left abandoned when the process terminates unexpectedly. This is one more argument against long steps inside a migration.

**The model drift check.** According to the documentation, starting with EF Core 9 `Migrate` throws when the model differs from the last migration (`RelationalEventId.PendingModelChangesWarning`); for CI the `dotnet ef migrations has-pending-model-changes` command is suggested.

In the module's examples the migrations are written by hand and there is no model snapshot (`ModelSnapshot`), so `Migrate` runs there without an exception; in a normal project `dotnet ef migrations add` creates the snapshot.

## Reference

| What | How |
|---|---|
| Script of all migrations | `dotnet ef migrations script` |
| An idempotent script to a file | `dotnet ef migrations script --idempotent --output artifacts/migrations.sql` |
| A script between migrations | `dotnet ef migrations script From To`; if `From` is newer than `To` — a rollback script |
| A bundle | `dotnet ef migrations bundle --output artifacts/efbundle` (`--self-contained --target-runtime linux-x64`, `--force`) |
| Running a bundle | `efbundle --connection "..."`; rollback — `efbundle PreviousMigration` or `0` |
| Migrations in code | `GetAppliedMigrations()`, `GetPendingMigrations()`, `IMigrator.GenerateScript` |
| Raw SQL | `migrationBuilder.Sql(...)` (mind the provider: `ActiveProvider`) |
| Model drift | `dotnet ef migrations has-pending-model-changes` |

## Gotchas

### Gotcha 1. A rename is a removal plus an addition

Changing a property name gives `DropColumn` + `AddColumn`: the column data is lost. Edit the migration to `RenameColumn` or go through expand/contract.

### Gotcha 2. SQLite cannot `DropColumn` without a model

The SQLite provider rebuilds a table from the model; for a hand-written migration without a model the operation fails: `NotSupportedException: SQLite does not support this migration operation ('DropColumnOperation')`. The example had to write `ALTER TABLE ... DROP COLUMN` through `Sql`. This also limits checking on SQLite: migrations that work there may behave differently on a server.

### Gotcha 3. Raw SQL bypasses a check by operation types

A check that looks for `DropColumnOperation` will not see `migrationBuilder.Sql("ALTER TABLE ... DROP COLUMN ...")`. Scan the text of `SqlOperation` separately.

### Gotcha 4. An idempotent script on SQLite

`MigrationsSqlGenerationOptions.Idempotent` is not supported: `NotSupportedException`. To check such a script you need a server provider.

### Gotcha 5. The second backfill after the migration

The old release keeps writing rows without the new column: after expand a repeated fill is needed (in the example `Linus` got into the database after the migration and received `FullName` only after `ExecuteUpdate`).

### Gotcha 6. Contract before the old release is gone

You removed the column while some replicas still read it: `no such column`. Contract is a separate rollout, after which the old version exists nowhere.

### Gotcha 7. Data inside a migration through `DbContext`

The documentation warns: do not use the current `DbContext` and entity CLR types to move data in a migration — the model changes, while a migration must work as written. Write SQL or use separate types.

## Code review checklist

- [ ] There is no `Migrate()` at the start of every replica: applying is a separate release step (a bundle or a script).
- [ ] A column rename is written as `RenameColumn` or expand/contract, not `DropColumn` + `AddColumn`.
- [ ] A new column is added as `NULL`, and becomes required in a separate migration after the fill.
- [ ] Removal (contract) is separate from expand and goes after the old version is retired.
- [ ] A big backfill is moved to batches as a separate job, and the condition makes it repeatable.
- [ ] CI checks migrations for destructive operations (including the text of raw SQL) and for model drift.
- [ ] The rollback plan is a corrective migration forward; `Down` is not considered a way to get data back.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| A migration bundle | one executable, convenient in a pipeline | needs a separate release step |
| An SQL script | can be reviewed and approved | not protected by the lock, an idempotent variant is needed |
| `Migrate()` at startup | the simplest | replica races and schema rights for the application |
| Expand/contract | rollout without downtime | several releases and temporary duplication |
| A maintenance window | simple | downtime |
| A corrective migration forward | keeps the history | needed before it is too late |

## Interview questions

**1. How do you apply migrations in production?**

<details><summary>Answer</summary>

For automation — a bundle, for a DBA's review — an SQL script (`--idempotent`); the documentation does not recommend `Migrate()` at the start of every replica.

</details>

**2. (Trick) What happens when a property is renamed?**

<details><summary>Answer</summary>

EF Core generates `DropColumn` + `AddColumn` and the column data is lost; replace it with `RenameColumn` or go through expand/contract.

</details>

**3. Describe expand/contract.**

<details><summary>Answer</summary>

Add the new (nullable) and copy the data, release code that writes to both places, backfill, move the reads, and only then remove the old.

</details>

**4. (Trick) Does `Down` return deleted data?**

<details><summary>Answer</summary>

No: after `Down` to `AddFullName` the column `Name` exists but is empty (`[""]`). Roll forward with a corrective migration.

</details>

**5. What happens if a column is removed too early?**

<details><summary>Answer</summary>

The old release fails: `no such column: c.Name`.

</details>

**6. How do you fill millions of rows?**

<details><summary>Answer</summary>

In batches by id range as a separate job; the condition `FullName == null` makes the step repeatable (`1000` rows by `300` — `4` batches).

</details>

**7. How do you prevent a race when replicas start at the same time?**

<details><summary>Answer</summary>

Do not apply migrations from every replica. Since EF Core 9 `Migrate` and a bundle take a database-wide lock, but scripts are not protected by it.

</details>

**8. How does a bundle differ from a script?**

<details><summary>Answer</summary>

A bundle is an executable that applies migrations itself (`--connection`), a script is SQL text for review and manual application.

</details>

**9. Can migrations be checked automatically in CI?**

<details><summary>Answer</summary>

Yes: walk `UpOperations` and find `DropColumn`, `DropTable`, `RenameColumn` and raw SQL with `DROP`; `dotnet ef migrations has-pending-model-changes` catches model drift.

</details>

**10. (Trick) Does an idempotent script work on SQLite?**

<details><summary>Answer</summary>

No: `NotSupportedException` ("not currently supported for SQLite").

</details>

**11. Why should the current EF Core model not be used inside a migration?**

<details><summary>Answer</summary>

The model changes over time, while a migration must be reproducible as written; use SQL to move data.

</details>

**12. How are transactions related to migrations?**

<details><summary>Answer</summary>

Each migration runs in its own transaction; commands it breaks are marked `suppressTransaction: true`. `MigrateAsync` cannot be wrapped in your own transaction.

</details>

## Cheat sheet

```text
bundle                automation      efbundle --connection "..."
script --idempotent   DBA review      not protected by the lock
Migrate() at startup  carefully       not from every replica
Down                  shape, not data
expand -> bridge -> backfill -> switch -> contract
CI                    UpOperations + Sql text + has-pending-model-changes
```

## Related materials

- [Advanced level](advanced.en.md), [Migrations](../06-migrations/expert.en.md), [Transactions](../10-transactions/expert.en.md).
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md).

## Sources

- [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Managing migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
