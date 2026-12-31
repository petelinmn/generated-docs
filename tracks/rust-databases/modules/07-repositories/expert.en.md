---
title: "07 · Repositories and layers: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 07-repositories
part: 2
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Repositories and layers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## A generic executor

`impl PgExecutor<'_>` accepts both a pool and a connection. But the executor is consumed by the first query: a function of two queries does not build. So `&mut PgConnection` is handier: it can be lent any number of times through `&mut *db`. Besides, it does not let a pool be passed by accident.

## A closure with a transaction

```rust
async fn in_transaction<T, E: From<sqlx::Error>>(
    pool: &PgPool,
    work: impl AsyncFnOnce(&mut PgConnection) -> Result<T, E>,
) -> Result<T, E> {
    let mut tx = pool.begin().await?;
    let value = work(&mut tx).await?;
    tx.commit().await?;
    Ok(value)
}
```

[Asynchronous closures](../../../rust-async/modules/08-async-traits-and-closures/basics.en.md) let one write this without `Box::pin`. Such a wrapper is a convenient place for retries on `40001`.

## A code review example

```rust
async fn cancel(pool: &PgPool, id: i64) -> Result<(), StoreError> {
    let order = orders::find(pool, id).await?;
    products::give_back(pool, order.product_id, order.quantity).await?;
    mailer::send("cancelled", order.email).await?;
    orders::set_status(pool, id, "cancelled").await?;
    Ok(())
}
```

Comments:

1. **Important.** There is no transaction: on a failure after `give_back` the goods return while the order stays active.
2. **Important.** Two simultaneous calls return the goods twice: the status is not checked and the row is not locked.
3. **Important.** The letter is sent before the commit and holds the request for the time of the mail server.

The fix:

```rust
async fn cancel(pool: &PgPool, id: i64) -> Result<bool, StoreError> {
    let mut tx = pool.begin().await?;
    // changes the status only once, and returns the row
    let Some(order) = orders::cancel_active(&mut tx, id).await? else {
        return Ok(false);
    };
    products::give_back(&mut tx, order.product_id, order.quantity).await?;
    outbox::add(&mut tx, "order_cancelled", id).await?; // a worker sends the mail later
    tx.commit().await?;
    Ok(true)
}
```

`cancel_active` is `UPDATE … WHERE id = $1 AND status = 'active' RETURNING …`.

## Gotchas

- An in-memory fake knows nothing of foreign keys, locks and the order of rows without `ORDER BY`. Scenarios with concurrency are checked only on a database.
- A `Transaction` lost without `rollback().await` is rolled back on the next use of the connection: the locks live a little longer.
- A long external call inside a transaction holds the connection and the locks.
- A trait for every repository "for cleanliness" doubles the code and hides the SQL, which is what most often has to be read.

## Interview questions

<details>
<summary>Who controls the transaction: the repository or the scenario?</summary>


The scenario: only it knows which changes are indivisible.


</details>

<details>
<summary>Why does a query function not take a pool?</summary>


It would take another connection and leave the transaction.


</details>

<details>
<summary>When does a repository need a trait?</summary>


When there is a second implementation: a fake for a large number of rules or another store.


</details>

<details>
<summary>How to keep a fake from diverging from the database?</summary>


A shared set of checks for both implementations.


</details>

<details>
<summary>Why translate `sqlx::Error`?</summary>


So that the rules depend on the meaning and not on database codes.


</details>

<details>
<summary>What is a unit of work?</summary>


An object gathering changes and committing them together.


</details>

<details>
<summary>Why is a `Repository<T>` with CRUD unfortunate?</summary>


Real queries do not reduce to CRUD, and workarounds grow around it.


</details>

<details>
<summary>How to send a letter together with a change in the database?</summary>


Write the intention into an outbox table in the same transaction.


</details>

<details>
<summary>`PgExecutor` or `&mut PgConnection`?</summary>


The latter: it allows several queries and excludes a pool.


</details>

<details>
<summary>Are three types per table needed?</summary>


Only when they start to diverge.


</details>

## Code review checklist

- Query functions neither open nor commit transactions.
- The pool does not go deeper than the scenario.
- There is no network inside a transaction except the database.
- Database errors are translated into domain notions.
- Simultaneous calls are checked.

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [State and configuration (axum)](../../../rust-web/modules/04-state-and-configuration/overview.en.md)
- [The SQLAlchemy session](../../../sqlalchemy/modules/04-session/overview.en.md)
- [Transactions in Go](../../../go-databases/modules/04-transactions/overview.en.md)

## Sources

- [PgExecutor](https://docs.rs/sqlx/0.9.1/sqlx/trait.PgExecutor.html)
- [Fowler: Unit of Work](https://martinfowler.com/eaaCatalog/unitOfWork.html)
- [Transactional outbox](https://microservices.io/patterns/data/transactional-outbox.html)
