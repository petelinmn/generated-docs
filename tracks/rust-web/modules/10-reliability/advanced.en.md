---
title: "10 · Reliability: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 10-reliability
part: 3
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 10 · Reliability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A rate limit

A limit of simultaneous requests protects the service but does not divide it fairly: one script occupies all places. A **rate limit** counts the requests of each client. The "token bucket" algorithm: tokens drip at a constant speed, a request spends one, a full bucket allows a short burst.

```rust
use axum::{
    Router,
    body::Body,
    extract::{Request, State},
    http::StatusCode,
    middleware::{self, Next},
    response::{IntoResponse, Response},
    routing::get,
};
use std::collections::HashMap;
use std::sync::{Arc, Mutex};
use std::time::Instant;
use tower::ServiceExt;

struct Bucket {
    tokens: f64,
    filled: Instant,
}

#[derive(Clone)]
struct Limiter {
    size: f64,
    per_second: f64,
    buckets: Arc<Mutex<HashMap<String, Bucket>>>,
}

impl Limiter {
    /// Ok, or how many seconds to wait.
    fn take(&self, client: &str) -> Result<(), u64> {
        let mut buckets = self.buckets.lock().unwrap();
        let now = Instant::now();
        let bucket = buckets
            .entry(client.to_string())
            .or_insert(Bucket { tokens: self.size, filled: now });
        let earned = now.duration_since(bucket.filled).as_secs_f64() * self.per_second;
        bucket.tokens = (bucket.tokens + earned).min(self.size);
        bucket.filled = now;
        if bucket.tokens >= 1.0 {
            bucket.tokens -= 1.0;
            Ok(())
        } else {
            Err(((1.0 - bucket.tokens) / self.per_second).ceil() as u64)
        }
    }
}

async fn limit(State(limiter): State<Limiter>, request: Request, next: Next) -> Response {
    let key = request.headers().get("x-api-key").and_then(|value| value.to_str().ok());
    match limiter.take(key.unwrap_or("anonymous")) {
        Ok(()) => next.run(request).await,
        Err(wait) => (StatusCode::TOO_MANY_REQUESTS, [("retry-after", wait.to_string())]).into_response(),
    }
}

#[tokio::main]
async fn main() {
    let limiter = Limiter { size: 3.0, per_second: 0.5, buckets: Arc::default() };
    let app = Router::new()
        .route("/teas", get(|| async { "teas" }))
        .layer(middleware::from_fn_with_state(limiter, limit));

    for client in ["ann", "ann", "ann", "ann", "bob"] {
        let request = Request::get("/teas").header("x-api-key", client).body(Body::empty()).unwrap();
        let response = app.clone().oneshot(request).await.unwrap();
        println!("{client}: {} {:?}", response.status().as_u16(), response.headers().get("retry-after"));
    }
}
```

```text
ann: 200 None
ann: 200 None
ann: 200 None
ann: 429 Some("2")
bob: 200 None
```

Walkthrough:

- Ann spent three tokens, and a new one appears once in two seconds: `Retry-After` tells that. Bob is not affected.
- The key is a user or an API key. An IP address is worse: an office may stand behind one address, and `X-Forwarded-For` is trusted only if your own proxy sets it.
- Records of clients long gone must be removed, otherwise the map grows endlessly. The `tower_governor` crate can do it.
- With several instances each has its own counters. A shared limit is kept in [Redis](../../../redis/overview.en.md) or in the proxy.

## A repeated `POST`

```rust
use axum::{Json, Router, body::Body, extract::State, http::{HeaderMap, Request, StatusCode}, routing::post};
use std::collections::HashMap;
use std::sync::atomic::{AtomicU32, Ordering};
use std::sync::{Arc, Mutex};
use std::time::Duration;
use tokio::sync::OnceCell;
use tower::ServiceExt;

static CHARGES: AtomicU32 = AtomicU32::new(0);

type Answers = Arc<Mutex<HashMap<String, Arc<OnceCell<u32>>>>>;

async fn charge() -> u32 {
    tokio::time::sleep(Duration::from_millis(50)).await;
    CHARGES.fetch_add(1, Ordering::SeqCst) + 1 // the payment number
}

async fn pay(State(answers): State<Answers>, headers: HeaderMap) -> Result<Json<u32>, StatusCode> {
    let key = headers.get("idempotency-key").and_then(|value| value.to_str().ok());
    let key = key.ok_or(StatusCode::BAD_REQUEST)?.to_string();
    let cell = answers.lock().unwrap().entry(key).or_default().clone();
    Ok(Json(*cell.get_or_init(charge).await))
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/payments", post(pay)).with_state(Answers::default());
    let send = |key: &str| {
        let request = Request::post("/payments").header("idempotency-key", key).body(Body::empty());
        let service = app.clone();
        async move {
            let response = service.oneshot(request.unwrap()).await.unwrap();
            axum::body::to_bytes(response.into_body(), 100).await.unwrap()
        }
    };
    // a double click, then a late retry, then a new payment
    let (first, second) = tokio::join!(send("k1"), send("k1"));
    println!("{first:?} {second:?} {:?} {:?}", send("k1").await, send("k2").await);
    println!("charges: {}", CHARGES.load(Ordering::SeqCst));
}
```

```text
b"1" b"1" b"1" b"2"
charges: 2
```

Walkthrough:

- Two simultaneous clicks got one payment: the second task waited for the `OnceCell` of the first.
- The late retry returned the saved answer, and a new key created a new payment.
- In a real service the key and the answer are stored in the database in one transaction with the payment: memory is lost on a restart. A unique index on the key resolves the race between instances.
- A fingerprint of the body is stored with the key: the same key with another amount is a client error, `422`.

## The order of layers

From outside inwards: request identifier → log → catching panics → size and time limits → refusal on overload → authentication → a per-user limit → handler. Cheap refusals stand before expensive checks, and the log sees everything.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Designing asynchronous programs](../../../rust-async/modules/12-design-patterns/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [API security](../../../application-security/modules/11-api-security/overview.en.md)

## Sources

- [tower_governor](https://docs.rs/tower_governor/latest/tower_governor/)
- [RFC 6585: 429](https://www.rfc-editor.org/rfc/rfc6585#section-4)
- [Stripe: idempotent requests](https://docs.stripe.com/api/idempotent_requests)
