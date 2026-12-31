---
title: "03 · Middleware"
lang: ru
track: rust-web
kind: module
doc: overview
slug: 03-middleware
part: 1
levels: [1, 2, 3, 4]
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# 03 · Middleware

🌐 **Русский** · [English](overview.en.md)

> Middleware — код вокруг обработчика: он видит запрос до него и ответ после. В axum это слои Tower, а простые случаи пишут функцией `from_fn`.

## Коротко

Модуль разбирает порядок слоёв, проверку доступа, готовые слои tower-http и собственный `Layer`.

## Ключевые идеи

- Middleware может изменить запрос, ответ или не пустить дальше.
- Повторный `Router::layer` оборачивает снаружи.
- `ServiceBuilder` перечисляет слои в порядке прохождения запроса.
- `route_layer` действует только на найденные маршруты.
- Данные обработчику передают через расширения запроса.

## Минимальный пример

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::Request;
use axum::middleware::{self, Next};
use axum::response::Response;
use axum::routing::get;
use tower::{ServiceBuilder, ServiceExt};

async fn trace(name: &str, request: Request, next: Next) -> Response {
    println!("{name}: in");
    let response = next.run(request).await;
    println!("{name}: out {}", response.status().as_u16());
    response
}

async fn outer(request: Request, next: Next) -> Response {
    trace("outer", request, next).await
}

async fn inner(request: Request, next: Next) -> Response {
    trace("inner", request, next).await
}

async fn handler() {
    println!("handler");
}

#[tokio::main]
async fn main() {
    println!("-- Router::layer twice");
    let app = Router::new()
        .route("/", get(handler))
        .layer(middleware::from_fn(inner))
        .layer(middleware::from_fn(outer));
    app.oneshot(Request::new(Body::empty())).await.unwrap();

    println!("-- ServiceBuilder");
    let app = Router::new().route("/", get(handler)).layer(
        ServiceBuilder::new()
            .layer(middleware::from_fn(outer))
            .layer(middleware::from_fn(inner)),
    );
    app.oneshot(Request::new(Body::empty())).await.unwrap();
}
```

```text
-- Router::layer twice
outer: in
inner: in
handler
inner: out 200
outer: out 200
-- ServiceBuilder
outer: in
inner: in
handler
inner: out 200
outer: out 200
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| общее для всех или группы маршрутов | middleware |
| нужно одному обработчику и даёт значение | извлекатель |
| таймаут, лимит, сжатие, трассировка | слои tower-http |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `from_fn`, порядок слоёв, проверка доступа |
| [2. Продвинутая теория](advanced.ru.md) | слои tower-http, `route_layer`, передача данных обработчику |
| [3. Экспертная теория](expert.ru.md) | свой `Layer`, паники, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 03-middleware level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 03-middleware level 6` |

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [axum, hyper и Tower](../01-axum-hyper-tower/overview.ru.md)
- [Middleware (Go)](../../../go-web/modules/03-middleware/overview.ru.md)
- [Ошибки и middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)
