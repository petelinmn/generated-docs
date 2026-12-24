---
title: "15 · Web services: basics"
lang: en
track: rust
kind: module
doc: basics
slug: 15-web-services
part: 2
tags: [rust, web, http, rest-api, axum]
versions: "Rust 1.100; edition 2024; axum 0.8; tokio 1.54"
status: draft
updated: 2026-12-24
---

# 15 · Web services: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

A service is async tasks ([module 13](../13-async-and-tokio/basics.en.md)) plus JSON ([module 14](../14-io-and-serde/basics.en.md)) plus the HTTP protocol. The `axum` library joins these parts: routes, parsing a request into types and turning values into responses. By the end of the module the reader can:

- declare routes and get path and query parameters through extractors;
- accept and return JSON and understand the codes 400, 415, 422;
- pass shared state through `State`;
- turn errors into responses and add middleware.

## The model: a reception desk

A **route** is a pair "path + method → handler". A **handler** is an async function. An **extractor** is a handler parameter that `axum` fills from the request: `Path`, `Query`, `Json`, `State`. If extraction fails the handler is not called and the client gets a 4xx error. The handler result is any type with `IntoResponse` (a string, `Json`, a pair "code + body", a `Result`). **Middleware (a layer)** wraps all handlers like a doorman at the entrance. An analogy: a clinic reception desk: it directs to offices (routes), checks documents (extractors) and issues certificates (responses).

```mermaid
flowchart LR
  C["client"] --> L["layer (middleware)"]
  L --> R["Router: path + method"]
  R --> E["extractors: Path / Query / Json / State"]
  E -->|"ok"| H["handler"]
  E -->|"fail"| X["4xx response"]
  H --> I["IntoResponse"]
  I --> L
```

## Routes and extractors

```toml
[dependencies]
axum = "0.8"
tokio = { version = "1", features = ["full"] }
serde = { version = "1", features = ["derive"] }
tower = { version = "0.5", features = ["util"] }
```

The examples below open no port: the `call` function hands a request straight to the `Router` through `oneshot` from `tower`.

`src/main.rs`:

```rust
use axum::extract::{Path, Query};
use axum::{Router, body::Body, http::Request, routing::get};
use serde::Deserialize;
use tower::ServiceExt;

#[derive(Deserialize)]
struct Search {
    q: String,
    limit: Option<u32>,
}

async fn user(Path(id): Path<u32>) -> String {
    format!("user {id}")
}

async fn search(Query(params): Query<Search>) -> String {
    format!("{} (limit {})", params.q, params.limit.unwrap_or(10))
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/health", get(|| async { "ok" }))
        .route("/users/{id}", get(user))
        .route("/search", get(search));

    call(&app, "GET", "/health", "").await;
    call(&app, "GET", "/users/7", "").await;
    call(&app, "GET", "/search?q=rust&limit=3", "").await;
    call(&app, "GET", "/users/seven", "").await;
    call(&app, "GET", "/search", "").await;
    call(&app, "GET", "/nothing", "").await;
    call(&app, "DELETE", "/health", "").await;
}

// Sends a request straight into the router: no sockets involved.
async fn call(app: &Router, method: &str, uri: &str, body: &str) {
    let mut request = Request::builder().method(method).uri(uri);
    if !body.is_empty() {
        request = request.header("content-type", "application/json");
    }
    let request = request.body(Body::from(body.to_string())).unwrap();
    let response = app.clone().oneshot(request).await.unwrap();
    let status = response.status().as_u16();
    let bytes = axum::body::to_bytes(response.into_body(), 64 * 1024)
        .await
        .unwrap();
    println!(
        "{method} {uri} -> {status} {}",
        String::from_utf8_lossy(&bytes)
    );
}
```

