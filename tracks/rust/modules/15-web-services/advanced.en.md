---
title: "15 · Web services: advanced"
lang: en
track: rust
kind: module
doc: advanced
slug: 15-web-services
part: 2
tags: [rust, web, http, rest-api, axum]
versions: "Rust 1.100; edition 2024; axum 0.8; tokio 1.54"
status: draft
updated: 2026-12-08
---

# 15 · Web services: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Errors, middleware, custom extractors and shutdown.

## Application errors

`src/main.rs`:

```rust
use axum::extract::Path;
use axum::http::StatusCode;
use axum::response::{IntoResponse, Response};
use axum::{Json, Router, body::Body, http::Request, routing::get};
use serde_json::json;
use tower::ServiceExt;

enum ApiError {
    NotFound,
    BadAge(std::num::ParseIntError),
    Internal(String),
}

impl IntoResponse for ApiError {
    fn into_response(self) -> Response {
        let (status, message) = match self {
            ApiError::NotFound => (StatusCode::NOT_FOUND, "not found".to_string()),
            ApiError::BadAge(e) => (StatusCode::BAD_REQUEST, e.to_string()),
            ApiError::Internal(details) => {
                eprintln!("internal error: {details}"); // log it, do not leak it
                (StatusCode::INTERNAL_SERVER_ERROR, "internal error".into())
            }
        };
        (status, Json(json!({ "error": message }))).into_response()
    }
}

impl From<std::num::ParseIntError> for ApiError {
    fn from(e: std::num::ParseIntError) -> Self {
        ApiError::BadAge(e)
    }
}

async fn age(Path(raw): Path<String>) -> Result<String, ApiError> {
    if raw == "nobody" {
        return Err(ApiError::NotFound);
    }
    if raw == "crash" {
        return Err(ApiError::Internal("database password rejected".into()));
    }
    let age: u8 = raw.parse()?; // converted through From
    Ok(format!("age {age}"))
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/age/{raw}", get(age));

    call(&app, "GET", "/age/30", "").await;
    call(&app, "GET", "/age/abc", "").await;
    call(&app, "GET", "/age/nobody", "").await;
    call(&app, "GET", "/age/crash", "").await;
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
GET /age/30 -> 200 age 30
GET /age/abc -> 400 {"error":"invalid digit found in string"}
GET /age/nobody -> 404 {"error":"not found"}
GET /age/crash -> 500 {"error":"internal error"}
internal error: database password rejected
```

A single error type with `IntoResponse` and `From` lets handlers be written with `?`.

## Middleware

`src/main.rs`:

```rust
use axum::extract::Request;
use axum::middleware::{self, Next};
use axum::response::Response;
use axum::{Router, body::Body, routing::get};
use tower::ServiceExt;

async fn outer(request: Request, next: Next) -> Response {
    println!("  outer: before");
    let response = next.run(request).await;
    println!("  outer: after");
    response
}

async fn inner(request: Request, next: Next) -> Response {
    println!("  inner: before");
    let response = next.run(request).await;
    println!("  inner: after");
    response
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/covered", get(|| async { "covered" }))
        .layer(middleware::from_fn(inner))
        .layer(middleware::from_fn(outer)) // added last, runs first
        .route("/open", get(|| async { "open" })); // added after the layers

    call(&app, "GET", "/covered", "").await;
    call(&app, "GET", "/open", "").await;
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
  outer: before
  inner: before
  inner: after
  outer: after
GET /covered -> 200 covered
GET /open -> 200 open
```

A layer covers only the routes added before it. With `.layer(a).layer(b)` a request passes through `b` first. `tower::ServiceBuilder` applies layers top to bottom.

## A custom extractor and a timeout

`src/main.rs`:

