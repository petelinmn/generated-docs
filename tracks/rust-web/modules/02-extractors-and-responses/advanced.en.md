---
title: "02 · Extractors and responses: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 02-extractors-and-responses
part: 1
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 02 · Extractors and responses: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Argument order

The request body is a stream read once. A body extractor must be last, otherwise the function is not a handler:

```rust
use axum::Json;
use axum::Router;
use axum::http::HeaderMap;
use axum::routing::post;

async fn create(Json(_body): Json<serde_json::Value>, _headers: HeaderMap) {}

#[tokio::main]
async fn main() {
    let _app: Router = Router::new().route("/products", post(create));
}
```

```text
error[E0277]: the trait bound `fn(Json<Value>, HeaderMap) -> impl Future<Output = ()> {create}: Handler<_, _>` is not satisfied
   --> src/main.rs:10:62
    |
 10 |     let _app: Router = Router::new().route("/products", post(create));
    |                                                         ---- ^^^^^^ the trait `Handler<_, _>` is not implemented for fn item `fn(Json<Value>, HeaderMap) -> impl Future<Output = ()> {create}`
    |                                                         |
    |                                                         required by a bound introduced by this call
    |
    = note: Consider using `#[axum::debug_handler]` to improve the error message
note: required by a bound in `post`
   --> ~/.cargo/registry/axum-0.8.9\src\routing\method_routing.rs:167:16
    |
167 |             H: Handler<T, S>,
    |                ^^^^^^^^^^^^^ required by this bound in `post`
...
445 | top_level_handler_fn!(post, POST);
    | --------------------------------- in this macro invocation
    = note: this error originates in the macro `top_level_handler_fn` (in Nightly builds, run with -Z macro-backtrace for more info)
```

The message does not name the cause directly; the `#[axum::debug_handler]` attribute points at it.

## The body limit

```rust
use axum::Router;
use axum::body::{Body, Bytes};
use axum::extract::DefaultBodyLimit;
use axum::http::Request;
use axum::routing::post;
use tower::ServiceExt;

async fn upload(body: Bytes) -> String {
    format!("{} bytes", body.len())
}

#[tokio::main]
async fn main() {
    let default = Router::new().route("/upload", post(upload));
    let raised = default.clone().layer(DefaultBodyLimit::max(4 * 1024 * 1024));

    for (name, app) in [("default", default), ("raised", raised)] {
        let body = Body::from(vec![0u8; 3 * 1024 * 1024]);
        let request = Request::post("/upload").body(body).unwrap();
        let response = app.oneshot(request).await.unwrap();
        println!("{name}: {}", response.status());
    }
}
```

```text
default: 413 Payload Too Large
raised: 200 OK
```

Without configuration `Bytes`, `String`, `Json` and `Form` accept at most 2 MB. Raise the limit only for the routes that need it.

## A rejection as a value

An argument like `Result<Json<Product>, JsonRejection>` calls the handler on an error too: this is how you set your own response format.

## Related materials

- [axum, hyper and Tower](../01-axum-hyper-tower/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- [Requests and responses (Go)](../../../go-web/modules/02-requests-and-responses/overview.en.md)

## Sources

- [Extractor order](https://docs.rs/axum/0.8/axum/extract/index.html#the-order-of-extractors)
- [DefaultBodyLimit](https://docs.rs/axum/0.8/axum/extract/struct.DefaultBodyLimit.html)
