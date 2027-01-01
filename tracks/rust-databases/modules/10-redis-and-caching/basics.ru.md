---
title: "10 · Redis и кэш: базовая теория"
lang: ru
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

# 10 · Redis и кэш: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 09](../09-performance/basics.ru.md), [основы Redis](../../../redis/modules/01-redis-basics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Главную страницу «Лавки чая» открывают тысячу раз в минуту, а каталог меняется дважды в день. База снова и снова собирает один и тот же ответ. К концу модуля читатель умеет:

- работать с Redis из Rust;
- держать копию данных рядом с базой;
- выбирать срок жизни и вовремя выбрасывать копию.

## Модель: листок на прилавке

Продавцу часто задают вопрос о цене улуна. Он один раз сходил к большому прейскуранту и записал ответ на листок у кассы. Следующим отвечает с листка. Когда цена меняется, листок выбрасывают. На случай, если забудут, на нём написано «годен до вечера».

```mermaid
flowchart LR
  R[request] --> C{key in Redis?}
  C -->|hit| A[answer]
  C -->|miss| D[(PostgreSQL)]
  D --> S[SET with a lifetime]
  S --> A
```

- **Попадание** (hit) и **промах** (miss): копия нашлась или нет.
- **Срок жизни** (time to live, TTL): через сколько секунд Redis сам удалит запись.
- **Сброс** (invalidation): удаление копии при изменении данных.

## Подготовка

```bash
docker run -d --name learn-redis -p 6379:6379 redis:8
cargo add redis --features tokio-comp,connection-manager
```

> Примеры модуля выполнены на `miniredis` — совместимом сервере в памяти: он понимает те же команды.

## Команды из Rust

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

Разбор:

- `ConnectionManager` держит одно соединение для всех задач и восстанавливает его после обрыва. Его копируют в каждый обработчик; пул обычно не нужен.
- `AsyncCommands` даёт методы с именами команд. Тип результата задаёт вызывающий: `Option<u32>` означает «может не быть».
- `set_ex` записывает вместе со сроком жизни. Ключ без срока останется навсегда.

## Кэш рядом с базой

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

Разбор:

- Первый запрос — промах: данные из PostgreSQL и копия в Redis. Второй — попадание.
- `rename` сначала меняет базу, затем удаляет ключ. Следующий читатель получит новое имя.
- Почему удалить, а не записать новое значение? Два одновременных изменения могли бы записать копии в другом порядке, и устаревшая осталась бы до конца срока.
- В имени ключа есть версия `v1`. Когда в структуре появится новое поле, версию увеличивают, и старые копии никто не прочитает.

Такая схема называется **кэш сбоку** (cache-aside).

## Когда использовать

| Критерий | Redis | Кэш в памяти (`moka`) | Без кэша |
|---|---|---|---|
| скорость чтения | доли миллисекунды | наносекунды | запрос к базе |
| общий для экземпляров | да | нет | — |
| переживает перезапуск | да | нет | — |
| новая система в эксплуатации | да | нет | нет |

Кэш не нужен, если запрос и так занимает миллисекунду. Подробнее о стратегиях — [кэширование в Redis](../../../redis/modules/05-caching/overview.ru.md) и [проектирование систем](../../../system-design/modules/03-caching/overview.ru.md).

## Попробуйте сами

<details>
<summary>Уберите `del` из `rename`. Что увидит третий вызов?</summary>


Старое имя — до истечения пяти минут.


</details>

<details>
<summary>Измените запись в базе через `psql`. Узнает ли о ней кэш?</summary>


Нет: сброс делает только код. Срок жизни ограничивает ущерб.


</details>

## Ошибки новичка

- ❌ Запись без срока → ✅ `set_ex`.
- ❌ Сброс до фиксации в базе → ✅ после.
- ❌ Кэш вместо индекса → ✅ сначала план запроса.

## Итоги

- Кэш — копия с риском устареть.
- Срок жизни обязателен, сброс — после изменения.
- Для решений о деньгах и остатках спрашивают базу.

**Дальше:** что делать, когда база сама не отвечает, — [модуль 11](../11-reliability/overview.ru.md).

## Связанные материалы

- [Производительность](../09-performance/overview.ru.md)
- [Кэширование (Redis)](../../../redis/modules/05-caching/overview.ru.md)
- [Кэширование (проектирование систем)](../../../system-design/modules/03-caching/overview.ru.md)
- [Проектирование асинхронных программ](../../../rust-async/modules/12-design-patterns/overview.ru.md)

## Источники

- [redis-rs](https://docs.rs/redis/1.8.6/redis/)
- [ConnectionManager](https://docs.rs/redis/1.8.6/redis/aio/struct.ConnectionManager.html)
