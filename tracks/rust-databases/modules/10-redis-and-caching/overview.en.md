---
title: "10 · Redis and caching"
lang: en
track: rust-databases
kind: module
doc: overview
slug: 10-redis-and-caching
part: 3
levels: [1, 2, 3, 4]
tags: [rust, redis, caching, cache-invalidation, distributed-lock]
versions: "Rust 1.101, redis 1.8, SQLx 0.9"
status: draft
updated: 2026-12-31
---

# 10 · Redis and caching

🌐 [Русский](overview.ru.md) · **English**

> A cache keeps a ready answer close to the program so as not to ask the database again. The price is a copy that may become stale and the decision when to throw it away.

## In short

The module shows the `redis` crate, a cache next to the database, lifetimes, invalidation on a change, a pipeline and the behaviour on a Redis failure.

## Key ideas

- One reads from the cache, on a miss from the database, and puts a copy.
- Every entry has a lifetime.
- On a change the key is deleted after the commit in the database.
- A cache failure must not break the page.
- First an index and a good query, then a cache.

## Minimal example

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

## When to use it and when not

| Situation | Choice |
|---|---|
| read often, changed rarely | a cache in Redis |
| one instance, small data | an in-memory cache, `moka` |
| the stock at a purchase | the database |
| a slow query without an index | an index |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the `redis` crate, a cache next to the database, lifetime and invalidation |
| [2. Advanced](advanced.en.md) | a pipeline, atomic scripts, a stampede, counters |
| [3. Expert](expert.en.md) | consistency, a Redis failure, locks, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-databases 10-redis-and-caching level 5` |
| 6. Tests | not created yet — `/learn rust-databases 10-redis-and-caching level 6` |

## Related materials

- [Performance](../09-performance/overview.en.md)
- [Caching (Redis)](../../../redis/modules/05-caching/overview.en.md)
- [Caching (system design)](../../../system-design/modules/03-caching/overview.en.md)
- [Designing asynchronous programs](../../../rust-async/modules/12-design-patterns/overview.en.md)
- [11 · Redis and caching (Go databases)](../../../go-databases/modules/11-redis-and-caching/overview.en.md)
