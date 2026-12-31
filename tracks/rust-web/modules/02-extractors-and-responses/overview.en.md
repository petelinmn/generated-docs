---
title: "02 · Extractors and responses"
lang: en
track: rust-web
kind: module
doc: overview
slug: 02-extractors-and-responses
part: 1
levels: [1, 2, 3, 4]
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 02 · Extractors and responses

🌐 [Русский](overview.ru.md) · **English**

> An extractor is an argument type that takes its data from the request itself. Anything implementing `IntoResponse` can be returned from a handler.

## In short

The module covers the ready extractors, forming responses, rejections and custom extractors.

## Key ideas

- The argument type says where data comes from and how it is checked.
- An unsuitable request is rejected before the handler.
- The request body is read once, so such an extractor comes last.
- A tuple assembles a response from a status, headers and a body.
- The body is limited by default.

## Minimal example

```rust
async fn create(Json(product): Json<Product>) -> (StatusCode, Json<Product>) {
    (StatusCode::CREATED, Json(product))
}
```

## When to use it and when not

| Data | Extractor |
|---|---|
| a part of the path | `Path` |
| parameters after `?` | `Query` |
| a JSON body | `Json` |
| a form | `Form` |
| headers | `HeaderMap` or your type |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `Path`, `Query`, `Json`, statuses and headers |
| [2. Advanced](advanced.en.md) | extractor rejections, a custom extractor |
| [3. Expert](expert.en.md) | ordering, body limit, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 02-extractors-and-responses level 5` |
| 6. Tests | not created yet — `/learn rust-web 02-extractors-and-responses level 6` |

## Related materials

- [axum, hyper and Tower](../01-axum-hyper-tower/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- [Requests and responses (Go)](../../../go-web/modules/02-requests-and-responses/overview.en.md)
