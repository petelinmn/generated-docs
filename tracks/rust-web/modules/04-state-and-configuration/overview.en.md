---
title: "04 · State and configuration"
lang: en
track: rust-web
kind: module
doc: overview
slug: 04-state-and-configuration
part: 1
levels: [1, 2, 3, 4]
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 04 · State and configuration

🌐 [Русский](overview.ru.md) · **English**

> A handler gets shared dependencies through `State`, and settings are read from the environment once at startup.

## In short

The module covers passing a pool and clients to handlers, splitting the state into parts and checking settings.

## Key ideas

- The state is cloned for every request, so heavy things live in an `Arc`.
- A forgotten `with_state` is a compile error.
- `FromRef` gives a handler only the part of the state it needs.
- Settings are parsed into types at startup; a wrong value stops the launch.
- Secrets must not get into `Debug`.

## Minimal example

```rust
use axum::{Json, Router, extract::State, routing::get};
use std::sync::Arc;
use std::sync::atomic::{AtomicU64, Ordering};

#[derive(Clone)]
struct AppState {
    shop: Arc<str>,
    visits: Arc<AtomicU64>,
}

async fn home(State(state): State<AppState>) -> Json<serde_json::Value> {
    let visit = state.visits.fetch_add(1, Ordering::Relaxed) + 1;
    Json(serde_json::json!({ "shop": *state.shop, "visit": visit }))
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let state = AppState { shop: "Tea Stall".into(), visits: Arc::default() };
    let app = Router::new().route("/", get(home)).with_state(state);

    let listener = tokio::net::TcpListener::bind("127.0.0.1:0").await?;
    let url = format!("http://{}", listener.local_addr()?);
    tokio::spawn(async move { axum::serve(listener, app).await });

    for _ in 0..2 {
        println!("{}", reqwest::get(&url).await?.text().await?);
    }
    Ok(())
}
```

```text
{"shop":"Tea Stall","visit":1}
{"shop":"Tea Stall","visit":2}
```

## When to use it and when not

| Data | Where to keep it |
|---|---|
| a database pool, an HTTP client, settings | `State` |
| the user of the current request | `Extension` or a custom extractor |
| a counter, an in-memory cache | `State` with an atomic type or a lock |
| data needed by all service instances | an external database or Redis |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `State`, shared dependencies, settings from the environment |
| [2. Advanced](advanced.en.md) | `FromRef`, traits instead of concrete types, validating settings |
| [3. Expert](expert.en.md) | `State` or `Extension`, locks, secrets, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 04-state-and-configuration level 5` |
| 6. Tests | not created yet — `/learn rust-web 04-state-and-configuration level 6` |

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Channels and synchronization (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.en.md)
- [Smart pointers (Rust)](../../../rust/modules/11-smart-pointers/overview.en.md)
- [Dependencies (FastAPI)](../../../fastapi/modules/04-dependencies/overview.en.md)
- [07 · Repositories and layers (Rust databases)](../../../rust-databases/modules/07-repositories/overview.en.md)
