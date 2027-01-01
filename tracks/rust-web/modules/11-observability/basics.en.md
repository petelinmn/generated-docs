---
title: "11 · Observability: basics"
lang: en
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

# 11 · Observability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [middleware](../03-middleware/basics.en.md), [spans](../../../rust-async/modules/11-diagnostics/basics.en.md) · **Time:** ~1 h

## What this module is about

A customer writes: "The order did not go through yesterday around seven". The log holds thousands of lines, and it is unclear which are theirs. By the end of the module the reader can:

- find all records of one request;
- count requests, errors and latencies;
- give metrics to Prometheus.

## Model: a patient's record and a summary

A **log** is a patient's record: everything that happened to them, in order. Every sheet carries the record number, otherwise sheets of different people mix. **Metrics** are the head physician's summary: how many were seen, how many waited longer than an hour. The summary shows that something is wrong, the record shows what exactly.

```mermaid
flowchart LR
  R[request] --> I[id: req-1]
  I --> L[log: every line has the id]
  I --> M[metrics: +1 to a counter]
  M --> P[Prometheus]
  L --> S[log storage]
```

## Setup

```bash
cargo add tower-http --features trace,request-id,util
cargo add tracing metrics metrics-exporter-prometheus
cargo add tracing-subscriber --features json,env-filter
```

## A log with an identifier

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

Walkthrough:

- `set_x_request_id` gives the request a number unless a proxy has sent one. `propagate_x_request_id` returns it to the client: this is the number a customer tells support.
- `make_span_with` opens a [span](../../../rust-async/modules/11-diagnostics/basics.en.md) with the number, method and path. The record "reading the order" was made inside a handler that knows nothing of the number, yet the number is there.
- Every line is JSON. A storage finds `status >= 500` without parsing text.
- The order of layers matters: first the number, then the log.

Passwords, tokens and bodies with personal data are not written to the log.

## Metrics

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

Walkthrough:

- A **counter** only grows: Prometheus computes requests per second from it.
- A **histogram** sorts durations into buckets: "95% of requests are faster than 250 ms" is obtained from them.
- A **gauge** shows the current value.
- The label `route` is the template `/orders/{id}`: `MatchedPath` is available because the layer is added with `route_layer`. With a real address every order would create a new series, and Prometheus would run out of memory.
- `/metrics` is added after the layer and does not count itself. This address is not opened to the outside.

## When to use

| Criterion | Log | Metrics | Traces |
|---|---|---|---|
| detail | a separate request | only numbers | the path of a request |
| price as the load grows | grows | constant | regulated by sampling |
| for alerts | bad | good | bad |

One starts with a log and four metrics: traffic, errors, latency, saturation. More about the tools: the [Observability](../../../observability/overview.en.md) track.

## Try it yourself

<details>
<summary>Send a request with the header `x-request-id: from-proxy`. What changes?</summary>


The log and the response hold `from-proxy`: a ready number is not replaced.


</details>

<details>
<summary>Replace `route_layer` with `layer` and request `/missing`. What is the label?</summary>


`unknown`: the layer now sees unknown addresses too, and they have no template.


</details>

## Beginner mistakes

- ❌ `println!` → ✅ `tracing` with fields.
- ❌ An order number in a label → ✅ in a log field.
- ❌ Average latency → ✅ a histogram and percentiles.

## Summary

- One number links the records of a request.
- Metrics answer "how many", a log "why".
- Labels take values from a small set.

**Next:** how to build and release a service: [module 12](../12-delivery/overview.en.md).

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Diagnostics and performance](../../../rust-async/modules/11-diagnostics/overview.en.md)
- [Instrumenting applications](../../../observability/modules/09-instrumenting-applications/overview.en.md)
- [OpenTelemetry](../../../observability/modules/08-opentelemetry/overview.en.md)

## Sources

- [tower_http::trace](https://docs.rs/tower-http/0.7/tower_http/trace/index.html)
- [metrics](https://docs.rs/metrics/0.25/metrics/)
- [Prometheus: instrumentation](https://prometheus.io/docs/practices/instrumentation/)
