---
title: "07 · Migrations: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 07-migrations
part: 2
tags: [go, postgresql, migrations, zero-downtime, schema]
versions: "Go 1.27, goose 3.30, golang-migrate 4.20, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Migrations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## What is dangerous in PostgreSQL

| Change | Danger | Replacement |
|---|---|---|
| `ADD COLUMN` with a constant `DEFAULT` | none, data is not rewritten | — |
| `ADD COLUMN` with `random()` and the like | rewrites the table | a column, then portions |
| `ALTER COLUMN TYPE` | usually rewrites | a new column |
| `varchar(50)` → `varchar(100)`, → `text` | none | — |
| `CREATE INDEX` | forbids writes | `CONCURRENTLY` |
| `ADD FOREIGN KEY` | a check under a lock of two tables | `NOT VALID`, then `VALIDATE` |
| `ADD UNIQUE` | builds an index under a lock | an index `CONCURRENTLY`, then `USING INDEX` |
| `DROP COLUMN` | breaks the old program | remove it from the code first |

## Migrations in Go

When SQL is not enough (for example, a value has to be recomputed with a library), goose runs a function: `goose.NewGoMigration(3, &goose.GoFunc{RunTx: up}, nil)`, passed to `goose.WithGoMigrations`. Do not use types of the program in it: they change, and the migration must work in a year too. The same goes for reading tables through [sqlc](../05-sqlc/basics.en.md).

## Two branches

Numbers by time do not collide, but the merge order may differ: a file with a smaller number appears after a larger one. goose refuses to apply it; `goose.WithAllowOutofOrder(true)` allows it. Before a release `goose fix` can be run: the numbers become sequential.

## Rights

Two accounts: the owner of the schema for migrations, an ordinary one for the program, only `SELECT, INSERT, UPDATE, DELETE`. `ALTER DEFAULT PRIVILEGES` gives rights to new tables.

## Gotchas

- PgBouncer in the transaction mode breaks a session lock: migrations connect to the database directly.
- Functions with `$$` and semicolons inside are surrounded by `-- +goose StatementBegin` and `-- +goose StatementEnd` in goose.
- pgx caches plans: after a column type change an old connection may get `cached plan must not change result type`. The library clears the cache, but a query in an open transaction is already lost.
- A `down` nobody has run most likely does not work: check the chain `up → down → up` in CI.
- Rolling back the program does not roll back the schema: so the schema must suit the previous version too.

## Interview questions

<details>
<summary>Why must an applied migration not be changed?</summary>


The migrator does not repeat it, and the databases drift apart.


</details>

<details>
<summary>How do you rename a column without a stop?</summary>


A new column, writing to both, moving, switching reads, dropping the old one.


</details>

<details>
<summary>Why does a fast `ALTER TABLE` stop a service?</summary>


It waits for a lock behind a long transaction, and new queries wait for it.


</details>

<details>
<summary>How do you add `NOT NULL` to a large table?</summary>


`CHECK … NOT VALID`, `VALIDATE`, `SET NOT NULL`.


</details>

<details>
<summary>Where do you run migrations?</summary>


As a separate rollout step or at the start with a lock.


</details>

<details>
<summary>What does "dirty" mean?</summary>


A file was started and not finished; a person checks the state.


</details>

<details>
<summary>Are `down` migrations needed?</summary>


For development; in production you more often fix forward.


</details>

<details>
<summary>Why put the files into the program?</summary>


One artifact: the code and the schema of one version.


</details>

<details>
<summary>What is bad about `AutoMigrate`?</summary>


It does not delete, does not rename, does not show a plan and keeps no history.


</details>

<details>
<summary>How do you check a migration before a release?</summary>


On a copy of a database of similar size, measuring time and locks.


</details>

## Code review checklist

- The old version of the program survives the change.
- There is a `lock_timeout`, indexes are created `CONCURRENTLY`.
- Data is moved in portions.
- Old files are not changed.
- A removal is separated from the code by at least one release.

## Related materials

- [Transactions](../04-transactions/overview.en.md)
- [sqlc](../05-sqlc/overview.en.md)
- [Alembic](../../../sqlalchemy/modules/08-alembic/overview.en.md)
- [Migrations in Rust](../../../rust-databases/modules/04-migrations/overview.en.md)

## Sources

- [PostgreSQL: explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [goose: provider](https://pressly.github.io/goose/documentation/provider/)
- [golang-migrate: FAQ](https://github.com/golang-migrate/migrate/blob/master/FAQ.md)