```console
$ cargo run -q
GET /health -> 200 ok
GET /users/7 -> 200 user 7
GET /search?q=rust&limit=3 -> 200 rust (limit 3)
GET /users/seven -> 400 Invalid URL: Cannot parse `seven` to a `u32`
GET /search -> 400 Failed to deserialize query string: missing field `q`
GET /nothing -> 404 
DELETE /health -> 405 
```

If extraction fails the handler is not called and the client gets an error.

## JSON

`src/main.rs`:

```rust
use axum::http::StatusCode;
use axum::{Json, Router, body::Body, http::Request, routing::post};
use serde::{Deserialize, Serialize};
use tower::ServiceExt;

#[derive(Deserialize)]
struct NewUser {
    name: String,
}

#[derive(Serialize)]
struct User {
    id: u32,
    name: String,
}

async fn create(Json(input): Json<NewUser>) -> (StatusCode, Json<User>) {
    let user = User {
        id: 1,
        name: input.name,
    };
    (StatusCode::CREATED, Json(user))
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/users", post(create));

    call(&app, "POST", "/users", r#"{"name":"Ann"}"#).await;
    call(&app, "POST", "/users", r#"{"name":"#).await;
    call(&app, "POST", "/users", r#"{"nick":"Ann"}"#).await;
    call(&app, "POST", "/users", "").await; // no content-type
}

// Sends a request straight into the router: no sockets involved.
async fn call(app: &Router, method: &str, uri: &str, body: &str) {
    let mut request = Request::builder().method(method).uri(uri);
    if !body.is_empty() {
        request = request.header("content-type", "application/json");
    }
    let request = request.body(Body::from(body.to_string())).unwrap();
    let response = app.clone().oneshot(request).await.unwrap();
    let status = response.status().as_u16();
    let bytes = axum::body::to_bytes(response.into_body(), 64 * 1024)
        .await
        .unwrap();
    println!(
        "{method} {uri} -> {status} {}",
        String::from_utf8_lossy(&bytes)
    );
}
```

```console
$ cargo run -q
POST /users -> 201 {"id":1,"name":"Ann"}
POST /users -> 400 Failed to parse the request body as JSON: name: EOF while parsing a value at line 1 column 8
POST /users -> 422 Failed to deserialize the JSON body into the target type: missing field `name` at line 1 column 14
POST /users -> 415 Expected request with `Content-Type: application/json`
```

400 means the body is not JSON, 422 that the JSON does not fit the type, 415 that `content-type: application/json` is missing.

## Shared state

`src/main.rs`:

```rust
use axum::extract::{Path, State};
use axum::http::StatusCode;
use axum::{Json, Router, body::Body, http::Request, routing::get};
use std::sync::{Arc, RwLock};
use tower::ServiceExt;

type Notes = Arc<RwLock<Vec<String>>>;

async fn add(State(notes): State<Notes>, text: String) -> StatusCode {
    notes.write().unwrap().push(text);
    StatusCode::CREATED
}

async fn list(State(notes): State<Notes>) -> Json<Vec<String>> {
    Json(notes.read().unwrap().clone())
}

async fn one(State(notes): State<Notes>, Path(index): Path<usize>) -> Result<String, StatusCode> {
    let notes = notes.read().unwrap();
    notes.get(index).cloned().ok_or(StatusCode::NOT_FOUND)
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/notes", get(list).post(add))
        .route("/notes/{index}", get(one))
        .with_state(Notes::default());

    call(&app, "POST", "/notes", "first").await;
    call(&app, "GET", "/notes", "").await;
    call(&app, "GET", "/notes/0", "").await;
    call(&app, "GET", "/notes/5", "").await;
}

// Sends a request straight into the router: no sockets involved.
async fn call(app: &Router, method: &str, uri: &str, body: &str) {
    let mut request = Request::builder().method(method).uri(uri);
    if !body.is_empty() {
        request = request.header("content-type", "application/json");
    }
    let request = request.body(Body::from(body.to_string())).unwrap();
    let response = app.clone().oneshot(request).await.unwrap();
    let status = response.status().as_u16();
    let bytes = axum::body::to_bytes(response.into_body(), 64 * 1024)
        .await
        .unwrap();
    println!(
        "{method} {uri} -> {status} {}",
        String::from_utf8_lossy(&bytes)
    );
}
```

