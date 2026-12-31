---
title: "05 · Errors and input validation: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 05-errors-and-validation
part: 2
tags: [rust, axum, error-handling, validation, problem-details]
versions: "Rust 1.101, axum 0.8, garde 0.23"
status: draft
updated: 2026-12-31
---

# 05 · Errors and input validation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-state-and-configuration/basics.en.md), [errors in Rust](../../../rust/modules/05-error-handling/basics.en.md) · **Time:** ~1 h

## What this module is about

A "Tea Stall" customer asks for a tea that does not exist, and the database is temporarily down. These are different troubles: the first one the client can fix, the second only the service team. By the end of the module the reader can:

- describe application errors with one type;
- use `?` in handlers;
- answer so that the client understands the reason and internal details do not leak.

## Model: a waiter between the hall and the kitchen

The kitchen tells the waiter: "the stove burnt out". The guest hears: "sorry, not today", and the reason goes into the log. If the guest ordered something not on the menu, the waiter says exactly that. The waiter's role is played by **`IntoResponse`**, a trait that turns a value into an HTTP response.

```mermaid
flowchart LR
  H[handler] -->|Ok| R[200 + JSON]
  H -->|Err AppError| I[into_response]
  I -->|client can fix| C[4xx + reason]
  I -->|our fault| S[500 + general text]
  I --> L[(log: details)]
```

## Setup

The project of [module 01](../01-axum-hyper-tower/basics.en.md) and crates: `cargo add thiserror anyhow serde_json http-body-util` and `cargo add tower --features util`. `oneshot` sends a request to the application without a network.

## One error type

```rust
use axum::{
    Json, Router,
    body::Body,
    extract::Path,
    http::{Request, StatusCode},
    response::{IntoResponse, Response},
    routing::get,
};
use http_body_util::BodyExt;
use serde_json::json;
use tower::ServiceExt;

#[derive(Debug, thiserror::Error)]
enum AppError {
    #[error("no tea with id {0}")]
    NotFound(u64),
    #[error(transparent)]
    Internal(#[from] anyhow::Error),
}

impl IntoResponse for AppError {
    fn into_response(self) -> Response {
        let (status, message) = match &self {
            AppError::NotFound(_) => (StatusCode::NOT_FOUND, self.to_string()),
            AppError::Internal(error) => {
                eprintln!("log: {error:#}"); // the details stay on the server
                (StatusCode::INTERNAL_SERVER_ERROR, "internal error".to_string())
            }
        };
        (status, Json(json!({ "error": message }))).into_response()
    }
}

fn load(id: u64) -> anyhow::Result<Option<&'static str>> {
    match id {
        1 => Ok(Some("Sencha")),
        2 => anyhow::bail!("connection to db-prod-3 refused"),
        _ => Ok(None),
    }
}

async fn show(Path(id): Path<u64>) -> Result<Json<serde_json::Value>, AppError> {
    let name = load(id)?.ok_or(AppError::NotFound(id))?;
    Ok(Json(json!({ "id": id, "name": name })))
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let app = Router::new().route("/teas/{id}", get(show));
    for id in [1, 2, 3] {
        let request = Request::get(format!("/teas/{id}")).body(Body::empty())?;
        let response = app.clone().oneshot(request).await?;
        let status = response.status();
        let body = response.into_body().collect().await?.to_bytes();
        println!("{status}: {}", String::from_utf8_lossy(&body));
    }
    Ok(())
}
```

```text
200 OK: {"id":1,"name":"Sencha"}
500 Internal Server Error: {"error":"internal error"}
404 Not Found: {"error":"no tea with id 3"}
```

The `log:` line goes to the error stream, so it is not shown here.

Walkthrough:

- `load(id)?` returns an `anyhow::Error`, and `#[from]` turns it into `AppError::Internal`.
- `ok_or(AppError::NotFound(id))?` makes a 404 error out of a missing row.
- The client did not see the address `db-prod-3`: the `Internal` branch answers with a general text. Such details help an attacker and give nothing to a customer.
- `thiserror` creates the error text from the `#[error]` attribute.

## Why not every error can be returned

```rust
use axum::{Router, routing::get};

async fn show() -> Result<String, std::io::Error> {
    std::fs::read_to_string("menu.txt")
}

#[tokio::main]
async fn main() {
    let app: Router = Router::new().route("/", get(show));
    let listener = tokio::net::TcpListener::bind("127.0.0.1:0").await.unwrap();
    axum::serve(listener, app).await.unwrap();
}
```

