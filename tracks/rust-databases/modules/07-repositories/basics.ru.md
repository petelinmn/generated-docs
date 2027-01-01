---
title: "07 · Репозитории и слои: базовая теория"
lang: ru
track: rust-databases
kind: module
doc: basics
slug: 07-repositories
part: 2
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Репозитории и слои: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-sqlx-basics/basics.ru.md), [модуль 03](../03-transactions/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В «Лавке чая» текст `UPDATE products …` нашёлся в пяти обработчиках, и в одном из них забыли проверить остаток. К концу модуля читатель умеет:

- держать каждый запрос в одном месте;
- использовать одну функцию и внутри транзакции, и без неё;
- решать, где начинается и кончается транзакция.

## Модель: кладовщик и старший продавец

Кладовщик умеет простое: снять с полки три пачки, записать заказ в журнал. Он не знает, зачем. Старший продавец ведёт всю продажу и решает, когда она состоялась. Если кладовщик сам будет «закрывать продажу» после каждого движения, отменить её целиком уже не получится.

```mermaid
flowchart TD
  H[handler: HTTP] --> S["scenario: place_order<br/>rules + transaction"]
  S --> P["products::take"]
  S --> O["orders::insert"]
  P --> D[(PostgreSQL)]
  O --> D
```

- **Репозиторий** (repository) — набор функций или тип, где собраны запросы об одной сущности.
- **Сценарий** (use case, service) — действие предметной области: оформить заказ, вернуть товар.

## Подготовка

Проект и база из [модуля 01](../01-sqlx-basics/basics.ru.md).

## Запросы и сценарий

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

Разбор:

- Функции `products` и `orders` принимают `&mut PgConnection` — одно соединение. `&mut tx` превращается в него сам: транзакция внутри содержит соединение.
- Вне транзакции то же соединение берут из пула через `acquire`.
- `place_order` открывает транзакцию, вызывает запросы и фиксирует. При `return Ok(None)` значение `tx` уничтожается, и всё откатывается.
- Запросы сообщают факты («забрал» или «нет»), а что это значит, решает сценарий.

## Чего не делать: пул внутри запроса

Если функция принимает `&PgPool`, она возьмёт **другое** соединение и окажется вне транзакции:

```rust
use sqlx::PgPool;

async fn rename(pool: &PgPool) -> sqlx::Result<()> {
    let mut tx = pool.begin().await?;
    sqlx::query("UPDATE products SET name = 'Matcha' WHERE id = 1").execute(&mut *tx).await?;
    // takes ANOTHER connection: it is not a part of the transaction
    sqlx::query("UPDATE products SET stock = 100 WHERE id = 2").execute(pool).await?;
    tx.rollback().await
}

#[tokio::main]
async fn main() -> sqlx::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    rename(&pool).await?;
    let rows: Vec<(String, i32)> =
        sqlx::query_as("SELECT name, stock FROM products ORDER BY id").fetch_all(&pool).await?;
    println!("{rows:?}");
    Ok(())
}
```

```text
[("Sencha", 2), ("Puer", 100)]
```

Имя вернулось к прежнему, а остаток у второго товара остался 100: откат его не коснулся. Компилятор здесь не поможет, поэтому правило простое: функции запросов не принимают пул.

## Когда использовать

| Критерий | SQL в обработчике | Функции-запросы | Трейт |
|---|---|---|---|
| объём кода | наименьший | небольшой | больше |
| повторное использование | нет | да | да |
| проверка правил без базы | нет | нет | да |
| одна транзакция на несколько запросов | да | да | сложнее |

Для большинства сервисов достаточно второго столбца. Аналоги: [сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/overview.ru.md) и `DbContext` в [EF Core](../../../entity-framework-core/overview.ru.md) объединяют изменения сами.

## Попробуйте сами

<details>
<summary>Поменяйте местами `take` и `insert`. Изменится ли результат?</summary>


Нет: при нехватке товара откатится и заказ. Но номер из последовательности будет потрачен.


</details>

<details>
<summary>Удалите `tx.commit()`. Что увидит `stock`?</summary>


Прежние 5: без фиксации всё отменяется.


</details>

## Ошибки новичка

- ❌ `commit` внутри функции запроса → ✅ в сценарии.
- ❌ Правила в SQL-функциях («если VIP, то…») → ✅ в сценарии.
- ❌ Универсальный `Repository<T>` с `find_all` → ✅ функции под настоящие вопросы.

## Итоги

- Запросы собраны по сущностям.
- Соединение передаётся снаружи.
- Транзакцией владеет сценарий.

**Дальше:** как проверять всё это на настоящей базе — [модуль 08](../08-testing/overview.ru.md).

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Состояние и настройки (axum)](../../../rust-web/modules/04-state-and-configuration/overview.ru.md)
- [Сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/overview.ru.md)
- [Транзакции в Go](../../../go-databases/modules/04-transactions/overview.ru.md)

## Источники

- [sqlx::Transaction](https://docs.rs/sqlx/0.9.1/sqlx/struct.Transaction.html)
- [sqlx::Executor](https://docs.rs/sqlx/0.9.1/sqlx/trait.Executor.html)
