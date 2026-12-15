---
title: "Quiz: migrations in production"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, zero-downtime, expand-contract, bundle, idempotent-script, schema-changes, deployment]
status: draft
updated: 2026-12-15
---

# Quiz: migrations in production

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which way of applying migrations does the documentation recommend for automated deployment?

- A) `Migrate()` at the start of every replica
- B) `dotnet ef database update` on the server
- C) a migration bundle
- D) a manual `ALTER TABLE`

<details><summary>Answer</summary>

**C.** A bundle for automation, an SQL script when a DBA must review it.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How do you get a rollback script between migrations?

- A) `script From To` where `From` is newer than `To`
- B) `migrations remove`
- C) `database drop`
- D) it is impossible

<details><summary>Answer</summary>

**A.** The documentation: a `from` newer than `to` produces a rollback script.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `GetPendingMigrations()` return for a database migrated to `AddFullName`?

- A) `Create`
- B) `AddFullName`
- C) nothing
- D) `DropName`

<details><summary>Answer</summary>

**D.** `Create` and `AddFullName` are applied, `DropName` is pending.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Does SQLite support idempotent migration scripts?

- A) yes
- B) only for `CreateTable`
- C) no, `NotSupportedException`
- D) only in a transaction

<details><summary>Answer</summary>

**C.** The message: "not currently supported for SQLite".
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does EF Core generate when a property is simply renamed?

- A) `RenameColumn`
- B) nothing
- C) `AlterColumn`
- D) `DropColumn` and `AddColumn`

<details><summary>Answer</summary>

**D.** The column data is lost unless you replace the operation.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How is the new column added in the expand step?

- A) `NULL`, then copying the data
- B) `NOT NULL` without a value
- C) as a foreign key
- D) as an index

<details><summary>Answer</summary>

**A.** The old release does not notice a nullable column.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is a second backfill needed after expand?

- A) the migration does not copy data
- B) the old release keeps writing rows without the new column
- C) the index is not built
- D) the table must be compacted

<details><summary>Answer</summary>

**B.** `Linus` was written after the migration and got `FullName` only on the second backfill.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How many batches does 1000 rows in batches of 300 need?

- A) 3
- B) 5
- C) 4
- D) 1000

<details><summary>Answer</summary>

**C.** The ranges 0–300, 300–600, 600–900, 900–1200: `4` batches.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why must the migration check look at `SqlOperation` too?

- A) raw SQL can delete data without creating a `DropColumnOperation`
- B) `SqlOperation` is faster
- C) the CLI requires it
- D) otherwise it does not compile

<details><summary>Answer</summary>

**A.** In the example `ALTER TABLE ... DROP COLUMN` is found only by its text.
→ [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does the `Name` column hold after the `Down` of `DropName`?

- A) the former values
- B) `NULL` everywhere
- C) an exception
- D) an empty string: the shape came back, the data did not

<details><summary>Answer</summary>

**D.** Instead of `Ada` the result is `""`.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 What does `MigrateAsync` do in EF Core 9 and later so two replicas do not migrate at once?

- A) nothing
- B) runs on another replica
- C) takes a database-wide lock
- D) is wrapped in your transaction

<details><summary>Answer</summary>

**C.** SQL scripts are not protected by this lock.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why should the current CLR entity types not be used to move data inside a migration?

- A) they are slower
- B) the model changes over time, while a migration must work as written
- C) the compiler forbids it
- D) they do not support `Sql`

<details><summary>Answer</summary>

**B.** Use SQL to move data.
→ [Expert](expert.en.md)

</details>
