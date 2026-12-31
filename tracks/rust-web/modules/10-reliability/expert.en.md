---
title: "10 · Reliability: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 10-reliability
part: 3
tags: [rust, axum, tower, rate-limiting, load-shedding, idempotency, resilience]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 10 · Reliability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Which limit to choose

Little's law: simultaneous requests = flow × response time. With 200 requests per second and 50 ms it is 10. The limit is set with a margin, for example 30–50, and checked with load: it is raised while the throughput grows and stopped when only the latency grows.

If a pool of 10 connections stands behind the handler, a limit of 1000 requests merely moves the queue to the pool. The pool must have a short waiting time as well.

## Slow clients

`TimeoutLayer` limits the handler but not reading the headers or a slow delivery of the response. The Slowloris attack holds thousands of half-open connections. The protection:

- a proxy (nginx, Envoy) in front of the service: it accepts the request as a whole;
- `header_read_timeout` in `hyper_util` with your own accept loop;
- a limit of connections.

## Gotchas

- `ConcurrencyLimitLayer` in `Router::layer` applies to every route separately: each has its own limit. `GlobalConcurrencyLimitLayer` gives a shared one.
- `load_shed` below the limiter refuses nothing: it must stand outside.
- `CatchPanicLayer` saves the response, but a poisoned `std::sync::Mutex` stays poisoned.
- A place in the limit is freed when the **response** is ready and not when the body is sent: the limit hardly counts streaming responses.
- The client disconnected: hyper drops the handler's future at the nearest `await`. Actions that must not be interrupted are moved to `tokio::spawn`.
- The same `Retry-After` for everyone returns everyone at once: add randomness.

## Interview questions

<details>
<summary>How do 429 and 503 differ?</summary>


429: this client exceeded a limit; 503: the service is overloaded or unavailable.


</details>

<details>
<summary>Why is a refusal better than a queue?</summary>


A queue increases the latency for everyone, while clients leave and retry.


</details>

<details>
<summary>Does liveness or readiness check the database?</summary>


Readiness. Restarting the process does not repair the database.


</details>

<details>
<summary>Why a pause between withdrawing readiness and the shutdown?</summary>


The balancer does not learn of the change at once.


</details>

<details>
<summary>How does a token bucket work?</summary>


Tokens are refilled at a constant speed up to a limit; a request spends one.


</details>

<details>
<summary>How to make a `POST` safe to retry?</summary>


An idempotency key and the answer saved in the same transaction.


</details>

<details>
<summary>How to estimate the number of simultaneous requests?</summary>


Multiply the flow by the response time.


</details>

<details>
<summary>What happens to a handler if the client left?</summary>


Its future is dropped at an `await`.


</details>

<details>
<summary>Where to limit the rate with five instances?</summary>


In a shared store or a proxy; local limits add up.


</details>

<details>
<summary>Is a proxy in front of axum needed?</summary>


Not mandatory, but it takes on TLS, slow clients and balancing.


</details>

## Code review checklist

- Every wait has a limit, queues have a size.
- Health checks are not under the shared limit.
- Repeating a changing request is safe.
- Actions that must not be interrupted do not depend on the connection.
- The shutdown fits the orchestrator's deadline.

## Related materials

- [Middleware](../03-middleware/overview.en.md)
- [Designing asynchronous programs](../../../rust-async/modules/12-design-patterns/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [API security](../../../application-security/modules/11-api-security/overview.en.md)

## Sources

- [axum: Router::layer](https://docs.rs/axum/0.8/axum/struct.Router.html#method.layer)
- [ConcurrencyLimitLayer](https://docs.rs/tower/0.5/tower/limit/struct.ConcurrencyLimitLayer.html)
- [Google SRE: handling overload](https://sre.google/sre-book/handling-overload/)
