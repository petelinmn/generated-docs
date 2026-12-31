---
title: "04 · Миграции"
lang: ru
track: rust-databases
kind: module
doc: overview
slug: 04-migrations
part: 1
levels: [1, 2, 3, 4]
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Миграции

🌐 **Русский** · [English](overview.en.md)

> Миграция — пронумерованный файл SQL, который меняет схему базы. sqlx применяет недостающие файлы по порядку и запоминает, что уже сделано.

## Коротко

Модуль разбирает применение миграций при запуске, откат, правку применённых файлов и изменения без остановки сервиса.

## Ключевые идеи

- Схема хранится в репозитории рядом с кодом.
- `migrate!()` встраивает файлы в программу при компиляции.
- Таблица `_sqlx_migrations` помнит версии и контрольные суммы.
- Применённый файл не меняют, а добавляют новый.
- Старый и новый код какое-то время работают с одной схемой.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| схема меняется вместе с сервисом | миграции sqlx |
| несколько сервисов на разных языках | отдельный инструмент (Flyway, Atlas) |
| разовая правка данных в миллионах строк | фоновая задача порциями, а не миграция |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | версии схемы, `migrate!`, порядок и таблица учёта |
| [2. Продвинутая теория](advanced.ru.md) | откат, изменённая миграция, изменения без простоя |
| [3. Экспертная теория](expert.ru.md) | блокировки, несколько экземпляров, `CONCURRENTLY`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 04-migrations level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 04-migrations level 6` |

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [08 · Миграции Alembic (SQLAlchemy)](../../../sqlalchemy/modules/08-alembic/overview.ru.md)
- [07 · Миграции (Go databases)](../../../go-databases/modules/07-migrations/overview.ru.md)
