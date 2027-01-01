---
title: "09 · Testing a service: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 09 · Testing a service: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-state-and-configuration/basics.en.md), [module 05](../05-errors-and-validation/basics.en.md), [testing asynchronous code](../../../rust-async/modules/09-testing-async/basics.en.md) · **Time:** ~1 h

## What this module is about

A field was renamed in the "Tea Stall", and the mobile app stopped showing orders. The compiler was happy: it does not check the name of a field in JSON. By the end of the module the reader can:

- check an application with requests without a network;
- write a helper so that tests are readable;
- replace the bank and the supplier.

## Model: checking the till before opening

A till is checked before the shop opens: an employee walks up as a customer, pays and gets a receipt. No street with passers-by is needed: it is enough to approach the till from inside. It is the same here: a request is fed right into the application, bypassing the network.

```mermaid
flowchart LR
  T[test] -->|Request| A["app(): layers, router, handlers"]
  A -->|Response| T
  A --> F[fake bank]
  M[main] -->|TcpListener| A
```

## Setup

```bash
cargo add --dev tower --features util
cargo add --dev http-body-util
cargo add serde_json
```

The application is built in a function in `lib.rs`, and the port and settings stay in `main.rs`. Otherwise a test has nothing to call.

## Requests without a network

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

Walkthrough:

- `app()` builds the application with a **new** state. So tests do not see each other's orders and run in parallel.
- `oneshot` of `tower::ServiceExt` takes a request and gives a response. It consumes the service, hence `clone`; the state inside is shared because it lies in an `Arc`.
- The helper `send` hides building a request. The scenario remains in the test.
- Both success and refusal are checked. For a client 404 and 400 are just as much a part of the contract.

## Replacing the bank

```rust
use async_trait::async_trait;
use axum::{Router, extract::{Path, State}, http::StatusCode, routing::post};
use std::sync::Arc;

#[async_trait]
trait Bank: Send + Sync {
    async fn charge(&self, amount: u32) -> Result<(), String>;
}

async fn pay(State(bank): State<Arc<dyn Bank>>, Path(amount): Path<u32>) -> StatusCode {
    match bank.charge(amount).await {
        Ok(()) => StatusCode::NO_CONTENT,
        Err(_) => StatusCode::BAD_GATEWAY,
    }
}

fn app(bank: Arc<dyn Bank>) -> Router {
    Router::new().route("/pay/{amount}", post(pay)).with_state(bank)
}

#[cfg(test)]
mod tests {
    use super::*;
    use axum::{body::Body, http::Request};
    use std::sync::Mutex;
    use tower::ServiceExt;

    #[derive(Default)]
    struct FakeBank {
        charged: Mutex<Vec<u32>>,
        broken: bool,
    }

    #[async_trait]
    impl Bank for FakeBank {
        async fn charge(&self, amount: u32) -> Result<(), String> {
            if self.broken {
                return Err("no connection".into());
            }
            self.charged.lock().unwrap().push(amount);
            Ok(())
        }
    }

    async fn pay_450(bank: Arc<FakeBank>) -> StatusCode {
        let request = Request::post("/pay/450").body(Body::empty()).unwrap();
        app(bank).oneshot(request).await.unwrap().status()
    }

    #[tokio::test]
    async fn the_bank_gets_the_amount() {
        let bank = Arc::new(FakeBank::default());
        assert_eq!(pay_450(bank.clone()).await, StatusCode::NO_CONTENT);
        assert_eq!(*bank.charged.lock().unwrap(), [450]);
    }

    #[tokio::test]
    async fn a_broken_bank_is_502() {
        let bank = Arc::new(FakeBank { broken: true, ..Default::default() });
        assert_eq!(pay_450(bank).await, StatusCode::BAD_GATEWAY);
    }
}
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Walkthrough:

- The handler knows the trait `Bank` and not a particular client. [Module 04](../04-state-and-configuration/advanced.en.md) showed how to pass it in the state.
- The fake remembers calls and can break: a failure of a real bank cannot be ordered.
- The bank client itself is checked separately, [with an HTTP stub](../08-http-client/advanced.en.md).

## When to use

| Criterion | `#[test]` | `oneshot` | a real server |
|---|---|---|---|
| speed | microseconds | fractions of a millisecond | milliseconds |
| sees routes and layers | no | yes | yes |
| sees the network and shutdown | no | no | yes |
| share in the suite | large | large | a few |

Analogues: `WebApplicationFactory` in [ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md), `TestClient` in [FastAPI](../../../fastapi/overview.en.md), `httptest` in [Go](../../../go-web/overview.en.md).

## Try it yourself

<details>
<summary>Remove `content-type` from the helper. What does creating an order return?</summary>


`415 Unsupported Media Type`: the `Json` extractor requires the header.


</details>

<details>
<summary>Make the state a global variable. What happens to the tests?</summary>


They start influencing each other, and order numbers become random.


</details>

## Beginner mistakes

- ❌ Calling a handler as a function → ✅ `oneshot`: the path, extractors and layers are checked.
- ❌ Comparing only the status → ✅ the body too.
- ❌ A real bank in tests → ✅ a fake.

## Summary

- An application is a function from a request to a response, and a test uses that.
- Building the application is separated from running it.
- External systems are passed from outside.

**Next:** how a service survives overload and a restart: [module 10](../10-reliability/overview.en.md).

## Related materials

- [HTTP client](../08-http-client/overview.en.md)
- [Testing asynchronous code](../../../rust-async/modules/09-testing-async/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)
- [Integration tests in ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md)

## Sources

- [axum: testing example](https://github.com/tokio-rs/axum/blob/main/examples/testing/src/main.rs)
- [ServiceExt::oneshot](https://docs.rs/tower/0.5/tower/trait.ServiceExt.html#method.oneshot)
