---
title: "04 · Миграции: базовая теория"
lang: ru
track: rust-databases
kind: module
doc: basics
slug: 04-migrations
part: 1
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Миграции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-transactions/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В «Лавке чая» появилась цена товара. Колонку нужно добавить на ноутбуке каждого разработчика, на тестовом сервере и в production — и ровно один раз. До сих пор примеры создавали таблицы командой `CREATE TABLE` при каждом запуске; с настоящими данными так нельзя. К концу модуля читатель умеет:

- описывать изменения схемы файлами;
- применять их при запуске;
- понимать, как sqlx узнаёт, что уже сделано.

## Модель: журнал перепланировок

Дом перестраивают по пронумерованным листам, а в журнале отмечают выполненные. Чтобы привести любой дом к текущему виду, достаточно выполнить листы, которых нет в его журнале. **Миграция** (migration) — такой лист, а журнал — таблица `_sqlx_migrations`.

```mermaid
flowchart LR
  F[files 0001, 0002, 0003] --> M[migrator]
  T[(_sqlx_migrations: 1, 2)] --> M
  M -->|only 0003| D[(schema)]
  M -->|record 3| T
```

## Подготовка

Сервер и проект — из [модуля 01](../01-sqlx-basics/basics.ru.md), sqlx с функцией `migrate`. Таблицы прошлых модулей мешают примеру, удалите их:

```sql
DROP TABLE IF EXISTS orders, products CASCADE;
```

В корне проекта, рядом с `Cargo.toml`, создайте папку `migrations` с двумя файлами. Имя состоит из версии, подчёркивания и описания.

`migrations/0001_create_products.sql`:

```sql
CREATE TABLE products (
    id bigserial PRIMARY KEY,
    name text NOT NULL
);
```

`migrations/0002_add_price.sql`:

```sql
ALTER TABLE products ADD COLUMN price int NOT NULL DEFAULT 0;
```

## Применение

```rust
use sqlx::PgPool;

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;

    for launch in 1..=2 {
        sqlx::migrate!().run(&pool).await?;
        let applied: Vec<(i64, String, bool)> = sqlx::query_as(
            "SELECT version, description, success FROM _sqlx_migrations ORDER BY version",
        )
        .fetch_all(&pool)
        .await?;
        println!("launch {launch}: {applied:?}");
    }

    sqlx::query("INSERT INTO products (name, price) VALUES ('Sencha', 450)").execute(&pool).await?;
    let row: (i64, String, i32) = sqlx::query_as("SELECT id, name, price FROM products")
        .fetch_one(&pool)
        .await?;
    println!("{row:?}");
    Ok(())
}
```

```text
launch 1: [(1, "create products", true), (2, "add price", true)]
launch 2: [(1, "create products", true), (2, "add price", true)]
(1, "Sencha", 450)
```

Разбор:

- `sqlx::migrate!()` читает папку `migrations` **при компиляции** и кладёт SQL в исполняемый файл. На сервер папку копировать не нужно.
- При первом запуске выполнены обе миграции по возрастанию версии.
- Второй запуск ничего не менял: версии 1 и 2 уже в журнале. Поэтому `run` можно вызывать при каждом старте.
- `DEFAULT 0` нужен из-за `NOT NULL`: у строк, созданных раньше, цены нет.

Каждая миграция выполняется в [транзакции](../03-transactions/basics.ru.md) вместе с записью в журнал. PostgreSQL умеет откатывать и `CREATE TABLE`, поэтому ошибка посередине файла не оставит полусделанной схемы. В MySQL это не так: там команды изменения схемы фиксируются сразу.

## Когда использовать

| Когда применять | Плюсы | Минусы |
|---|---|---|
| при запуске сервиса | схема всегда готова | у сервиса должны быть права менять схему |
| отдельным шагом поставки | права разделены, ошибка видна до выкладки | ещё один шаг |
| вручную | полный контроль | забывают, порядок теряется |

Небольшому сервису хватает первого способа. Аналоги: [Alembic](../../../sqlalchemy/modules/08-alembic/overview.ru.md) в Python, [goose и golang-migrate](../../../go-databases/modules/07-migrations/overview.ru.md) в Go.

## Попробуйте сами

<details>
<summary>Добавьте файл `0003_add_origin.sql` с новой колонкой и запустите программу. Что выполнится?</summary>


Только третья миграция. Если изменился лишь файл `.sql`, Cargo может не пересобрать программу: помогает `build.rs` со строкой `println!("cargo:rerun-if-changed=migrations");`.


</details>

<details>
<summary>Удалите файл `0001_create_products.sql` и запустите снова. Что будет?</summary>


Ошибка: применённая миграция 1 отсутствует среди файлов. Журнал и папка обязаны совпадать.


</details>

## Ошибки новичка

- ❌ Правка уже применённого файла → ✅ новая миграция.
- ❌ `CREATE TABLE IF NOT EXISTS` «на всякий случай» → ✅ журнал сам следит за повторами, а `IF NOT EXISTS` скрывает расхождение схем.
- ❌ Файл без числа в начале имени → ✅ `0003_описание.sql`.

## Итоги

- Миграции — пронумерованные файлы в репозитории.
- `migrate!()` встраивает их в программу.
- Повторный запуск безопасен.
- Ошибка откатывает файл целиком.

**Дальше:** как обойтись без строк SQL, описав схему типами: [модуль 05](../05-diesel/overview.ru.md).

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)

## Источники

- [sqlx::migrate!](https://docs.rs/sqlx/0.9/sqlx/macro.migrate.html)
- [Migrator](https://docs.rs/sqlx/0.9/sqlx/migrate/struct.Migrator.html)
