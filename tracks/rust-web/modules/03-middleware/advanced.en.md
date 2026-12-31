---
title: "03 · Middleware: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 03-middleware
part: 1
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# 03 · Middleware: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Ready tower-http layers

```bash
cargo add tower-http --features timeout,limit,request-id
```

```rust
use axum::Router;
use axum::body::{Body, Bytes};
use axum::extract::Request;
use axum::http::StatusCode;
use axum::routing::{get, post};
use std::time::Duration;
use tower::{ServiceBuilder, ServiceExt};
use tower_http::limit::RequestBodyLimitLayer;
use tower_http::request_id::{MakeRequestId, PropagateRequestIdLayer, RequestId, SetRequestIdLayer};
use tower_http::timeout::TimeoutLayer;

#[derive(Clone)]
struct Fixed;

impl MakeRequestId for Fixed {
    fn make_request_id<B>(&mut self, _request: &axum::http::Request<B>) -> Option<RequestId> {
        Some(RequestId::new("req-1".parse().unwrap()))
    }
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/slow", get(|| async { tokio::time::sleep(Duration::from_secs(5)).await }))
        .route("/upload", post(|body: Bytes| async move { body.len().to_string() }))
        .layer(
            ServiceBuilder::new()
                .layer(SetRequestIdLayer::x_request_id(Fixed))
                .layer(PropagateRequestIdLayer::x_request_id())
                .layer(TimeoutLayer::with_status_code(StatusCode::GATEWAY_TIMEOUT, Duration::from_millis(50)))
                .layer(RequestBodyLimitLayer::new(10)),
        );

    let requests = [
        Request::get("/slow").body(Body::empty()).unwrap(),
        Request::post("/upload").body(Body::from("sencha")).unwrap(),
        Request::post("/upload").body(Body::from("a very long order")).unwrap(),
    ];
    for request in requests {
        let path = request.uri().path().to_string();
        let response = app.clone().oneshot(request).await.unwrap();
        let id = response.headers()["x-request-id"].to_str().unwrap();
        println!("{path} -> {} {id}", response.status().as_u16());
    }
}
```

```text
/slow -> 504 req-1
/upload -> 200 req-1
/upload -> 413 req-1
```

- A request identifier is assigned and returned to the client; here it is constant, a service usually takes `MakeRequestUuid`.
- The slow handler was cut off by the timeout: its future is dropped.
- `RequestBodyLimitLayer` rejects a too large body with 413.

The timeout layer is inside the identifier layers, so the 504 response got the header too.

## What else there is

| Layer | Purpose |
|---|---|
| `TraceLayer` | `tracing` records about requests |
| `CompressionLayer` | response compression |
| `CorsLayer` | CORS headers |
| `CatchPanicLayer` | a panic into a 500 response |

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [axum, hyper and Tower](../01-axum-hyper-tower/overview.en.md)
- [Middleware (Go)](../../../go-web/modules/03-middleware/overview.en.md)
- [Errors and middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)

## Sources

- [tower-http](https://docs.rs/tower-http/0.7/tower_http/)
- [TimeoutLayer](https://docs.rs/tower-http/0.7/tower_http/timeout/struct.TimeoutLayer.html)
