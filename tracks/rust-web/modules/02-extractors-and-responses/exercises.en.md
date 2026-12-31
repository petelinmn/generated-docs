---
title: "Exercises: 02 · Extractors and responses"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 02-extractors-and-responses
part: 1
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# Exercises: 02 · Extractors and responses

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A price filter

**Task:** add an optional `?max_price=`.

<details>
<summary>Solution</summary>


```rust
#[derive(Deserialize)]
struct Filter {
    max_price: Option<u32>,
}
```

A missing value means "no limit".


</details>

## 2. Checking a value

**Task:** a product with price 0 must get 422.

<details>
<summary>Hint</summary>


A handler may return a `Result`.


</details>

<details>
<summary>Solution</summary>


```rust
async fn create(Json(p): Json<Product>) -> Result<StatusCode, (StatusCode, &'static str)> {
    if p.price == 0 {
        return Err((StatusCode::UNPROCESSABLE_ENTITY, "price must be positive"));
    }
    Ok(StatusCode::CREATED)
}
```


</details>

## 3. Your own rejection format

**Task:** answer invalid JSON with an `{"error": "..."}` object.

<details>
<summary>Solution</summary>


```rust
async fn create(payload: Result<Json<Product>, JsonRejection>) -> Response {
    match payload {
        Ok(Json(product)) => (StatusCode::CREATED, Json(product)).into_response(),
        Err(rejection) => {
            let body = serde_json::json!({ "error": rejection.body_text() });
            (rejection.status(), Json(body)).into_response()
        }
    }
}
```


</details>