```console
$ cargo run -q
POST /notes -> 201 
GET /notes -> 200 ["first"]
GET /notes/0 -> 200 first
GET /notes/5 -> 404 
```

State is cloned for every request, so it is an `Arc` or a type that is cheap to clone. Mutable data goes behind a lock that is not held across `.await`.

## Running the server

```rust
let listener = tokio::net::TcpListener::bind("127.0.0.1:3000").await?;
axum::serve(listener, app).await?;
```

The `127.0.0.1` address is reachable only from this machine; inside a container listen on `0.0.0.0`.

## A scenario: an orders API with errors and middleware

The running example needs a service that returns an order by number, answers an error with JSON and the code 404 and adds a header to every response. The dependencies are as in the section above plus `serde_json = "1"`.

```toml
[dependencies]
axum = "0.8"
tokio = { version = "1", features = ["full"] }
serde = { version = "1", features = ["derive"] }
serde_json = "1"
tower = { version = "0.5", features = ["util"] }
```

```rust
use axum::extract::{Path, State};
use axum::http::{HeaderValue, StatusCode, header};
use axum::middleware::{self, Next};
use axum::response::{IntoResponse, Response};
use axum::{Json, Router, body::Body, http::Request, routing::get};
use serde::Serialize;
use std::collections::HashMap;
use std::sync::Arc;
use tower::ServiceExt;

#[derive(Serialize, Clone)]
struct Order {
    id: u32,
    total_cents: u64,
}

type Orders = Arc<HashMap<u32, Order>>;

// One error type for all handlers; it knows how to become an HTTP response.
enum AppError {
    NotFound(u32),
}

impl IntoResponse for AppError {
    fn into_response(self) -> Response {
        match self {
            AppError::NotFound(id) => (
                StatusCode::NOT_FOUND,
                Json(serde_json::json!({ "error": format!("order {id} not found") })),
            )
                .into_response(),
        }
    }
}

async fn get_order(
    State(orders): State<Orders>,
    Path(id): Path<u32>,
) -> Result<Json<Order>, AppError> {
    orders.get(&id).cloned().map(Json).ok_or(AppError::NotFound(id))
}

// Middleware: runs around every handler.
async fn add_header(request: Request<Body>, next: Next) -> Response {
    let mut response = next.run(request).await;
    response
        .headers_mut()
        .insert("x-served-by", HeaderValue::from_static("orders-api"));
    response
}

#[tokio::main]
async fn main() {
    let orders: Orders = Arc::new(HashMap::from([(1, Order { id: 1, total_cents: 1999 })]));
    let app = Router::new()
        .route("/orders/{id}", get(get_order))
        .layer(middleware::from_fn(add_header))
        .with_state(orders);

    for uri in ["/orders/1", "/orders/2"] {
        let request = Request::builder().uri(uri).body(Body::empty()).unwrap();
        let response = app.clone().oneshot(request).await.unwrap();
        let status = response.status().as_u16();
        let served = response.headers()["x-served-by"].to_str().unwrap().to_string();
        let kind = response.headers().get(header::CONTENT_TYPE).map(|v| v.to_str().unwrap().to_string());
        let bytes = axum::body::to_bytes(response.into_body(), 64 * 1024).await.unwrap();
        println!("{uri} -> {status} {served} {kind:?} {}", String::from_utf8_lossy(&bytes));
    }
}
```

```console
$ cargo run -q
/orders/1 -> 200 orders-api Some("application/json") {"id":1,"total_cents":1999}
/orders/2 -> 404 orders-api Some("application/json") {"error":"order 2 not found"}
```

To open a real port it is enough to start the server on `0.0.0.0` inside a container and call it:

