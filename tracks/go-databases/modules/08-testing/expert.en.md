---
title: "08 · Testing: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 08-testing
part: 2
tags: [go, postgresql, testing, integration-testing, testcontainers]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## The limits of a draft transaction

| Cannot be checked in it | Why |
|---|---|
| code that does `COMMIT` itself | a nested `Begin` in pgx becomes a savepoint |
| deferred constraints (`DEFERRABLE`) | are checked on `COMMIT`; `SET CONSTRAINTS ALL IMMEDIATE` helps |
| `now()` in different steps | one value per transaction |
| `LISTEN/NOTIFY` | is sent on `COMMIT` |
| locks, isolation levels | a second connection is needed |

Counters (`IDENTITY`) are not rolled back: do not expect `id = 1`.

## What is worth checking

- Translation of errors: `23505`, `23503`, `23514` into errors of the program.
- An empty result, `NULL`, page borders, the order.
- Cancelling a context: the query stopped, the connection returned.
- A retry on `40001`.
- That queries match the schema: `sqlc vet`, `sqlc diff` or a run of all queries on an empty database.

## A fake connection

`pgxmock` and `go-sqlmock` compare the text of a query. A test breaks because of an extra space and does not notice wrong SQL. Use them for rare errors that are hard to cause: a break in the middle of reading. For the rest fake your own store and not the driver.

## Gotchas

- `CREATE DATABASE … TEMPLATE` requires that nobody is connected to the template.
- A database name is limited to 63 bytes: a long test name is cut and may coincide with another.
- `t.Context()` is cancelled by the time of `Cleanup`: take `context.Background()` for cleaning.
- `go test` caches the result: the database changed but the test did not run. `-count=1` helps.
- A test forgot to close `rows`: the connection is busy, a pool of one connection hangs. This is useful: `MaxConns=1` in a test finds leaks.

## Interview questions

<details>
<summary>Why not check SQL with a fake?</summary>


It does not run the query and agrees with any error.


</details>

<details>
<summary>How do you isolate tests?</summary>


Rolling back a transaction, a copy of a database, a separate schema.


</details>

<details>
<summary>When is a transaction not enough?</summary>


Several connections, `COMMIT`, locks.


</details>

<details>
<summary>What is bad about SQLite in tests for PostgreSQL?</summary>


Other types, constraints, syntax and locks.


</details>

<details>
<summary>How do you check a race?</summary>


Many goroutines, a common start, its own database, repeats.


</details>

<details>
<summary>Where does the schema in tests come from?</summary>


From the production migrations.


</details>

<details>
<summary>How do you speed up a suite?</summary>


One server, a template, parallelism, no `fsync`.


</details>

<details>
<summary>What do you do if there is no database?</summary>


Skip explicitly, and fail in CI.


</details>

<details>
<summary>Why do queries in a transaction not run after an error?</summary>


PostgreSQL waits for a rollback: `25P02`.


</details>

<details>
<summary>How do you check migrations?</summary>


`up → down → up` on an empty database and a run on a copy with data.


</details>

## Code review checklist

- The query is checked on the real DBMS.
- The test does not depend on order and foreign data.
- The state is checked and not only the error.
- Cleaning works on a failure too.
- CI cannot silently skip database tests.

## Related materials

- [Migrations](../07-migrations/overview.en.md)
- [Testing web applications](../../../go-web/modules/09-testing/overview.en.md)
- [Testing databases in Rust](../../../rust-databases/modules/08-testing/overview.en.md)

## Sources

- [PostgreSQL: error codes](https://www.postgresql.org/docs/17/errcodes-appendix.html)
- [PostgreSQL: non-durable settings](https://www.postgresql.org/docs/17/non-durability.html)
