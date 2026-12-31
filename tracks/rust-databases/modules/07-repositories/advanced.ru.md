---
title: "07 · Репозитории и слои: продвинутая теория"
lang: ru
track: rust-databases
kind: module
doc: advanced
slug: 07-repositories
part: 2
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Репозитории и слои: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Трейт и подделка

Когда правил много, их хочется проверять без базы. Тогда сценарий зависит от трейта:

```rust
use async_trait::async_trait;
use sqlx::PgPool;
use std::collections::HashMap;
use std::sync::{Arc, Mutex};

#[derive(Debug, Clone, PartialEq)]
struct Product {
    id: i64,
    name: String,
    stock: i32,
}

#[derive(Debug, thiserror::Error)]
enum StoreError {
    #[error("the name is taken")]
    Duplicate,
    #[error("the store is unavailable")]
    Unavailable(#[source] sqlx::Error),
}

impl From<sqlx::Error> for StoreError {
    fn from(error: sqlx::Error) -> Self {
        match &error {
            sqlx::Error::Database(e) if e.is_unique_violation() => Self::Duplicate,
            _ => Self::Unavailable(error),
        }
    }
}

#[async_trait]
trait Products: Send + Sync {
    async fn find(&self, id: i64) -> Result<Option<Product>, StoreError>;
    async fn add(&self, name: &str, stock: i32) -> Result<Product, StoreError>;
}

struct PgProducts(PgPool);

#[async_trait]
impl Products for PgProducts {
    async fn find(&self, id: i64) -> Result<Option<Product>, StoreError> {
        let row: Option<(i64, String, i32)> =
            sqlx::query_as("SELECT id, name, stock FROM products WHERE id = $1")
                .bind(id)
                .fetch_optional(&self.0)
                .await?;
        Ok(row.map(|(id, name, stock)| Product { id, name, stock }))
    }

    async fn add(&self, name: &str, stock: i32) -> Result<Product, StoreError> {
        let id = sqlx::query_scalar("INSERT INTO products (name, stock) VALUES ($1, $2) RETURNING id")
            .bind(name)
            .bind(stock)
            .fetch_one(&self.0)
            .await?;
        Ok(Product { id, name: name.into(), stock })
    }
}

#[derive(Default)]
struct MemoryProducts(Mutex<HashMap<i64, Product>>);

#[async_trait]
impl Products for MemoryProducts {
    async fn find(&self, id: i64) -> Result<Option<Product>, StoreError> {
        Ok(self.0.lock().unwrap().get(&id).cloned())
    }

    async fn add(&self, name: &str, stock: i32) -> Result<Product, StoreError> {
        let mut rows = self.0.lock().unwrap();
        if rows.values().any(|product| product.name == name) {
            return Err(StoreError::Duplicate); // the fake keeps the same promises
        }
        let product = Product { id: rows.len() as i64 + 1, name: name.into(), stock };
        rows.insert(product.id, product.clone());
        Ok(product)
    }
}

/// One set of checks for every implementation.
async fn contract(products: Arc<dyn Products>) {
    let added = products.add("Puer", 2).await.unwrap();
    assert_eq!(products.find(added.id).await.unwrap(), Some(added));
    assert!(matches!(products.add("Puer", 1).await, Err(StoreError::Duplicate)));
    assert_eq!(products.find(-1).await.unwrap(), None);
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    contract(Arc::new(MemoryProducts::default())).await;
    println!("memory: ok");

    let pool = PgPool::connect("postgres://postgres:postgres@127.0.0.1:55432/postgres").await?;
    contract(Arc::new(PgProducts(pool))).await;
    println!("postgres: ok");
    Ok(())
}
```

```text
memory: ok
postgres: ok
```

Разбор:

- `PgProducts` и `MemoryProducts` проходят **одни и те же** проверки. Без этого подделка постепенно начинает врать, и тесты сценариев ничего не доказывают.
- `StoreError` не содержит слов базы: вызывающий код видит «имя занято», а не код `23505`. Исходная ошибка сохранена для журнала через `#[source]`.
- `Arc<dyn Products>` удобно хранить в [состоянии axum](../../../rust-web/modules/04-state-and-configuration/advanced.ru.md).

## Транзакция через трейты

Трейт с `&self` не умеет делить транзакцию между двумя репозиториями. Варианты:

| Вариант | Плюс | Минус |
|---|---|---|
| метод на целый сценарий: `Orders::place(order)` | просто, атомарность внутри | SQL содержит часть правил |
| методы принимают `&mut PgConnection` | гибко | трейт знает о PostgreSQL |
| единица работы (unit of work) с `commit` | чисто | много кода |

Чаще всего хватает первого: «сохранить заказ вместе с позициями и остатком» — одна операция хранилища.

## Отдельные типы

Строка таблицы, модель предметной области и ответ API меняются по разным причинам. Структуру с `FromRow` держат рядом с запросом и переводят в модель. Пока они совпадают, хватает одной.

## Связанные материалы

- [Транзакции](../03-transactions/overview.ru.md)
- [Состояние и настройки (axum)](../../../rust-web/modules/04-state-and-configuration/overview.ru.md)
- [Сессия SQLAlchemy](../../../sqlalchemy/modules/04-session/overview.ru.md)
- [Транзакции в Go](../../../go-databases/modules/04-transactions/overview.ru.md)

## Источники

- [DatabaseError::is_unique_violation](https://docs.rs/sqlx/0.9.1/sqlx/error/trait.DatabaseError.html)
- [thiserror](https://docs.rs/thiserror/2/thiserror/)
