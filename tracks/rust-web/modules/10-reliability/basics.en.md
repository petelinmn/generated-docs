---
title: "10 · Reliability: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 10-reliability
part: 3
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 10 · Reliability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [middleware](../03-middleware/basics.en.md), [limits and a refusal](../../../rust-async/modules/12-design-patterns/basics.en.md) · **Time:** ~1 h

## What this module is about

Before the holidays the "Tea Stall" got twenty times more customers. The service did not fall but answered in a minute, and customers left after pressing "refresh" five times. By the end of the module the reader can:

- limit the load and refuse quickly;
- tell a balancer whether the service is ready;
- restart a service without lost orders.

## Model: a cafe at rush hour

A cafe has twenty seats. If two hundred people are let in, nobody eats: the waiters cannot pass between the tables. So at the entrance they say "no seats, come in ten minutes". Before closing, the "open" sign is taken down in advance, and those already eating are not thrown out.

```mermaid
flowchart LR
  B[balancer] -->|/ready?| S
  B --> L{free place?}
  subgraph S[service]
    L -->|no| R[503 + Retry-After]
    L -->|yes| H[handler]
  end
```

## Setup

```bash
cargo add tower --features util,limit,load-shed
```

## A limit of simultaneous requests

```rust
use axum::{
    BoxError, Router, body::Body, error_handling::HandleErrorLayer, http::{Request, StatusCode}, routing::get,
};
use std::time::Duration;
use tokio::task::JoinSet;
use tower::{ServiceBuilder, ServiceExt, limit::GlobalConcurrencyLimitLayer};

async fn report() -> &'static str {
    tokio::time::sleep(Duration::from_millis(100)).await;
    "report"
}

fn app() -> Router {
    let protection = ServiceBuilder::new()
        .layer(HandleErrorLayer::new(|_: BoxError| async {
            (StatusCode::SERVICE_UNAVAILABLE, [("retry-after", "1")], "busy, try again")
        }))
        .load_shed() // no free place: an error at once, no queue
        .layer(GlobalConcurrencyLimitLayer::new(2));
    Router::new()
        .route("/report", get(report))
        .layer(protection)
        .route("/health", get(|| async { "ok" })) // added later: not limited
}

#[tokio::main]
async fn main() {
    let app = app();
    let mut clients = JoinSet::new();
    for _ in 0..5 {
        let request = Request::get("/report").body(Body::empty()).unwrap();
        let service = app.clone();
        clients.spawn(async move { service.oneshot(request).await.unwrap().status().as_u16() });
    }
    let mut answers = clients.join_all().await;
    answers.sort();
    println!("{answers:?}");
}
```

```text
[200, 200, 503, 503, 503]
```

Walkthrough:

- `GlobalConcurrencyLimitLayer` lets two in. By itself it would make the others **wait**.
- `load_shed` turns "no place" into an error, and `HandleErrorLayer` turns the error into a `503` response. The layers read from top to bottom, like the path of a request.
- `Retry-After` hints to a good client when to return.
- `/health` is added after `layer` and is not under the limit. Otherwise the balancer would consider an overloaded service dead and restart it at the worst moment.

## Alive and ready

```rust
use axum::{Router, body::Body, extract::State, http::{Request, StatusCode}, routing::get};
use std::sync::Arc;
use std::sync::atomic::{AtomicBool, Ordering};
use tower::ServiceExt;

#[derive(Clone, Default)]
struct Health {
    ready: Arc<AtomicBool>,
}

async fn ready(State(health): State<Health>) -> StatusCode {
    if health.ready.load(Ordering::Relaxed) { StatusCode::OK } else { StatusCode::SERVICE_UNAVAILABLE }
}

fn app(health: Health) -> Router {
    Router::new()
        .route("/live", get(|| async { StatusCode::OK }))
        .route("/ready", get(ready))
        .with_state(health)
}

#[tokio::main]
async fn main() {
    let health = Health::default();
    let app = app(health.clone());
    for (moment, value) in [("starting", false), ("working", true), ("stopping", false)] {
        health.ready.store(value, Ordering::Relaxed);
        let mut line = format!("{moment}:");
        for path in ["/live", "/ready"] {
            let request = Request::get(path).body(Body::empty()).unwrap();
            let status = app.clone().oneshot(request).await.unwrap().status();
            line += &format!(" {path} {}", status.as_u16());
        }
        println!("{line}");
    }
}
```

```text
starting: /live 200 /ready 503
working: /live 200 /ready 200
stopping: /live 200 /ready 503
```

- **Liveness**: the process has not hung. A negative answer means "restart me".
- **Readiness**: requests may be sent. A negative one means "do not send for now".

An unavailable database is "not ready" and not "not alive": a restart does not repair it. This is how [Kubernetes](../../../kubernetes/overview.en.md) asks.

## Shutdown

```rust
async fn stop_signal(health: Health) {
    let ctrl_c = tokio::signal::ctrl_c();
    #[cfg(unix)]
    {
        use tokio::signal::unix::{SignalKind, signal};
        let mut term = signal(SignalKind::terminate()).expect("a signal handler");
        tokio::select! { _ = ctrl_c => {}, _ = term.recv() => {} }
    }
    #[cfg(not(unix))]
    ctrl_c.await.expect("a signal handler");

    health.ready.store(false, Ordering::Relaxed); // the balancer stops sending requests
    tokio::time::sleep(Duration::from_secs(5)).await; // it needs time to notice
}

axum::serve(listener, app).with_graceful_shutdown(stop_signal(health)).await?;
```

The order: withdraw readiness, wait until the balancer notices, and only then close the entrance and [wait for started requests](../../../rust-async/modules/05-timeouts-and-shutdown/basics.en.md). Without the pause some new requests come to a closed door.

> ⚠️ Verify: the reaction to SIGTERM was not checked by running in this module: the examples ran on Windows.

## When to use

| Technique | Where | What replaces it |
|---|---|---|
| a request limit | every service | a limit in the proxy if there is one for all |
| a refusal instead of a queue | a person waits for the answer | a message queue if waiting is possible |
| `/live`, `/ready` | there is a balancer or an orchestrator | not needed by a lone program |

General techniques without a tie to a language: [reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md).

## Try it yourself

<details>
<summary>Remove `.load_shed()`. What does the output become?</summary>


Five `200` answers: extra requests wait for their turn.


</details>

<details>
<summary>Move `/health` above `.layer(…)`. What happens under load?</summary>


The check gets a `503` as well, and the service is restarted.


</details>

## Beginner mistakes

- ❌ An endless queue → ✅ a limit and a `503`.
- ❌ Checking the database in `/live` → ✅ in `/ready`.
- ❌ Ending immediately on a signal → ✅ a graceful shutdown.

## Summary

- A limit protects those who can still be served.
- Readiness controls the flow of requests.
- A shutdown is a procedure and not an instant.

**Next:** how to see what happens inside: [module 11](../11-observability/overview.en.md).

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Designing asynchronous programs](../../../rust-async/modules/12-design-patterns/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [API security](../../../application-security/modules/11-api-security/overview.en.md)

## Sources

- [tower::load_shed](https://docs.rs/tower/0.5/tower/load_shed/index.html)
- [GlobalConcurrencyLimitLayer](https://docs.rs/tower/0.5/tower/limit/struct.GlobalConcurrencyLimitLayer.html)
- [axum: error handling](https://docs.rs/axum/0.8/axum/error_handling/index.html)
