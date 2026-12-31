---
title: "10 · Redis и кэш"
lang: ru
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

# 10 · Redis и кэш

🌐 **Русский** · [English](overview.en.md)

> Кэш хранит готовый ответ рядом с программой, чтобы не спрашивать базу снова. Цена — копия, которая может устареть, и решение, когда её выбрасывать.

## Коротко

Модуль показывает крейт `redis`, кэш рядом с базой, срок жизни, сброс при изменении, конвейер и поведение при отказе Redis.

## Ключевые идеи

- Читают из кэша, при промахе — из базы, и кладут копию.
- У каждой записи есть срок жизни.
- При изменении ключ удаляют после фиксации в базе.
- Отказ кэша не должен ломать страницу.
- Сначала индекс и хороший запрос, потом кэш.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| читают часто, меняют редко | кэш в Redis |
| один экземпляр, небольшие данные | кэш в памяти, `moka` |
| остаток на складе при покупке | база |
| медленный запрос без индекса | индекс |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | крейт `redis`, кэш рядом с базой, срок жизни и сброс |
| [2. Продвинутая теория](advanced.ru.md) | конвейер, атомарные сценарии, лавина запросов, счётчики |
| [3. Экспертная теория](expert.ru.md) | согласованность, отказ Redis, блокировки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 10-redis-and-caching level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 10-redis-and-caching level 6` |

## Связанные материалы

- [Производительность](../09-performance/overview.ru.md)
- [Кэширование (Redis)](../../../redis/modules/05-caching/overview.ru.md)
- [Кэширование (проектирование систем)](../../../system-design/modules/03-caching/overview.ru.md)
- [Проектирование асинхронных программ](../../../rust-async/modules/12-design-patterns/overview.ru.md)
- [11 · Redis и кэширование (Go databases)](../../../go-databases/modules/11-redis-and-caching/overview.ru.md)
