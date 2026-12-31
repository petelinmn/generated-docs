---
title: "03 · Transactions: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 03-transactions
part: 1
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 03 · Transactions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## An aborted transaction and savepoints

```rust
use sqlx::Acquire;
use sqlx::postgres::PgPoolOptions;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;

    let mut tx = pool.begin().await?;
    let failed = sqlx::query("SELECT 1 / 0").execute(&mut *tx).await;
    println!("first: {}", failed.unwrap_err().as_database_error().unwrap().message());
    let next = sqlx::query("SELECT 1").execute(&mut *tx).await;
    println!("next: {}", next.unwrap_err().as_database_error().unwrap().message());
    tx.rollback().await?;

    let mut tx = pool.begin().await?;
    {
        let mut savepoint = tx.begin().await?;
        let failed = sqlx::query("SELECT 1 / 0").execute(&mut *savepoint).await;
        println!("in savepoint failed: {}", failed.is_err());
        savepoint.rollback().await?;
    }
    let next = sqlx::query("SELECT 1").execute(&mut *tx).await;
    println!("outer goes on: {}", next.is_ok());
    tx.commit().await?;
    Ok(())
}
```

```text
first: division by zero
next: current transaction is aborted, commands ignored until end of transaction block
in savepoint failed: true
outer goes on: true
```

After any error PostgreSQL rejects the remaining queries of the transaction until a rollback. A **savepoint** limits the rollback to a part of the work: a nested `begin` creates exactly that, not a second transaction. Calling it on a transaction needs the `Acquire` trait.

## PostgreSQL isolation levels

| Level | Data snapshot | Write conflict |
|---|---|---|
| `READ COMMITTED` | new for each query | the second waits and goes on |
| `REPEATABLE READ` | one per transaction | `40001` |
| `SERIALIZABLE` | one per transaction | `40001`, including indirect dependencies |

In PostgreSQL `READ UNCOMMITTED` behaves like `READ COMMITTED`.

## Gotchas

- `Drop` cannot wait, so sqlx rolls the transaction back when the connection returns to the pool; an explicit `rollback().await` shows a rollback error.
- Cancelling a future in the middle of a transaction also drops `tx` and rolls it back.
- If the link breaks during `commit`, it is unknown whether the changes were applied: idempotency is needed.
- If every task holds a transaction and asks the pool for a second connection, the pool can deadlock.
- Sequence values are not rolled back: gaps stay in identifiers.

## Interview questions

<details>
<summary>What happens when `tx` is dropped without `commit`?</summary>


A rollback.


</details>

<details>
<summary>Why does a query through the pool not see a transaction's changes?</summary>


Another connection, the changes are not committed.


</details>

<details>
<summary>What is a lost update?</summary>


A write overwrites someone's change, relying on an old read.


</details>

<details>
<summary>How to avoid it?</summary>


An atomic `UPDATE`, a row lock or a retry on `40001`.


</details>

<details>
<summary>The default isolation level of PostgreSQL?</summary>


`READ COMMITTED`.


</details>

<details>
<summary>What is repeated on `40001`?</summary>


The whole transaction.


</details>

<details>
<summary>What does a nested `begin` do?</summary>


A savepoint.


</details>

<details>
<summary>Why do queries not run after an error?</summary>


The transaction is aborted until a rollback.


</details>

<details>
<summary>Why are there gaps in identifiers?</summary>


Sequences are not rolled back.


</details>

<details>
<summary>May an external service be called in a transaction?</summary>


Better not: it holds locks and is not rolled back.


</details>

## Code review checklist

- All queries go through `tx`.
- `commit` is on the success path.
- No unprotected "read, compute, write".
- The retry is limited and covers the whole transaction.
- No external calls inside.

## Related materials

- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [Transactions and isolation (SQL)](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [Transactions (Go)](../../../go-databases/modules/04-transactions/overview.en.md)

## Sources

- [Acquire](https://docs.rs/sqlx/0.9/sqlx/trait.Acquire.html)
- [SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
- [Sequence functions](https://www.postgresql.org/docs/17/functions-sequence.html)
