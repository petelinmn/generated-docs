---
title: "11 · Наблюдаемость"
lang: ru
track: rust-web
kind: module
doc: overview
slug: 11-observability
part: 3
levels: [1, 2, 3, 4]
tags: [rust, axum, tracing, prometheus, opentelemetry, observability]
versions: "Rust 1.101, axum 0.8, tracing 0.1, metrics 0.25, OpenTelemetry 0.33"
status: draft
updated: 2026-12-31
---

# 11 · Наблюдаемость

🌐 **Русский** · [English](overview.en.md)

> Журнал рассказывает, что случилось с одним запросом, метрики — сколько таких запросов, трасса — где прошло время. В Rust все три начинаются с крейта `tracing` и одного middleware.

## Коротко

Модуль показывает журнал запросов в JSON с идентификатором, метрики для Prometheus и трассировку OpenTelemetry через несколько сервисов.

## Ключевые идеи

- Идентификатор запроса связывает все его записи и виден клиенту.
- Журнал пишут структурой, а не строкой: поля можно искать.
- Метка метрики — шаблон маршрута, а не адрес.
- Контекст трассы передаётся заголовком `traceparent`.
- При завершении программы накопленные спаны отправляют явно.

## Минимальный пример

```rust
use axum::{Router, body::Body, http::Request, routing::get};
use tower::{ServiceBuilder, ServiceExt};
use tower_http::{
    ServiceBuilderExt,
    request_id::{MakeRequestId, RequestId},
    trace::TraceLayer,
};
use tracing::{Span, info, info_span};

#[derive(Clone, Default)]
struct Counter(std::sync::Arc<std::sync::atomic::AtomicU64>);

// A real service uses MakeRequestUuid; numbers keep the demo repeatable.
impl MakeRequestId for Counter {
    fn make_request_id<B>(&mut self, _: &Request<B>) -> Option<RequestId> {
        let number = self.0.fetch_add(1, std::sync::atomic::Ordering::Relaxed) + 1;
        Some(RequestId::new(format!("req-{number}").parse().unwrap()))
    }
}

async fn order() -> &'static str {
    info!("reading the order");
    "order"
}

#[tokio::main]
async fn main() {
    tracing_subscriber::fmt().json().without_time().with_target(false).with_span_list(false).init();

    let trace = TraceLayer::new_for_http()
        .make_span_with(|request: &Request<Body>| {
            let id = request.headers().get("x-request-id").and_then(|v| v.to_str().ok());
            info_span!("request", id, method = %request.method(), path = request.uri().path())
        })
        .on_request(())
        .on_response(|response: &axum::http::Response<_>, spent: std::time::Duration, _: &Span| {
            info!(status = response.status().as_u16(), fast = spent.as_millis() < 100, "done");
        });
    let app = Router::new().route("/orders/7", get(order)).layer(
        ServiceBuilder::new()
            .set_x_request_id(Counter::default())
            .layer(trace)
            .propagate_x_request_id(),
    );

    for path in ["/orders/7", "/missing"] {
        let request = Request::get(path).body(Body::empty()).unwrap();
        let response = app.clone().oneshot(request).await.unwrap();
        println!("client sees {:?}", response.headers()["x-request-id"]);
    }
}
```

```text
{"level":"INFO","fields":{"message":"reading the order"},"span":{"id":"req-1","method":"GET","path":"/orders/7","name":"request"}}
{"level":"INFO","fields":{"message":"done","status":200,"fast":true},"span":{"id":"req-1","method":"GET","path":"/orders/7","name":"request"}}
client sees "req-1"
{"level":"INFO","fields":{"message":"done","status":404,"fast":true},"span":{"id":"req-2","method":"GET","path":"/missing","name":"request"}}
client sees "req-2"
```

## Когда использовать и когда нет

| Вопрос | Инструмент |
|---|---|
| почему упал заказ 7 | журнал |
| сколько ошибок за час, пора ли будить дежурного | метрики |
| какой из пяти сервисов медленный | трассировка |
| на что уходит процессор | профилировщик |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | журнал запросов с идентификатором, метрики для Prometheus |
| [2. Продвинутая теория](advanced.ru.md) | распределённая трассировка, передача контекста между сервисами |
| [3. Экспертная теория](expert.ru.md) | выборка, стоимость меток, ошибки в журнале, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-web 11-observability level 5` |
| 6. Тесты | пока не создан — `/learn rust-web 11-observability level 6` |

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Диагностика и производительность](../../../rust-async/modules/11-diagnostics/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [OpenTelemetry](../../../observability/modules/08-opentelemetry/overview.ru.md)
- [12 · Наблюдаемость (Go web)](../../../go-web/modules/12-observability/overview.ru.md)
