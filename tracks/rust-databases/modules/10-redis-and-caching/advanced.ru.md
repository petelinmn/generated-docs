---
title: "10 · Redis и кэш: продвинутая теория"
lang: ru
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

# 10 · Redis и кэш: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Несколько команд за раз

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

Разбор:

- `pipe()` отправляет команды одной пачкой: одно ожидание вместо трёх. `ignore()` убирает ненужный ответ. Между командами могут вклиниться чужие; `pipe().atomic()` оборачивает пачку в `MULTI`/`EXEC`.
- Сценарий Lua выполняется целиком: никто не изменит остаток между чтением и записью. `Script` отправляет хеш текста, а сам текст — только если сервер его не знает.

## Лавина

Популярный ключ истёк, и тысяча запросов одновременно идёт в базу: **лавина** (cache stampede). Защита:

| Приём | Как |
|---|---|
| объединить запросы в одном процессе | [`OnceCell`](../../../rust-async/modules/12-design-patterns/advanced.ru.md) или `moka` с `try_get_with` |
| разнести сроки | TTL = 300 + случайные 0–60 секунд |
| обновлять заранее | фоновая задача до истечения срока |
| отдавать старое | хранить дольше, но помечать время |

## Пустой ответ тоже кэшируют

Запросы несуществующих номеров всегда проходят мимо кэша. Записывают отметку «нет такого» с коротким сроком, например 30 секунд.

## Отказ Redis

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

Кэш — ускорение, а не источник истины: при ошибке идут в базу. Предел времени здесь короче обычного запроса к базе, иначе «ускорение» замедлит страницу. Но проверьте нагрузкой, что база выдержит весь поток без кэша, или [отклоняйте лишнее](../../../rust-web/modules/10-reliability/basics.ru.md).

## Связанные материалы

- [Производительность](../09-performance/overview.ru.md)
- [Кэширование (Redis)](../../../redis/modules/05-caching/overview.ru.md)
- [Кэширование (проектирование систем)](../../../system-design/modules/03-caching/overview.ru.md)
- [Проектирование асинхронных программ](../../../rust-async/modules/12-design-patterns/overview.ru.md)

## Источники

- [redis::Script](https://docs.rs/redis/1.8.6/redis/struct.Script.html)
- [redis::Pipeline](https://docs.rs/redis/1.8.6/redis/struct.Pipeline.html)
- [moka: try_get_with](https://docs.rs/moka/latest/moka/future/struct.Cache.html#method.try_get_with)
