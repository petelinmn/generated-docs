---
title: "Rust: web services"
lang: en
track: rust-web
kind: track
doc: overview
slug: rust-web
tags: [rust, web, axum, tower, hyper]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
default_level: 4
status: draft
updated: 2026-12-31
---

# Rust: web services

🌐 [Русский](overview.ru.md) · **English**

## In short

HTTP services in [Rust](../rust/overview.en.md) are usually assembled from hyper (the protocol), Tower (middleware) and axum (routes and extractors). The track covers a whole service: from a handler to observability and delivery. The first introduction is in [module 15 of the Rust track](../rust/modules/15-web-services/overview.en.md).

**Prerequisites:** Rust: modules 01–03, 05, 08, 13; HTTP.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is the API of the "Tea Stall" online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Libraries | axum 0.8, Tower 0.5, tower-http 0.7, serde |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `cargo new learn`, add crates with `cargo add`, paste the code into `src/main.rs`, `cargo run` |

> The examples were run on Windows with Rust 1.101.0 (`x86_64-pc-windows-gnullvm`).

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · axum, hyper and Tower](modules/01-axum-hyper-tower/overview.en.md) — `Router`, a handler, a service, running and checking without a network
- [02 · Extractors and responses](modules/02-extractors-and-responses/overview.en.md) — `Path`, `Query`, `Json`, ordering, custom extractors, `IntoResponse`
- [03 · Middleware](modules/03-middleware/overview.en.md) — `from_fn`, Tower layers, ordering, timeouts and limits
- [04 · State and configuration](modules/04-state-and-configuration/overview.en.md) — `State`, `FromRef`, settings from the environment

### Part 2. Advanced topics

- [05 · Errors and validation](modules/05-errors-and-validation/overview.en.md) — one error format, extractor rejections
- [06 · Authentication and security](modules/06-authentication/overview.en.md) — sessions, JWT, CORS, TLS
- [07 · OpenAPI](modules/07-openapi/overview.en.md) — a specification from code and code from a specification
- [08 · HTTP client](modules/08-http-client/overview.en.md) — reqwest, timeouts, retries
- [09 · Testing](modules/09-testing/overview.en.md) — `oneshot`, integration tests

### Part 3. Expert topics

- [10 · Reliability](modules/10-reliability/overview.en.md) — shutdown, overload, rate limits
- [11 · Observability](modules/11-observability/overview.en.md) — `tracing`, metrics, traces
- [12 · Performance and delivery](modules/12-delivery/overview.en.md) — build profiles, images, load

## Related tracks

- [Rust](../rust/overview.en.md)
- [Rust: async and Tokio](../rust-async/overview.en.md)
- [Rust: databases](../rust-databases/overview.en.md)

## Sources

- [The Rust Programming Language: async](https://doc.rust-lang.org/book/ch17-00-async-await.html)
- [axum documentation](https://docs.rs/axum/0.8/axum/)
