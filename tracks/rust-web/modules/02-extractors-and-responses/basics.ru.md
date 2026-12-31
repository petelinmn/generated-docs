---
title: "02 · Извлекатели и ответы: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 02-extractors-and-responses
part: 1
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 02 · Извлекатели и ответы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-axum-hyper-tower/basics.ru.md), [serde](../../../rust/modules/14-io-and-serde/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

API «Лавки чая» должно принимать новый товар, отдавать список частями и отвечать понятными статусами. К концу модуля читатель умеет:

- читать путь, строку запроса и JSON-тело;
- задавать статус и заголовки ответа;
- предсказать, что ответит сервер на неверный запрос.

## Модель: аргументы как требования

```mermaid
flowchart LR
  R[request] --> P[Path]
  R --> Q[Query]
  R --> B[Json: reads body]
  P --> H[handler]
  Q --> H
  B --> H
  H --> I[IntoResponse] --> A[response]
```

**Извлекатель** (extractor) объявляет требование к запросу. Если оно не выполнено, обработчик не вызывается, а клиент получает ответ с причиной — **отказ** (rejection).

## Подготовка

```bash
cargo add axum tower --features tower/util
cargo add tokio --features full
cargo add serde --features derive
cargo add serde_json http-body-util
```

## Чтение и ответ

**Десериализация** — превращение текста в значение типа. Её выполняет `serde` по `#[derive(Deserialize)]`.

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::{Path, Query};
use axum::http::{Request, StatusCode, header};
use axum::response::IntoResponse;
use axum::routing::{get, post};
use axum::Json;
use http_body_util::BodyExt;
use serde::{Deserialize, Serialize};
use tower::ServiceExt;

#[derive(Deserialize)]
struct Page {
    #[serde(default = "default_limit")]
    limit: usize,
}

fn default_limit() -> usize {
    2
}

#[derive(Serialize, Deserialize)]
struct Product {
    name: String,
    price: u32,
}

async fn list(Query(page): Query<Page>) -> Json<Vec<&'static str>> {
    Json(["sencha", "assam", "puer"].into_iter().take(page.limit).collect())
}

async fn create(Json(product): Json<Product>) -> impl IntoResponse {
    let location = format!("/products/{}", product.name);
    (StatusCode::CREATED, [(header::LOCATION, location)], Json(product))
}

async fn remove(Path(_name): Path<String>) -> StatusCode {
    StatusCode::NO_CONTENT
}

