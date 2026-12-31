---
title: "04 · Migrations: advanced"
lang: en
track: rust-databases
kind: module
doc: advanced
slug: 04-migrations
part: 1
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Migrations: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## An error and an edited applied file

The experiment reads migrations from a folder at run time (`Migrator::new`) to change the files on the go. It drops the tables of the basics.

```rust
use sqlx::migrate::Migrator;
use sqlx::postgres::PgPoolOptions;
use std::{fs, path::Path};

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(1).connect(url).await?; // see the expert part
    sqlx::raw_sql("DROP TABLE _sqlx_migrations, products").execute(&pool).await?;

    let dir = std::env::temp_dir().join("tea-migrations");
    let _ = fs::remove_dir_all(&dir);
    fs::create_dir(&dir)?;
    let write = |name: &str, sql: &str| fs::write(Path::new(&dir).join(name), sql);

    write("1_products.sql", "CREATE TABLE products (id bigserial PRIMARY KEY, name text);")?;
    write("2_wrong.sql", "ALTER TABLE products ADD COLUMN a int; ALTER TABLE nowhere ADD b int;")?;
    let error = Migrator::new(dir.as_path()).await?.run(&pool).await.unwrap_err();
    println!("{error}");
    let columns: i64 = sqlx::query_scalar(
        "SELECT count(*) FROM information_schema.columns WHERE table_name = 'products'",
    )
    .fetch_one(&pool)
    .await?;
    println!("columns: {columns}");

    write("2_wrong.sql", "ALTER TABLE products ADD COLUMN a int;")?;
    Migrator::new(dir.as_path()).await?.run(&pool).await?;
    println!("fixed and applied");

    write("1_products.sql", "CREATE TABLE products (id bigserial PRIMARY KEY, title text);")?;
    let error = Migrator::new(dir.as_path()).await?.run(&pool).await.unwrap_err();
    println!("{error}");
    fs::remove_dir_all(&dir)?;
    Ok(())
}
```

```text
while executing migration 2: error returned from database: relation "nowhere" does not exist at line 639
columns: 2
fixed and applied
migration 1 was previously applied but has been modified
```

- Migration 2 failed on its second statement, and the first was rolled back with it: the table still has two columns.
- A file not applied yet may be edited.
- The changed file 1 is rejected: its checksum does not match the one in the log. Otherwise a new database would differ from the old ones.

## Reverting

A pair of files `N_name.up.sql` and `N_name.down.sql` gives a change and its reverse:

```rust
use sqlx::PgPool;
use sqlx::migrate::Migrator;
use std::fs;

async fn versions(pool: &PgPool) -> sqlx::Result<Vec<i64>> {
    sqlx::query_scalar("SELECT version FROM _sqlx_migrations ORDER BY version").fetch_all(pool).await
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::raw_sql("DROP TABLE _sqlx_migrations, products").execute(&pool).await?;

    let dir = std::env::temp_dir().join("tea-migrations");
    let _ = fs::remove_dir_all(&dir);
    fs::create_dir(&dir)?;
    for (name, sql) in [
        ("1_products.up.sql", "CREATE TABLE products (id bigserial PRIMARY KEY, name text);"),
        ("1_products.down.sql", "DROP TABLE products;"),
        ("2_note.up.sql", "ALTER TABLE products ADD COLUMN note text;"),
        ("2_note.down.sql", "ALTER TABLE products DROP COLUMN note;"),
    ] {
        fs::write(dir.join(name), sql)?;
    }

    let migrator = Migrator::new(dir.as_path()).await?;
    migrator.run(&pool).await?;
    println!("applied {:?}", versions(&pool).await?);
    migrator.undo(&pool, 1).await?; // down to version 1, which stays
    println!("applied {:?}", versions(&pool).await?);
    fs::remove_dir_all(&dir)?;
    Ok(())
}
```

```text
applied [1, 2]
applied [1]
```

The argument of `undo` is the version **down to** which to revert. Reversible and simple migrations cannot be mixed in one folder. From the console the same is done by `sqlx migrate revert` of `sqlx-cli`.

> ⚠️ Verify: the `sqlx-cli` commands in this module are given from the documentation and were not run.

Reverting a `DROP COLUMN` brings the column back but not the data. So in production a wrong change is more often fixed by a new migration forward.

## Changes without downtime

During a rollout old and new code work at the same time. Renaming a column with one command breaks the old one. It is split into **expand — migrate — contract** steps:

| Step | Schema | Code |
|---|---|---|
| 1 | add a nullable `title` | the old one writes `name` |
| 2 | — | the new one writes both columns, reads `name` |
| 3 | fill `title` in batches | the same |
| 4 | — | reads and writes only `title` |
| 5 | drop `name` | — |

Each step is compatible with its neighbour, and you can stop at any of them.

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [Compile-time checked queries](../02-checked-queries/overview.en.md)

## Sources

- [Migrator::undo](https://docs.rs/sqlx/0.9/sqlx/migrate/struct.Migrator.html#method.undo)
- [sqlx-cli](https://github.com/launchbadge/sqlx/blob/main/sqlx-cli/README.md)
- [Parallel change](https://martinfowler.com/bliki/ParallelChange.html)
