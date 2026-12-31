---
title: "01 · sqlx: запросы и пул"
lang: ru
track: rust-databases
kind: module
doc: overview
slug: 01-sqlx-basics
part: 1
levels: [1, 2, 3, 4]
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 01 · sqlx: запросы и пул

🌐 **Русский** · [English](overview.en.md)

> sqlx — асинхронная библиотека: SQL пишется руками, значения передаются параметрами, строки читаются в типы Rust.

## Коротко

Модуль разбирает пул соединений, способы получить результат и ошибки базы.

## Ключевые идеи

- `PgPool` создаётся один раз и клонируется свободно.
- Значения передаются через `bind`, а не подставляются в текст.
- Метод выбирают по числу ожидаемых строк.
- `FromRow` заполняет структуру по именам столбцов.
- Ошибки базы различимы по коду и ограничению.

## Минимальный пример

```rust
let products: Vec<Product> = sqlx::query_as("SELECT id, name, price FROM products WHERE price <= $1")
    .bind(500)
    .fetch_all(&pool)
    .await?;
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| SQL под своим контролем | sqlx |
| запросы, собираемые типами | Diesel |
| сущности и связи без SQL | SeaORM |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пул, параметры, чтение строк |
| [2. Продвинутая теория](advanced.ru.md) | ошибки базы, настройки пула, поток строк |
| [3. Экспертная теория](expert.ru.md) | подготовленные запросы, типы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 01-sqlx-basics level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 01-sqlx-basics level 6` |

## Связанные материалы

- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [pgx (Go)](../../../go-databases/modules/02-pgx/overview.ru.md)
- [Engine и соединения (SQLAlchemy)](../../../sqlalchemy/modules/01-engine-and-connections/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
