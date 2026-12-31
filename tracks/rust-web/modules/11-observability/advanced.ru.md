---
title: "11 · Наблюдаемость: продвинутая теория"
lang: ru
track: rust-web
kind: module
doc: advanced
slug: 11-observability
part: 3
tags: [rust, axum, tracing, prometheus, opentelemetry, observability]
versions: "Rust 1.101, axum 0.8, tracing 0.1, metrics 0.25, OpenTelemetry 0.33"
status: draft
updated: 2026-12-31
---

# 11 · Наблюдаемость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Трасса через несколько сервисов

**Трасса** (trace) — дерево спанов одного запроса, в том числе из разных сервисов. OpenTelemetry — общий стандарт, а `tracing-opentelemetry` превращает уже имеющиеся спаны `tracing` в спаны трассы:

```rust
use opentelemetry::{global, trace::TracerProvider};
use opentelemetry_sdk::{
    propagation::TraceContextPropagator,
    trace::{InMemorySpanExporter, SdkTracerProvider},
};
use std::collections::HashMap;
use tracing::{Instrument, info_span, instrument};
use tracing_opentelemetry::OpenTelemetrySpanExt;
use tracing_subscriber::layer::SubscriberExt;
use tracing_subscriber::util::SubscriberInitExt;

#[instrument]
async fn load_order(id: u32) {
    tokio::task::yield_now().await;
}

// service "shop": puts the context into the outgoing headers
async fn shop() -> HashMap<String, String> {
    load_order(7).await;
    let mut headers = HashMap::new();
    let context = tracing::Span::current().context();
    global::get_text_map_propagator(|propagator| propagator.inject_context(&context, &mut headers));
    headers
}

#[tokio::main]
async fn main() {
    let exporter = InMemorySpanExporter::default(); // a real service sends OTLP
    let provider = SdkTracerProvider::builder().with_simple_exporter(exporter.clone()).build();
    global::set_text_map_propagator(TraceContextPropagator::new());
    tracing_subscriber::registry()
        .with(tracing_opentelemetry::layer().with_tracer(provider.tracer("tea")))
        .init();

    let headers = shop().instrument(info_span!("GET /orders/{id}")).await;
    println!("traceparent has {} parts", headers["traceparent"].split('-').count());

    // service "bank": continues the same trace
    let parent = global::get_text_map_propagator(|propagator| propagator.extract(&headers));
    let span = info_span!("POST /charge");
    let _ = span.set_parent(parent);
    async {}.instrument(span).await;

    let spans = exporter.get_finished_spans().unwrap();
    let trace = spans[0].span_context.trace_id();
    for span in &spans {
        let parent = spans.iter().find(|other| other.span_context.span_id() == span.parent_span_id);
        let parent = parent.map_or("-", |span| &span.name);
        println!("{} <- {parent}, same trace: {}", span.name, span.span_context.trace_id() == trace);
    }
}
```

```text
traceparent has 4 parts
load_order <- GET /orders/{id}, same trace: true
GET /orders/{id} <- -, same trace: true
POST /charge <- GET /orders/{id}, same trace: true
```

Разбор:

- `load_order` оказался внутри `GET /orders/{id}` без лишнего кода: спаны вложены.
- `inject_context` записал в заголовки `traceparent`: версия, номер трассы, номер родителя и флаги.
- «Банк» извлёк контекст и продолжил ту же трассу. В одном процессе мы лишь изобразили два сервиса; настоящий запрос передаёт те же заголовки по сети.

В axum извлечение и запись делает middleware: готовые есть в `axum-tracing-opentelemetry`, для `reqwest` — в `reqwest-tracing`.

## Отправка

```rust
let exporter = opentelemetry_otlp::SpanExporter::builder().with_tonic().build()?;
let provider = SdkTracerProvider::builder()
    .with_batch_exporter(exporter)
    .with_resource(Resource::builder().with_service_name("shop").build())
    .build();
// before exit, or the last spans are lost
provider.shutdown()?;
```

> ⚠️ Проверить: отправка по OTLP в [коллектор](../../../observability/modules/11-collector/overview.ru.md) не запускалась; выше спаны собирались в памяти.

## Что писать на каком уровне

| Уровень | Что | Пример |
|---|---|---|
| `error` | нужно вмешательство | платёж списан, заказ не сохранён |
| `warn` | справились, но странно | поставщик ответил с третьей попытки |
| `info` | события предметной области | заказ оформлен |
| `debug` | подробности для разработчика | текст запроса |

Ответ 404 — не `error`: ошибся клиент. Уровни переключают без пересборки: `RUST_LOG=info,tea_shop::payments=debug`.

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Диагностика и производительность](../../../rust-async/modules/11-diagnostics/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [OpenTelemetry](../../../observability/modules/08-opentelemetry/overview.ru.md)

## Источники

- [tracing-opentelemetry](https://docs.rs/tracing-opentelemetry/0.34/tracing_opentelemetry/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [EnvFilter](https://docs.rs/tracing-subscriber/0.3/tracing_subscriber/filter/struct.EnvFilter.html)
