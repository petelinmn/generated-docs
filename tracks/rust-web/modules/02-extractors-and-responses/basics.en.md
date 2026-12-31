---
title: "02 · Extractors and responses: basics"
lang: en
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

# 02 · Extractors and responses: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-axum-hyper-tower/basics.en.md), [serde](../../../rust/modules/14-io-and-serde/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" API must accept a new product, return the list in pieces and answer with clear statuses. By the end of the module the reader can:

- read the path, the query string and a JSON body;
- set the status and headers of a response;
- predict what the server answers to a bad request.

## Model: arguments as requirements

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

An **extractor** declares a requirement on the request. If it is not met, the handler is not called and the client gets a response with the reason, a **rejection**.

## Setup

```bash
cargo add axum tower --features tower/util
cargo add tokio --features full
cargo add serde --features derive
cargo add serde_json http-body-util
```

## Reading and answering

**Deserialization** turns text into a value of a type. `serde` does it through `#[derive(Deserialize)]`.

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

Walkthrough:

- Without `limit` the `serde` default applied.
- `limit=x` gives 400: the query string did not parse.
- The tuple `(status, headers, body)` gave 201 with `Location`.
- No `content-type` is 415, broken JSON 400, valid JSON without a required field 422.
- `StatusCode::NO_CONTENT` is returned as a whole response without a body.

Three different codes let the client tell "wrong format" from "wrong data".

## Custom extractors

A header identifies the customer. Parsing it would repeat in every handler, so it moves into a type:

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

`FromRequestParts` sees everything but the body. For the body there is `FromRequest`. The header here is only a teaching example: it must not be trusted as proof of identity.

## When to use

| Criterion | Ready extractor | Your type |
|---|---|---|
| standard parts of a request | yes | not needed |
| a rule repeats across handlers | — | yes |
| your own error format | no | yes |

## Try it yourself

<details>
<summary>Remove `#[serde(default = ...)]` from `limit`. What does `GET /products` answer?</summary>


400: the query string lacks a required field.


</details>

<details>
<summary>Change the type of `limit` to `Option<usize>`. Is a `serde` default needed?</summary>


No: a missing field becomes `None`, and the handler supplies the value.


</details>

## Beginner mistakes

- ❌ `Json` not as the last argument → ✅ only the last may take the body.
- ❌ Returning 200 on creation → ✅ 201 and `Location`.
- ❌ Parsing headers in every handler → ✅ a custom extractor.

## Summary

- An extractor is parsing and checking in one.
- Rejections get different statuses.
- A response is assembled from parts as a tuple.
- Repeating rules become a type.

**Next:** what has to be done for all requests at once: [module 03](../03-middleware/overview.en.md).

## Related materials

- [axum, hyper and Tower](../01-axum-hyper-tower/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- [Requests and responses (Go)](../../../go-web/modules/02-requests-and-responses/overview.en.md)

## Sources

- [Extractors](https://docs.rs/axum/0.8/axum/extract/)
- [IntoResponse](https://docs.rs/axum/0.8/axum/response/)
- [serde: field attributes](https://serde.rs/field-attrs.html)
