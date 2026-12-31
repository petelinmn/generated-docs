---
title: "02 · Compile-time checked queries: advanced"
lang: en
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

# 02 · Compile-time checked queries: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## When sqlx cannot guess NULL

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

| Alias | Meaning |
|---|---|
| `"name!"` | definitely not `NULL` |
| `"name?"` | may be `NULL` |
| `"name: Type"` | your Rust type |
| `"name!: Type"` | both |

Inference for outer joins and expressions can be wrong either way; a suffix is the programmer's promise, and a false promise gives a run time error.

## Building without a database

```bash
cargo install sqlx-cli
cargo sqlx prepare          # writes .sqlx/ with query descriptions
cargo sqlx prepare --check  # fails in CI if .sqlx/ is stale
```

The `.sqlx` folder is committed. Without `DATABASE_URL`, or with `SQLX_OFFLINE=true`, the macros read it.

> ⚠️ Проверить: the `sqlx-cli` commands were not executed; the behaviour is described from its documentation.

## Related materials

- [sqlx: queries and the pool](../01-sqlx-basics/overview.en.md)
- [Transactions](../03-transactions/overview.en.md)
- [sqlc (Go)](../../../go-databases/modules/05-sqlc/overview.en.md)
- [Macros (Rust)](../../../rust/modules/17-macros/overview.en.md)

## Sources

- [Type overrides](https://docs.rs/sqlx/0.9/sqlx/macro.query.html#type-overrides-output-columns)
- [sqlx-cli](https://github.com/launchbadge/sqlx/blob/main/sqlx-cli/README.md)
