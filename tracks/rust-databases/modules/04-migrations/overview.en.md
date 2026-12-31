---
title: "04 · Migrations"
lang: en
track: rust-databases
kind: module
doc: overview
slug: 04-migrations
part: 1
levels: [1, 2, 3, 4]
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Migrations

🌐 [Русский](overview.ru.md) · **English**

> A migration is a numbered SQL file that changes the database schema. sqlx applies the missing files in order and remembers what is already done.

## In short

The module covers applying migrations at startup, reverting, editing applied files and changes without stopping the service.

## Key ideas

- The schema is kept in the repository next to the code.
- `migrate!()` embeds the files into the program at compile time.
- The `_sqlx_migrations` table remembers versions and checksums.
- An applied file is not edited, a new one is added.
- For a while old and new code work with the same schema.

## Minimal example

```rust
use sqlx::PgPool;

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;

    for launch in 1..=2 {
        sqlx::migrate!().run(&pool).await?;
        let applied: Vec<(i64, String, bool)> = sqlx::query_as(
            "SELECT version, description, success FROM _sqlx_migrations ORDER BY version",
        )
        .fetch_all(&pool)
        .await?;
        println!("launch {launch}: {applied:?}");
    }

    sqlx::query("INSERT INTO products (name, price) VALUES ('Sencha', 450)").execute(&pool).await?;
    let row: (i64, String, i32) = sqlx::query_as("SELECT id, name, price FROM products")
        .fetch_one(&pool)
        .await?;
    println!("{row:?}");
    Ok(())
}
```

## When to use it and when not

| Situation | Solution |
|---|---|
| the schema changes along with the service | sqlx migrations |
| several services in different languages | a separate tool (Flyway, Atlas) |
| a one-off fix of data in millions of rows | a background job in batches, not a migration |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | schema versions, `migrate!`, order and the tracking table |
| [2. Advanced](advanced.en.md) | reverting, a changed migration, changes without downtime |
| [3. Expert](expert.en.md) | locks, several instances, `CONCURRENTLY`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-databases 04-migrations level 5` |
| 6. Tests | not created yet — `/learn rust-databases 04-migrations level 6` |

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [Compile-time checked queries](../02-checked-queries/overview.en.md)
- [08 · Alembic migrations (SQLAlchemy)](../../../sqlalchemy/modules/08-alembic/overview.en.md)
- [07 · Migrations (Go databases)](../../../go-databases/modules/07-migrations/overview.en.md)
