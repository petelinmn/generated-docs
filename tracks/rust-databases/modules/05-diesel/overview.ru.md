---
title: "05 · Diesel"
lang: ru
track: rust-databases
kind: module
doc: overview
slug: 05-diesel
part: 2
levels: [1, 2, 3, 4]
tags: [rust, diesel, orm, query-builder, postgresql]
versions: "Rust 1.101, Diesel 2.4, diesel-async 0.10, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 05 · Diesel

🌐 **Русский** · [English](overview.en.md)

> Diesel описывает таблицы типами Rust и собирает SQL из методов. Неверное имя колонки или тип значения — ошибка компиляции, база для проверки не нужна.

## Коротко

Модуль разбирает схему, основные запросы, связи и транзакции на Diesel 2.4 с асинхронным соединением.

## Ключевые идеи

- `table!` задаёт колонки и их типы, обычно его создаёт `diesel print-schema`.
- Запрос — значение, которое проверяет компилятор и выполняет соединение.
- `Selectable` выбирает ровно те колонки, что есть в структуре.
- Связи загружаются явно, отдельным запросом: скрытого N+1 нет.
- Асинхронность даёт крейт `diesel-async`.

## Минимальный пример

```rust
use diesel::prelude::*;

diesel::table! {
    products (id) { id -> Int8, name -> Text, price -> Int4, note -> Nullable<Text>, }
}

fn main() {
    let query = products::table
        .filter(products::price.lt(400).or(products::note.is_null()))
        .order(products::price.desc())
        .select((products::name, products::price))
        .limit(10);
    println!("{}", diesel::debug_query::<diesel::pg::Pg, _>(&query));
}
```

```text
SELECT "products"."name", "products"."price" FROM "products" WHERE (("products"."price" < $1) OR ("products"."note" IS NULL)) ORDER BY "products"."price" DESC LIMIT $2 -- binds: [400, 10]
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| запросы собираются из частей, нужна проверка без базы | Diesel |
| команда думает на SQL | [sqlx](../01-sqlx-basics/overview.ru.md) |
| нужна привычная ORM с сущностями | SeaORM |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | схема в типах, выборка, вставка, изменение |
| [2. Продвинутая теория](advanced.ru.md) | связи, соединения, транзакции, сырой SQL |
| [3. Экспертная теория](expert.ru.md) | синхронный и асинхронный Diesel, пул, сообщения компилятора, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 05-diesel level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 05-diesel level 6` |

## Связанные материалы

- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [Транзакции](../03-transactions/overview.ru.md)
- [Миграции](../04-migrations/overview.ru.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.ru.md)
- [Запросы Core (SQLAlchemy)](../../../sqlalchemy/modules/02-core-queries/overview.ru.md)
