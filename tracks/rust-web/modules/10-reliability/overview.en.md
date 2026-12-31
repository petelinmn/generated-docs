---
title: "10 · Reliability"
lang: en
track: rust-web
kind: module
doc: overview
slug: 10-reliability
part: 3
levels: [1, 2, 3, 4]
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 10 · Reliability

🌐 [Русский](overview.ru.md) · **English**

> A reliable service knows its limit: it refuses extra requests at once, slows frequent clients down, and on a restart finishes what it started.

## In short

The module covers limits of simultaneous requests, `live` and `ready` checks, rate limits, idempotent operations and the order of layers.

## Key ideas

- A queue without a limit turns an overload into a failure for everyone.
- A `503` at once is more useful than an answer in a minute.
- "Alive" and "ready" are different questions.
- A rate limit divides resources between clients.
- Repeating a request must not repeat the action.

## Minimal example

```rust
use axum::{
    BoxError, Router, body::Body, error_handling::HandleErrorLayer, http::{Request, StatusCode}, routing::get,
};
use std::time::Duration;
use tokio::task::JoinSet;
use tower::{ServiceBuilder, ServiceExt, limit::GlobalConcurrencyLimitLayer};

async fn report() -> &'static str {
    tokio::time::sleep(Duration::from_millis(100)).await;
    "report"
}

fn app() -> Router {
    let protection = ServiceBuilder::new()
        .layer(HandleErrorLayer::new(|_: BoxError| async {
            (StatusCode::SERVICE_UNAVAILABLE, [("retry-after", "1")], "busy, try again")
        }))
        .load_shed() // no free place: an error at once, no queue
        .layer(GlobalConcurrencyLimitLayer::new(2));
    Router::new()
        .route("/report", get(report))
        .layer(protection)
        .route("/health", get(|| async { "ok" })) // added later: not limited
}

#[tokio::main]
async fn main() {
    let app = app();
    let mut clients = JoinSet::new();
    for _ in 0..5 {
        let request = Request::get("/report").body(Body::empty()).unwrap();
        let service = app.clone();
        clients.spawn(async move { service.oneshot(request).await.unwrap().status().as_u16() });
    }
    let mut answers = clients.join_all().await;
    answers.sort();
    println!("{answers:?}");
}
```

```text
[200, 200, 503, 503, 503]
```

## When to use it and when not

| Threat | Protection |
|---|---|
| a burst of load | a limit of simultaneous requests |
| one client occupies everything | a rate limit by key |
| retries and double clicks | an idempotency key |
| releasing a new version | readiness and a graceful shutdown |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a limit of simultaneous requests, readiness checks, shutdown |
| [2. Advanced](advanced.en.md) | rate limits, an idempotent `POST`, layers in order |
| [3. Expert](expert.en.md) | how many requests to allow, slow clients, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 10-reliability level 5` |
| 6. Tests | not created yet — `/learn rust-web 10-reliability level 6` |

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Designing asynchronous programs](../../../rust-async/modules/12-design-patterns/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [API security](../../../application-security/modules/11-api-security/overview.en.md)
- [11 · Reliability (Go web)](../../../go-web/modules/11-reliability/overview.en.md)
