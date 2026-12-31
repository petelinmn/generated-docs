---
title: "01 · sqlx: queries and the pool: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 01-sqlx-basics
part: 1
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 01 · sqlx: queries and the pool: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## PostgreSQL and Rust types

| PostgreSQL | Rust | Feature |
|---|---|---|
| `int2`, `int4`, `int8` | `i16`, `i32`, `i64` | — |
| `text`, `varchar` | `String` | — |
| `bool` | `bool` | — |
| `bytea` | `Vec<u8>` | — |
| `T[]` | `Vec<T>` | — |
| `NULL` | `Option<T>` | — |
| `uuid` | `uuid::Uuid` | `uuid` |
| `timestamptz` | a type from `chrono` or `time` | `chrono`, `time` |
| `numeric` | a decimal type | `rust_decimal`, `bigdecimal` |
| `jsonb` | `sqlx::types::Json<T>` | `json` |

## Gotchas

- sqlx prepares queries and caches them on the connection; some external poolers in transaction mode do not get along with this.
- `IN ($1)` does not take a list: write `= ANY($1)` and pass a `Vec`.
- PostgreSQL has no unsigned integers: `u32` is neither read nor passed directly.
- An unfinished `fetch` holds the connection until the stream ends.
- `SELECT *` ties the struct to how the schema changes: better list the columns.

## Interview questions

<details>
<summary>Why a pool?</summary>


To reuse expensive connections and bound their number.


</details>

<details>
<summary>How is injection prevented?</summary>


With parameters.


</details>

<details>
<summary>`fetch_one` and `fetch_optional`?</summary>


The first requires a row, the second allows none.


</details>

<details>
<summary>How to read `NULL`?</summary>


`Option`.


</details>

<details>
<summary>How to pass a list?</summary>


`= ANY($1)`.


</details>

<details>
<summary>What happens when the pool is exhausted?</summary>


Waiting, then `PoolTimedOut`.


</details>

<details>
<summary>How to recognize a uniqueness violation?</summary>


`is_unique_violation` or code `23505`.


</details>

<details>
<summary>When `fetch` rather than `fetch_all`?</summary>


When there are many rows.


</details>

<details>
<summary>How to choose the pool size?</summary>


By the server's capacity and the number of instances.


</details>

<details>
<summary>Does cloning a pool create connections?</summary>


No, it is a reference to the same pool.


</details>

## Code review checklist

- No values put into SQL text.
- One pool, with a limit and a timeout set.
- A missing row is handled.
- Columns are listed explicitly.
- Large selections are read as a stream or in pages.

## Related materials

- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [pgx (Go)](../../../go-databases/modules/02-pgx/overview.en.md)
- [Engine and connections (SQLAlchemy)](../../../sqlalchemy/modules/01-engine-and-connections/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [sqlx::postgres::types](https://docs.rs/sqlx/0.9/sqlx/postgres/types/)
- [DatabaseError](https://docs.rs/sqlx/0.9/sqlx/error/trait.DatabaseError.html)
