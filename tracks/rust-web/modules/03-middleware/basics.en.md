---
title: "03 · Middleware: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 03-middleware
part: 1
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# 03 · Middleware: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-extractors-and-responses/basics.en.md) · **Time:** ~1.5 h

## What this module is about

In the "Tea Stall" API all requests must be logged and reports given only to staff. Repeating that in every handler means forgetting it one day. By the end of the module the reader can:

- write middleware as a function;
- predict the order in which layers run;
- close a group of routes with an access check.

## Model: an onion

**Middleware** surrounds a handler: the request goes in, the response goes out.

```mermaid
flowchart LR
  Q[request] --> O[outer] --> I[inner] --> H[handler]
  H --> I2[inner] --> O2[outer] --> A[response]
```

## Setup

```bash
cargo add axum tower --features tower/util
cargo add tokio --features full
```

## Order

A function for `from_fn` gets the request and `Next`, everything that is inside.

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

Walkthrough:

- The layer added by the **last** `layer` call turned out to be the outer one.
- In `ServiceBuilder` the outer one comes first: reading order matches the order the request passes.
- Code before `next.run` sees the request, code after it the response.

For several layers `ServiceBuilder` reads more easily.

## An access check

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::{Extension, Request};
use axum::http::StatusCode;
use axum::middleware::{self, Next};
use axum::response::Response;
use axum::routing::get;
use tower::ServiceExt;

#[derive(Clone)]
struct Staff(&'static str);

async fn require_staff(mut request: Request, next: Next) -> Result<Response, StatusCode> {
    let token = request.headers().get("authorization").and_then(|v| v.to_str().ok());
    if token != Some("Bearer demo-token") {
        return Err(StatusCode::UNAUTHORIZED); // the handler is never called
    }
    request.extensions_mut().insert(Staff("Ann"));
    Ok(next.run(request).await)
}

async fn report(Extension(staff): Extension<Staff>) -> String {
    format!("report for {}", staff.0)
}

async fn status(app: &Router, uri: &str, token: Option<&str>) {
    let mut request = Request::builder().uri(uri);
    if let Some(token) = token {
        request = request.header("authorization", token);
    }
    let response = app.clone().oneshot(request.body(Body::empty()).unwrap()).await.unwrap();
    println!("{uri} token={} -> {}", token.is_some(), response.status().as_u16());
}

#[tokio::main]
async fn main() {
    let admin = Router::new()
        .route("/admin/report", get(report))
        .route_layer(middleware::from_fn(require_staff));
    let app = Router::new().route("/menu", get(|| async { "menu" })).merge(admin);

    status(&app, "/menu", None).await;
    status(&app, "/admin/report", None).await;
    status(&app, "/admin/report", Some("Bearer demo-token")).await;
    status(&app, "/admin/nothing", None).await;
}
```

```text
/menu token=false -> 200
/admin/report token=false -> 401
/admin/report token=true -> 200
/admin/nothing token=false -> 404
```

Walkthrough:

- Without a token the function returned 401, and the handler was not called.
- Checked data is put into request **extensions**; the handler gets it with the `Extension` extractor.
- `route_layer` applied the check only to the `admin` routes. A non-existent path answered 404, not 401.

A token in the code is a simplification for the example. A real check is in [module 06](../06-authentication/overview.en.md).

## When to use

| Criterion | Middleware | Extractor |
|---|---|---|
| affects | a group of routes | one handler |
| sees the response | yes | no |
| forgetting to attach | harder | easy |

## Try it yourself

<details>
<summary>Move `route_layer` to the whole `app`, after `merge`. What do `/menu` and `/admin/nothing` answer without a token?</summary>

`/menu` gives 401: the check now covers all routes. `/admin/nothing` is still 404: `route_layer` does not affect unmatched paths.

</details>

<details>
<summary>Remove `next.run` from `inner`, returning a response at once. What is printed?</summary>


`handler` does not appear: inner layers and the handler are not called.


</details>

## Beginner mistakes

- ❌ Expecting the first `layer` to be outer → ✅ the last one is.
- ❌ An access check on the whole service together with open routes → ✅ a separate router.
- ❌ Reading the body in middleware needlessly → ✅ it has to be collected and put back.

## Summary

- Middleware surrounds a handler.
- Layer order matters.
- A refusal is returning without `next.run`.
- Data is passed through extensions.

**Next:** how to give handlers a database connection and settings: [module 04](../04-state-and-configuration/overview.en.md).

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [axum, hyper and Tower](../01-axum-hyper-tower/overview.en.md)
- [Middleware (Go)](../../../go-web/modules/03-middleware/overview.en.md)
- [Errors and middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)

## Sources

- [axum middleware](https://docs.rs/axum/0.8/axum/middleware/)
- [from_fn](https://docs.rs/axum/0.8/axum/middleware/fn.from_fn.html)
