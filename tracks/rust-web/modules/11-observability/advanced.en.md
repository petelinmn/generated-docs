---
title: "11 · Observability: advanced"
lang: en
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

# 11 · Observability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A trace across several services

A **trace** is the tree of spans of one request, including those from different services. OpenTelemetry is the common standard, and `tracing-opentelemetry` turns the existing `tracing` spans into trace spans:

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

Walkthrough:

- `load_order` ended up inside `GET /orders/{id}` without extra code: the spans are nested.
- `inject_context` wrote `traceparent` into the headers: the version, the trace number, the parent number and flags.
- The "bank" extracted the context and continued the same trace. Within one process we merely acted out two services; a real request passes the same headers over the network.

In axum a middleware does the extraction and writing: ready ones are in `axum-tracing-opentelemetry`, for `reqwest` in `reqwest-tracing`.

## Sending

```rust
let exporter = opentelemetry_otlp::SpanExporter::builder().with_tonic().build()?;
let provider = SdkTracerProvider::builder()
    .with_batch_exporter(exporter)
    .with_resource(Resource::builder().with_service_name("shop").build())
    .build();
// before exit, or the last spans are lost
provider.shutdown()?;
```

> ⚠️ Verify: sending over OTLP to a [collector](../../../observability/modules/11-collector/overview.en.md) was not run; above, the spans were gathered in memory.

## What to write at which level

| Level | What | Example |
|---|---|---|
| `error` | intervention is needed | a payment was charged, the order was not saved |
| `warn` | coped, but strange | the supplier answered on the third attempt |
| `info` | domain events | an order was placed |
| `debug` | details for a developer | the text of a query |

A 404 response is not an `error`: the client made the mistake. Levels are switched without a rebuild: `RUST_LOG=info,tea_shop::payments=debug`.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Diagnostics and performance](../../../rust-async/modules/11-diagnostics/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [OpenTelemetry](../../../observability/modules/08-opentelemetry/overview.en.md)

## Sources

- [tracing-opentelemetry](https://docs.rs/tracing-opentelemetry/0.34/tracing_opentelemetry/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [EnvFilter](https://docs.rs/tracing-subscriber/0.3/tracing_subscriber/filter/struct.EnvFilter.html)
