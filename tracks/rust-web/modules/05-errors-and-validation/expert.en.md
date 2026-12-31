---
title: "05 · Errors and input validation: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 05-errors-and-validation
part: 2
tags: [rust, axum, error-handling, validation, problem-details]
versions: "Rust 1.101, axum 0.8, garde 0.23"
status: draft
updated: 2026-12-31
---

# 05 · Errors and input validation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Problem Details

RFC 9457 defines the fields of an error answer. All of them are optional, and own fields may be added.

| Field | Meaning |
|---|---|
| `type` | a URI of the error kind, the client branches on it |
| `title` | a short name, the same for the kind |
| `status` | the status code |
| `detail` | what happened this time |
| `instance` | where: for example, a request identifier |

A client needs a stable machine sign. Texts may change, while `type` is a part of the contract.

## Status codes

| Situation | Code |
|---|---|
| JSON does not parse | 400 |
| not signed in | 401 |
| not enough rights | 403 |
| no such object | 404 |
| a conflict with the current state | 409 |
| the body is too big | 413 |
| fields failed validation | 422 |
| too often | 429 |
| our error | 500 |
| temporarily unavailable | 503 |

## A panic in a handler

By default a panic ends the connection task, and the client sees a break without an answer. The `CatchPanicLayer` (the `catch-panic` feature of the tower-http crate) turns it into a 500:

```rust
use axum::{Router, body::Body, http::Request, routing::get};
use tower::ServiceExt;
use tower_http::catch_panic::CatchPanicLayer;

async fn broken() -> &'static str {
    let prices: Vec<u32> = Vec::new();
    println!("first price {}", prices[0]);
    "ok"
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    std::panic::set_hook(Box::new(|info| println!("log: {}", info.payload_as_str().unwrap_or("?"))));
    let app = Router::new().route("/", get(broken)).layer(CatchPanicLayer::new());
    let response = app.oneshot(Request::get("/").body(Body::empty())?).await?;
    println!("{}", response.status());
    Ok(())
}
```

```text
log: index out of bounds: the len is 0 but the index is 0
500 Internal Server Error
```

With `panic = "abort"` in the build profile there is nothing to catch: the process ends.

## Gotchas

- The order of layers: `CatchPanicLayer` must be outside the handler but inside logging, otherwise the request record is lost.
- Logging one error on every level litters the log. It is written once, where it turns into an answer.
- `4xx` errors are not logged at the `ERROR` level: clients cause them, and alerts become useless.
- The answer "user not found" at sign-in lets addresses be enumerated. For sign-in the reason is always general.
- `HandleErrorLayer` is needed for Tower middleware that returns an error: axum requires a service that does not fail (`Infallible`).

## Interview questions

<details>
<summary>What is needed for a handler to return `Result<T, E>`?</summary>


Both `T` and `E` implement `IntoResponse`.


</details>

<details>
<summary>How does `?` work with different errors?</summary>


Through `From` into the function's error type.


</details>

<details>
<summary>How does 400 differ from 422?</summary>


In the former the body could not be parsed, in the latter it is clear but unacceptable.


</details>

<details>
<summary>Why not return the text of an internal error?</summary>


It reveals how the system is built.


</details>

<details>
<summary>When to choose `anyhow` and when `thiserror`?</summary>


`thiserror` when the caller tells variants apart, `anyhow` when the error is only logged.


</details>

<details>
<summary>Why collect all field errors?</summary>


The client fixes them in one request.


</details>

<details>
<summary>What does "parse, don't validate" mean?</summary>


Turning input into a type that cannot hold a wrong value.


</details>

<details>
<summary>How to check that a name is unique?</summary>


With a database constraint and handling its violation.


</details>

<details>
<summary>What does the client see on a panic?</summary>


Without catching it, a broken connection.


</details>

<details>
<summary>Where to log an error?</summary>


Once, when it turns into an answer.


</details>

## Code review checklist

- No `unwrap` on request data.
- One error format, including extractor refusals.
- Internal texts do not get into the answer.
- Codes fit the meaning.
- Uniqueness is ensured by the database.

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [State and configuration](../04-state-and-configuration/overview.en.md)
- [Error handling (Rust)](../../../rust/modules/05-error-handling/overview.en.md)
- [Validation and errors (Go)](../../../go-web/modules/05-validation-and-errors/overview.en.md)
- [Errors and middleware (FastAPI)](../../../fastapi/modules/05-errors-and-middleware/overview.en.md)

## Sources

- [RFC 9457: Problem Details](https://www.rfc-editor.org/rfc/rfc9457)
- [RFC 9110: status codes](https://www.rfc-editor.org/rfc/rfc9110#name-status-codes)
- [CatchPanicLayer](https://docs.rs/tower-http/latest/tower_http/catch_panic/)
