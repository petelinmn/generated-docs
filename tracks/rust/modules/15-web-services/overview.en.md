---
title: "15 · Web services"
lang: en
track: rust
kind: module
doc: overview
slug: 15-web-services
part: 2
levels: [1, 2, 3, 4]
tags: [rust, web, http, rest-api, axum]
versions: "Rust 1.100; edition 2024; axum 0.8; tokio 1.54"
status: draft
updated: 2026-12-07
---

# 15 · Web services

🌐 [Русский](overview.ru.md) · **English**

> `axum` is a web framework on top of Tokio, hyper and tower. A handler is an ordinary async function: its arguments are extracted from the request by type and its result is turned into a response.

## In short

Routes, extractors, errors, middleware and graceful shutdown were checked by running Rust 1.100.1 and axum 0.8.9.

## Key ideas

- Extractors take the request apart according to argument types.
- Only the last argument may consume the request body.
- Anything implementing `IntoResponse` can be a response.
- Shared state is passed through `State`.
- A router can be tested without a network.

## Minimal example

```toml
[dependencies]
axum = "0.8"
tokio = { version = "1", features = ["full"] }
```

```rust
use axum::{Router, routing::get};

#[tokio::main]
async fn main() {
    let app = Router::new().route("/health", get(|| async { "ok" }));
    let listener = tokio::net::TcpListener::bind("127.0.0.1:3000").await.unwrap();
    axum::serve(listener, app).await.unwrap();
}
```

## When to use and when not

| Task | Means |
|---|---|
| An HTTP API on Tokio | `axum` |
| Ready layers: tracing, CORS, compression | `tower-http` |
| An HTTP client only | `reqwest` |
| gRPC | `tonic` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | routes, extractors, JSON, state |
| [2. Advanced theory](advanced.en.md) | errors, middleware, tests, shutdown |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust 15-web-services level 5` |
| 6. Tests | not created yet — `/learn rust 15-web-services level 6` |

## Related materials

- [13 · Async and Tokio](../../modules/13-async-and-tokio/overview.en.md)
- [14 · I/O and serde](../../modules/14-io-and-serde/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [Go HTTP services](../../../golang/modules/12-http-services/overview.en.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.en.md)
- [01 · axum, hyper and Tower (Rust web)](../../../rust-web/modules/01-axum-hyper-tower/overview.en.md)
