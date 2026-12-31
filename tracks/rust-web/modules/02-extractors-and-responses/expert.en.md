---
title: "02 · Extractors and responses: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 02-extractors-and-responses
part: 1
tags: [rust, axum, extractors, serde, json]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 02 · Extractors and responses: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Extractors

| Extractor | Reads | Body |
|---|---|---|
| `Path<T>` | path parameters | no |
| `Query<T>` | the query string | no |
| `HeaderMap`, `Method`, `Uri` | request parts | no |
| `State<S>` | application state | no |
| `Extension<T>` | request extensions | no |
| `String`, `Bytes` | the body | yes |
| `Json<T>`, `Form<T>` | the body, or the query string for `Form` on `GET` | yes |
| `Request` | the whole request | yes |

## Gotchas

- `Option<T>` as an extractor does not work for every type: in axum 0.8 a type must support it separately.
- A missing `Extension` gives 500: a mistake in assembling the application, not the client's.
- `Json` requires `content-type: application/json`.
- Extra JSON fields are silently skipped without `#[serde(deny_unknown_fields)]`.
- A `StatusCode` in a response tuple overrides the status of the whole construction.

## Interview questions

<details>
<summary>What is an extractor?</summary>


A type getting a value from a request.


</details>

<details>
<summary>Why is the body last?</summary>


It is read once and consumes the request.


</details>

<details>
<summary>How does `FromRequestParts` differ from `FromRequest`?</summary>


It has no access to the body.


</details>

<details>
<summary>When 415?</summary>


The wrong `content-type`.


</details>

<details>
<summary>When 422?</summary>


The JSON is valid but does not match the type.


</details>

<details>
<summary>How to handle a rejection yourself?</summary>


Take `Result<T, Rejection>` or write your own extractor.


</details>

<details>
<summary>What is `IntoResponse`?</summary>


Turning a value into a response.


</details>

<details>
<summary>What is the default body limit?</summary>


2 MB.


</details>

<details>
<summary>What to return after creation?</summary>


201 and `Location`.


</details>

<details>
<summary>How to reject extra fields?</summary>


`deny_unknown_fields`.


</details>

## Code review checklist

- The body extractor is last.
- The body limit is set deliberately.
- Status codes match the situation.
- Internal details do not leak into a rejection.
- Identity is not taken from an unverified header.

## Related materials

- [axum, hyper and Tower](../01-axum-hyper-tower/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- [Requests and responses (Go)](../../../go-web/modules/02-requests-and-responses/overview.en.md)

## Sources

- [FromRequest](https://docs.rs/axum/0.8/axum/extract/trait.FromRequest.html)
- [Optional extractors](https://docs.rs/axum/0.8/axum/extract/index.html#optional-extractors)
