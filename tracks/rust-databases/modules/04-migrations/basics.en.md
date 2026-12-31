---
title: "04 · Migrations: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 04-migrations
part: 1
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Migrations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-transactions/basics.en.md) · **Time:** ~1 h

## What this module is about

The "Tea Stall" got a product price. The column has to be added on every developer's laptop, on the test server and in production, exactly once. So far the examples created tables with `CREATE TABLE` on every run; with real data that is impossible. By the end of the module the reader can:

- describe schema changes in files;
- apply them at startup;
- understand how sqlx knows what is already done.

## Model: a rebuilding log

A house is rebuilt from numbered sheets, and finished ones are ticked in a log. To bring any house to the current state it is enough to carry out the sheets missing from its log. A **migration** is such a sheet, and the log is the `_sqlx_migrations` table.

```mermaid
flowchart LR
  F[files 0001, 0002, 0003] --> M[migrator]
  T[(_sqlx_migrations: 1, 2)] --> M
  M -->|only 0003| D[(schema)]
  M -->|record 3| T
```

## Setup

The server and the project come from [module 01](../01-sqlx-basics/basics.en.md), sqlx with the `migrate` feature. Tables of the previous modules get in the way, drop them:

```sql
DROP TABLE IF EXISTS orders, products CASCADE;
```

In the project root, next to `Cargo.toml`, create a `migrations` folder with two files. A name consists of a version, an underscore and a description.

`migrations/0001_create_products.sql`:

```sql
CREATE TABLE products (
    id bigserial PRIMARY KEY,
    name text NOT NULL
);
```

`migrations/0002_add_price.sql`:

```sql
ALTER TABLE products ADD COLUMN price int NOT NULL DEFAULT 0;
```

## Applying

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

```text
launch 1: [(1, "create products", true), (2, "add price", true)]
launch 2: [(1, "create products", true), (2, "add price", true)]
(1, "Sencha", 450)
```

Walkthrough:

- `sqlx::migrate!()` reads the `migrations` folder **at compile time** and puts the SQL into the executable. The folder need not be copied to the server.
- On the first launch both migrations ran in ascending order of version.
- The second launch changed nothing: versions 1 and 2 are already in the log. So `run` may be called on every start.
- `DEFAULT 0` is needed because of `NOT NULL`: rows created earlier have no price.

Each migration runs in a [transaction](../03-transactions/basics.en.md) together with its log record. PostgreSQL can roll back `CREATE TABLE` too, so an error in the middle of a file leaves no half-made schema. MySQL is different: there schema commands are committed at once.

## When to use

| When to apply | Pros | Cons |
|---|---|---|
| at service startup | the schema is always ready | the service needs rights to change the schema |
| as a separate delivery step | rights are split, an error shows before the rollout | one more step |
| by hand | full control | it gets forgotten, the order is lost |

A small service is fine with the first way. Counterparts: [Alembic](../../../sqlalchemy/modules/08-alembic/overview.en.md) in Python, [goose and golang-migrate](../../../go-databases/modules/07-migrations/overview.en.md) in Go.

## Try it yourself

<details>
<summary>Add a file `0003_add_origin.sql` with a new column and run the program. What is executed?</summary>


Only the third migration. If just an `.sql` file changed, Cargo may not rebuild the program: a `build.rs` with the line `println!("cargo:rerun-if-changed=migrations");` helps.


</details>

<details>
<summary>Delete `0001_create_products.sql` and run again. What happens?</summary>


An error: the applied migration 1 is missing among the files. The log and the folder must agree.


</details>

## Beginner mistakes

- ❌ Editing an already applied file → ✅ a new migration.
- ❌ `CREATE TABLE IF NOT EXISTS` "just in case" → ✅ the log tracks repeats, while `IF NOT EXISTS` hides a schema difference.
- ❌ A file without a number at the start of its name → ✅ `0003_description.sql`.

## Summary

- Migrations are numbered files in the repository.
- `migrate!()` embeds them into the program.
- A repeated launch is safe.
- An error rolls back the whole file.

**Next:** how to do without SQL strings by describing the schema with types: [module 05](../05-diesel/overview.en.md).

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [Compile-time checked queries](../02-checked-queries/overview.en.md)

## Sources

- [sqlx::migrate!](https://docs.rs/sqlx/0.9/sqlx/macro.migrate.html)
- [Migrator](https://docs.rs/sqlx/0.9/sqlx/migrate/struct.Migrator.html)
