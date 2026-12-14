---
title: "15 · Web services: expert"
lang: en
track: rust
kind: module
doc: expert
slug: 15-web-services
part: 2
tags: [rust, web, http, rest-api, axum]
versions: "Rust 1.100; edition 2024; axum 0.8; tokio 1.54"
status: draft
updated: 2026-12-08
---

# 15 · Web services: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Handler rules, limits and pitfalls.

## Argument order

Extractors working on request parts implement `FromRequestParts`, those reading the body implement `FromRequest`. The body is read once, so such an argument must be last.

`src/main.rs`:

```rust
use axum::extract::State;
use axum::{Router, routing::post};

// The body extractor is not the last argument.
async fn handler(body: String, State(n): State<u32>) -> String {
    format!("{body} {n}")
}

fn main() {
    let _app: Router = Router::new().route("/", post(handler)).with_state(1);
}
```

```console
$ cargo build -q
error[E0277]: the trait bound `fn(String, State<u32>) -> impl Future<Output = String> {handler}: Handler<_, _>` is not satisfied
    |
 10 |     let _app: Router = Router::new().route("/", post(handler)).with_state(1);
    |                                                 ---- ^^^^^^^ the trait `Handler<_, _>` is not implemented for fn item `fn(String, State<u32>) -> impl Future<Output = String> {handler}`
    |                                                 |
    |                                                 required by a bound introduced by this call
    |
    = note: Consider using `#[axum::debug_handler]` to improve the error message
note: required by a bound in `post`
    |
167 |             H: Handler<T, S>,
    |                ^^^^^^^^^^^^^ required by this bound in `post`
...
445 | top_level_handler_fn!(post, POST);
    | --------------------------------- in this macro invocation
    = note: this error originates in the macro `top_level_handler_fn` (in Nightly builds, run with -Z macro-backtrace for more info)

For more information about this error, try `rustc --explain E0277`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

The message does not name the cause directly. The `#[axum::debug_handler]` attribute (feature `macros`) gives a readable diagnostic.

## Path syntax

In axum 0.8 parameters are written `{id}` and `{*rest}`. The old form panics while the router is built:

`src/main.rs`:

```rust
use axum::{Router, routing::get};

fn main() {
    let _app: Router = Router::new().route("/users/:id", get(|| async { "x" }));
}
```

```console
$ cargo run -q

thread 'main' panicked at src\main.rs:4:38:
Path segments must not start with `:`. For capture groups, use `{capture}`. If you meant to literally match a segment starting with a colon, call `without_v07_checks` on the router.
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

## Body size

`src/main.rs`:

```rust
use axum::extract::DefaultBodyLimit;
use axum::{Router, body::Body, http::Request, routing::post};
use tower::ServiceExt;

async fn size(body: String) -> String {
    body.len().to_string()
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/default", post(size))
        .route("/small", post(size).layer(DefaultBodyLimit::max(8)));

    call(&app, "POST", "/default", "0123456789").await;
    call(&app, "POST", "/small", "01234567").await;
    call(&app, "POST", "/small", "0123456789").await;
}

