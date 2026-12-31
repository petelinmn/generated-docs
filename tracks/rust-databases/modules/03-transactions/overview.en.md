---
title: "03 · Transactions"
lang: en
track: rust-databases
kind: module
doc: overview
slug: 03-transactions
part: 1
levels: [1, 2, 3, 4]
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 03 · Transactions

🌐 [Русский](overview.ru.md) · **English**

> A transaction makes several queries one whole. In sqlx it is a value: `commit` makes it permanent, dropping it without `commit` rolls it back.

## In short

The module covers placing an order, visibility of changes, the lost update and retries.

## Key ideas

- `pool.begin()` ties one connection to the transaction.
- An early exit through `?` leads to a rollback.
- A query through `&pool` is not part of the transaction.
- The "read, compute, write" scheme loses updates.
- A serialization conflict is cured by repeating the whole transaction.

## Minimal example

```rust
let mut tx = pool.begin().await?;
sqlx::query("UPDATE products SET stock = stock - 1 WHERE id = 1").execute(&mut *tx).await?;
tx.commit().await?;
```

## When to use it and when not

| Situation | Solution |
|---|---|
| several related writes | a transaction |
| a single change | one `UPDATE` with a condition |
| a call to an external service | outside the transaction |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `begin`, `commit`, rollback on `Drop` |
| [2. Advanced](advanced.en.md) | the lost update, isolation, row locks, retries |
| [3. Expert](expert.en.md) | savepoints, an aborted transaction, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-databases 03-transactions level 5` |
| 6. Tests | not created yet — `/learn rust-databases 03-transactions level 6` |

## Related materials

- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [Transactions and isolation (SQL)](../../../sql/modules/12-transactions-and-isolation/overview.en.md)
- [Transactions (Go)](../../../go-databases/modules/04-transactions/overview.en.md)
