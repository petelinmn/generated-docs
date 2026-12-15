---
title: "Quiz: migrations"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 06-migrations
part: 1
tags: [ef-core, migrations]
status: draft
updated: 2026-12-15
---

# Quiz: migrations

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a migration created by `migrations add` consist of?

- A) only an SQL file
- B) a file with `Up`/`Down`, a `Designer` and an updated model snapshot
- C) only a database record
- D) a backup of the schema

<details><summary>Answer</summary>

**B.** Three artifacts: the migration, the Designer, the snapshot.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where does EF Core keep the list of applied migrations?

- A) in a `migrations.json` file
- B) in the `__EFMigrationsHistory` table
- C) in the model snapshot
- D) in process memory

<details><summary>Answer</summary>

**B.** One row per migration: `MigrationId` and `ProductVersion`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `GetPendingMigrations().Count()` return on a new database with three migrations, and after `Migrate()`?

- A) 0 and 0
- B) 3 and 0
- C) 3 and 3
- D) 1 and 0

<details><summary>Answer</summary>

**B.** Checked: `(3, 0, 3)` with the number of applied ones.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How do you roll the database back to empty?

- A) `database update 0`
- B) `database drop` only
- C) `migrations remove`
- D) you cannot

<details><summary>Answer</summary>

**A.** The target `0` runs `Down` of all migrations (checked: the tables disappear). `migrations remove` removes a file but does not touch the database.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `migrations bundle` do?

- A) creates SQL for review
- B) creates a self-contained executable that applies migrations
- C) archives migrations
- D) publishes the application

<details><summary>Answer</summary>

**B.** A bundle needs no SDK or sources. SQL for review comes from `migrations script`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens with `--idempotent` on SQLite?

- A) everything works
- B) `NotSupportedException`
- C) the script is empty
- D) only `Down` is skipped

<details><summary>Answer</summary>

**B.** Checked with the command and with `GenerateScript`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you perform a data migration?

- A) in `OnModelCreating`
- B) `migrationBuilder.Sql(...)` in `Up`
- C) via `EnsureCreated`
- D) in the model snapshot

<details><summary>Answer</summary>

**B.** Existing rows got the values `5` and `2` (checked).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What happens on `Migrate()` after `EnsureCreated()`?

- A) migrations apply on top
- B) an exception: tables exist, no history
- C) the database is recreated
- D) nothing

<details><summary>Answer</summary>

**B.** `SqliteException` (checked).
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does EF Core compare the model with on `migrations add`?

- A) with the database
- B) with the model snapshot
- C) with the previous build
- D) with the history

<details><summary>Answer</summary>

**B.** The command does not open the database.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why must you not edit an already applied migration?

- A) the file is read-only
- B) it is already in other databases' history and will not run again
- C) the fix would break the license
- D) you can, without consequences

<details><summary>Answer</summary>

**B.** Create a new migration.
→ [Expert](expert.en.md)

</details>
