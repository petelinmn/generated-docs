---
title: "04 · Migrations: expert"
lang: en
track: rust-databases
kind: module
doc: expert
slug: 04-migrations
part: 1
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Migrations: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## `ALTER TABLE` locks

`ALTER TABLE` needs an exclusive lock and waits for all queries on the table to end. While it waits, ordinary `SELECT`s queue up behind it. A waiting limit turns a service outage into a migration error:

```rust
use sqlx::PgPool;

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;

    let mut report = pool.begin().await?; // a long report reads the table
    sqlx::query("SELECT count(*) FROM products").execute(&mut *report).await?;

    let mut change = pool.begin().await?;
    sqlx::query("SET LOCAL lock_timeout = '200ms'").execute(&mut *change).await?;
    let result = sqlx::query("ALTER TABLE products ADD COLUMN origin text")
        .execute(&mut *change)
        .await;
    println!("{}", result.unwrap_err());
    Ok(())
}
```

```text
error returned from database: canceling statement due to lock timeout at line 3400
```

| Operation in PostgreSQL | Blocks for long? | Workaround |
|---|---|---|
| `ADD COLUMN` with a constant `DEFAULT` | no (since version 11) | — |
| `ADD COLUMN` with a volatile `DEFAULT` | yes, a table rewrite | add without it, fill in batches |
| `SET NOT NULL` | yes, a table scan | first `CHECK … NOT VALID` and `VALIDATE` |
| `CREATE INDEX` | forbids writes | `CREATE INDEX CONCURRENTLY` |
| `ALTER COLUMN TYPE` | usually yes | a new column |
| a foreign key | a check of rows | `NOT VALID`, then `VALIDATE CONSTRAINT` |

## Several instances and `CONCURRENTLY`

```rust
use sqlx::PgPool;
use sqlx::migrate::Migrator;
use std::fs;

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::raw_sql("DROP TABLE _sqlx_migrations, products").execute(&pool).await?;

    let dir = std::env::temp_dir().join("tea-migrations");
    let _ = fs::remove_dir_all(&dir);
    fs::create_dir(&dir)?;
    fs::write(dir.join("1_products.sql"), "CREATE TABLE products (id bigserial, name text);")?;
    fs::write(
        dir.join("2_index.sql"),
        "-- no-transaction\nCREATE INDEX CONCURRENTLY products_name ON products (name);",
    )?;

    let migrator = Migrator::new(dir.as_path()).await?;
    let (a, b, c) = tokio::join!(migrator.run(&pool), migrator.run(&pool), migrator.run(&pool));
    println!("{} {} {}", a.is_ok(), b.is_ok(), c.is_ok());

    let indexes: Vec<String> =
        sqlx::query_scalar("SELECT indexname::text FROM pg_indexes WHERE tablename = 'products'")
            .fetch_all(&pool)
            .await?;
    println!("{indexes:?}");
    fs::remove_dir_all(&dir)?;
    Ok(())
}
```

```text
true true true
["products_name"]
```

- Three simultaneous launches succeeded: in PostgreSQL sqlx takes an advisory lock, one runs the migrations, and the rest wait and see a finished log.
- `CREATE INDEX CONCURRENTLY` is forbidden inside a transaction. The first line `-- no-transaction` turns it off for this file. Keep one statement in such a file: on an error there is nothing to roll back, and an interrupted build leaves an invalid index that is dropped by hand.

## `Migrator` reference

| Method | Action |
|---|---|
| `run` | apply the missing ones |
| `run_to(version, …)` | apply up to a version inclusive |
| `undo(…, version)` | revert down to a version |
| `skip` | mark as applied without running: for an existing database |
| `set_ignore_missing(true)` | records without files are not an error |
| `set_locking(false)` | no advisory lock, for example for CockroachDB |

## Gotchas

- After an error `run` does not release the advisory lock: it lives as long as the connection is open. A second `run` on the same pool may take another connection and wait forever. The right reaction to a migration error is to end the process. The experiment of the advanced part avoids this with a pool of one connection: taking the lock again in the same session succeeds.
- Git on Windows may replace line endings, and the checksum will differ from the server's. Pin `*.sql text eol=lf` in `.gitattributes`.
- Two branches with the same migration number conflict. `sqlx migrate add` uses a timestamp by default.
- PgBouncer in transaction mode is incompatible with session advisory locks: migrations are run around it.
- A long data move inside a migration holds locks and delays the service start.
- `query!` checks need the developer's database to have the same schema: migrations first, then the build.

## Interview questions

<details>
<summary>How does sqlx know that a migration is applied?</summary>


By the version in the `_sqlx_migrations` table.


</details>

<details>
<summary>What is the checksum for?</summary>


To detect a change of an already applied file.


</details>

<details>
<summary>What happens on an error in the middle of a file?</summary>


In PostgreSQL the whole file is rolled back.


</details>

<details>
<summary>When does `migrate!()` read the files?</summary>


At compile time.


</details>

<details>
<summary>How to add an index without stopping writes?</summary>


`CREATE INDEX CONCURRENTLY` in a migration without a transaction.


</details>

<details>
<summary>Why is `ALTER TABLE` dangerous during a long report?</summary>


It waits for the report, and new queries wait for it.


</details>

<details>
<summary>How to rename a column without downtime?</summary>


Add a new one, write to both, move the data, drop the old one.


</details>

<details>
<summary>What if the service starts in three instances?</summary>


The advisory lock lets the migrations through one at a time.


</details>

<details>
<summary>Why is reverting not a cure-all?</summary>


It does not bring back deleted data.


</details>

<details>
<summary>Where is it better to apply migrations in a big system?</summary>


In a separate delivery step with separate rights.


</details>

## Code review checklist

- A new file is added, old ones are unchanged.
- The schema is compatible with the code still running.
- No long locks on big tables; `lock_timeout` is set.
- Data moves are taken out and go in batches.
- `CONCURRENTLY` stands alone in a file without a transaction.

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [Compile-time checked queries](../02-checked-queries/overview.en.md)

## Sources

- [Migrator](https://docs.rs/sqlx/0.9/sqlx/migrate/struct.Migrator.html)
- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [CREATE INDEX CONCURRENTLY](https://www.postgresql.org/docs/17/sql-createindex.html#SQL-CREATEINDEX-CONCURRENTLY)
