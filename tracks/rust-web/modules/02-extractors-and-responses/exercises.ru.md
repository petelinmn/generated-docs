---
title: "Упражнения: 02 · Извлекатели и ответы"
lang: ru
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

# Упражнения: 02 · Извлекатели и ответы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Фильтр по цене

**Задача:** добавьте `?max_price=`, необязательный.

<details>
<summary>Решение</summary>


```rust
#[derive(Deserialize)]
struct Filter {
    max_price: Option<u32>,
}
```

Отсутствие значения означает «без ограничения».


</details>

## 2. Проверка значения

**Задача:** товар с ценой 0 должен получать 422.

<details>
<summary>Подсказка</summary>


Обработчик может вернуть `Result`.


</details>

<details>
<summary>Решение</summary>


```rust
async fn create(Json(p): Json<Product>) -> Result<StatusCode, (StatusCode, &'static str)> {
    if p.price == 0 {
        return Err((StatusCode::UNPROCESSABLE_ENTITY, "price must be positive"));
    }
    Ok(StatusCode::CREATED)
}
```


</details>

## 3. Свой формат отказа

**Задача:** отвечать на неверный JSON объектом `{"error": "..."}`.

<details>
<summary>Решение</summary>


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
