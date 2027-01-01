---
title: "10 · Redis and caching: basics"
lang: en
track: rust-databases
kind: module
doc: basics
slug: 10-redis-and-caching
part: 3
tags: [rust, redis, caching, cache-invalidation, distributed-lock]
versions: "Rust 1.101, redis 1.8, SQLx 0.9"
status: draft
updated: 2026-12-31
---

# 10 · Redis and caching: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 09](../09-performance/basics.en.md), [Redis basics](../../../redis/modules/01-redis-basics/basics.en.md) · **Time:** ~1 h

## What this module is about

The main page of the "Tea Stall" is opened a thousand times a minute, while the catalogue changes twice a day. The database assembles the same answer again and again. By the end of the module the reader can:

- work with Redis from Rust;
- keep a copy of data next to the database;
- choose a lifetime and throw the copy away in time.

## Model: a note on the counter

A salesperson is often asked the price of oolong. They went to the big price list once and wrote the answer on a note by the till. The next customers are answered from the note. When the price changes, the note is thrown away. In case that is forgotten, it says "valid until evening".

```mermaid
flowchart LR
  R[request] --> C{key in Redis?}
  C -->|hit| A[answer]
  C -->|miss| D[(PostgreSQL)]
  D --> S[SET with a lifetime]
  S --> A
```

- A **hit** and a **miss**: a copy was found or not.
- **Time to live** (TTL): after how many seconds Redis deletes the entry by itself.
- **Invalidation**: deleting the copy when the data changes.

## Setup

```bash
docker run -d --name learn-redis -p 6379:6379 redis:8
cargo add redis --features tokio-comp,connection-manager
```

> The examples of the module ran on `miniredis`, a compatible in-memory server: it understands the same commands.

## Commands from Rust

```rust
use redis::AsyncCommands;

#[tokio::main]
async fn main() -> redis::RedisResult<()> {
    let client = redis::Client::open("redis://127.0.0.1:6379")?;
    let mut redis = client.get_connection_manager().await?; // cheap to clone, reconnects by itself

    let _: () = redis.set_ex("tea:1:price", 450, 60).await?;
    let price: Option<u32> = redis.get("tea:1:price").await?;
    let missing: Option<u32> = redis.get("tea:2:price").await?;
    let seconds: i64 = redis.ttl("tea:1:price").await?;
    println!("{price:?} {missing:?}, lives {seconds} s more");

    let visits: u32 = redis.incr("visits", 1).await?;
    println!("visit {visits}");
    let removed: u32 = redis.del(&["tea:1:price", "visits"]).await?;
    println!("removed {removed}");
    Ok(())
}
```

```text
Some(450) None, lives 60 s more
visit 1
removed 2
```

Walkthrough:

- `ConnectionManager` keeps one connection for all tasks and restores it after a break. It is copied into every handler; a pool is usually not needed.
- `AsyncCommands` gives methods named after the commands. The caller sets the result type: `Option<u32>` means "may be absent".
- `set_ex` writes together with a lifetime. A key without one stays forever.

## A cache next to the database

```rust
use redis::{AsyncCommands, aio::ConnectionManager};
use serde::{Deserialize, Serialize};
use sqlx::PgPool;

#[derive(Debug, Serialize, Deserialize, sqlx::FromRow)]
struct Product {
    id: i64,
    name: String,
    stock: i32,
}

struct Catalog {
    db: PgPool,
    redis: ConnectionManager,
}

impl Catalog {
    async fn product(&self, id: i64) -> anyhow::Result<Option<Product>> {
        let key = format!("product:v1:{id}");
        let mut redis = self.redis.clone();
        if let Some(text) = redis.get::<_, Option<String>>(&key).await? {
            println!("from Redis");
            return Ok(Some(serde_json::from_str(&text)?));
        }
        println!("from PostgreSQL");
        let product: Option<Product> = sqlx::query_as("SELECT id, name, stock FROM products WHERE id = $1")
            .bind(id)
            .fetch_optional(&self.db)
            .await?;
        if let Some(product) = &product {
            let _: () = redis.set_ex(&key, serde_json::to_string(product)?, 300).await?;
        }
        Ok(product)
    }

    async fn rename(&self, id: i64, name: &str) -> anyhow::Result<()> {
        sqlx::query("UPDATE products SET name = $2 WHERE id = $1").bind(id).bind(name).execute(&self.db).await?;
        let _: () = self.redis.clone().del(format!("product:v1:{id}")).await?; // after the commit
        Ok(())
    }
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let db = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS order_items, orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL, stock int NOT NULL);
         INSERT INTO products (name, stock) VALUES ('Sencha', 5);",
    )
    .execute(&db)
    .await?;
    let redis = redis::Client::open("redis://127.0.0.1:6379")?.get_connection_manager().await?;
    let catalog = Catalog { db, redis };

    for _ in 0..2 {
        println!("{:?}", catalog.product(1).await?);
    }
    catalog.rename(1, "Sencha Premium").await?;
    println!("{:?}", catalog.product(1).await?.map(|product| product.name));
    catalog.redis.clone().del::<_, ()>("product:v1:1").await?;
    Ok(())
}
```

```text
from PostgreSQL
Some(Product { id: 1, name: "Sencha", stock: 5 })
from Redis
Some(Product { id: 1, name: "Sencha", stock: 5 })
from PostgreSQL
Some("Sencha Premium")
```

Walkthrough:

- The first request is a miss: the data from PostgreSQL and a copy in Redis. The second is a hit.
- `rename` first changes the database, then deletes the key. The next reader gets the new name.
- Why delete and not write the new value? Two simultaneous changes could write their copies in another order, and the stale one would stay until its lifetime ends.
- The key name contains the version `v1`. When the struct gets a new field, the version is raised, and nobody reads the old copies.

This scheme is called **cache-aside**.

## When to use

| Criterion | Redis | In-memory cache (`moka`) | No cache |
|---|---|---|---|
| read speed | fractions of a millisecond | nanoseconds | a database query |
| shared by instances | yes | no | — |
| survives a restart | yes | no | — |
| a new system to operate | yes | no | no |

A cache is not needed if the query takes a millisecond anyway. More about strategies: [caching in Redis](../../../redis/modules/05-caching/overview.en.md) and [system design](../../../system-design/modules/03-caching/overview.en.md).

## Try it yourself

<details>
<summary>Remove `del` from `rename`. What does the third call see?</summary>


The old name, until five minutes pass.


</details>

<details>
<summary>Change the row in the database through `psql`. Does the cache learn of it?</summary>


No: only the code invalidates. The lifetime limits the damage.


</details>

## Beginner mistakes

- ❌ An entry without a lifetime → ✅ `set_ex`.
- ❌ Invalidation before the commit in the database → ✅ after.
- ❌ A cache instead of an index → ✅ the query plan first.

## Summary

- A cache is a copy at risk of becoming stale.
- A lifetime is mandatory, invalidation follows a change.
- For decisions about money and stock the database is asked.

**Next:** what to do when the database itself does not answer: [module 11](../11-reliability/overview.en.md).

## Related materials

- [Performance](../09-performance/overview.en.md)
- [Caching (Redis)](../../../redis/modules/05-caching/overview.en.md)
- [Caching (system design)](../../../system-design/modules/03-caching/overview.en.md)
- [Designing asynchronous programs](../../../rust-async/modules/12-design-patterns/overview.en.md)

## Sources

- [redis-rs](https://docs.rs/redis/1.8.6/redis/)
- [ConnectionManager](https://docs.rs/redis/1.8.6/redis/aio/struct.ConnectionManager.html)
