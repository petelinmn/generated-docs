---
title: "04 · State and configuration: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 04 · State and configuration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A part of the state for a handler

With many dependencies a handler need not see all of them. `#[derive(FromRef)]` (the `macros` feature of the axum crate) lets it ask for one field:

```rust
use axum::{
    Router,
    body::Body,
    extract::{FromRef, State},
    http::Request,
    routing::get,
};
use http_body_util::BodyExt;
use tower::ServiceExt;

#[derive(Clone)]
struct Prices(&'static str);
#[derive(Clone)]
struct Mailer(&'static str);

#[derive(Clone, FromRef)]
struct AppState {
    prices: Prices,
    mailer: Mailer,
}

async fn price(State(prices): State<Prices>) -> String {
    prices.0.to_string() // knows nothing about the mailer
}

async fn notify(State(mailer): State<Mailer>) -> String {
    format!("sent from {}", mailer.0)
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let state = AppState { prices: Prices("450"), mailer: Mailer("shop@example.com") };
    let app = Router::new()
        .route("/price", get(price))
        .route("/notify", get(notify))
        .with_state(state);

    for path in ["/price", "/notify"] {
        let request = Request::get(path).body(Body::empty())?;
        let body = app.clone().oneshot(request).await?.into_body().collect().await?.to_bytes();
        println!("{path}: {}", String::from_utf8_lossy(&body));
    }
    Ok(())
}
```

```text
/price: 450
/notify: sent from shop@example.com
```

`price` knows nothing about mail: that is visible in the signature, and in a test it is enough to build the state from `Prices`.

## A trait instead of the database

The state can be a trait object. Then the routes are checked without a database:

```rust
use async_trait::async_trait;
use axum::{
    Router,
    body::Body,
    extract::{Path, State},
    http::{Request, StatusCode},
    routing::get,
};
use std::sync::Arc;
use tower::ServiceExt;

#[async_trait]
trait Catalog: Send + Sync {
    async fn price(&self, tea: &str) -> Option<u32>;
}

struct FakeCatalog;

#[async_trait]
impl Catalog for FakeCatalog {
    async fn price(&self, tea: &str) -> Option<u32> {
        (tea == "sencha").then_some(450)
    }
}

type SharedCatalog = Arc<dyn Catalog>;

async fn show(
    State(catalog): State<SharedCatalog>,
    Path(tea): Path<String>,
) -> Result<String, StatusCode> {
    let price = catalog.price(&tea).await.ok_or(StatusCode::NOT_FOUND)?;
    Ok(price.to_string())
}

fn app(catalog: SharedCatalog) -> Router {
    Router::new().route("/teas/{tea}", get(show)).with_state(catalog)
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let app = app(Arc::new(FakeCatalog));
    for path in ["/teas/sencha", "/teas/coffee"] {
        let response = app.clone().oneshot(Request::get(path).body(Body::empty())?).await?;
        println!("{path}: {}", response.status());
    }
    Ok(())
}
```

```text
/teas/sencha: 200 OK
/teas/coffee: 404 Not Found
```

`async fn` in a trait is still incompatible with `dyn`, so the `async-trait` crate is needed here. The alternative is a type parameter: `Router` gets `AppState<C>`, there is no dynamic call, but the parameter spreads through signatures.

## Several routers

A nested router can have its own state. It is given **before** `nest`: `Router::new().nest("/admin", admin.with_state(admin_state))`. After `with_state` the type becomes `Router<S>` for any `S` again, and such parts combine freely.

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Channels and synchronization (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.en.md)
- [Smart pointers (Rust)](../../../rust/modules/11-smart-pointers/overview.en.md)
- [Dependencies (FastAPI)](../../../fastapi/modules/04-dependencies/overview.en.md)

## Sources

- [FromRef](https://docs.rs/axum/0.8/axum/extract/trait.FromRef.html)
- [Router::with_state](https://docs.rs/axum/0.8/axum/struct.Router.html#method.with_state)
- [async-trait](https://docs.rs/async-trait/latest/async_trait/)
