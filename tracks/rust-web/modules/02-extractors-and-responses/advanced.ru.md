---
title: "02 · Извлекатели и ответы: продвинутая теория"
lang: ru
track: rust-web
kind: module
doc: advanced
slug: 02-extractors-and-responses
part: 1
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 02 · Извлекатели и ответы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Порядок аргументов

Тело запроса — поток, его читают один раз. Извлекатель тела обязан быть последним, иначе обработчик не подходит:

```rust
use axum::Json;
use axum::Router;
use axum::http::HeaderMap;
use axum::routing::post;

async fn create(Json(_body): Json<serde_json::Value>, _headers: HeaderMap) {}

#[tokio::main]
async fn main() {
    let _app: Router = Router::new().route("/products", post(create));
}
```

```text
error[E0277]: the trait bound `fn(Json<Value>, HeaderMap) -> impl Future<Output = ()> {create}: Handler<_, _>` is not satisfied
   --> src/main.rs:10:62
    |
 10 |     let _app: Router = Router::new().route("/products", post(create));
    |                                                         ---- ^^^^^^ the trait `Handler<_, _>` is not implemented for fn item `fn(Json<Value>, HeaderMap) -> impl Future<Output = ()> {create}`
    |                                                         |
    |                                                         required by a bound introduced by this call
    |
    = note: Consider using `#[axum::debug_handler]` to improve the error message
note: required by a bound in `post`
   --> ~/.cargo/registry/axum-0.8.9\src\routing\method_routing.rs:167:16
    |
167 |             H: Handler<T, S>,
    |                ^^^^^^^^^^^^^ required by this bound in `post`
...
445 | top_level_handler_fn!(post, POST);
    | --------------------------------- in this macro invocation
    = note: this error originates in the macro `top_level_handler_fn` (in Nightly builds, run with -Z macro-backtrace for more info)
```

Сообщение не называет причину прямо; атрибут `#[axum::debug_handler]` указывает на неё.

## Лимит тела

```rust
use axum::Router;
use axum::body::{Body, Bytes};
use axum::extract::DefaultBodyLimit;
use axum::http::Request;
use axum::routing::post;
use tower::ServiceExt;

async fn upload(body: Bytes) -> String {
    format!("{} bytes", body.len())
}

#[tokio::main]
async fn main() {
    let default = Router::new().route("/upload", post(upload));
    let raised = default.clone().layer(DefaultBodyLimit::max(4 * 1024 * 1024));

    for (name, app) in [("default", default), ("raised", raised)] {
        let body = Body::from(vec![0u8; 3 * 1024 * 1024]);
        let request = Request::post("/upload").body(body).unwrap();
        let response = app.oneshot(request).await.unwrap();
        println!("{name}: {}", response.status());
    }
}
```

```text
default: 413 Payload Too Large
raised: 200 OK
```

Без настройки `Bytes`, `String`, `Json` и `Form` принимают не больше 2 МБ. Поднимайте лимит только для тех маршрутов, где это нужно.

## Отказ как значение

Аргумент вида `Result<Json<Product>, JsonRejection>` вызывает обработчик и при ошибке: так задают свой формат ответа.

## Связанные материалы

- [axum, hyper и Tower](../01-axum-hyper-tower/overview.ru.md)
- [Middleware](../03-middleware/overview.ru.md)
- [Ввод-вывод и serde](../../../rust/modules/14-io-and-serde/overview.ru.md)
- [Запросы и ответы (Go)](../../../go-web/modules/02-requests-and-responses/overview.ru.md)

## Источники

- [Extractor order](https://docs.rs/axum/0.8/axum/extract/index.html#the-order-of-extractors)
- [DefaultBodyLimit](https://docs.rs/axum/0.8/axum/extract/struct.DefaultBodyLimit.html)