```rust
use axum::extract::{FromRequestParts, Request};
use axum::http::{StatusCode, request::Parts};
use axum::middleware::{self, Next};
use axum::response::{IntoResponse, Response};
use axum::{Router, body::Body, routing::get};
use std::time::Duration;
use tower::ServiceExt;

struct ApiKey(String);

impl<S: Send + Sync> FromRequestParts<S> for ApiKey {
    type Rejection = StatusCode;

    async fn from_request_parts(parts: &mut Parts, _: &S) -> Result<Self, StatusCode> {
        match parts.headers.get("x-api-key").and_then(|v| v.to_str().ok()) {
            Some(key) => Ok(ApiKey(key.to_string())),
            None => Err(StatusCode::UNAUTHORIZED),
        }
    }
}

async fn deadline(request: Request, next: Next) -> Response {
    match tokio::time::timeout(Duration::from_millis(50), next.run(request)).await {
        Ok(response) => response,
        Err(_) => StatusCode::GATEWAY_TIMEOUT.into_response(),
    }
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/me", get(|ApiKey(key): ApiKey| async move { key }))
        .route(
            "/slow",
            get(|| async {
                tokio::time::sleep(Duration::from_secs(5)).await;
                "late"
            }),
        )
        .layer(middleware::from_fn(deadline));

    call(&app, "GET", "/me", "").await;
    call(&app, "GET", "/slow", "").await;

    let request = Request::builder()
        .uri("/me")
        .header("x-api-key", "demo-key")
        .body(Body::empty())
        .unwrap();
    let response = app.clone().oneshot(request).await.unwrap();
    println!("with a key -> {}", response.status().as_u16());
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
GET /me -> 401 
GET /slow -> 504 
with a key -> 200
```

This shows the mechanism, not key checking: real authentication verifies against a store and compares without leaking timing.

## Graceful shutdown

`src/main.rs`:

```rust
use axum::{Router, routing::get};
use std::time::Duration;
use tokio::io::{AsyncReadExt, AsyncWriteExt};
use tokio::net::{TcpListener, TcpStream};
use tokio::sync::oneshot;
use tokio::time::sleep;

#[tokio::main]
async fn main() -> std::io::Result<()> {
    let app = Router::new().route(
        "/slow",
        get(|| async {
            sleep(Duration::from_millis(200)).await;
            "finished"
        }),
    );
    let listener = TcpListener::bind("127.0.0.1:0").await?; // any free port
    let address = listener.local_addr()?;
    let (stop, stopped) = oneshot::channel::<()>();
    let server = tokio::spawn(async move {
        axum::serve(listener, app)
            .with_graceful_shutdown(async {
                let _ = stopped.await;
            })
            .await
    });

    let mut client = TcpStream::connect(address).await?;
    client
        .write_all(b"GET /slow HTTP/1.1\r\nHost: x\r\nConnection: close\r\n\r\n")
        .await?;
    sleep(Duration::from_millis(50)).await;
    stop.send(()).unwrap(); // while the request is still in flight
    println!("shutdown requested");

    let mut response = String::new();
    client.read_to_string(&mut response).await?;
    println!("{}", response.lines().next().unwrap_or(""));
    println!("{}", response.lines().last().unwrap_or(""));
    server.await??;
    println!("server stopped");
    println!("refused: {}", TcpStream::connect(address).await.is_err());
    Ok(())
}
```

```console
$ cargo run -q
shutdown requested
HTTP/1.1 200 OK
finished
server stopped
refused: true
```

The request already running got its response, and new connections are no longer accepted. A real service awaits `tokio::signal::ctrl_c()` and SIGTERM instead of a channel.

## Nested routes

`src/main.rs`:

```rust
use axum::http::{StatusCode, Uri};
use axum::{Router, body::Body, http::Request, routing::get};
use tower::ServiceExt;

#[tokio::main]
async fn main() {
    let api = Router::new()
        .route("/users", get(|uri: Uri| async move { uri.to_string() }))
        .route(
            "/files/{*path}",
            get(|uri: Uri| async move { uri.to_string() }),
        );
    let app = Router::new()
        .nest("/api/v1", api)
        .fallback(|| async { (StatusCode::NOT_FOUND, "custom 404") });

    call(&app, "GET", "/api/v1/users", "").await;
    call(&app, "GET", "/api/v1/files/a/b.txt", "").await;
    call(&app, "GET", "/api/v1/users/", "").await;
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
GET /api/v1/users -> 200 /users
GET /api/v1/files/a/b.txt -> 200 /files/a/b.txt
GET /api/v1/users/ -> 404 custom 404
```

Inside a nested router the `Uri` arrives without the prefix; a trailing slash makes a different path.

## Related materials

- [Expert theory](expert.en.md)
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
