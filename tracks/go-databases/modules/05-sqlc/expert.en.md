---
title: "05 · sqlc: expert"
lang: en
track: go-databases
kind: module
doc: expert
slug: 05-sqlc
part: 2
tags: [golang, sqlc, code-generation, sql, pgx]
versions: "Go 1.27, sqlc 1.32, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · sqlc: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Settings that change the code

| Setting | What it does |
|---|---|
| `sql_package` | `pgx/v5` or `database/sql` |
| `emit_interface` | the `Querier` interface |
| `emit_json_tags` | `json` tags in structs |
| `emit_pointers_for_null_types` | pointers instead of `pgtype` for nullables |
| `emit_empty_slices` | `[]` instead of `nil` for an empty `:many` |
| `overrides` | your Go type for a type or a column |

## Gotchas

- An empty `:many` result is `nil`, `null` in JSON, until `emit_empty_slices` is on.
- The check is against the schema in files, not the real database: diverged migrations give run time errors.
- `IN (...)` with a variable number of values is written as `= ANY($1::bigint[])`.
- SQL cannot express sorting by a parameter directly; list the options in `CASE` or write separate queries.
- Batch operations are the `:batchexec`, `:copyfrom` annotations (pgx only).

## Interview questions

<details>
<summary>What does sqlc do?</summary>


Generates typed code from SQL.


</details>

<details>
<summary>How does it differ from an ORM?</summary>


The developer writes SQL, nothing is built at run time.


</details>

<details>
<summary>What do `:one`, `:many`, `:exec` mean?</summary>


The kind of the method's result.


</details>

<details>
<summary>How is `NULL` handled?</summary>


Separate types with a `Valid` flag or pointers.


</details>

<details>
<summary>How to use it in a transaction?</summary>


`WithTx`.


</details>

<details>
<summary>What is caught at generation?</summary>


Unknown tables and columns, type mismatches in a query.


</details>

<details>
<summary>How to make an optional filter?</summary>


`sqlc.narg` and a `NULL` check.


</details>

<details>
<summary>Commit generated code?</summary>


Usually yes, with a `sqlc diff` check.


</details>

<details>
<summary>How to pass a list?</summary>


`= ANY($1::type[])`.


</details>

<details>
<summary>Where is sqlc awkward?</summary>


Queries whose structure changes at run time.


</details>

## Code review checklist

- Generated files were not edited by hand.
- `sqlc diff` in CI.
- Queries select the needed columns.
- `WithTx` is used in a transaction.
- Aggregate types are checked.

## Related materials

- [pgx](../02-pgx/overview.en.md)
- [Transactions](../04-transactions/overview.en.md)
- [GORM](../06-gorm/overview.en.md)
- [Code generation in Go](../../../golang/modules/18-reflection-unsafe-and-codegen/overview.en.md)

## Sources

- [Configuration reference](https://docs.sqlc.dev/en/stable/reference/config.html)
- [Overriding types](https://docs.sqlc.dev/en/stable/howto/overrides.html)
- [Batch queries](https://docs.sqlc.dev/en/stable/reference/query-annotations.html#batchexec)