```text
error[E0277]: the trait bound `fn() -> impl Future<Output = Result<String, std::io::Error>> {show}: Handler<_, _>` is not satisfied
   --> src/main.rs:9:52
    |
  9 |     let app: Router = Router::new().route("/", get(show));
    |                                                --- ^^^^ the trait `Handler<_, _>` is not implemented for fn item `fn() -> impl Future<Output = Result<String, std::io::Error>> {show}`
    |                                                |
    |                                                required by a bound introduced by this call
    |
    = note: Consider using `#[axum::debug_handler]` to improve the error message
note: required by a bound in `axum::routing::get`
   --> ~/.cargo/registry/axum-0.8.9\src\routing\method_routing.rs:167:16
    |
```

`std::io::Error` does not know which code to answer with, and axum does not decide for you. The start of the message is shown: the point is that the function does not fit the `Handler` trait.

## What axum answers by itself

```rust
use axum::{Json, Router, body::Body, http::Request, routing::post};
use http_body_util::BodyExt;
use serde::Deserialize;
use tower::ServiceExt;

#[derive(Deserialize)]
struct NewOrder {
    tea: String,
    quantity: u32,
}

async fn create(Json(order): Json<NewOrder>) -> String {
    format!("{} x{}", order.tea, order.quantity)
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let app = Router::new().route("/orders", post(create));
    for body in [r#"{"tea":"Sencha","quantity":0}"#, r#"{"tea":"Sencha"}"#, "{"] {
        let request = Request::post("/orders")
            .header("content-type", "application/json")
            .body(Body::from(body))?;
        let response = app.clone().oneshot(request).await?;
        let status = response.status();
        let text = response.into_body().collect().await?.to_bytes();
        println!("{status}: {}", String::from_utf8_lossy(&text));
    }
    Ok(())
}
```

```text
200 OK: Sencha x0
422 Unprocessable Entity: Failed to deserialize the JSON body into the target type: missing field `quantity` at line 1 column 16
400 Bad Request: Failed to parse the request body as JSON: EOF while parsing an object at line 1 column 1
```

- A quantity of `0` passed: the type `u32` allows it, and no rules were set.
- A missing field gives `422`, syntactically wrong JSON gives `400`. These answers are created by the [extractor](../02-extractors-and-responses/basics.en.md) before the handler is called.
- Refusals come as plain text, application errors as JSON. That is awkward for the client; the [advanced part](advanced.en.md) builds one format.

## When to use

| Return type | Pros | Cons |
|---|---|---|
| `Result<T, StatusCode>` | short | the client does not know the reason |
| `Result<T, (StatusCode, String)>` | has a text | format and codes are scattered over handlers |
| `Result<T, AppError>` | one place, an exhaustive `match` | a separate type |

## Try it yourself

<details>
<summary>Add a `SoldOut` variant with code 409. Where does the code have to change?</summary>


In the enum and in the `match`: the compiler does not let an unhandled variant through.


</details>

<details>
<summary>Return `self.to_string()` in the `Internal` branch. What does the client see?</summary>


`connection to db-prod-3 refused`, an internal server name.


</details>

## Beginner mistakes

- ❌ `unwrap()` in a handler → ✅ `?` and an error type.
- ❌ A 200 answer with an `error` field → ✅ a status code that fits the meaning.
- ❌ The text of an internal error in the answer → ✅ a general text and a log record.

## Summary

- `AppError` with `IntoResponse` keeps the answer rules in one place.
- `?` works thanks to `From`.
- Separate what the client fixes from what you fix.
- A type checks the form of data but not its meaning.

**Next:** who exactly sent the request: [module 06](../06-authentication/overview.en.md).

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [State and configuration](../04-state-and-configuration/overview.en.md)
- [Error handling (Rust)](../../../rust/modules/05-error-handling/overview.en.md)
- [Validation and errors (Go)](../../../go-web/modules/05-validation-and-errors/overview.en.md)
- [Errors and middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)

## Sources

- [axum: error handling](https://docs.rs/axum/0.8/axum/error_handling/index.html)
- [IntoResponse](https://docs.rs/axum/0.8/axum/response/trait.IntoResponse.html)
- [thiserror](https://docs.rs/thiserror/2/thiserror/)
