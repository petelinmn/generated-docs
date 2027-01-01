---
title: "11 · Наблюдаемость: базовая теория"
lang: ru
track: rust-web
kind: module
doc: basics
slug: 11-observability
part: 3
tags: [rust, axum, tracing, prometheus, opentelemetry, observability]
versions: "Rust 1.101, axum 0.8, tracing 0.1, metrics 0.25, OpenTelemetry 0.33"
status: draft
updated: 2026-12-31
---

# 11 · Наблюдаемость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [middleware](../03-middleware/basics.ru.md), [спаны](../../../rust-async/modules/11-diagnostics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Покупатель пишет: «Заказ не оформился вчера около семи». В журнале тысячи строк, и неясно, какие из них его. К концу модуля читатель умеет:

- находить все записи одного запроса;
- считать запросы, ошибки и задержки;
- отдавать метрики Prometheus.

## Модель: больничная карта и сводка

**Журнал** — карта пациента: всё, что с ним было, по порядку. На каждом листе номер карты, иначе листы разных людей смешаются. **Метрики** — сводка главного врача: сколько принято, сколько ждали дольше часа. По сводке видно, что что-то не так, по карте — что именно.

```mermaid
flowchart LR
  R[request] --> I[id: req-1]
  I --> L[log: every line has the id]
  I --> M[metrics: +1 to a counter]
  M --> P[Prometheus]
  L --> S[log storage]
```

## Подготовка

```bash
cargo add tower-http --features trace,request-id,util
cargo add tracing metrics metrics-exporter-prometheus
cargo add tracing-subscriber --features json,env-filter
```

## Журнал с идентификатором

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

Разбор:

- `set_x_request_id` даёт запросу номер, если его не прислал прокси. `propagate_x_request_id` возвращает его клиенту: этот номер покупатель назовёт поддержке.
- `make_span_with` открывает [спан](../../../rust-async/modules/11-diagnostics/basics.ru.md) с номером, методом и путём. Запись «reading the order» сделана внутри обработчика, который о номере не знает, а номер в ней есть.
- Каждая строка — JSON. Хранилище найдёт `status >= 500` без разбора текста.
- Порядок слоёв важен: сначала номер, потом журнал.

В журнал не пишут пароли, токены и тела с личными данными.

## Метрики

```rust
use axum::{
    Router,
    body::Body,
    extract::{MatchedPath, Request},
    middleware::{self, Next},
    response::Response,
    routing::get,
};
use metrics::{counter, gauge, histogram};
use metrics_exporter_prometheus::{Matcher, PrometheusBuilder};
use std::time::Instant;
use tower::ServiceExt;

async fn measure(request: Request, next: Next) -> Response {
    let method = request.method().to_string();
    // the template "/orders/{id}", not "/orders/7"
    let route = request.extensions().get::<MatchedPath>().map_or("unknown", MatchedPath::as_str).to_string();
    gauge!("http_requests_in_flight").increment(1);
    let start = Instant::now();
    let response = next.run(request).await;
    gauge!("http_requests_in_flight").decrement(1);
    let status = response.status().as_u16().to_string();
    counter!("http_requests_total", "method" => method, "route" => route.clone(), "status" => status).increment(1);
    histogram!("http_request_duration_seconds", "route" => route).record(start.elapsed());
    response
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let prometheus = PrometheusBuilder::new()
        .set_buckets_for_metric(Matcher::Suffix("seconds".into()), &[0.05, 0.25, 1.0])?
        .install_recorder()?;
    let app = Router::new()
        .route("/orders/{id}", get(|| async { "order" }))
        .route_layer(middleware::from_fn(measure))
        .route("/metrics", get(move || async move { prometheus.render() }));

    for path in ["/orders/1", "/orders/2", "/metrics"] {
        let request = Request::get(path).body(Body::empty())?;
        let response = app.clone().oneshot(request).await?;
        if path == "/metrics" {
            let text = axum::body::to_bytes(response.into_body(), 100_000).await?;
            for line in std::str::from_utf8(&text)?.lines().filter(|line| !line.contains("_sum")) {
                println!("{line}");
            }
        }
    }
    Ok(())
}
```

```text
# TYPE http_requests_total counter
http_requests_total{method="GET",route="/orders/{id}",status="200"} 2

# TYPE http_requests_in_flight gauge
http_requests_in_flight 0

# TYPE http_request_duration_seconds histogram
http_request_duration_seconds_bucket{route="/orders/{id}",le="0.05"} 2
http_request_duration_seconds_bucket{route="/orders/{id}",le="0.25"} 2
http_request_duration_seconds_bucket{route="/orders/{id}",le="1"} 2
http_request_duration_seconds_bucket{route="/orders/{id}",le="+Inf"} 2
http_request_duration_seconds_count{route="/orders/{id}"} 2
```

Разбор:

- **Счётчик** (counter) только растёт: по нему Prometheus вычисляет запросы в секунду.
- **Гистограмма** (histogram) раскладывает длительности по корзинам: из них получают «95% запросов быстрее 250 мс».
- **Датчик** (gauge) показывает текущее значение.
- Метка `route` — шаблон `/orders/{id}`: `MatchedPath` доступен, потому что слой добавлен через `route_layer`. С настоящим адресом каждый заказ создал бы новый ряд, и память Prometheus закончилась бы.
- `/metrics` добавлен после слоя и сам себя не считает. Наружу этот адрес не открывают.

## Когда использовать

| Критерий | Журнал | Метрики | Трассы |
|---|---|---|---|
| подробность | отдельный запрос | только числа | путь запроса |
| цена роста нагрузки | растёт | постоянна | регулируется выборкой |
| для тревог | плохо | хорошо | плохо |

Начинают с журнала и четырёх метрик: поток, ошибки, задержка, загрузка. Подробнее об инструментах — трек [Наблюдаемость](../../../observability/overview.ru.md).

## Попробуйте сами

<details>
<summary>Пришлите запрос с заголовком `x-request-id: from-proxy`. Что изменится?</summary>


В журнале и ответе будет `from-proxy`: готовый номер не заменяется.


</details>

<details>
<summary>Замените `route_layer` на `layer` и запросите `/missing`. Какой будет метка?</summary>


`unknown`: слой теперь видит и неизвестные адреса, а шаблона у них нет.


</details>

## Ошибки новичка

- ❌ `println!` → ✅ `tracing` с полями.
- ❌ Номер заказа в метке → ✅ в поле журнала.
- ❌ Средняя задержка → ✅ гистограмма и процентили.

## Итоги

- Один номер связывает записи запроса.
- Метрики отвечают «сколько», журнал — «почему».
- Метки берут значения из небольшого набора.

**Дальше:** как собрать и выпустить сервис — [модуль 12](../12-delivery/overview.ru.md).

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Диагностика и производительность](../../../rust-async/modules/11-diagnostics/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [OpenTelemetry](../../../observability/modules/08-opentelemetry/overview.ru.md)

## Источники

- [tower_http::trace](https://docs.rs/tower-http/0.7/tower_http/trace/index.html)
- [metrics](https://docs.rs/metrics/0.25/metrics/)
- [Prometheus: instrumentation](https://prometheus.io/docs/practices/instrumentation/)
