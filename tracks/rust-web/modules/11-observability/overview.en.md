---
title: "11 · Observability"
lang: en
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

# 11 · Observability

🌐 [Русский](overview.ru.md) · **English**

> A log tells what happened to one request, metrics how many such requests there are, a trace where the time went. In Rust all three start with the `tracing` crate and one middleware.

## In short

The module shows a request log in JSON with an identifier, metrics for Prometheus and OpenTelemetry tracing across several services.

## Key ideas

- A request identifier links all its records and is visible to the client.
- A log is written as a structure and not a string: fields can be searched.
- A metric label is a route template and not an address.
- The trace context is passed in the `traceparent` header.
- On program exit the accumulated spans are sent explicitly.

## Minimal example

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

## When to use it and when not

| Question | Tool |
|---|---|
| why order 7 failed | the log |
| how many errors per hour, is it time to wake the on-call person | metrics |
| which of the five services is slow | tracing |
| what the processor is spent on | a profiler |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a request log with an identifier, metrics for Prometheus |
| [2. Advanced](advanced.en.md) | distributed tracing, passing context between services |
| [3. Expert](expert.en.md) | sampling, the price of labels, errors in the log, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 11-observability level 5` |
| 6. Tests | not created yet — `/learn rust-web 11-observability level 6` |

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Diagnostics and performance](../../../rust-async/modules/11-diagnostics/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [OpenTelemetry](../../../observability/modules/08-opentelemetry/overview.en.md)
- [12 · Observability (Go web)](../../../go-web/modules/12-observability/overview.en.md)
