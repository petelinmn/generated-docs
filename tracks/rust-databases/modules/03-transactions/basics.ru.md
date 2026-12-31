---
title: "03 · Транзакции: базовая теория"
lang: ru
track: rust-databases
kind: module
doc: basics
slug: 03-transactions
part: 1
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 03 · Транзакции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-sqlx-basics/basics.ru.md), [транзакции в SQL](../../../sql/modules/12-transactions-and-isolation/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Заказ в «Лавке чая» — это две записи: строка заказа и списание со склада. Если между ними программа упадёт или чая не хватит, останется заказ без товара. К концу модуля читатель умеет:

- объединять запросы в транзакцию;
- полагаться на откат при ошибке;
- отличать запрос внутри транзакции от запроса рядом с ней.

## Модель: черновик, который подписывают

**Транзакция** (transaction) — группа запросов, которая применяется целиком или не применяется вовсе. Пока черновик не подписан (`commit`), другие его не видят; порванный черновик следов не оставляет.

```mermaid
flowchart LR
  B[begin] --> I[insert order] --> U[update stock]
  U -->|enough| C[commit]
  U -->|not enough| D[tx dropped: rollback]
```

## Подготовка

Сервер PostgreSQL и проект — из [модуля 01](../01-sqlx-basics/basics.ru.md).

## Заказ целиком

```rust
use sqlx::PgPool;
use sqlx::postgres::PgPoolOptions;

#[derive(Debug)]
enum OrderError {
    NotEnough,
    Db(sqlx::Error),
}

impl From<sqlx::Error> for OrderError {
    fn from(error: sqlx::Error) -> Self {
        OrderError::Db(error)
    }
}

async fn place_order(pool: &PgPool, product: i64, quantity: i32) -> Result<i64, OrderError> {
    let mut tx = pool.begin().await?;

    let order: i64 =
        sqlx::query_scalar("INSERT INTO orders (product_id, quantity) VALUES ($1, $2) RETURNING id")
            .bind(product)
            .bind(quantity)
            .fetch_one(&mut *tx)
            .await?;

    let taken = sqlx::query("UPDATE products SET stock = stock - $2 WHERE id = $1 AND stock >= $2")
        .bind(product)
        .bind(quantity)
        .execute(&mut *tx)
        .await?;
    if taken.rows_affected() == 0 {
        return Err(OrderError::NotEnough); // tx is dropped here: rollback
    }

    tx.commit().await?;
    Ok(order)
}

#[tokio::main]
async fn main() -> Result<(), OrderError> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;
    sqlx::raw_sql(
        "DROP TABLE IF EXISTS orders, products CASCADE;
         CREATE TABLE products (id bigserial PRIMARY KEY, name text NOT NULL, stock int NOT NULL);
         CREATE TABLE orders (id bigserial PRIMARY KEY,
                              product_id bigint NOT NULL REFERENCES products, quantity int NOT NULL);
         INSERT INTO products (name, stock) VALUES ('Sencha', 5);",
    )
    .execute(&pool)
    .await?;

    println!("{:?}", place_order(&pool, 1, 3).await);
    println!("{:?}", place_order(&pool, 1, 4).await);

    let stock: i32 = sqlx::query_scalar("SELECT stock FROM products").fetch_one(&pool).await?;
    let orders: i64 = sqlx::query_scalar("SELECT count(*) FROM orders").fetch_one(&pool).await?;
    println!("stock {stock}, orders {orders}");
    Ok(())
}
```

```text
Ok(1)
Err(NotEnough)
stock 2, orders 1
```

Разбор:

- Первый заказ прошёл: остаток 5 − 3 = 2.
- Во втором заказе строка в `orders` уже вставлена, но `UPDATE` не нашёл достаточного остатка. Функция вышла с ошибкой, `tx` уничтожен, и вставка отменена: заказ остался один.
- `&mut *tx` даёт запросу соединение, закреплённое за транзакцией.
- Условие `stock >= $2` проверяет и списывает одним запросом, поэтому остаток не станет отрицательным.

Откат при уничтожении связан с правилом Rust: у значения, вышедшего из области видимости, вызывается [`Drop`](../../../rust/modules/11-smart-pointers/basics.ru.md). Забыть откат при `?` нельзя. Забыть `commit` можно: тогда изменения пропадут без ошибки.

## Внутри и снаружи

```rust
use sqlx::postgres::PgPoolOptions;

const COUNT: &str = "SELECT count(*) FROM products WHERE name = 'Assam'";

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(5).connect(url).await?;

    let mut tx = pool.begin().await?;
    sqlx::query("INSERT INTO products (name, stock) VALUES ('Assam', 2)").execute(&mut *tx).await?;

    let inside: i64 = sqlx::query_scalar(COUNT).fetch_one(&mut *tx).await?;
    let outside: i64 = sqlx::query_scalar(COUNT).fetch_one(&pool).await?;
    println!("inside {inside}, outside {outside}");

    tx.rollback().await?;
    let after: i64 = sqlx::query_scalar(COUNT).fetch_one(&pool).await?;
    println!("after rollback {after}");
    Ok(())
}
```

```text
inside 1, outside 0
after rollback 0
```

Транзакция видит свою вставку, а запрос через `&pool` идёт по другому соединению и не видит её. Отсюда частая ошибка: один из запросов функции случайно выполнен через пул, и на него не действуют ни откат, ни видимость.

## Когда использовать

| Критерий | Транзакция | Один запрос с условием |
|---|---|---|
| изменений | несколько | одно |
| занятое соединение | до конца транзакции | на время запроса |
| риск забыть `commit` | есть | нет |

Транзакция держит соединение и блокировки. Письма и вызовы других сервисов выносят за её пределы: откатить их она не может. То же в Go: [транзакции с pgx](../../../go-databases/modules/04-transactions/overview.ru.md).

## Попробуйте сами

<details>
<summary>Уберите `tx.commit()` из `place_order`. Что напечатает программа?</summary>


Первый заказ вернёт `Ok(1)`, но остаток будет 5, а заказов 0: транзакция откатилась при уничтожении.


</details>

<details>
<summary>Выполните `INSERT` через `pool` вместо `&mut *tx`. Сколько заказов останется?</summary>


Два: вставка второго заказа зафиксирована отдельно, и откат её не касается.


</details>

## Ошибки новичка

- ❌ `execute(pool)` внутри транзакции → ✅ `execute(&mut *tx)`.
- ❌ Забытый `commit` → ✅ последняя операция функции.
- ❌ HTTP-запрос между `begin` и `commit` → ✅ до или после.

## Итоги

- Транзакция — значение, привязанное к соединению.
- Без `commit` изменений не будет.
- Ошибка через `?` откатывает всё.
- Проверку и изменение лучше совмещать в одном запросе.

**Дальше:** как менять саму схему базы вместе с кодом: [модуль 04 в дорожной карте](../../overview.ru.md).

## Связанные материалы

- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [Транзакции и изоляция (SQL)](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [Транзакции (Go)](../../../go-databases/modules/04-transactions/overview.ru.md)

## Источники

- [Transaction](https://docs.rs/sqlx/0.9/sqlx/struct.Transaction.html)
- [PostgreSQL: transactions](https://www.postgresql.org/docs/17/tutorial-transactions.html)
