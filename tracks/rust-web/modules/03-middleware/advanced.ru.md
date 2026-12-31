---
title: "03 · Middleware: продвинутая теория"
lang: ru
track: rust-web
kind: module
doc: advanced
slug: 03-middleware
part: 1
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# 03 · Middleware: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Готовые слои tower-http

```bash
cargo add tower-http --features timeout,limit,request-id
```

```rust
use axum::Router;
use axum::body::{Body, Bytes};
use axum::extract::Request;
use axum::http::StatusCode;
use axum::routing::{get, post};
use std::time::Duration;
use tower::{ServiceBuilder, ServiceExt};
use tower_http::limit::RequestBodyLimitLayer;
use tower_http::request_id::{MakeRequestId, PropagateRequestIdLayer, RequestId, SetRequestIdLayer};
use tower_http::timeout::TimeoutLayer;

#[derive(Clone)]
struct Fixed;

impl MakeRequestId for Fixed {
    fn make_request_id<B>(&mut self, _request: &axum::http::Request<B>) -> Option<RequestId> {
        Some(RequestId::new("req-1".parse().unwrap()))
    }
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/slow", get(|| async { tokio::time::sleep(Duration::from_secs(5)).await }))
        .route("/upload", post(|body: Bytes| async move { body.len().to_string() }))
        .layer(
            ServiceBuilder::new()
                .layer(SetRequestIdLayer::x_request_id(Fixed))
                .layer(PropagateRequestIdLayer::x_request_id())
                .layer(TimeoutLayer::with_status_code(StatusCode::GATEWAY_TIMEOUT, Duration::from_millis(50)))
                .layer(RequestBodyLimitLayer::new(10)),
        );

    let requests = [
        Request::get("/slow").body(Body::empty()).unwrap(),
        Request::post("/upload").body(Body::from("sencha")).unwrap(),
        Request::post("/upload").body(Body::from("a very long order")).unwrap(),
    ];
    for request in requests {
        let path = request.uri().path().to_string();
        let response = app.clone().oneshot(request).await.unwrap();
        let id = response.headers()["x-request-id"].to_str().unwrap();
        println!("{path} -> {} {id}", response.status().as_u16());
    }
}
```

```text
/slow -> 504 req-1
/upload -> 200 req-1
/upload -> 413 req-1
```

- Идентификатор запроса присваивается и возвращается клиенту; в примере он постоянный, в сервисе обычно берут `MakeRequestUuid`.
- Медленный обработчик прерван по таймауту: его будущее уничтожается.
- `RequestBodyLimitLayer` отклоняет слишком большое тело с 413.

Слой таймаута стоит внутри слоёв идентификатора, поэтому и ответ 504 получил заголовок.

## Что ещё есть

| Слой | Назначение |
|---|---|
| `TraceLayer` | записи `tracing` о запросах |
| `CompressionLayer` | сжатие ответа |
| `CorsLayer` | заголовки CORS |
| `CatchPanicLayer` | паника в ответ 500 |

## Связанные материалы

- [Извлекатели и ответы](../02-extractors-and-responses/overview.ru.md)
- [axum, hyper и Tower](../01-axum-hyper-tower/overview.ru.md)
- [Middleware (Go)](../../../go-web/modules/03-middleware/overview.ru.md)
- [Ошибки и middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.ru.md)

## Источники

- [tower-http](https://docs.rs/tower-http/0.7/tower_http/)
- [TimeoutLayer](https://docs.rs/tower-http/0.7/tower_http/timeout/struct.TimeoutLayer.html)
