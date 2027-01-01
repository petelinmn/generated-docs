---
title: "09 · Тестирование сервиса: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование сервиса: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-state-and-configuration/basics.ru.md), [модуль 05](../05-errors-and-validation/basics.ru.md), [тесты асинхронного кода](../../../rust-async/modules/09-testing-async/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В «Лавке чая» переименовали поле, и мобильное приложение перестало показывать заказы. Компилятор был доволен: имя поля в JSON он не проверяет. К концу модуля читатель умеет:

- проверять приложение запросами без сети;
- писать помощник, чтобы тесты читались;
- подменять банк и поставщика.

## Модель: проверка кассы до открытия

Кассу проверяют до открытия магазина: сотрудник подходит как покупатель, платит, получает чек. Ему не нужна улица с прохожими — достаточно подойти к кассе изнутри. Так же и здесь: запрос подают прямо в приложение, минуя сеть.

```mermaid
flowchart LR
  T[test] -->|Request| A["app(): layers, router, handlers"]
  A -->|Response| T
  A --> F[fake bank]
  M[main] -->|TcpListener| A
```

## Подготовка

```bash
cargo add --dev tower --features util
cargo add --dev http-body-util
cargo add serde_json
```

Приложение собирают в функции в `lib.rs`, а в `main.rs` остаются порт и настройки. Иначе тесту нечего вызвать.

## Запросы без сети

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

Разбор:

- `app()` строит приложение с **новым** состоянием. Поэтому тесты не видят заказы друг друга и идут параллельно.
- `oneshot` из `tower::ServiceExt` принимает запрос и отдаёт ответ. Он поглощает сервис, поэтому нужен `clone`; состояние внутри общее, так как лежит в `Arc`.
- Помощник `send` прячет сборку запроса. В тесте остаётся сценарий.
- Проверены и успех, и отказ. Для клиента 404 и 400 — такая же часть договора.

## Подмена банка

```rust
use async_trait::async_trait;
use axum::{Router, extract::{Path, State}, http::StatusCode, routing::post};
use std::sync::Arc;

#[async_trait]
trait Bank: Send + Sync {
    async fn charge(&self, amount: u32) -> Result<(), String>;
}

async fn pay(State(bank): State<Arc<dyn Bank>>, Path(amount): Path<u32>) -> StatusCode {
    match bank.charge(amount).await {
        Ok(()) => StatusCode::NO_CONTENT,
        Err(_) => StatusCode::BAD_GATEWAY,
    }
}

fn app(bank: Arc<dyn Bank>) -> Router {
    Router::new().route("/pay/{amount}", post(pay)).with_state(bank)
}

#[cfg(test)]
mod tests {
    use super::*;
    use axum::{body::Body, http::Request};
    use std::sync::Mutex;
    use tower::ServiceExt;

    #[derive(Default)]
    struct FakeBank {
        charged: Mutex<Vec<u32>>,
        broken: bool,
    }

    #[async_trait]
    impl Bank for FakeBank {
        async fn charge(&self, amount: u32) -> Result<(), String> {
            if self.broken {
                return Err("no connection".into());
            }
            self.charged.lock().unwrap().push(amount);
            Ok(())
        }
    }

    async fn pay_450(bank: Arc<FakeBank>) -> StatusCode {
        let request = Request::post("/pay/450").body(Body::empty()).unwrap();
        app(bank).oneshot(request).await.unwrap().status()
    }

    #[tokio::test]
    async fn the_bank_gets_the_amount() {
        let bank = Arc::new(FakeBank::default());
        assert_eq!(pay_450(bank.clone()).await, StatusCode::NO_CONTENT);
        assert_eq!(*bank.charged.lock().unwrap(), [450]);
    }

    #[tokio::test]
    async fn a_broken_bank_is_502() {
        let bank = Arc::new(FakeBank { broken: true, ..Default::default() });
        assert_eq!(pay_450(bank).await, StatusCode::BAD_GATEWAY);
    }
}
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

Разбор:

- Обработчик знает трейт `Bank`, а не конкретный клиент. [Модуль 04](../04-state-and-configuration/advanced.ru.md) показывал, как передать его в состоянии.
- Подделка запоминает вызовы и умеет ломаться: сбой настоящего банка не вызвать по заказу.
- Сам клиент банка проверяют отдельно, [с заглушкой HTTP](../08-http-client/advanced.ru.md).

## Когда использовать

| Критерий | `#[test]` | `oneshot` | настоящий сервер |
|---|---|---|---|
| скорость | микросекунды | доли миллисекунды | миллисекунды |
| видит маршруты и слои | нет | да | да |
| видит сеть и остановку | нет | нет | да |
| доля в наборе | большая | большая | несколько |

Аналоги: `WebApplicationFactory` в [ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.ru.md), `TestClient` в [FastAPI](../../../fastapi/overview.ru.md), `httptest` в [Go](../../../go-web/overview.ru.md).

## Попробуйте сами

<details>
<summary>Уберите `content-type` из помощника. Что вернёт создание заказа?</summary>


`415 Unsupported Media Type`: извлекатель `Json` требует заголовок.


</details>

<details>
<summary>Сделайте состояние глобальной переменной. Что случится с тестами?</summary>


Они начнут влиять друг на друга, и номера заказов станут случайными.


</details>

## Ошибки новичка

- ❌ Вызывать обработчик как функцию → ✅ `oneshot`: проверяются путь, извлекатели и слои.
- ❌ Сравнивать только статус → ✅ ещё и тело.
- ❌ Настоящий банк в тестах → ✅ подделка.

## Итоги

- Приложение — функция из запроса в ответ, и тест пользуется этим.
- Сборка приложения отделена от запуска.
- Внешние системы передаются снаружи.

**Дальше:** как сервис переносит перегрузку и перезапуск — [модуль 10](../10-reliability/overview.ru.md).

## Связанные материалы

- [HTTP-клиент](../08-http-client/overview.ru.md)
- [Тестирование асинхронного кода](../../../rust-async/modules/09-testing-async/overview.ru.md)
- [Тестирование (Rust)](../../../rust/modules/07-testing/overview.ru.md)
- [Интеграционные тесты ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.ru.md)

## Источники

- [axum: testing example](https://github.com/tokio-rs/axum/blob/main/examples/testing/src/main.rs)
- [ServiceExt::oneshot](https://docs.rs/tower/0.5/tower/trait.ServiceExt.html#method.oneshot)
