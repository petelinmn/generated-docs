---
title: "08 · Тестирование кода с базой"
lang: ru
track: rust-databases
kind: module
doc: overview
slug: 08-testing
part: 2
levels: [1, 2, 3, 4]
tags: [rust, sqlx, testing, integration-tests, postgresql]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Тестирование кода с базой

🌐 **Русский** · [English](overview.en.md)

> Код с базой проверяют на настоящей базе. `#[sqlx::test]` создаёт для каждого теста отдельную базу, накатывает миграции и удаляет её после успеха.

## Коротко

Модуль показывает изолированные базы, наборы данных, тесты с откатом, проверку гонок и настройку CI.

## Ключевые идеи

- Подделка не найдёт ошибку в SQL.
- Своя база на тест делает тесты независимыми и параллельными.
- Миграции проверяются заодно.
- Гонку находят только одновременные вызовы.
- Тест называет в данных лишь то, что для него важно.

## Минимальный пример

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

## Когда использовать и когда нет

| Что проверяется | Способ |
|---|---|
| запрос, ограничение, транзакция | настоящая база |
| правило без базы | обычный тест |
| обработчик HTTP | `oneshot` и настоящая база |
| работа с чужой базой | контейнер той же версии |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `#[sqlx::test]`, своя база на тест, наборы данных |
| [2. Продвинутая теория](advanced.ru.md) | откат транзакции, гонки, построители данных |
| [3. Экспертная теория](expert.ru.md) | что даёт настоящая база, скорость, CI, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 08-testing level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 08-testing level 6` |

## Связанные материалы

- [Репозитории и слои](../07-repositories/overview.ru.md)
- [Миграции](../04-migrations/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)
- [Тестирование сервиса](../../../rust-web/modules/09-testing/overview.ru.md)
- [08 · Тестирование (Go databases)](../../../go-databases/modules/08-testing/overview.ru.md)
