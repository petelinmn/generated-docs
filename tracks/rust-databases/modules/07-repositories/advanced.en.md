---
title: "07 · Repositories and layers: advanced"
lang: en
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

# 07 · Repositories and layers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A trait and a fake

When there are many rules, one wants to check them without a database. Then the scenario depends on a trait:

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

Walkthrough:

- `PgProducts` and `MemoryProducts` pass **the same** checks. Without that the fake gradually starts to lie, and scenario tests prove nothing.
- `StoreError` contains no database words: the calling code sees "the name is taken" and not the code `23505`. The original error is kept for the log through `#[source]`.
- `Arc<dyn Products>` is handy to keep in the [axum state](../../../rust-web/modules/04-state-and-configuration/advanced.en.md).

## A transaction through traits

A trait with `&self` cannot share a transaction between two repositories. The options:

| Option | Pro | Con |
|---|---|---|
| a method for a whole scenario: `Orders::place(order)` | simple, atomic inside | SQL holds a part of the rules |
| methods take `&mut PgConnection` | flexible | the trait knows of PostgreSQL |
| a unit of work with `commit` | clean | much code |

Most often the first is enough: "save an order together with its items and the stock" is one operation of the store.

## Separate types

A table row, a domain model and an API response change for different reasons. A struct with `FromRow` is kept next to the query and converted to the model. While they coincide, one is enough.

## Related materials

- [Transactions](../03-transactions/overview.en.md)
- [State and configuration (axum)](../../../rust-web/modules/04-state-and-configuration/overview.en.md)
- [The SQLAlchemy session](../../../sqlalchemy/modules/04-session/overview.en.md)
- [Transactions in Go](../../../go-databases/modules/04-transactions/overview.en.md)

## Sources

- [DatabaseError::is_unique_violation](https://docs.rs/sqlx/0.9.1/sqlx/error/trait.DatabaseError.html)
- [thiserror](https://docs.rs/thiserror/2/thiserror/)
