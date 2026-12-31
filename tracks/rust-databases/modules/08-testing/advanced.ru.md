---
title: "08 · Тестирование кода с базой: продвинутая теория"
lang: ru
track: rust-databases
kind: module
doc: advanced
slug: 08-testing
part: 2
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Тестирование кода с базой: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Откат вместо новой базы

Если тестов тысячи, создание баз становится заметным. Функции, принимающие [`&mut PgConnection`](../07-repositories/basics.ru.md), проверяют внутри транзакции, которую не фиксируют:

```rust
use sqlx::{Connection, PgConnection};

pub async fn rename(db: &mut PgConnection, id: i64, name: &str) -> sqlx::Result<u64> {
    let query = sqlx::query("UPDATE items SET name = $2 WHERE id = $1").bind(id).bind(name);
    Ok(query.execute(db).await?.rows_affected())
}

#[cfg(test)]
mod tests {
    use super::*;

    async fn connect() -> PgConnection {
        let url = std::env::var("DATABASE_URL").expect("DATABASE_URL");
        PgConnection::connect(&url).await.unwrap()
    }

    #[tokio::test]
    async fn renames_one_item() {
        let mut db = connect().await;
        let mut tx = db.begin().await.unwrap();
        // DDL is transactional in PostgreSQL: the table disappears with the rollback
        sqlx::raw_sql("CREATE TABLE items (id bigint, name text); INSERT INTO items VALUES (1, 'a'), (2, 'b')")
            .execute(&mut *tx)
            .await
            .unwrap();
        assert_eq!(rename(&mut tx, 1, "tea").await.unwrap(), 1);
        tx.rollback().await.unwrap();

        let left: bool = sqlx::query_scalar("SELECT to_regclass('items') IS NOT NULL").fetch_one(&mut db).await.unwrap();
        assert!(!left);
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.24s
```

Ограничения: код под проверкой не должен сам делать `commit` и открывать другие соединения. Последовательности откатом не возвращаются, поэтому на конкретные номера не рассчитывают.

В Diesel для этого есть `connection.begin_test_transaction()`.

## Гонка

```rust
use sqlx::PgPool;

/// Reads, thinks, writes: looks right and passes a simple test.
pub async fn take_badly(pool: &PgPool, id: i64) -> sqlx::Result<bool> {
    let stock: i32 = sqlx::query_scalar("SELECT stock FROM products WHERE id = $1").bind(id).fetch_one(pool).await?;
    if stock == 0 {
        return Ok(false);
    }
    sqlx::query("UPDATE products SET stock = $2 WHERE id = $1").bind(id).bind(stock - 1).execute(pool).await?;
    Ok(true)
}

pub async fn take_well(pool: &PgPool, id: i64) -> sqlx::Result<bool> {
    let sql = "UPDATE products SET stock = stock - 1 WHERE id = $1 AND stock >= 1";
    Ok(sqlx::query(sql).bind(id).execute(pool).await?.rows_affected() == 1)
}

#[cfg(test)]
mod tests {
    use super::*;
    use tokio::task::JoinSet;

    async fn sold<F>(take: impl Fn(PgPool) -> F, pool: &PgPool) -> usize
    where
        F: Future<Output = sqlx::Result<bool>> + Send + 'static,
    {
        let mut buyers = JoinSet::new();
        for _ in 0..20 {
            buyers.spawn(take(pool.clone()));
        }
        buyers.join_all().await.into_iter().filter(|result| *result.as_ref().unwrap()).count()
    }

    #[sqlx::test(fixtures("products"))]
    async fn never_sells_more_than_there_is(pool: PgPool) {
        assert_eq!(sold(|pool| async move { take_well(&pool, 1).await }, &pool).await, 5);
    }

    #[sqlx::test(fixtures("products"))]
    async fn the_naive_version_oversells(pool: PgPool) {
        assert!(sold(|pool| async move { take_badly(&pool, 1).await }, &pool).await > 5);
    }
}
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 1.02s
```

Разбор:

- Обе функции проходят обычный тест. Двадцать одновременных покупателей показывают разницу: «прочитал, подумал, записал» продаёт больше, чем есть.
- Проверка гонки вероятностная: ошибка видна почти всегда, но не гарантированно. Её дополняет правило в базе: `CHECK (stock >= 0)`.
- Общий пул нужен обязательно, поэтому способ с откатом здесь не годится.

## Построители данных

Фикстура хороша для справочников. Для остального удобнее функция с разумными значениями:

```rust
struct NewProduct {
    name: String,
    stock: i32,
}

impl Default for NewProduct {
    fn default() -> Self {
        static NUMBER: AtomicU32 = AtomicU32::new(0);
        let number = NUMBER.fetch_add(1, Ordering::Relaxed);
        Self { name: format!("tea-{number}"), stock: 10 } // unique by default
    }
}

// the test names only what matters to it
let empty = insert(&pool, NewProduct { stock: 0, ..Default::default() }).await;
```

Тест читается сам: важен нулевой остаток, а имя любое. С общей фикстурой читателю пришлось бы искать, чем товар 2 отличается от товара 1.

## Связанные материалы

- [Репозитории и слои](../07-repositories/overview.ru.md)
- [Миграции](../04-migrations/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)
- [Тестирование сервиса](../../../rust-web/modules/09-testing/overview.ru.md)

## Источники

- [sqlx::test: fixtures](https://docs.rs/sqlx/0.9.1/sqlx/attr.test.html#automatic-fixture-application)
- [Diesel: begin_test_transaction](https://docs.rs/diesel/2/diesel/connection/trait.Connection.html#method.begin_test_transaction)
