---
title: "04 · Миграции: продвинутая теория"
lang: ru
track: rust-databases
kind: module
doc: advanced
slug: 04-migrations
part: 1
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 04 · Миграции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Ошибка и правка применённого файла

Опыт читает миграции из папки во время работы (`Migrator::new`), чтобы менять файлы на ходу. Он удаляет таблицы базовой теории.

```rust
use sqlx::migrate::Migrator;
use sqlx::postgres::PgPoolOptions;
use std::{fs, path::Path};

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let url = "postgres://postgres:postgres@127.0.0.1:55432/postgres";
    let pool = PgPoolOptions::new().max_connections(1).connect(url).await?; // see the expert part
    sqlx::raw_sql("DROP TABLE _sqlx_migrations, products").execute(&pool).await?;

    let dir = std::env::temp_dir().join("tea-migrations");
    let _ = fs::remove_dir_all(&dir);
    fs::create_dir(&dir)?;
    let write = |name: &str, sql: &str| fs::write(Path::new(&dir).join(name), sql);

    write("1_products.sql", "CREATE TABLE products (id bigserial PRIMARY KEY, name text);")?;
    write("2_wrong.sql", "ALTER TABLE products ADD COLUMN a int; ALTER TABLE nowhere ADD b int;")?;
    let error = Migrator::new(dir.as_path()).await?.run(&pool).await.unwrap_err();
    println!("{error}");
    let columns: i64 = sqlx::query_scalar(
        "SELECT count(*) FROM information_schema.columns WHERE table_name = 'products'",
    )
    .fetch_one(&pool)
    .await?;
    println!("columns: {columns}");

    write("2_wrong.sql", "ALTER TABLE products ADD COLUMN a int;")?;
    Migrator::new(dir.as_path()).await?.run(&pool).await?;
    println!("fixed and applied");

    write("1_products.sql", "CREATE TABLE products (id bigserial PRIMARY KEY, title text);")?;
    let error = Migrator::new(dir.as_path()).await?.run(&pool).await.unwrap_err();
    println!("{error}");
    fs::remove_dir_all(&dir)?;
    Ok(())
}
```

```text
while executing migration 2: error returned from database: relation "nowhere" does not exist at line 639
columns: 2
fixed and applied
migration 1 was previously applied but has been modified
```

- Миграция 2 сломалась на втором операторе, и первый откатился вместе с ним: в таблице по-прежнему две колонки.
- Файл, который ещё не применён, править можно.
- Изменённый файл 1 отвергнут: его контрольная сумма не совпала с записанной в журнале. Иначе новая база отличалась бы от старых.

## Откат

Пара файлов `N_имя.up.sql` и `N_имя.down.sql` задаёт изменение и обратное действие:

```rust
use sqlx::PgPool;
use sqlx::migrate::Migrator;
use std::fs;

async fn versions(pool: &PgPool) -> sqlx::Result<Vec<i64>> {
    sqlx::query_scalar("SELECT version FROM _sqlx_migrations ORDER BY version").fetch_all(pool).await
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    sqlx::raw_sql("DROP TABLE _sqlx_migrations, products").execute(&pool).await?;

    let dir = std::env::temp_dir().join("tea-migrations");
    let _ = fs::remove_dir_all(&dir);
    fs::create_dir(&dir)?;
    for (name, sql) in [
        ("1_products.up.sql", "CREATE TABLE products (id bigserial PRIMARY KEY, name text);"),
        ("1_products.down.sql", "DROP TABLE products;"),
        ("2_note.up.sql", "ALTER TABLE products ADD COLUMN note text;"),
        ("2_note.down.sql", "ALTER TABLE products DROP COLUMN note;"),
    ] {
        fs::write(dir.join(name), sql)?;
    }

    let migrator = Migrator::new(dir.as_path()).await?;
    migrator.run(&pool).await?;
    println!("applied {:?}", versions(&pool).await?);
    migrator.undo(&pool, 1).await?; // down to version 1, which stays
    println!("applied {:?}", versions(&pool).await?);
    fs::remove_dir_all(&dir)?;
    Ok(())
}
```

```text
applied [1, 2]
applied [1]
```

Аргумент `undo` — версия, **до** которой откатить. Обратимые и простые миграции в одной папке смешивать нельзя. Из консоли то же делает `sqlx migrate revert` из `sqlx-cli`.

> ⚠️ Проверить: команды `sqlx-cli` в этом модуле приведены по документации и не запускались.

Откат `DROP COLUMN` вернёт колонку, но не данные. Поэтому в production ошибочное изменение чаще исправляют новой миграцией вперёд.

## Изменения без простоя

Во время выкладки старый и новый код работают одновременно. Переименование колонки одной командой сломает старый. Его разбивают на шаги **расширить — перенести — сжать** (expand and contract):

| Шаг | Схема | Код |
|---|---|---|
| 1 | добавить `title`, допускающий `NULL` | старый пишет `name` |
| 2 | — | новый пишет обе колонки, читает `name` |
| 3 | заполнить `title` порциями | тот же |
| 4 | — | читает и пишет только `title` |
| 5 | удалить `name` | — |

Каждый шаг совместим с соседним, и на любом можно остановиться.

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)

## Источники

- [Migrator::undo](https://docs.rs/sqlx/0.9/sqlx/migrate/struct.Migrator.html#method.undo)
- [sqlx-cli](https://github.com/launchbadge/sqlx/blob/main/sqlx-cli/README.md)
- [Parallel change](https://martinfowler.com/bliki/ParallelChange.html)
