---
title: "03 · Middleware: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 03-middleware
part: 1
tags: [rust, axum, middleware, tower, tower-http]
versions: "Rust 1.101, axum 0.8, Tower 0.5, tower-http 0.7"
status: draft
updated: 2026-12-31
---

# 03 · Middleware: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Your own Layer

`from_fn` is enough for most cases. A separate type is needed for a configurable layer usable outside axum:

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::Request;
use axum::routing::get;
use std::sync::Arc;
use std::sync::atomic::{AtomicUsize, Ordering};
use std::task::{Context, Poll};
use tower::{Layer, Service, ServiceExt};

#[derive(Clone)]
struct CountLayer(Arc<AtomicUsize>);

impl<S> Layer<S> for CountLayer {
    type Service = Count<S>;

    fn layer(&self, inner: S) -> Self::Service {
        Count { inner, hits: self.0.clone() }
    }
}

#[derive(Clone)]
struct Count<S> {
    inner: S,
    hits: Arc<AtomicUsize>,
}

impl<S: Service<Request>> Service<Request> for Count<S> {
    type Response = S::Response;
    type Error = S::Error;
    type Future = S::Future;

    fn poll_ready(&mut self, cx: &mut Context<'_>) -> Poll<Result<(), Self::Error>> {
        self.inner.poll_ready(cx)
    }

    fn call(&mut self, request: Request) -> Self::Future {
        self.hits.fetch_add(1, Ordering::Relaxed);
        self.inner.call(request)
    }
}

#[tokio::main]
async fn main() {
    let hits = Arc::new(AtomicUsize::new(0));
    let app = Router::new().route("/", get(|| async {})).layer(CountLayer(hits.clone()));
    for _ in 0..3 {
        app.clone().oneshot(Request::new(Body::empty())).await.unwrap();
    }
    println!("hits: {}", hits.load(Ordering::Relaxed));
}
```

```text
hits: 3
```

A `Layer` builds a service, and the service implements `poll_ready` and `call`. Readiness is passed to the inner service.

## Ways of attaching

| Way | Affects |
|---|---|
| `Router::layer` | all routes added before and the `fallback` |
| `Router::route_layer` | only matched routes |
| `MethodRouter::layer` | the methods of one route |
| wrapping the whole `Router` outside | route selection too |

## Gotchas

- Rewriting a URI with `Router::layer` is too late: the route is chosen. Wrap the whole `Router` for that.
- A layer whose service returns an error needs `HandleErrorLayer`: in axum a service error must be `Infallible`.
- `route_layer` on an empty router panics.
- State in a layer is shared between copies with `Arc`: services are cloned.
- A timeout drops the handler's future but does not cancel tasks already spawned.

## Interview questions

<details>
<summary>What is middleware?</summary>


Code around a handler.


</details>

<details>
<summary>Which layer is outer with two `layer` calls?</summary>


The one added last.


</details>

<details>
<summary>How does `route_layer` differ from `layer`?</summary>


It does not affect unmatched paths.


</details>

<details>
<summary>How to pass data to a handler?</summary>


Request extensions.


</details>

<details>
<summary>How to stop processing?</summary>


Return a response without calling `next`.


</details>

<details>
<summary>What is `ServiceBuilder`?</summary>


Assembling layers in the order the request passes them.


</details>

<details>
<summary>What happens on a timeout?</summary>


The future is dropped, the client gets the set status.


</details>

<details>
<summary>Why `HandleErrorLayer`?</summary>


To turn a service error into a response.


</details>

<details>
<summary>Why is layer state in an `Arc`?</summary>


Services are cloned.


</details>

<details>
<summary>When to write your own `Layer`?</summary>


When a reusable configurable layer is needed.


</details>

## Code review checklist

- The layer order is thought through.
- Open and closed routes are separated.
- There is a timeout and a body limit.
- Secrets do not reach the log.
- Layer errors are turned into responses.

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [axum, hyper and Tower](../01-axum-hyper-tower/overview.en.md)
- [Middleware (Go)](../../../go-web/modules/03-middleware/overview.en.md)
- [Errors and middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)

## Sources

- [Writing middleware](https://docs.rs/axum/0.8/axum/middleware/index.html#writing-middleware)
- [HandleErrorLayer](https://docs.rs/axum/0.8/axum/error_handling/struct.HandleErrorLayer.html)
