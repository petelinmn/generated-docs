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
updated: 2026-12-24
---

# 15 · Веб-сервисы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Сервис — это асинхронные задачи ([модуль 13](../13-async-and-tokio/basics.ru.md)) плюс JSON ([модуль 14](../14-io-and-serde/basics.ru.md)) плюс протокол HTTP. Библиотека `axum` соединяет эти части: маршруты, разбор запроса в типы и превращение значений в ответы. К концу модуля читатель умеет:

- объявлять маршруты и получать параметры пути и строки запроса через extractors;
- принимать и отдавать JSON и понимать коды 400, 415, 422;
- передавать общее состояние через `State`;
- превращать ошибки в ответы и добавлять middleware.

## Модель: регистратура

**Маршрут (route)** — пара «путь + метод → обработчик». **Обработчик (handler)** — асинхронная функция. **Extractor** — параметр обработчика, который `axum` заполняет из запроса: `Path`, `Query`, `Json`, `State`. Если извлечь не удалось, обработчик не вызывается, и клиент получает ошибку 4xx. Результат обработчика — любой тип с `IntoResponse` (строка, `Json`, пара «код + тело», `Result`). **Middleware (слой)** оборачивает все обработчики как вахтёр на входе. Аналогия: регистратура поликлиники: направляет по кабинетам (маршруты), проверяет документы (extractors) и выдаёт справки (ответы).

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

## Сценарий: API заказов с ошибками и middleware

Для сквозного примера нужен сервис, который отдаёт заказ по номеру, на ошибку отвечает JSON с кодом 404 и добавляет заголовок во все ответы. Зависимости — как в разделе выше плюс `serde_json = "1"`.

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

Чтобы открыть настоящий порт, достаточно запустить сервер на `0.0.0.0` внутри контейнера и обратиться к нему:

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

### Разбор

- `AppError` реализует `IntoResponse`, поэтому обработчик возвращает `Result<Json<Order>, AppError>`: успех и ошибка превращаются в ответ одинаково. Для `/orders/2` приходит `404` с JSON `{"error": ...}`.
- `State<Orders>` — общий неизменяемый справочник за `Arc`; он клонируется для каждого запроса, но копируется только указатель.
- `middleware::from_fn(add_header)` оборачивает все маршруты: заголовок `x-served-by` есть и у успешного, и у ошибочного ответа.
- `.layer(...)` стоит до `.with_state(...)`: порядок объявления определяет, к чему применяется слой — он обернёт все маршруты, добавленные выше.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| JSON API и внутренние сервисы | `axum` + `tokio` + `serde` | ручной разбор HTTP |
| общая конфигурация или пул соединений | `State` с `Arc` | глобальные переменные |
| сквозное поведение (логи, заголовки, авторизация) | middleware (`layer`) | повтор в каждом обработчике |
| сервер-рендеринг страниц | `axum` с шаблонизатором | отдельный фронтенд, если страниц мало |
| единый формат ошибок | собственный тип с `IntoResponse` | `unwrap()` в обработчиках |

Сравнение с аналогами: Близкие аналоги: [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md), [Go `net/http`](../../../golang/modules/12-http-services/overview.ru.md) и [FastAPI](../../../python/modules/19-web-fastapi/overview.ru.md). В `axum` разбор запроса и ответ описаны типами, и многие ошибки (например, несоответствие JSON типу) обнаруживаются до вызова обработчика. Принципы проектирования самого API — в [материале о проектировании API](../../../system-design/modules/05-api-design/overview.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Какой код вернёт `GET /orders/abc` в сценарии и почему обработчик не вызывается?
2. Что изменится, если убрать `.layer(middleware::from_fn(add_header))`?
3. Почему блокировку `RwLock` не следует держать через `.await`?

<details>
<summary>Ответы</summary>

1. `400`: `Path<u32>` не смог разобрать `abc`; extractor вернул ошибку, и ответ сформирован до вызова обработчика.
2. Ответы останутся прежними, но без заголовка `x-served-by`: ни успешные, ни ошибочные ответы его больше не получат.
3. Другая задача, ждущая замок на том же потоке, не сможет его получить, пока первая приостановлена: возможна взаимоблокировка, а стандартный `RwLock` не пригоден для такого случая; блокировку отпускают до `.await`.

</details>

## Итоги

- Маршруты связывают путь и метод с асинхронным обработчиком; параметры обработчика — extractors.
- Неудачный extractor даёт 4xx без вызова обработчика: 400 — не разобрался, 415 — нет `content-type`, 422 — JSON не подходит типу.
- Возвращаемое значение — любой `IntoResponse`; собственный тип ошибки превращается в единообразный ответ.
- `State` с `Arc` хранит общие данные; изменяемое прячут за замком, не удерживая его через `.await`.
- Middleware (`layer`) оборачивает маршруты и добавляет сквозное поведение.

**Дальше:** какие более продвинутые средства типов нужны, чтобы строить такие API безопаснее — статическая и динамическая диспетчеризация, ассоциированные типы, `newtype` — в [модуле 16](../16-advanced-types/basics.ru.md).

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
