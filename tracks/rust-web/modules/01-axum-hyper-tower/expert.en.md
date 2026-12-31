---
title: "01 · axum, hyper and Tower: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 01-axum-hyper-tower
part: 1
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# 01 · axum, hyper and Tower: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Paths

| Pattern | What matches |
|---|---|
| `/products` | the exact path |
| `/products/{id}` | one segment |
| `/files/{*path}` | the whole rest of the path |
| `/{{literal}}` | braces as text |

## When a function can be a handler

- it is `async` and its future is `Send`;
- at most 16 arguments, each an extractor;
- only the last may consume the request body;
- the result implements `IntoResponse`.

Compiler messages about violations are long; the `#[axum::debug_handler]` attribute (the `macros` feature) makes them clearer.

## Gotchas

- `Router::layer` affects only routes added **before** it.
- `merge` of two routers with the same path and method panics.
- Cloning a router is cheap: reference counters inside.
- `oneshot` consumes the service, so checks clone it.
- `poll_ready` must be awaited before `call`.

## Interview questions

<details>
<summary>What is a `Service`?</summary>


An asynchronous "request to response" function with a readiness check.


</details>

<details>
<summary>What is a `Layer`?</summary>


A wrapper building a new service from an existing one.


</details>

<details>
<summary>What is the role of hyper?</summary>


The HTTP implementation.


</details>

<details>
<summary>When is the response 405?</summary>


The path exists, the method does not.


</details>

<details>
<summary>How to check an API without a network?</summary>


`oneshot`.


</details>

<details>
<summary>What does the order of `layer` and `route` change?</summary>


Routes after `layer` are not covered by it.


</details>

<details>
<summary>What are the requirements for a handler?</summary>


`async`, `Send`, extractors, `IntoResponse`.


</details>

<details>
<summary>What happens with a duplicate route?</summary>


A panic while building.


</details>

<details>
<summary>How to capture the rest of a path?</summary>


`{*name}`.


</details>

<details>
<summary>Why `poll_ready`?</summary>


Backpressure: a service may be busy.


</details>

## Code review checklist

- No blocking work in handlers.
- Layers are added after all the routes they need.
- A `fallback` is set if a custom 404 is wanted.
- Status codes reflect the cause.
- Routes are covered by checks without a network.

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Web services (Rust)](../../../rust/modules/15-web-services/overview.en.md)
- [net/http inside (Go)](../../../go-web/modules/01-net-http/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)

## Sources

- [Handlers](https://docs.rs/axum/0.8/axum/handler/)
- [debug_handler](https://docs.rs/axum/0.8/axum/attr.debug_handler.html)
