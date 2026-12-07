---
title: "Exercises: 15 · Web services"
lang: en
track: rust
kind: module
doc: exercises
slug: 15-web-services
part: 2
tags: [rust, web, http, rest-api, axum]
versions: "Rust 1.100; edition 2024; axum 0.8; tokio 1.54"
status: draft
updated: 2026-12-07
---

# Exercises: 15 · Web services

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Echo with validation

**Task:** `GET /square/{n}` returns the square, or 422 on overflow.

**Expected result:** `49` and 422.

<details><summary>Hint</summary>

`checked_mul` and `ok_or`.

</details>

<details><summary>Solution</summary>

`src/main.rs`:

```rust
use axum::extract::Path;
use axum::http::StatusCode;
use axum::{Router, body::Body, http::Request, routing::get};
use tower::ServiceExt;

async fn square(Path(n): Path<u32>) -> Result<String, StatusCode> {
    n.checked_mul(n)
        .map(|v| v.to_string())
        .ok_or(StatusCode::UNPROCESSABLE_ENTITY)
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/square/{n}", get(square));
    call(&app, "GET", "/square/7", "").await;
    call(&app, "GET", "/square/100000", "").await;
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
GET /square/7 -> 200 49
GET /square/100000 -> 422 
```

</details>

## 2. A visit counter

**Task:** a route increments an atomic counter in the state and returns it.

**Expected result:** `1`, then `2`.

<details><summary>Hint</summary>

`State<Arc<AtomicU64>>`.

</details>

<details><summary>Solution</summary>

`src/main.rs`:

```rust
use axum::extract::State;
use axum::{Router, body::Body, http::Request, routing::post};
use std::sync::Arc;
use std::sync::atomic::{AtomicU64, Ordering};
use tower::ServiceExt;

async fn visit(State(count): State<Arc<AtomicU64>>) -> String {
    (count.fetch_add(1, Ordering::Relaxed) + 1).to_string()
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/visit", post(visit))
        .with_state(Arc::new(AtomicU64::new(0)));
    call(&app, "POST", "/visit", "").await;
    call(&app, "POST", "/visit", "").await;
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
POST /visit -> 200 1
POST /visit -> 200 2
```

</details>

## 3. A response header

**Task:** a middleware adds the `x-service: learn` header to every response.

**Expected result:** `Some("learn")`.

<details><summary>Hint</summary>

`response.headers_mut().insert(...)`.

</details>

<details><summary>Solution</summary>

`src/main.rs`:

```rust
use axum::extract::Request;
use axum::http::HeaderValue;
use axum::middleware::{self, Next};
use axum::response::Response;
use axum::{Router, body::Body, routing::get};
use tower::ServiceExt;

async fn tag(request: Request, next: Next) -> Response {
    let mut response = next.run(request).await;
    response
        .headers_mut()
        .insert("x-service", HeaderValue::from_static("learn"));
    response
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/", get(|| async { "hi" }))
        .layer(middleware::from_fn(tag));
    let request = Request::builder().uri("/").body(Body::empty()).unwrap();
    let response = app.oneshot(request).await.unwrap();
    println!("{:?}", response.headers().get("x-service"));
}
```

```console
$ cargo run -q
Some("learn")
```

</details>
