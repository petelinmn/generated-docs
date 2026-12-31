---
title: "02 · Проверка запросов при компиляции: продвинутая теория"
lang: ru
track: rust-databases
kind: module
doc: advanced
slug: 02-checked-queries
part: 1
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 02 · Проверка запросов при компиляции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Когда sqlx не угадывает NULL

```rust
use sqlx::postgres::PgPoolOptions;

#[tokio::main]
async fn main() -> Result<(), sqlx::Error> {
    let pool = PgPoolOptions::new().connect(&std::env::var("DATABASE_URL").unwrap()).await?;

    let row = sqlx::query!(
        r#"SELECT count(*) AS total,
                  count(*) AS "certain!",
                  name AS "maybe?"
           FROM products WHERE id = 1 GROUP BY name"#
    )
    .fetch_one(&pool)
    .await?;
    let total: Option<i64> = row.total;
    let certain: i64 = row.certain;
    let maybe: Option<String> = row.maybe;
    println!("{total:?} {certain} {maybe:?}");
    Ok(())
}
```

```text
Some(1) 1 Some("Sencha")
```

| Псевдоним | Значение |
|---|---|
| `"name!"` | точно не `NULL` |
| `"name?"` | может быть `NULL` |
| `"name: Type"` | свой тип Rust |
| `"name!: Type"` | и то и другое |

Вывод для внешних соединений и выражений может ошибаться в обе стороны; суффикс — это обещание программиста, и неверное обещание даст ошибку при выполнении.

## Сборка без базы

```bash
cargo install sqlx-cli
cargo sqlx prepare          # writes .sqlx/ with query descriptions
cargo sqlx prepare --check  # fails in CI if .sqlx/ is stale
```

Папку `.sqlx` коммитят. Без `DATABASE_URL` или с `SQLX_OFFLINE=true` макросы читают её.

> ⚠️ Проверить: команды `sqlx-cli` не выполнялись; поведение описано по его документации.

## Связанные материалы

- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [Транзакции](../03-transactions/overview.ru.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.ru.md)
- [Макросы (Rust)](../../../rust/modules/17-macros/overview.ru.md)

## Источники

- [Type overrides](https://docs.rs/sqlx/0.9/sqlx/macro.query.html#type-overrides-output-columns)
- [sqlx-cli](https://github.com/launchbadge/sqlx/blob/main/sqlx-cli/README.md)
