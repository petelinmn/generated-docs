---
title: "08 · Testing code with a database: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 08-testing
part: 2
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Testing code with a database: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## How `#[sqlx::test]` works

The macro keeps the list of test databases in a service table of the schema `_sqlx_test` of the main database. The name of a database is derived from the test path. A shared pool limits the number of connections of all tests of the program so as not to exhaust `max_connections`.

| Parameter | Meaning |
|---|---|
| `migrations = "db/migrations"` | another folder |
| `migrator = "crate::MIGRATOR"` | a ready set of migrations |
| `migrations = false` | without migrations |
| `fixtures("users", "posts")` | several sets in order |
| the argument `PgPoolOptions, PgConnectOptions` | your own pool |

## Speed

- Creating a database copies a template. On a test machine durability is turned off: `fsync=off`, `synchronous_commit=off`, data in `tmpfs`. **Only for a disposable database.**
- Many migrations are applied to every database. They are squashed into one, or a template database is prepared: `CREATE DATABASE t TEMPLATE prepared`.
- `cargo nextest` runs separate processes, and the shared limit of connections stops being shared: raise `max_connections`.

## CI

```yaml
services:
  postgres:
    image: postgres:17-alpine
    env: { POSTGRES_PASSWORD: postgres }
    ports: ["5432:5432"]
    options: --health-cmd "pg_isready" --health-interval 2s
env:
  DATABASE_URL: postgres://postgres:postgres@127.0.0.1:5432/postgres
```

Another way is `testcontainers`: the program starts a container by itself, a developer has nothing to configure.

## Gotchas

- Inserting rows with explicit `id`s does not move the sequence: the next `INSERT` without an `id` collides with a taken number. `setval` is needed.
- Equal time: `now()` does not change within one transaction, so the order by it in a rollback test is undefined.
- The order of rows without `ORDER BY` seems constant on three rows and changes on a large table.
- On ten rows the planner does not use an index: such tests do not check speed.
- A different collation (locale) in the Alpine image changes the order of rows with Cyrillic.

## Interview questions

<details>
<summary>Why not SQLite in tests?</summary>


Different types, locks, syntax and constraints: the test would check something else.


</details>

<details>
<summary>How to isolate tests with a database?</summary>


Its own database or schema, a transaction rollback, unique data.


</details>

<details>
<summary>When does a rollback not fit?</summary>


The code commits transactions itself or uses several connections.


</details>

<details>
<summary>How to check a race?</summary>


Many simultaneous calls and a check of the outcome; a constraint in the database as insurance.


</details>

<details>
<summary>Why check database constraints?</summary>


They protect the data from any code, and they are easy to lose in a migration.


</details>

<details>
<summary>A fixture or a builder?</summary>


Reference data with a fixture, test data with a builder.


</details>

<details>
<summary>What to check in a migration?</summary>


Applying it to an empty database and to one with data of the previous version.


</details>

<details>
<summary>How to speed up a thousand tests?</summary>


A template database, rollbacks, `fsync` off, fewer migrations.


</details>

<details>
<summary>Does the database remain after a failed `#[sqlx::test]` test?</summary>


Yes, it can be examined; it is removed on the next run.


</details>

<details>
<summary>What share of tests must go to the database?</summary>


All queries and transactions; rules do not.


</details>

## Code review checklist

- A new query is checked on a real database.
- Tests do not depend on the order or on each other.
- The important data is visible in the test.
- Concurrency is checked where it is possible.
- The DBMS version in CI is the same as in production.

## Related materials

- [Repositories and layers](../07-repositories/overview.en.md)
- [Migrations](../04-migrations/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)
- [Testing a service](../../../rust-web/modules/09-testing/overview.en.md)

## Sources

- [sqlx::testing](https://docs.rs/sqlx/0.9.1/sqlx/testing/index.html)
- [PostgreSQL: template databases](https://www.postgresql.org/docs/17/manage-ag-templatedbs.html)
- [testcontainers-rs](https://rust.testcontainers.org/)
