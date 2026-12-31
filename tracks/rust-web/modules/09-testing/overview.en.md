---
title: "09 · Testing a service"
lang: en
track: rust-web
kind: module
doc: overview
slug: 09-testing
part: 2
levels: [1, 2, 3, 4]
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 09 · Testing a service

🌐 [Русский](overview.ru.md) · **English**

> An axum application is a Tower service: a function from a request to a response. So it is checked as a whole, with all layers and routes, without opening a port.

## In short

The module shows tests through `oneshot`, helpers, replacing external systems, a real server on a free port and checking the contract.

## Key ideas

- The application is built by the function `app(…)`, shared by `main` and tests.
- `oneshot` sends one request without a network.
- An external system is passed from outside and replaced.
- A test checks what the client sees: the status, headers, JSON.
- A real socket is needed for the client address, shutdown, WebSocket.

## Minimal example

```rust
use axum::{
    Json, Router,
    body::Body,
    extract::{Path, State},
    http::{Request, StatusCode},
    routing::{get, post},
};
use http_body_util::BodyExt;
use serde_json::{Value, json};
use std::sync::{Arc, Mutex};
use tower::ServiceExt;

type Orders = Arc<Mutex<Vec<Value>>>;

async fn create(State(orders): State<Orders>, Json(mut order): Json<Value>) -> (StatusCode, Json<Value>) {
    let mut orders = orders.lock().unwrap();
    order["id"] = json!(orders.len() + 1);
    orders.push(order.clone());
    (StatusCode::CREATED, Json(order))
}

async fn show(State(orders): State<Orders>, Path(id): Path<usize>) -> Result<Json<Value>, StatusCode> {
    let orders = orders.lock().unwrap();
    orders.get(id.wrapping_sub(1)).cloned().map(Json).ok_or(StatusCode::NOT_FOUND)
}

// The whole application is built by one function: main and tests share it.
pub fn app() -> Router {
    Router::new()
        .route("/orders", post(create))
        .route("/orders/{id}", get(show))
        .with_state(Orders::default())
}

#[cfg(test)]
mod tests {
    use super::*;

    async fn send(app: &Router, method: &str, path: &str, body: Value) -> (StatusCode, Value) {
        let request = Request::builder()
            .method(method)
            .uri(path)
            .header("content-type", "application/json")
            .body(Body::from(body.to_string()))
            .unwrap();
        let response = app.clone().oneshot(request).await.unwrap();
        let status = response.status();
        let bytes = response.into_body().collect().await.unwrap().to_bytes();
        (status, serde_json::from_slice(&bytes).unwrap_or(Value::Null))
    }

    #[tokio::test]
    async fn a_created_order_can_be_read() {
        let app = app();
        let (status, order) = send(&app, "POST", "/orders", json!({"tea": "sencha"})).await;
        assert_eq!(status, StatusCode::CREATED);

        let (status, found) = send(&app, "GET", &format!("/orders/{}", order["id"]), Value::Null).await;
        assert_eq!(status, StatusCode::OK);
        assert_eq!(found["tea"], "sencha");
    }

    #[tokio::test]
    async fn a_missing_order_is_404() {
        assert_eq!(send(&app(), "GET", "/orders/7", Value::Null).await.0, StatusCode::NOT_FOUND);
    }

    #[tokio::test]
    async fn broken_json_is_rejected() {
        let request = Request::post("/orders")
            .header("content-type", "application/json")
            .body(Body::from("{"))
            .unwrap();
        let response = app().oneshot(request).await.unwrap();
        assert_eq!(response.status(), StatusCode::BAD_REQUEST);
    }
}
```

```text
running 3 tests
...
test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

## When to use it and when not

| What is checked | The way |
|---|---|
| computing a discount | an ordinary `#[test]` without HTTP |
| a route, extractors, errors, middleware | `oneshot` |
| shutdown, the client address, WebSocket | a server on port 0 |
| database queries | a real database |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | checking routes with `oneshot`, helpers, replacing dependencies |
| [2. Advanced](advanced.en.md) | a real server on a free port, middleware, the contract |
| [3. Expert](expert.en.md) | what to check, isolation, speed, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 09-testing level 5` |
| 6. Tests | not created yet — `/learn rust-web 09-testing level 6` |

## Related materials

- [HTTP client](../08-http-client/overview.en.md)
- [Testing asynchronous code](../../../rust-async/modules/09-testing-async/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)
- [Integration tests in ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md)
- [08 · Testing code with a database (Rust databases)](../../../rust-databases/modules/08-testing/overview.en.md)
- [09 · Testing (Go web)](../../../go-web/modules/09-testing/overview.en.md)