// Sends a request straight into the router: no sockets involved.
async fn call(app: &Router, method: &str, uri: &str, body: &str) {
    let mut request = Request::builder().method(method).uri(uri);
    if !body.is_empty() {
        request = request.header("content-type", "application/json");
    }
    let request = request.body(Body::from(body.to_string())).unwrap();
    let response = app.clone().oneshot(request).await.unwrap();
    let status = response.status().as_u16();
    let bytes = axum::body::to_bytes(response.into_body(), 64 * 1024)
        .await
        .unwrap();
    println!(
        "{method} {uri} -> {status} {}",
        String::from_utf8_lossy(&bytes)
    );
}
```

```console
$ cargo run -q
POST /default -> 200 10
POST /small -> 200 8
POST /small -> 413 Failed to buffer the request body: length limit exceeded
```

By default the extractors that buffer the body (`String`, `Bytes`, `Json`, `Form`) accept at most 2 MB.

> ⚠️ Check: The 2 MB value comes from the `DefaultBodyLimit` documentation; only the explicit limit was checked here.

## Reference

| Extractor | Takes |
|---|---|
| `Path<T>` | path parameters |
| `Query<T>` | the query string |
| `HeaderMap`, `Method`, `Uri` | request parts |
| `State<S>` | router state |
| `Extension<T>` | a value inserted by a layer |
| `String`, `Bytes`, `Json<T>`, `Form<T>` | the body |
| `Request` | the whole request |
| `Option<T>`, `Result<T, T::Rejection>` | optionality or your own rejection handling |

| Response | Gives |
|---|---|
| `&str`, `String` | `text/plain` |
| `Json<T>` | `application/json` |
| `StatusCode` | status only |
| `(StatusCode, HeaderMap, body)` | all of them |
| `Redirect`, `Html`, `Sse` | special responses |
| `Result<T, E>` | both sides must be `IntoResponse` |

`Option<T>` as an extractor is not available for every type: `T` has to implement it explicitly.

## Pitfalls

- A forgotten `with_state` shows up as a type error at `serve`.
- Declaring the same method and path twice panics while building the router.
- An `Extension` without its layer fails with 500 only at run time; `State` is checked by the compiler.
- A blocking call in a handler stalls other requests.
- A panic in a handler drops the connection with no response; `CatchPanicLayer` from `tower-http` turns it into a 500.
- Timeouts, connection limits and TLS are not on by themselves: add them as layers or in front of the service.
- A disconnected client cancels the handler future at its next `.await`.
- Internal error text must not reach the response.

> ⚠️ Check: These points come from the axum and tower-http documentation; they were not run here.

## Interview questions

<details><summary>1. What is an extractor?</summary>

An argument type built from the request.

→ [basics](basics.en.md#routes-and-extractors)

</details>

<details><summary>2. What does a client get for a bad path parameter?</summary>

400\.

→ [basics](basics.en.md#routes-and-extractors)

</details>

<details><summary>3. When does `Json` answer 422?</summary>

The body is JSON of the wrong shape.

→ [basics](basics.en.md#json)

</details>

<details><summary>4. Why keep state in an `Arc`?</summary>

It is cloned per request.

→ [basics](basics.en.md#shared-state)

</details>

<details><summary>5. What is needed to return your own error?</summary>

`IntoResponse`.

→ [advanced](advanced.en.md#application-errors)

</details>

<details><summary>6. Which layer runs first?</summary>

The one added last.

→ [advanced](advanced.en.md#middleware)

</details>

<details><summary>7. What does graceful shutdown do?</summary>

Refuses new work and finishes what runs.

→ [advanced](advanced.en.md#graceful-shutdown)

</details>

<details><summary>8. Why extract the body last?</summary>

It is consumed.

→ [expert](expert.en.md#argument-order)

</details>

<details><summary>9. How is a path parameter written in 0.8?</summary>

`{id}`.

→ [expert](expert.en.md#path-syntax)

</details>

<details><summary>10. Why is `State` safer than `Extension`?</summary>

It is checked at compile time.

→ [expert](expert.en.md#reference)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [13 · Async and Tokio](../../modules/13-async-and-tokio/overview.en.md)
- [14 · I/O and serde](../../modules/14-io-and-serde/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
- [ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- [Go HTTP services](../../../golang/modules/12-http-services/overview.en.md)
- [FastAPI](../../../python/modules/19-web-fastapi/overview.en.md)

## Sources

- [axum](https://docs.rs/axum/0.8.9/axum/)
- [axum: extractors](https://docs.rs/axum/0.8.9/axum/extract/index.html)
- [axum: middleware](https://docs.rs/axum/0.8.9/axum/middleware/index.html)
- [axum: error handling](https://docs.rs/axum/0.8.9/axum/error_handling/index.html)
- [tower::ServiceExt](https://docs.rs/tower/latest/tower/trait.ServiceExt.html)
- [axum 0.8 announcement](https://tokio.rs/blog/2025-01-01-announcing-axum-0-8-0)
