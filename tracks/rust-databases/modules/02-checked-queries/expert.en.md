---
title: "02 · Compile-time checked queries: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 02-checked-queries
part: 1
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 02 · Compile-time checked queries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## What is checked

| Checked at build time | Not checked |
|---|---|
| query syntax | data constraints: uniqueness, foreign keys |
| table and column names | rights of the user the application runs as |
| parameter and column types | that the production schema matches |
| the number of parameters | plans and speed |

## The macro family

`query!`, `query_as!`, `query_scalar!`; the `_unchecked` variants skip type checking; `query_file!` and `query_file_as!` take text from a file; `migrate!` embeds migrations.

## Gotchas

- A macro is re-evaluated when the source file changes; after a schema change a rebuild may be needed.
- A `.env` in the project root is read by the macros; it must not hold production passwords in the repository.
- The anonymous row type of `query!` cannot be named: to return it from a function, use `query_as!`.
- `SELECT *` makes a struct depend on migration order and the build database.
- Your PostgreSQL enums need `#[derive(sqlx::Type)]` and the type named in the alias.

## Interview questions

<details>
<summary>When is `query!` checked?</summary>


At compile time.


</details>

<details>
<summary>Is a database needed for a production build?</summary>


No, if there is `.sqlx`.


</details>

<details>
<summary>Does the macro run the query?</summary>


No, it only describes it.


</details>

<details>
<summary>What does `"x!"` mean?</summary>


The column is not `NULL`.


</details>

<details>
<summary>What does `"x?"` mean?</summary>


The column may be `NULL`.


</details>

<details>
<summary>Why is `count(*)` an `Option`?</summary>


The database does not say the expression is non-null.


</details>

<details>
<summary>Can query text be assembled from strings?</summary>


No.


</details>

<details>
<summary>How to return a row from a function?</summary>


With `query_as!` into your struct.


</details>

<details>
<summary>What does the check not catch?</summary>


Constraint violations and rights.


</details>

<details>
<summary>How to notice stale offline data?</summary>


`cargo sqlx prepare --check`.


</details>

## Code review checklist

- The `!` suffixes are justified.
- `.sqlx` is updated together with the queries.
- No `_unchecked` without a reason.
- Passwords are not in the repository.
- The build schema matches the migrations.

## Related materials

- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [Transactions](../03-transactions/overview.en.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.en.md)
- [Macros (Rust)](../../../rust/modules/17-macros/overview.en.md)

## Sources

- [sqlx macros](https://docs.rs/sqlx/0.9/sqlx/index.html#macros)
- [query! and nullability](https://docs.rs/sqlx/0.9/sqlx/macro.query.html#nullability-output-columns)
