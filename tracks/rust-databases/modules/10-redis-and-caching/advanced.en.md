---
title: "10 · Redis and caching: advanced"
lang: en
track: rust-databases
kind: module
doc: advanced
slug: 10-redis-and-caching
part: 3
tags: [rust, redis, caching, cache-invalidation, distributed-lock]
versions: "Rust 1.101, redis 1.8, SQLx 0.9"
status: draft
updated: 2026-12-31
---

# 10 · Redis and caching: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Several commands at once

```rust
use redis::AsyncCommands;

#[tokio::main]
async fn main() -> redis::RedisResult<()> {
    let client = redis::Client::open("redis://127.0.0.1:6379")?;
    let mut redis = client.get_multiplexed_async_connection().await?;

    // one trip, several commands
    let (first, second): (u32, Option<String>) =
        redis::pipe().set("a", "tea").ignore().incr("n", 5).get("a").query_async(&mut redis).await?;
    println!("{first} {second:?}");

    // take from the stock only if there is enough: read and write as one step
    let take = redis::Script::new(
        "local left = tonumber(redis.call('GET', KEYS[1]) or '0')
         if left < tonumber(ARGV[1]) then return -1 end
         return redis.call('DECRBY', KEYS[1], ARGV[1])",
    );
    let _: () = redis.set("stock:1", 5).await?;
    for quantity in [3, 3] {
        let left: i64 = take.key("stock:1").arg(quantity).invoke_async(&mut redis).await?;
        println!("take {quantity}: {left}");
    }
    let _: () = redis.del(&["a", "n", "stock:1"]).await?;
    Ok(())
}
```

```text
5 Some("tea")
take 3: 2
take 3: -1
```

Walkthrough:

- `pipe()` sends the commands in one batch: one wait instead of three. `ignore()` removes an unneeded answer. Foreign commands may get in between; `pipe().atomic()` wraps the batch in `MULTI`/`EXEC`.
- A Lua script runs as a whole: nobody changes the stock between the read and the write. `Script` sends the hash of the text, and the text itself only if the server does not know it.

## A stampede

A popular key expired, and a thousand requests go to the database at once: a **cache stampede**. The protection:

| Technique | How |
|---|---|
| coalesce requests within a process | [`OnceCell`](../../../rust-async/modules/12-design-patterns/advanced.en.md) or `moka` with `try_get_with` |
| spread the lifetimes | TTL = 300 + a random 0–60 seconds |
| refresh in advance | a background task before the lifetime ends |
| give the old value | store longer but mark the time |

## An empty answer is cached too

Requests for missing numbers always go past the cache. A mark "no such thing" is written with a short lifetime, for example 30 seconds.

## A Redis failure

```rust
use redis::AsyncCommands;
use std::time::Duration;

/// The cache must not break the page: any trouble means "not found".
async fn cached(client: &redis::Client, key: &str) -> Option<String> {
    let read = async {
        let mut redis = client.get_multiplexed_async_connection().await?;
        redis.get::<_, Option<String>>(key).await
    };
    match tokio::time::timeout(Duration::from_millis(300), read).await {
        Ok(Ok(value)) => value,
        Ok(Err(error)) => {
            println!("cache error: {:?}", error.kind());
            None
        }
        Err(_) => {
            println!("cache timeout");
            None
        }
    }
}

#[tokio::main]
async fn main() -> redis::RedisResult<()> {
    let nobody_listens = redis::Client::open("redis://127.0.0.1:1")?;
    let value = cached(&nobody_listens, "tea").await.unwrap_or_else(|| "from PostgreSQL".into());
    println!("{value}");
    Ok(())
}
```

```text
cache timeout
from PostgreSQL
```

A cache is an acceleration and not a source of truth: on an error one goes to the database. The time limit here is shorter than an ordinary database query, otherwise the "acceleration" slows the page down. But check under load that the database withstands the whole flow without the cache, or [refuse the excess](../../../rust-web/modules/10-reliability/basics.en.md).

## Related materials

- [Performance](../09-performance/overview.en.md)
- [Caching (Redis)](../../../redis/modules/05-caching/overview.en.md)
- [Caching (system design)](../../../system-design/modules/03-caching/overview.en.md)
- [Designing asynchronous programs](../../../rust-async/modules/12-design-patterns/overview.en.md)

## Sources

- [redis::Script](https://docs.rs/redis/1.8.6/redis/struct.Script.html)
- [redis::Pipeline](https://docs.rs/redis/1.8.6/redis/struct.Pipeline.html)
- [moka: try_get_with](https://docs.rs/moka/latest/moka/future/struct.Cache.html#method.try_get_with)
