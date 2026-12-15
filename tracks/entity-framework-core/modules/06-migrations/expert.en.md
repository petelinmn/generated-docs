---
title: "Migrations: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 06-migrations
part: 1
tags: [ef-core, migrations, model-snapshot, migrator, interview]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Migrations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

```mermaid
flowchart LR
    A["Current model"] --> D["Comparison<br/>(differ)"]
    B["ModelSnapshot<br/>(last migration)"] --> D
    D --> E["Operations<br/>AddColumn, CreateTable..."]
    E --> F["Migration file<br/>Up / Down"]
    F --> G["Migrator: SQL from operations<br/>provider-specific"]
    G --> H["Database + __EFMigrationsHistory"]
```

- **The model snapshot.** `BlogContextModelSnapshot` is code that builds the model as of the last migration. A new migration is the difference between the current model and the snapshot, not between the model and the database. `migrations add` does not open the database.
- **Operations.** A migration consists of operations (`AddColumnOperation`, `CreateTableOperation`, `SqlOperation`...). The provider turns them into SQL: that is why the same migration code gives different DDL on SQLite and SQL Server.
- **`IMigrator`.** Reads the history, picks the migrations between the current and the target one, calls `Up` or `Down` for each, runs the commands and writes the history. Available via `context.GetService<IMigrator>()`.
- **The identifier.** `MigrationId` = a timestamp + the name; the migration class is marked `[Migration("...")]` and `[DbContext(typeof(...))]`. The order is a string sort of identifiers.
- **The class name.** For the file `20261215105724_AddViews` the tool created a class `_20261215105724_AddViews` (checked) — visible in code, while `MigrationId` is the same.
- **Transactions.** Providers that support transactional DDL wrap a migration in a transaction; some operations (for example, part of the changes in SQL Server) run outside it.

## Reference

| Command / API | What it does |
|---|---|
| `migrations add <Name>` | creates a migration |
| `migrations remove` | removes the last unapplied one |
| `migrations list` | a list with the mark `(Pending)` |
| `migrations script [from] [to]` | SQL; `--idempotent`, `--no-transactions` |
| `migrations bundle` | a self-contained executable |
| `migrations has-pending-model-changes` | model drift check |
| `database update [target]` | apply or roll back to the target; `0` — everything |
| `database drop` | drop the database |
| `Database.Migrate()` | apply pending migrations |
| `Database.GetPendingMigrations()` / `GetAppliedMigrations()` / `GetMigrations()` | lists of identifiers |
| `Database.HasPendingModelChanges()` | the model differs from the snapshot |
| `Database.EnsureCreated()` / `EnsureDeleted()` | create without history / delete |

## Gotchas

### Gotcha 1. An idempotent script on SQLite

`GenerateScript(Idempotent)` and `migrations script --idempotent` give `NotSupportedException`. Write the production script for the provider that runs there and test it on it.

### Gotcha 2. `EnsureCreated`, then `Migrate`

Result on SQLite: `SqliteException` (the tables already exist, the history is empty). A common error when moving from a prototype to migrations: drop the database or fill the history by hand.

### Gotcha 3. An empty `Down` in a data migration

Rolling back the structure goes through, but the data does not come back. `Down` is generated automatically only for structural operations.

### Gotcha 4. A migration depends on the state of the model

If you later change an entity class, old migrations do not change — they keep their operations. But code that uses model types from a migration (for example, seeding via `context`) breaks. Use only `migrationBuilder` in migrations.

### Gotcha 5. Snapshot conflicts

Two branches created migrations — the snapshot conflicts. Solution: roll back your migration (`migrations remove`), merge the branches, create the migration again.

### Gotcha 6. A rename as a drop and add

If you rename a property without a hint, the tool may create `DropColumn` + `AddColumn`, and the data is lost. Check `Up` before applying and use `RenameColumn`.

> ⚠️ Проверить: gotchas 4–6 are described from the documentation and were not reproduced by a run.

## Code review checklist

- [ ] The migration is created separately from code changes and contains only the needed operations (`Up` and `Down` reviewed).
- [ ] Applied migrations are not edited; a fix is a new migration.
- [ ] A rename is expressed with `RenameColumn`/`RenameTable`, not a drop and create (data loss).
- [ ] Data migrations are idempotent and consider table size.
- [ ] CI has a `has-pending-model-changes` check; the production script is reviewed and tested on the right provider.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| EF Core migrations | versions next to the code | complexity on big schemas |
| Hand-written SQL scripts (DbUp, Flyway) | full control | no link with the model |
| `EnsureCreated` | simple | no history or schema evolution |
| Schema-first (scaffold) | the database is the source of truth | the model is generated, not written |

## Interview questions

**1. What does a migration consist of?**

<details><summary>Answer</summary>

A file with `Up`/`Down`, a `Designer` with metadata and an updated model snapshot.

</details>

**2. What is the model compared with on `migrations add`?**

<details><summary>Answer</summary>

With the model snapshot (`ModelSnapshot`), not with the database.

</details>

**3. Where is the information about applied migrations stored?**

<details><summary>Answer</summary>

In the `__EFMigrationsHistory` table: `MigrationId` and `ProductVersion`.

</details>

**4. How do you roll the database back to a specific migration? To empty?**

<details><summary>Answer</summary>

`dotnet ef database update <Migration>`; `0` — to an empty database (checked: the tables disappear). From code — `IMigrator.Migrate(target)`.

</details>

**5. (Trick) What happens if you call `Migrate()` after `EnsureCreated()`?**

<details><summary>Answer</summary>

An exception: the tables exist and the history is empty (on SQLite — `SqliteException`).

</details>

**6. How does a script differ from a bundle?**

<details><summary>Answer</summary>

A script is SQL for review and manual running; a bundle is an executable that applies migrations itself.

</details>

**7. Why an idempotent script?**

<details><summary>Answer</summary>

It can safely be run again: each step is guarded by a history check. SQLite does not support it.

</details>

**8. How do you perform a data migration?**

<details><summary>Answer</summary>

`migrationBuilder.Sql(...)` in `Up` (checked: existing rows got values).

</details>

**9. (Trick) Can you edit an already applied migration?**

<details><summary>Answer</summary>

No: for others it is already in the history, the changes will not be applied. Create a new one.

</details>

**10. How do you catch a forgotten migration in CI?**

<details><summary>Answer</summary>

`dotnet ef migrations has-pending-model-changes` or `Database.HasPendingModelChanges()` in a test.

</details>

**11. What if two branches conflict on the snapshot?**

<details><summary>Answer</summary>

Remove your migration (`migrations remove`), merge, create it again.

</details>

## Cheat sheet

```text
add / remove / list        manage migrations
update [target]            apply or roll back; 0 — everything
script [--idempotent]      SQL for review (SQLite has no idempotent)
bundle                     an executable for deployment
Migrate / EnsureCreated    do not mix
has-pending-model-changes  a CI check
```

## Related materials

- [Overview](overview.en.md), [basics](basics.en.md), [advanced](advanced.en.md)
- [C# · EF Core, expert theory](../../../csharp/modules/15-ef-core/expert.en.md)

## Sources

- [Migrations overview](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [Applying Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Migrations in Team Environments](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/teams)
