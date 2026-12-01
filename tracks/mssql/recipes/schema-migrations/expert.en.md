---
title: "Schema migrations: scale and alternatives"
lang: en
track: mssql
kind: recipe
doc: expert
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Schema migrations: scale and alternatives

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Tools

| Tool | Approach |
|---|---|
| EF Core migrations | from the model into code; can generate idempotent SQL |
| DbUp, Flyway, Liquibase | ordered scripts |
| SSDT / dacpac | desired state, the tool builds the difference |

## Gotchas

- DDL takes a schema modification lock (`Sch-M`) and waits for everyone; new queries queue behind it. Set `LOCK_TIMEOUT` and retry.
- Changing the type of a large column may rewrite the whole table.
- Rolling back a data migration is often impossible: plan forward and have a backup.
- A rename breaks the old application version.

## Rules

- An applied script is never edited.
- A migration is tried on a copy with realistic volume.
- DDL rights belong to the deployment process, not the application.

## Interview questions

**1. Why a version table?**

<details><summary>Answer</summary>

To know what was applied.

</details>

**2. How do you prevent simultaneous runs?**

<details><summary>Answer</summary>

`sp_getapplock`.

</details>

**3. What is expand and contract?**

<details><summary>Answer</summary>

A staged compatible change.

</details>

**4. Does `CREATE TABLE` roll back?**

<details><summary>Answer</summary>

Yes, inside a transaction.

</details>

**5. Trick: why "Invalid column name" after `ADD`?**

<details><summary>Answer</summary>

The same batch.

</details>

**6. What prevents `DROP COLUMN`?**

<details><summary>Answer</summary>

Dependent objects such as a default.

</details>

**7. Why in batches?**

<details><summary>Answer</summary>

Short transactions, less escalation and log growth.

</details>

**8. Why is `Sch-M` risky?**

<details><summary>Answer</summary>

It stalls other queries on the table.

</details>

**9. Do you edit an applied script?**

<details><summary>Answer</summary>

No, write a new one.

</details>

**10. Who runs migrations?**

<details><summary>Answer</summary>

A separate deployment step with the needed rights.

</details>

## Cheat sheet

- Numbered scripts.
- Compatibility one step back.
- Batches and timeouts.

## Sources

- [Applying EF Core migrations](https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying)
- [Transaction locking guide](https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide?view=sql-server-ver16)

## Related materials

- [Backups](../../modules/12-backups-and-recovery/overview.en.md)
