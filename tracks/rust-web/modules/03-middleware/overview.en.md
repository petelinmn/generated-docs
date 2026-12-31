---
title: "03 · Middleware"
lang: en
track: rust-web
kind: module
doc: overview
slug: 03-middleware
part: 1
levels: [1, 2, 3, 4]
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# 03 · Middleware

🌐 [Русский](overview.ru.md) · **English**

> Middleware is code around a handler: it sees the request before it and the response after. In axum these are Tower layers, and simple cases are written as a `from_fn` function.

## In short

The module covers layer ordering, an access check, the ready tower-http layers and your own `Layer`.

## Key ideas

- Middleware can change the request, the response or refuse to pass it on.
- A repeated `Router::layer` wraps from the outside.
- `ServiceBuilder` lists layers in the order the request passes them.
- `route_layer` affects only matched routes.
- Data is passed to a handler through request extensions.

## Minimal example

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::Request;
use axum::middleware::{self, Next};
use axum::response::Response;
use axum::routing::get;
use tower::{ServiceBuilder, ServiceExt};

async fn trace(name: &str, request: Request, next: Next) -> Response {
    println!("{name}: in");
    let response = next.run(request).await;
    println!("{name}: out {}", response.status().as_u16());
    response
}

async fn outer(request: Request, next: Next) -> Response {
    trace("outer", request, next).await
}

async fn inner(request: Request, next: Next) -> Response {
    trace("inner", request, next).await
}

async fn handler() {
    println!("handler");
}

#[tokio::main]
async fn main() {
    println!("-- Router::layer twice");
    let app = Router::new()
        .route("/", get(handler))
        .layer(middleware::from_fn(inner))
        .layer(middleware::from_fn(outer));
    app.oneshot(Request::new(Body::empty())).await.unwrap();

    println!("-- ServiceBuilder");
    let app = Router::new().route("/", get(handler)).layer(
        ServiceBuilder::new()
            .layer(middleware::from_fn(outer))
            .layer(middleware::from_fn(inner)),
    );
    app.oneshot(Request::new(Body::empty())).await.unwrap();
}
```

```text
-- Router::layer twice
outer: in
inner: in
handler
inner: out 200
outer: out 200
-- ServiceBuilder
outer: in
inner: in
handler
inner: out 200
outer: out 200
```

## When to use it and when not

| Task | Tool |
|---|---|
| common to all or a group of routes | middleware |
| needed by one handler and yields a value | an extractor |
| timeout, limit, compression, tracing | tower-http layers |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `from_fn`, layer ordering, an access check |
| [2. Advanced](advanced.en.md) | tower-http layers, `route_layer`, passing data to a handler |
| [3. Expert](expert.en.md) | your own `Layer`, panics, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 03-middleware level 5` |
| 6. Tests | not created yet — `/learn rust-web 03-middleware level 6` |

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [axum, hyper and Tower](../01-axum-hyper-tower/overview.en.md)
- [Middleware (Go)](../../../go-web/modules/03-middleware/overview.en.md)
- [Errors and middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)
