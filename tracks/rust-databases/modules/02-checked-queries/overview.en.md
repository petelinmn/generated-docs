---
title: "02 · Compile-time checked queries"
lang: en
track: rust-databases
kind: module
doc: overview
slug: 02-checked-queries
part: 1
levels: [1, 2, 3, 4]
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 02 · Compile-time checked queries

🌐 [Русский](overview.ru.md) · **English**

> The `query!` and `query_as!` macros ask the database at compile time whether a query is valid and what its types are. A typo in a column becomes a build error.

## In short

The module covers the checked macros of sqlx, `NULL` inference and building without database access.

## Key ideas

- A macro describes the query on a real database while building.
- Parameter and column types are checked by the Rust compiler.
- A nullable column becomes an `Option`.
- For computed expressions `NULL` is sometimes specified by hand.
- For building without a database the query descriptions are kept in the repository.

## Minimal example

```rust
#[tokio::main]
async fn main() {
    let _ = sqlx::query!("SELECT id, title FROM products");
}
```

```text
error: error returned from database: column "title" does not exist at line 3721
 --> src/main.rs:3:13
  |
3 |     let _ = sqlx::query!("SELECT id, title FROM products");
  |             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  |
  = note: this error originates in the macro `$crate::sqlx_macros::expand_query` which comes from the expansion of the macro `sqlx::query` (in Nightly builds, run with -Z macro-backtrace for more info)
```

## When to use it and when not

| Query | Tool |
|---|---|
| known in advance | `query!` |
| assembled from parts | `QueryBuilder` |
| no schema at build time | plain `query` or offline data |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `query!`, `query_as!`, `DATABASE_URL` |
| [2. Advanced](advanced.en.md) | `NULL` inference, type overrides, offline mode |
| [3. Expert](expert.en.md) | what is checked and what is not, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-databases 02-checked-queries level 5` |
| 6. Tests | not created yet — `/learn rust-databases 02-checked-queries level 6` |

## Related materials

- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [Transactions](../03-transactions/overview.en.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.en.md)
- [Macros (Rust)](../../../rust/modules/17-macros/overview.en.md)
