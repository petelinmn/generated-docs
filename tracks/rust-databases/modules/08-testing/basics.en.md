---
title: "08 · Testing code with a database: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 08-testing
part: 2
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Testing code with a database: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [migrations](../04-migrations/basics.en.md), [module 07](../07-repositories/basics.en.md), [testing in Rust](../../../rust/modules/07-testing/basics.en.md) · **Time:** ~1 h

## What this module is about

The function "take from the stock" in the "Tea Stall" passed all tests with a fake and failed on a real database: the query had a typo. By the end of the module the reader can:

- check queries on PostgreSQL;
- isolate tests from each other;
- prepare data without copying.

## Model: a training kitchen

Cooks are not examined in the kitchen of a working restaurant: one would spoil another's groceries. Nor on plastic vegetables: they do not burn. Everyone gets a small real kitchen with the same set of groceries, and afterwards it is cleared away.

```mermaid
flowchart LR
  T1[test 1] --> D1[(database 1)]
  T2[test 2] --> D2[(database 2)]
  M[migrations] --> D1
  M --> D2
  F[fixture products.sql] --> D1
  F --> D2
```

## Setup

A PostgreSQL server and a `DATABASE_URL` variable with the right to create databases are needed:

```bash
docker run -d --name learn-pg -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:17-alpine
export DATABASE_URL=postgres://postgres:postgres@127.0.0.1:5432/postgres
```

The migration `migrations/0001_shop.sql`:

```sql
CREATE TABLE products (
    id bigserial PRIMARY KEY,
    name text NOT NULL UNIQUE,
    stock int NOT NULL CHECK (stock >= 0)
);
```

The data set (**fixture**) `src/fixtures/products.sql`:

```sql
INSERT INTO products (id, name, stock) VALUES (1, 'Sencha', 5), (2, 'Puer', 0);
```

## A database per test

```rust
use sqlx::PgPool;

pub async fn take(pool: &PgPool, id: i64, quantity: i32) -> sqlx::Result<bool> {
    let sql = "UPDATE products SET stock = stock - $2 WHERE id = $1 AND stock >= $2";
    Ok(sqlx::query(sql).bind(id).bind(quantity).execute(pool).await?.rows_affected() == 1)
}

#[cfg(test)]
mod tests {
    use super::*;

    async fn stock(pool: &PgPool, id: i64) -> i32 {
        sqlx::query_scalar("SELECT stock FROM products WHERE id = $1").bind(id).fetch_one(pool).await.unwrap()
    }

    #[sqlx::test(fixtures("products"))]
    async fn takes_what_is_in_stock(pool: PgPool) {
        assert!(take(&pool, 1, 3).await.unwrap());
        assert_eq!(stock(&pool, 1).await, 2);
    }

    #[sqlx::test(fixtures("products"))]
    async fn does_not_take_too_much(pool: PgPool) {
        assert!(!take(&pool, 1, 6).await.unwrap());
        assert_eq!(stock(&pool, 1).await, 5); // the other test did not touch this row
    }

    #[sqlx::test]
    async fn a_new_shop_is_empty(pool: PgPool) {
        let count: i64 = sqlx::query_scalar("SELECT count(*) FROM products").fetch_one(&pool).await.unwrap();
        assert_eq!(count, 0); // migrations ran, fixtures did not
    }
}
```

```text
running 3 tests
...
test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 2.07s
```

Walkthrough:

- `#[sqlx::test]` replaces `#[tokio::test]`: it creates an empty database, applies the migrations from `migrations/` and passes a pool.
- `fixtures("products")` runs a file from the `fixtures` folder next to the source file.
- Two tests change the same product and do not disturb each other: the databases differ. So they run in parallel.
- After success the database is removed. After a failure it stays: its name is visible in the list of databases, and the data can be looked at.

## What such a check finds

- typos and wrong column names;
- violated constraints: `CHECK`, `UNIQUE`, foreign keys;
- a migration that does not apply to an empty database;
- a mismatch of Rust and PostgreSQL types.

[Checked queries](../02-checked-queries/basics.en.md) catch the first and the last at build time, but not the meaning: only a test notices `stock > $2` instead of `stock >= $2`.

## When to use

| Criterion | Own database | Transaction rollback | A fake |
|---|---|---|---|
| checks SQL | yes | yes | no |
| the code commits transactions itself | allowed | not allowed | allowed |
| time per test | tens to hundreds of ms | milliseconds | microseconds |
| several connections | yes | no | — |

A similar approach in other tracks: [integration tests in ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md).

## Try it yourself

<details>
<summary>Remove `fixtures` from the second test. What changes?</summary>


There is no product 1, `take` returns `false`, and `stock` panics: no row is found.


</details>

<details>
<summary>Put a stock of `-1` into the fixture. Where does it fail?</summary>


Before the test starts, while running the fixture: the `CHECK` fires.


</details>

## Beginner mistakes

- ❌ One shared database for all tests → ✅ its own for each.
- ❌ SQLite in tests instead of PostgreSQL → ✅ the same DBMS of the same version.
- ❌ A huge fixture for everyone → ✅ small ones for the task.

## Summary

- Only a database checks SQL.
- `#[sqlx::test]` gives isolation and migrations.
- Rules without a database are checked separately and fast.

**Next:** why a correct query may be slow: [module 09](../09-performance/overview.en.md).

## Related materials

- [Repositories and layers](../07-repositories/overview.en.md)
- [Migrations](../04-migrations/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)
- [Testing a service](../../../rust-web/modules/09-testing/overview.en.md)

## Sources

- [sqlx::test](https://docs.rs/sqlx/0.9.1/sqlx/attr.test.html)
