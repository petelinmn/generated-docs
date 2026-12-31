---
title: "09 · Тестирование сервиса"
lang: ru
track: rust-web
kind: module
doc: overview
slug: 09-testing
part: 2
levels: [1, 2, 3, 4]
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование сервиса

🌐 **Русский** · [English](overview.en.md)

> Приложение на axum — это сервис Tower: функция из запроса в ответ. Поэтому его проверяют целиком, со всеми слоями и маршрутами, не открывая порт.

## Коротко

Модуль показывает тесты через `oneshot`, помощники, подмену внешних систем, настоящий сервер на свободном порту и проверку договора.

## Ключевые идеи

- Приложение собирает функция `app(…)`, общая для `main` и тестов.
- `oneshot` отправляет один запрос без сети.
- Внешняя система передаётся снаружи и подменяется.
- Тест проверяет то, что видит клиент: статус, заголовки, JSON.
- Настоящий сокет нужен для адреса клиента, остановки, WebSocket.

## Минимальный пример

```rust
use axum::{
    Json, Router,
    body::Body,
    extract::{Path, State},
    http::{Request, StatusCode},
    routing::{get, post},
};
use http_body_util::BodyExt;
use serde_json::{Value, json};
use std::sync::{Arc, Mutex};
use tower::ServiceExt;

type Orders = Arc<Mutex<Vec<Value>>>;

async fn create(State(orders): State<Orders>, Json(mut order): Json<Value>) -> (StatusCode, Json<Value>) {
    let mut orders = orders.lock().unwrap();
    order["id"] = json!(orders.len() + 1);
    orders.push(order.clone());
    (StatusCode::CREATED, Json(order))
}

async fn show(State(orders): State<Orders>, Path(id): Path<usize>) -> Result<Json<Value>, StatusCode> {
    let orders = orders.lock().unwrap();
    orders.get(id.wrapping_sub(1)).cloned().map(Json).ok_or(StatusCode::NOT_FOUND)
}

// The whole application is built by one function: main and tests share it.
pub fn app() -> Router {
    Router::new()
        .route("/orders", post(create))
        .route("/orders/{id}", get(show))
        .with_state(Orders::default())
}

#[cfg(test)]
mod tests {
    use super::*;

    async fn send(app: &Router, method: &str, path: &str, body: Value) -> (StatusCode, Value) {
        let request = Request::builder()
            .method(method)
            .uri(path)
            .header("content-type", "application/json")
            .body(Body::from(body.to_string()))
            .unwrap();
        let response = app.clone().oneshot(request).await.unwrap();
        let status = response.status();
        let bytes = response.into_body().collect().await.unwrap().to_bytes();
        (status, serde_json::from_slice(&bytes).unwrap_or(Value::Null))
    }

    #[tokio::test]
    async fn a_created_order_can_be_read() {
        let app = app();
        let (status, order) = send(&app, "POST", "/orders", json!({"tea": "sencha"})).await;
        assert_eq!(status, StatusCode::CREATED);

        let (status, found) = send(&app, "GET", &format!("/orders/{}", order["id"]), Value::Null).await;
        assert_eq!(status, StatusCode::OK);
        assert_eq!(found["tea"], "sencha");
    }

    #[tokio::test]
    async fn a_missing_order_is_404() {
        assert_eq!(send(&app(), "GET", "/orders/7", Value::Null).await.0, StatusCode::NOT_FOUND);
    }

    #[tokio::test]
    async fn broken_json_is_rejected() {
        let request = Request::post("/orders")
            .header("content-type", "application/json")
            .body(Body::from("{"))
            .unwrap();
        let response = app().oneshot(request).await.unwrap();
        assert_eq!(response.status(), StatusCode::BAD_REQUEST);
    }
}
```

```text
running 3 tests
...
test result: ok. 3 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

## Когда использовать и когда нет

| Что проверяется | Способ |
|---|---|
| расчёт скидки | обычный `#[test]` без HTTP |
| маршрут, извлекатели, ошибки, middleware | `oneshot` |
| остановка, адрес клиента, WebSocket | сервер на порту 0 |
| запросы к базе | настоящая база |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проверка маршрутов через `oneshot`, помощники, подмена зависимостей |
| [2. Продвинутая теория](advanced.ru.md) | настоящий сервер на свободном порту, middleware, договор |
| [3. Экспертная теория](expert.ru.md) | что проверять, изоляция, скорость, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 09-testing level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 09-testing level 6` |

## Связанные материалы

- [HTTP-клиент](../08-http-client/overview.ru.md)
- [Тестирование асинхронного кода](../../../rust-async/modules/09-testing-async/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)
- [Интеграционные тесты ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.ru.md)
- [08 · Тестирование кода с базой (Rust databases)](../../../rust-databases/modules/08-testing/overview.ru.md)
- [09 · Тестирование (Go web)](../../../go-web/modules/09-testing/overview.ru.md)
