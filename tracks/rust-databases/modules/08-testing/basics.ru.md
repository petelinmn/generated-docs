---
title: "08 · Тестирование кода с базой: базовая теория"
lang: ru
track: rust-databases
kind: module
doc: basics
slug: 08-testing
part: 2
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Тестирование кода с базой: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [миграции](../04-migrations/basics.ru.md), [модуль 07](../07-repositories/basics.ru.md), [тестирование в Rust](../../../rust/modules/07-testing/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Функция «забрать со склада» в «Лавке чая» прошла все тесты с подделкой, а на настоящей базе упала: в запросе была опечатка. К концу модуля читатель умеет:

- проверять запросы на PostgreSQL;
- изолировать тесты друг от друга;
- готовить данные без копирования.

## Модель: учебная кухня

Поваров не экзаменуют на кухне работающего ресторана: один испортит продукты другому. И не экзаменуют на пластмассовых овощах: они не подгорают. Каждому дают маленькую настоящую кухню с одинаковым набором продуктов, а потом её убирают.

```mermaid
flowchart LR
  T1[test 1] --> D1[(database 1)]
  T2[test 2] --> D2[(database 2)]
  M[migrations] --> D1
  M --> D2
  F[fixture products.sql] --> D1
  F --> D2
```

## Подготовка

Нужны сервер PostgreSQL и переменная `DATABASE_URL` с правом создавать базы:

```bash
docker run -d --name learn-pg -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:17-alpine
export DATABASE_URL=postgres://postgres:postgres@127.0.0.1:5432/postgres
```

Миграция `migrations/0001_shop.sql`:

```sql
CREATE TABLE products (
    id bigserial PRIMARY KEY,
    name text NOT NULL UNIQUE,
    stock int NOT NULL CHECK (stock >= 0)
);
```

Набор данных (**фикстура**, fixture) `src/fixtures/products.sql`:

```sql
INSERT INTO products (id, name, stock) VALUES (1, 'Sencha', 5), (2, 'Puer', 0);
```

## Своя база на тест

```rust
use sqlx::PgPool;

pub async fn take(pool: &PgPool, id: i64, quantity: i32) -> sqlx::Result<bool> {
    let sql = "UPDATE products SET stock = stock - $2 WHERE id = $1 AND stock >= $2";
    Ok(sqlx::query(sql).bind(id).bind(quantity).execute(pool).await?.rows_affected() == 1)
}

#[cfg(test)]
mod tests {
    use super::*;

    async fn stock(pool: &PgPool, id: i64) -> i32 {
        sqlx::query_scalar("SELECT stock FROM products WHERE id = $1").bind(id).fetch_one(pool).await.unwrap()
    }

    #[sqlx::test(fixtures("products"))]
    async fn takes_what_is_in_stock(pool: PgPool) {
        assert!(take(&pool, 1, 3).await.unwrap());
        assert_eq!(stock(&pool, 1).await, 2);
    }

    #[sqlx::test(fixtures("products"))]
    async fn does_not_take_too_much(pool: PgPool) {
        assert!(!take(&pool, 1, 6).await.unwrap());
        assert_eq!(stock(&pool, 1).await, 5); // the other test did not touch this row
    }

    #[sqlx::test]
    async fn a_new_shop_is_empty(pool: PgPool) {
        let count: i64 = sqlx::query_scalar("SELECT count(*) FROM products").fetch_one(&pool).await.unwrap();
        assert_eq!(count, 0); // migrations ran, fixtures did not
    }
}
```

```text
running 3 tests
...
test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 2.07s
```

Разбор:

- `#[sqlx::test]` заменяет `#[tokio::test]`: создаёт пустую базу, накатывает миграции из `migrations/` и передаёт пул.
- `fixtures("products")` выполняет файл из папки `fixtures` рядом с исходником.
- Два теста меняют один и тот же товар и не мешают друг другу: базы разные. Поэтому они идут параллельно.
- После успеха база удаляется. После неудачи остаётся: её имя видно в списке баз, и данные можно посмотреть.

## Что находит такая проверка

- опечатки и неверные имена столбцов;
- нарушение ограничений: `CHECK`, `UNIQUE`, внешние ключи;
- миграцию, которая не применяется к пустой базе;
- несовпадение типов Rust и PostgreSQL.

[Проверяемые запросы](../02-checked-queries/basics.ru.md) ловят первое и последнее при сборке, но не смысл: `stock >= $2` вместо `stock > $2` заметит только тест.

## Когда использовать

| Критерий | Своя база | Откат транзакции | Подделка |
|---|---|---|---|
| проверяет SQL | да | да | нет |
| код сам фиксирует транзакции | можно | нельзя | можно |
| скорость на тест | десятки–сотни мс | миллисекунды | микросекунды |
| несколько соединений | да | нет | — |

Похожий подход в других треках: [интеграционные тесты ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.ru.md).

## Попробуйте сами

<details>
<summary>Уберите `fixtures` у второго теста. Что изменится?</summary>


Товара 1 нет, `take` вернёт `false`, а `stock` запаникует: строки не найдено.


</details>

<details>
<summary>Вставьте в набор данных остаток `-1`. Где упадёт?</summary>


До начала теста, при выполнении фикстуры: сработает `CHECK`.


</details>

## Ошибки новичка

- ❌ Одна общая база для всех тестов → ✅ своя на каждый.
- ❌ SQLite в тестах вместо PostgreSQL → ✅ та же СУБД той же версии.
- ❌ Огромная фикстура для всех → ✅ маленькие под задачу.

## Итоги

- SQL проверяет только база.
- `#[sqlx::test]` даёт изоляцию и миграции.
- Правила без базы проверяют отдельно и быстро.

**Дальше:** почему верный запрос бывает медленным — [модуль 09](../09-performance/overview.ru.md).

## Связанные материалы

- [Репозитории и слои](../07-repositories/overview.ru.md)
- [Миграции](../04-migrations/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)
- [Тестирование сервиса](../../../rust-web/modules/09-testing/overview.ru.md)

## Источники

- [sqlx::test](https://docs.rs/sqlx/0.9.1/sqlx/attr.test.html)