```rust
#[tokio::main]
async fn main() {
    let app = axum::Router::new().route("/health", axum::routing::get(|| async { "ok" }));
    let listener = tokio::net::TcpListener::bind("0.0.0.0:3000").await.unwrap();
    axum::serve(listener, app).await.unwrap();
}
```

```console
$ curl -si localhost:3000/health
HTTP/1.1 200 OK
content-type: text/plain; charset=utf-8
content-length: 2

ok
```

### Walkthrough

- `AppError` implements `IntoResponse` so the handler returns `Result<Json<Order>, AppError>`: success and error are turned into a response the same way. For `/orders/2` a `404` comes with the JSON `{"error": ...}`.
- `State<Orders>` is a shared immutable directory behind an `Arc`; it is cloned for every request but only the pointer is copied.
- `middleware::from_fn(add_header)` wraps all routes: the header `x-served-by` is present on both the successful and the error response.
- `.layer(...)` stands before `.with_state(...)`: the order of declaration determines what it applies to; it wraps all routes added above it.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| JSON APIs and internal services | `axum` + `tokio` + `serde` | manual HTTP parsing |
| shared configuration or a connection pool | `State` with `Arc` | global variables |
| cross-cutting behavior (logs, headers, authorization) | middleware (`layer`) | repetition in every handler |
| server-side page rendering | `axum` with a template engine | a separate frontend if there are few pages |
| a uniform error format | a custom type with `IntoResponse` | `unwrap()` in handlers |

Comparison with analogues: Close analogues: [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md), [Go `net/http`](../../../golang/modules/12-http-services/overview.en.md) and [FastAPI](../../../python/modules/19-web-fastapi/overview.en.md). In `axum` request parsing and the response are described by types and many errors (for example a JSON that does not fit the type) are found before the handler is called. The design principles of the API itself are in the [API design material](../../../system-design/modules/05-api-design/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What code does `GET /orders/abc` return in the scenario and why is the handler not called?
2. What changes if `.layer(middleware::from_fn(add_header))` is removed?
3. Why should an `RwLock` guard not be held across `.await`?

<details>
<summary>Answers</summary>

1. `400`: `Path<u32>` could not parse `abc`; the extractor returned an error and the response was built before the handler was called.
2. The responses stay the same but without the header `x-served-by`: neither successful nor error responses get it any more.
3. Another task waiting for the lock on the same thread cannot get it while the first is suspended: a deadlock is possible and the standard `RwLock` is not suitable for this case; the guard is released before `.await`.

</details>

## Summary

- Routes tie a path and method to an async handler; the handler parameters are extractors.
- A failed extractor gives 4xx without calling the handler: 400 could not parse, 415 no `content-type`, 422 the JSON does not fit the type.
- The return value is any `IntoResponse`; a custom error type turns into a uniform response.
- `State` with `Arc` holds shared data; mutable data is hidden behind a lock that is not held across `.await`.
- Middleware (`layer`) wraps routes and adds cross-cutting behavior.

**Next:** which more advanced type tools help to build such APIs more safely — static and dynamic dispatch, associated types, `newtype` — in [module 16](../16-advanced-types/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)
- [13 · Async and Tokio](../../modules/13-async-and-tokio/overview.en.md)
- [14 · I/O and serde](../../modules/14-io-and-serde/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [Go HTTP services](../../../golang/modules/12-http-services/overview.en.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.en.md)

## Sources

- [axum](https://docs.rs/axum/0.8.9/axum/)
- [axum: extractors](https://docs.rs/axum/0.8.9/axum/extract/index.html)
- [axum: middleware](https://docs.rs/axum/0.8.9/axum/middleware/index.html)
- [axum: error handling](https://docs.rs/axum/0.8.9/axum/error_handling/index.html)
- [tower::ServiceExt](https://docs.rs/tower/latest/tower/trait.ServiceExt.html)
- [axum 0.8 announcement](https://tokio.rs/blog/2025-01-01-announcing-axum-0-8-0)
