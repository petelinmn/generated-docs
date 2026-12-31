---
title: "06 · SeaORM: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 06-sea-orm
part: 2
tags: [rust, sea-orm, orm, active-record, postgresql]
versions: "Rust 1.101, SeaORM 2.0, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 06 · SeaORM: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Field states

| `ActiveValue` | In `INSERT` | In `UPDATE` |
|---|---|---|
| `Set(v)` | written | written |
| `Unchanged(v)` | written | not written; a key goes into the condition |
| `NotSet` | the database default | left alone |

## Tools

- `sea-orm-cli generate entity` creates entities from the database. Generated files are not edited: your own behaviour is written next to them.
- `sea-orm-migration` describes migrations in Rust code. You may also keep [sqlx migrations](../04-migrations/overview.en.md): the ORM does not care who created the tables.

> ⚠️ Verify: `sea-orm-cli` and `sea-orm-migration` are described from the documentation and were not run in this module.

## Hooks

`ActiveModelBehavior` contains `before_save`, `after_save`, `before_delete`, `after_delete`. They fire only for operations on an `ActiveModel`. The bulk `update_many`, `delete_many` and `insert_many` bypass them, so a rule that matters for the data is safer as a database constraint.

## Checks without a database

The `mock` feature gives a `MockDatabase`: it returns prepared rows and records the SQL. Such a test checks the logic around queries but not the queries themselves; those need a real database.

## Gotchas

- `save` inserts if the primary key is `NotSet` and updates if it is set. For keys created by the application (UUID) this is wrong: call `insert` explicitly.
- `find()` selects all columns, including heavy `text` and `jsonb`.
- `count` and pages through `paginate` run a separate `COUNT(*)`.
- The sqlx version inside SeaORM may differ from the one in your `Cargo.toml`: then the pool types are incompatible.
- An update overwrites `Set` fields without checking that the row has not changed. A version column or a lock is needed.

## Interview questions

<details>
<summary>How does `Model` differ from `ActiveModel`?</summary>


The former is a row read, the latter a set of changes with a state for each field.


</details>

<details>
<summary>What does `NotSet` mean?</summary>


The field takes no part in the query.


</details>

<details>
<summary>What happens if a required field is forgotten?</summary>


The code builds, and the database rejects the insert.


</details>

<details>
<summary>How to load relations without N+1?</summary>


`load_many` or `find_with_related`.


</details>

<details>
<summary>Does SeaORM track changes of objects?</summary>


No, there is no session: changes are sent explicitly.


</details>

<details>
<summary>When do hooks not fire?</summary>


In bulk operations.


</details>

<details>
<summary>What does `save` do with a set key?</summary>


An `UPDATE`.


</details>

<details>
<summary>What does `MockDatabase` check?</summary>


The logic around queries but not the correctness of the SQL.


</details>

<details>
<summary>What is SeaORM built on?</summary>


On sqlx (drivers and the pool) and SeaQuery (an SQL builder).


</details>

<details>
<summary>How to run a complex query?</summary>


`Statement` with `FromQueryResult`, or sqlx directly.


</details>

## Code review checklist

- No `find_related` in a loop.
- The insert is covered by a test.
- Data rules are fixed in the database, not only in hooks.
- `insert` is called for UUID keys.
- Lists select only the needed columns.

## Related materials

- [Diesel](../05-diesel/overview.en.md)
- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [GORM (Go)](../../../go-databases/modules/06-gorm/overview.en.md)
- [The session (SQLAlchemy)](../../../sqlalchemy/modules/04-session/overview.en.md)

## Sources

- [ActiveModelBehavior](https://docs.rs/sea-orm/2/sea_orm/entity/trait.ActiveModelBehavior.html)
- [sea-orm-cli](https://www.sea-ql.org/SeaORM/docs/generate-entity/sea-orm-cli/)
- [Mock interface](https://www.sea-ql.org/SeaORM/docs/write-test/mock/)
