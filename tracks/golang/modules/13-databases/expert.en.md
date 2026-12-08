---
title: "13 · Databases: expert"
lang: en
track: golang
kind: module
doc: expert
slug: 13-databases
part: 2
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-08
---

# 13 · Databases: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Pool tuning, internals and tool choice.

## Pool settings

| Method | Default | Meaning |
|---|---|---|
| `SetMaxOpenConns` | 0 — unlimited | total connections |
| `SetMaxIdleConns` | 2 | how many to keep idle |
| `SetConnMaxLifetime` | 0 — unlimited | recycle by age |
| `SetConnMaxIdleTime` | 0 — unlimited | close long-idle ones |

Unlimited, a service under load can exhaust the database's connection limit; the cap multiplied by the number of instances must fit within it. Watch `db.Stats()`: `WaitCount` and `WaitDuration` reveal a shortage.

## Internals and pitfalls

- A driver implements the `database/sql/driver` interfaces; package `sql` manages the pool and type conversion (Go 1.27 adds `sql.ConvertAssign` for drivers).
- `QueryRow` defers its error to `Scan`.
- `Query` for a statement with no result leaves `rows` that must be closed: use `Exec`.
- Using a transaction after `Commit` gives `sql.ErrTxDone`.
- Not every database supports `LastInsertId`: PostgreSQL uses `INSERT … RETURNING`.
- The isolation level is set in `sql.TxOptions`; support depends on the driver.
- Querying inside a loop over another result is the N+1 problem and costs extra connections.

> ⚠️ Check: Isolation levels, `ErrTxDone` and other databases' behaviour were not run here.

## Migrations and tests

Change the schema with versioned migrations (`golang-migrate`, `goose`, `atlas`), not `CREATE TABLE` at startup. Test repositories against the same database as production: the SQLite dialect differs. For unit tests of business code declare a small repository interface on the consumer side.

> ⚠️ Check: Migration tools were not run here.

## Interview questions

<details><summary>1. What is `*sql.DB`?</summary>

A goroutine-safe connection pool.

→ [basics](basics.en.md#connecting-and-querying)

</details>

<details><summary>2. How to detect a missing row?</summary>

`errors.Is(err, sql.ErrNoRows)`.

→ [basics](basics.en.md#connecting-and-querying)

</details>

<details><summary>3. How to read `NULL`?</summary>

`sql.Null[T]`, a pointer or `COALESCE`.

→ [basics](basics.en.md#null)

</details>

<details><summary>4. How to avoid injection?</summary>

Parameters instead of concatenation.

→ [basics](basics.en.md#sql-injection)

</details>

<details><summary>5. Why `defer tx.Rollback()`?</summary>

Rollback on every exit path.

→ [advanced](advanced.en.md#transactions)

</details>

<details><summary>6. What holds a connection?</summary>

Unclosed `rows`, a transaction, a `Conn`.

→ [advanced](advanced.en.md#pool-exhaustion)

</details>

<details><summary>7. Why is `db` inside a transaction risky?</summary>

It needs a second connection and can deadlock.

→ [advanced](advanced.en.md#pool-exhaustion)

</details>

<details><summary>8. How to guarantee one connection?</summary>

`db.Conn` or `tx`.

→ [advanced](advanced.en.md#a-database-per-connection)

</details>

<details><summary>9. Default idle connections?</summary>

Two.

→ [expert](expert.en.md#pool-settings)

</details>

<details><summary>10. Where does `QueryRow` report errors?</summary>

In `Scan`.

→ [expert](expert.en.md#internals-and-pitfalls)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [10 · Synchronization and context](../../modules/10-synchronization-and-context/overview.en.md)
- [12 · HTTP services](../../modules/12-http-services/overview.en.md)
- [PostgreSQL transactions](../../../postgresql/modules/06-transactions/overview.en.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
- [Databases in Python](../../../python/modules/20-databases/overview.en.md)
- [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md)

## Sources

- [database/sql](https://pkg.go.dev/database/sql)
- [Accessing a relational database](https://go.dev/doc/tutorial/database-access)
- [Managing connections](https://go.dev/doc/database/manage-connections)
- [Executing transactions](https://go.dev/doc/database/execute-transactions)
- [Avoiding SQL injection](https://go.dev/doc/database/sql-injection)
- [modernc.org/sqlite](https://pkg.go.dev/modernc.org/sqlite)