async fn send(app: Router, method: &str, uri: &str, content_type: &str, body: &str) {
    let mut request = Request::builder().method(method).uri(uri);
    if !content_type.is_empty() {
        request = request.header("content-type", content_type);
    }
    let response = app.oneshot(request.body(Body::from(body.to_string())).unwrap()).await.unwrap();
    let status = response.status().as_u16();
    let location = response.headers().get("location").map(|v| v.to_str().unwrap().to_string());
    let bytes = response.into_body().collect().await.unwrap().to_bytes();
    println!("{method} {uri} -> {status} {}", String::from_utf8_lossy(&bytes));
    if let Some(location) = location {
        println!("  location: {location}");
    }
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/products", get(list).merge(post(create)))
        .route("/products/{name}", axum::routing::delete(remove));

    send(app.clone(), "GET", "/products", "", "").await;
    send(app.clone(), "GET", "/products?limit=1", "", "").await;
    send(app.clone(), "GET", "/products?limit=x", "", "").await;
    let puer = r#"{"name":"puer","price":900}"#;
    send(app.clone(), "POST", "/products", "application/json", puer).await;
    send(app.clone(), "POST", "/products", "", puer).await;
    send(app.clone(), "POST", "/products", "application/json", "{").await;
    send(app.clone(), "POST", "/products", "application/json", r#"{"name":"puer"}"#).await;
    send(app, "DELETE", "/products/puer", "", "").await;
}
```

```text
GET /products -> 200 ["sencha","assam"]
GET /products?limit=1 -> 200 ["sencha"]
GET /products?limit=x -> 400 Failed to deserialize query string: limit: invalid digit found in string
POST /products -> 201 {"name":"puer","price":900}
  location: /products/puer
POST /products -> 415 Expected request with `Content-Type: application/json`
POST /products -> 400 Failed to parse the request body as JSON: EOF while parsing an object at line 1 column 1
POST /products -> 422 Failed to deserialize the JSON body into the target type: missing field `price` at line 1 column 15
DELETE /products/puer -> 204
```

Разбор:

- Без `limit` сработало значение по умолчанию из `serde`.
- `limit=x` — 400: строка запроса не разобрана.
- Кортеж `(статус, заголовки, тело)` дал 201 с `Location`.
- Без `content-type` — 415, испорченный JSON — 400, верный JSON без нужного поля — 422.
- `StatusCode::NO_CONTENT` возвращается как целый ответ без тела.

Три разных кода помогают клиенту отличить «не тот формат» от «не те данные».

## Свои извлекатели

Покупателя определяет заголовок. Разбор повторялся бы в каждом обработчике, поэтому он выносится в тип:

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::FromRequestParts;
use axum::http::request::Parts;
use axum::http::{Request, StatusCode};
use axum::routing::get;
use http_body_util::BodyExt;
use tower::ServiceExt;

struct Customer(u32);

impl<S: Send + Sync> FromRequestParts<S> for Customer {
    type Rejection = (StatusCode, &'static str);

    async fn from_request_parts(parts: &mut Parts, _state: &S) -> Result<Self, Self::Rejection> {
        parts
            .headers
            .get("x-customer")
            .and_then(|value| value.to_str().ok())
            .and_then(|value| value.parse().ok())
            .map(Customer)
            .ok_or((StatusCode::BAD_REQUEST, "x-customer header is required"))
    }
}

async fn orders(Customer(id): Customer) -> String {
    format!("orders of customer {id}")
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/orders", get(orders));
    for customer in ["7", "seven"] {
        let request = Request::get("/orders").header("x-customer", customer).body(Body::empty()).unwrap();
        let response = app.clone().oneshot(request).await.unwrap();
        let status = response.status().as_u16();
        let body = response.into_body().collect().await.unwrap().to_bytes();
        println!("{customer}: {status} {}", String::from_utf8_lossy(&body));
    }
}
```

```text
7: 200 orders of customer 7
seven: 400 x-customer header is required
```

`FromRequestParts` видит всё, кроме тела. Для тела есть `FromRequest`. Здесь заголовок служит только учебным примером: доверять ему как доказательству личности нельзя.

## Когда использовать

| Критерий | Готовый извлекатель | Свой тип |
|---|---|---|
| стандартные части запроса | да | не нужен |
| правило повторяется в обработчиках | — | да |
| свой формат ошибки | нет | да |

## Попробуйте сами

<details>
<summary>Уберите `#[serde(default = ...)]` у `limit`. Что ответит `GET /products`?</summary>


400: в строке запроса нет обязательного поля.


</details>

<details>
<summary>Замените тип `limit` на `Option<usize>`. Нужно ли значение по умолчанию в `serde`?</summary>


Нет: отсутствующее поле станет `None`, а значение подставит обработчик.


</details>

## Ошибки новичка

- ❌ `Json` не последним аргументом → ✅ тело забирает только последний.
- ❌ Возвращать 200 на создание → ✅ 201 и `Location`.
- ❌ Разбирать заголовки в каждом обработчике → ✅ свой извлекатель.

## Итоги

- Извлекатель — это разбор и проверка в одном.
- Отказы получают разные статусы.
- Ответ собирают из частей кортежем.
- Повторяющиеся правила оформляют типом.

**Дальше:** то, что нужно сделать для всех запросов сразу: [модуль 03](../03-middleware/overview.ru.md).

## Связанные материалы

- [axum, hyper и Tower](../01-axum-hyper-tower/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [Запросы и ответы (Go)](../../../go-web/modules/02-requests-and-responses/overview.ru.md)

## Источники

- [Extractors](https://docs.rs/axum/0.8/axum/extract/)
- [IntoResponse](https://docs.rs/axum/0.8/axum/response/)
- [serde: field attributes](https://serde.rs/field-attrs.html)
