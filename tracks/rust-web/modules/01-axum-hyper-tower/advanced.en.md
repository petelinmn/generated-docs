---
title: "01 · axum, hyper and Tower: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 01-axum-hyper-tower
part: 1
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# 01 · axum, hyper and Tower: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## What a service is

The `Service` trait is two methods: `poll_ready` ("ready to take a request?") and `call` (a request into a future with the response). A layer wraps one service in another:

```rust
use std::convert::Infallible;
use tower::{Service, ServiceBuilder, ServiceExt, service_fn};

#[tokio::main]
async fn main() {
    let price = service_fn(|tea: String| async move {
        Ok::<_, Infallible>(if tea == "sencha" { 450 } else { 300 })
    });

    let mut wrapped = ServiceBuilder::new()
        .map_request(|tea: String| tea.trim().to_lowercase())
        .map_response(|price: u32| format!("{price} rub"))
        .service(price);

    let ready = wrapped.ready().await.unwrap();
    println!("{}", ready.call("  Sencha ".to_string()).await.unwrap());
}
```

```text
450 rub
```

A request passes the layers top down, the response bottom up. Timeouts, logging and limits are built this way, and they work with more than HTTP.

## Nested routes and requests that do not fit

```rust
use axum::Router;
use axum::body::Body;
use axum::http::{Request, StatusCode, Uri};
use axum::routing::get;
use tower::ServiceExt;

async fn status(app: &Router, method: &str, uri: &str) {
    let request = Request::builder().method(method).uri(uri).body(Body::empty()).unwrap();
    let response = app.clone().oneshot(request).await.unwrap();
    let allow = response.headers().get("allow").map(|v| v.to_str().unwrap().to_string());
    println!("{method} {uri} -> {} {}", response.status().as_u16(), allow.unwrap_or_default());
}

async fn not_found(uri: Uri) -> (StatusCode, String) {
    (StatusCode::NOT_FOUND, format!("no route for {uri}"))
}

#[tokio::main]
async fn main() {
    let products = Router::new().route("/", get(|| async { "list" }));
    let app = Router::new().nest("/api/products", products).fallback(not_found);

    status(&app, "GET", "/api/products").await;
    status(&app, "GET", "/api/products/").await;
    status(&app, "HEAD", "/api/products").await;
    status(&app, "POST", "/api/products").await;
    status(&app, "GET", "/api").await;
}
```

```text
GET /api/products -> 200 
GET /api/products/ -> 404 
HEAD /api/products -> 200 
POST /api/products -> 405 GET,HEAD
GET /api -> 404
```

- `nest` adds a prefix; a path with a trailing slash is a different path.
- `HEAD` is served by the `GET` route.
- A 405 response lists the allowed methods in `Allow`.
- `fallback` sets the response for an unknown path.

## Path syntax

```rust
use axum::Router;
use axum::routing::get;

fn main() {
    std::panic::set_hook(Box::new(|info| {
        println!("{}", info.payload_as_str().unwrap_or("panic"));
    }));
    let result = std::panic::catch_unwind(|| {
        let _: Router = Router::new().route("/products/:id", get(|| async {}));
    });
    println!("panicked: {}", result.is_err());
}
```

```text
Path segments must not start with `:`. For capture groups, use `{capture}`. If you meant to literally match a segment starting with a colon, call `without_v07_checks` on the router.
panicked: true
```

Routes are checked while being built, so the error shows at startup.

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Web services (Rust)](../../../rust/modules/15-web-services/overview.en.md)
- [net/http inside (Go)](../../../go-web/modules/01-net-http/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)

## Sources

- [Middleware](https://docs.rs/axum/0.8/axum/middleware/)
- [ServiceBuilder](https://docs.rs/tower/0.5/tower/struct.ServiceBuilder.html)
