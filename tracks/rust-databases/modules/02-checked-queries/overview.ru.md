---
title: "02 · Проверка запросов при компиляции"
lang: ru
track: rust-databases
kind: module
doc: overview
slug: 02-checked-queries
part: 1
levels: [1, 2, 3, 4]
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 02 · Проверка запросов при компиляции

🌐 **Русский** · [English](overview.en.md)

> Макросы `query!` и `query_as!` во время компиляции спрашивают у базы, верен ли запрос и какие у него типы. Опечатка в столбце становится ошибкой сборки.

## Коротко

Модуль разбирает проверяемые макросы sqlx, вывод `NULL` и сборку без доступа к базе.

## Ключевые идеи

- Макрос описывает запрос на настоящей базе при сборке.
- Типы параметров и столбцов проверяет компилятор Rust.
- Обнуляемый столбец становится `Option`.
- Для вычисляемых выражений `NULL` иногда уточняют вручную.
- Для сборки без базы сохраняют описание запросов в репозитории.

## Минимальный пример

```rust
#[tokio::main]
async fn main() {
    let _ = sqlx::query!("SELECT id, title FROM products");
}
```

```text
error: error returned from database: column "title" does not exist at line 3721
 --> src/main.rs:3:13
  |
3 |     let _ = sqlx::query!("SELECT id, title FROM products");
  |             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  |
  = note: this error originates in the macro `$crate::sqlx_macros::expand_query` which comes from the expansion of the macro `sqlx::query` (in Nightly builds, run with -Z macro-backtrace for more info)
```

## Когда использовать и когда нет

| Запрос | Средство |
|---|---|
| известен заранее | `query!` |
| собирается из частей | `QueryBuilder` |
| схемы нет при сборке | обычный `query` или офлайн-данные |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `query!`, `query_as!`, `DATABASE_URL` |
| [2. Продвинутая теория](advanced.ru.md) | вывод `NULL`, переопределение типов, офлайн-режим |
| [3. Экспертная теория](expert.ru.md) | что проверяется и что нет, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 02-checked-queries level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 02-checked-queries level 6` |

## Связанные материалы

- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [Транзакции](../03-transactions/overview.ru.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.ru.md)
- [Макросы (Rust)](../../../rust/modules/17-macros/overview.ru.md)
