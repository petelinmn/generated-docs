---
title: "15 · Веб-сервисы: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 15-web-services
part: 2
tags: [rust, web, http, rest-api, axum]
versions: "Rust 1.100; edition 2024; axum 0.8; tokio 1.54"
status: draft
updated: 2026-12-08
---

# 15 · Веб-сервисы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Маршруты, экстракторы, JSON и состояние.

## Маршруты и извлекатели

```toml
[dependencies]
axum = "0.8"
tokio = { version = "1", features = ["full"] }
serde = { version = "1", features = ["derive"] }
tower = { version = "0.5", features = ["util"] }
```

Примеры ниже не открывают порт: функция `call` передаёт запрос прямо в `Router` через `oneshot` из `tower`.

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

Если извлечь данные не удалось, обработчик не вызывается и клиент получает ошибку.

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

400 — тело не является JSON, 422 — JSON не подходит под тип, 415 — не указан `content-type: application/json`.

## Общее состояние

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

Состояние клонируется для каждого запроса, поэтому это `Arc` или тип, дёшево клонируемый внутри. Изменяемые данные закрывают блокировкой и не держат её через `.await`.

## Запуск сервера

```rust
let listener = tokio::net::TcpListener::bind("127.0.0.1:3000").await?;
axum::serve(listener, app).await?;
```

Адрес `127.0.0.1` доступен только с этой машины; в контейнере слушают `0.0.0.0`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [13 · Async и Tokio](../../modules/13-async-and-tokio/overview.ru.md)
- [14 · Ввод-вывод и serde](../../modules/14-io-and-serde/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- [HTTP-сервисы в Go](../../../golang/modules/12-http-services/overview.ru.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md)

## Источники

- [axum](https://docs.rs/axum/0.8.9/axum/)
- [axum: extractors](https://docs.rs/axum/0.8.9/axum/extract/index.html)
- [axum: middleware](https://docs.rs/axum/0.8.9/axum/middleware/index.html)
- [axum: error handling](https://docs.rs/axum/0.8.9/axum/error_handling/index.html)
- [tower::ServiceExt](https://docs.rs/tower/latest/tower/trait.ServiceExt.html)
- [axum 0.8 announcement](https://tokio.rs/blog/2025-01-01-announcing-axum-0-8-0)
