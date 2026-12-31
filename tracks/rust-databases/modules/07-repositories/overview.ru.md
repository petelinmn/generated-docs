---
title: "07 · Репозитории и слои"
lang: ru
track: rust-databases
kind: module
doc: overview
slug: 07-repositories
part: 2
levels: [1, 2, 3, 4]
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Репозитории и слои

🌐 **Русский** · [English](overview.en.md)

> Репозиторий собирает запросы к базе в одном месте, а сценарий решает, что считать одной транзакцией. В Rust для этого хватает функций, принимающих соединение.

## Коротко

Модуль показывает деление на запросы и сценарии, передачу транзакции, трейты с подделкой для тестов и перевод ошибок базы.

## Ключевые идеи

- Запросы лежат отдельно от правил.
- Функция запроса принимает `&mut PgConnection` и не знает о транзакции.
- Границу транзакции задаёт сценарий.
- Трейт нужен, когда реализаций действительно две.
- Подделка обязана вести себя как настоящая база.

## Минимальный пример

```rust
use sqlx::postgres::PgPoolOptions;
use sqlx::{PgConnection, PgPool};

/// Queries about products. No rules, only SQL.
mod products {
    use super::PgConnection;

    pub async fn take(db: &mut PgConnection, id: i64, quantity: i32) -> sqlx::Result<bool> {
        let sql = "UPDATE products SET stock = stock - $2 WHERE id = $1 AND stock >= $2";
        Ok(sqlx::query(sql).bind(id).bind(quantity).execute(db).await?.rows_affected() == 1)
    }

    pub async fn stock(db: &mut PgConnection, id: i64) -> sqlx::Result<Option<i32>> {
        sqlx::query_scalar("SELECT stock FROM products WHERE id = $1").bind(id).fetch_optional(db).await
    }
}

mod orders {
    use super::PgConnection;

    pub async fn insert(db: &mut PgConnection, product: i64, quantity: i32) -> sqlx::Result<i64> {
        let sql = "INSERT INTO orders (product_id, quantity) VALUES ($1, $2) RETURNING id";
        sqlx::query_scalar(sql).bind(product).bind(quantity).fetch_one(db).await
    }
}

/// The scenario owns the transaction and the rules.
async fn place_order(pool: &PgPool, product: i64, quantity: i32) -> sqlx::Result<Option<i64>> {
    let mut tx = pool.begin().await?;
    if !products::take(&mut tx, product, quantity).await? {
        return Ok(None); // nothing is saved
    }
    let order = orders::insert(&mut tx, product, quantity).await?;
    tx.commit().await?;
    Ok(Some(order))
}

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL UNIQUE, stock int NOT NULL);
         CREATE TABLE orders (id bigserial PRIMARY KEY,
                              product_id bigint NOT NULL REFERENCES products, quantity int NOT NULL);
         INSERT INTO products (name, stock) VALUES ('Sencha', 5);",
    )
    .execute(&pool)
    .await?;

    println!("{:?}", place_order(&pool, 1, 3).await?);
    println!("{:?}", place_order(&pool, 1, 3).await?);
    let mut db = pool.acquire().await?; // the same function outside a transaction
    println!("stock {:?}", products::stock(&mut db, 1).await?);
    Ok(())
}
```

```text
Some(1)
None
stock Some(2)
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| маленький сервис | модули с функциями |
| правила проверяют без базы | трейт и подделка |
| один запрос на обработчик | запрос прямо в обработчике |
| смена базы «когда-нибудь» | не повод для трейта |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | SQL в одном месте, функции с исполнителем, граница транзакции |
| [2. Продвинутая теория](advanced.ru.md) | трейт репозитория, подделка в тестах, перевод ошибок |
| [3. Экспертная теория](expert.ru.md) | единица работы, цена абстракции, code review, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 07-repositories level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 07-repositories level 6` |

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Состояние и настройки (axum)](../../../rust-web/modules/04-state-and-configuration/overview.ru.md)
- [Сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/overview.ru.md)
- [Транзакции в Go](../../../go-databases/modules/04-transactions/overview.ru.md)
- [10 · Слой доступа к данным (Go databases)](../../../go-databases/modules/10-design/overview.ru.md)
