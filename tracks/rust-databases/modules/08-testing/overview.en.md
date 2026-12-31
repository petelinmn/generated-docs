---
title: "08 · Testing code with a database"
lang: en
track: rust-databases
kind: module
doc: overview
slug: 08-testing
part: 2
levels: [1, 2, 3, 4]
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Testing code with a database

🌐 [Русский](overview.ru.md) · **English**

> Code with a database is checked on a real database. `#[sqlx::test]` creates a separate database for every test, applies the migrations and removes it after success.

## In short

The module shows isolated databases, fixtures, tests with a rollback, checking races and setting up CI.

## Key ideas

- A fake does not find an error in SQL.
- A database per test makes tests independent and parallel.
- Migrations are checked along the way.
- Only simultaneous calls find a race.
- A test names in its data only what matters to it.

## Minimal example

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

## When to use it and when not

| What is checked | The way |
|---|---|
| a query, a constraint, a transaction | a real database |
| a rule without a database | an ordinary test |
| an HTTP handler | `oneshot` and a real database |
| working with a foreign database | a container of the same version |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `#[sqlx::test]`, a database per test, fixtures |
| [2. Advanced](advanced.en.md) | rolling a transaction back, races, data builders |
| [3. Expert](expert.en.md) | what a real database gives, speed, CI, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-databases 08-testing level 5` |
| 6. Tests | not created yet — `/learn rust-databases 08-testing level 6` |

## Related materials

- [Repositories and layers](../07-repositories/overview.en.md)
- [Migrations](../04-migrations/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)
- [Testing a service](../../../rust-web/modules/09-testing/overview.en.md)
- [08 · Testing (Go databases)](../../../go-databases/modules/08-testing/overview.en.md)
