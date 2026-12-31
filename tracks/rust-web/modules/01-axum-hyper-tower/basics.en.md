---
title: "01 · axum, hyper and Tower: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 01-axum-hyper-tower
part: 1
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# 01 · axum, hyper and Tower: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [web services in the Rust track](../../../rust/modules/15-web-services/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" needs an API: a product list and a product card. By the end of the module the reader can:

- explain the roles of hyper, Tower and axum;
- describe routes and handlers;
- run a server and check the application without a network.

## Model: three floors

```mermaid
flowchart TD
  C[client] --> H[hyper: bytes to HTTP request]
  H --> T[Tower layers: logging, limits]
  T --> R[axum Router: path and method]
  R --> F[your async fn]
```

- **hyper** reads the bytes of a connection and forms requests and responses.
- A Tower **service** is something that takes a request and asynchronously returns a response.
- **axum** picks the handler and converts types.

## Setup

```bash
cargo new learn && cd learn
cargo add axum tower --features tower/util
cargo add tokio --features full
cargo add reqwest http-body-util
```

## A server

```rust
use axum::Router;
use axum::routing::get;
use tokio::net::TcpListener;

async fn health() -> &'static str {
    "ok"
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/health", get(health));
    let listener = TcpListener::bind("127.0.0.1:0").await.unwrap(); // any free port
    let address = listener.local_addr().unwrap();
    let server = tokio::spawn(async move { axum::serve(listener, app).await });

    let response = reqwest::get(format!("http://{address}/health")).await.unwrap();
    println!("{:?} {}", response.version(), response.status());
    println!("{}", response.text().await.unwrap());
    server.abort();
}
```

```text
HTTP/1.1 200 OK
ok
```

Walkthrough:

- Port `0` means "any free one"; the real address comes from `local_addr`.
- `axum::serve` accepts connections until stopped; here it runs in a separate task.
- In a real service the address is fixed and `serve` is the last line of `main`.

## Routes and checking without a network

`Router` is a service, so a request can be handed to it directly: `oneshot` from `tower::ServiceExt`.

```rust
use axum::Router;
use axum::body::Body;
use axum::extract::Path;
use axum::http::{Request, StatusCode};
use axum::routing::get;
use http_body_util::BodyExt;
use tower::ServiceExt;

async fn list() -> &'static str {
    "sencha, assam"
}

async fn show(Path(id): Path<u32>) -> Result<String, StatusCode> {
    match id {
        1 => Ok("sencha".to_string()),
        _ => Err(StatusCode::NOT_FOUND),
    }
}

async fn send(app: Router, method: &str, uri: &str) {
    let request = Request::builder().method(method).uri(uri).body(Body::empty()).unwrap();
    let response = app.oneshot(request).await.unwrap();
    let status = response.status();
    let body = response.into_body().collect().await.unwrap().to_bytes();
    println!("{method} {uri} -> {} {}", status.as_u16(), String::from_utf8_lossy(&body));
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/products", get(list))
        .route("/products/{id}", get(show));

    send(app.clone(), "GET", "/products").await;
    send(app.clone(), "GET", "/products/1").await;
    send(app.clone(), "GET", "/products/9").await;
    send(app.clone(), "GET", "/products/abc").await;
    send(app.clone(), "DELETE", "/products").await;
    send(app, "GET", "/missing").await;
}
```

```text
GET /products -> 200 sencha, assam
GET /products/1 -> 200 sencha
GET /products/9 -> 404 
GET /products/abc -> 400 Invalid URL: Cannot parse `abc` to a `u32`
DELETE /products -> 405 
GET /missing -> 404
```

Line by line:

- `{id}` in the path is a parameter; `Path<u32>` parses it into a number.
- `/products/9`: the handler returned `Err(StatusCode)`, which is a response too.
- `/products/abc`: the handler was not reached, the extractor answered 400 itself.
- `DELETE` on an existing path gives 405, an unknown path 404.

## When to use

| Criterion | axum | hyper directly |
|---|---|---|
| routes and parameter parsing | ready | write them yourself |
| control over the protocol | less | full |
| Tower layers | yes | wired by hand |

Other Rust web frameworks are Actix Web and Rocket. The same task in Go: [net/http](../../../go-web/modules/01-net-http/overview.en.md).

## Try it yourself

<details>
<summary>Add `.route("/products", axum::routing::post(create))` as a separate line. What happens to `get(list)`?</summary>


Both methods work: routes with one path and different methods are merged. Declaring the same method again panics while building.


</details>

<details>
<summary>Replace `Path<u32>` with `Path<String>`. What does `/products/abc` answer?</summary>


The parameter parses and the `match` on it has to be rewritten; "abc" reaches the handler and gets whatever it chooses.


</details>

## Beginner mistakes

- ❌ The old `/products/:id` syntax → ✅ since axum 0.8 it is `{id}`.
- ❌ A blocking call in a handler → ✅ [`spawn_blocking`](../../../rust-async/modules/02-runtime-and-tasks/basics.en.md).
- ❌ Checking everything through a real port → ✅ `oneshot` is faster and more reliable.

## Summary

- hyper is the protocol, Tower services and layers, axum routes.
- A handler is an `async fn`, argument types describe the input.
- The application is checked without a network.

**Next:** how to get everything needed from a request and form a response: [module 02](../02-extractors-and-responses/overview.en.md).

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Web services (Rust)](../../../rust/modules/15-web-services/overview.en.md)
- [net/http inside (Go)](../../../go-web/modules/01-net-http/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)

## Sources

- [axum](https://docs.rs/axum/0.8/axum/)
- [Routing](https://docs.rs/axum/0.8/axum/struct.Router.html)
- [tower::Service](https://docs.rs/tower/0.5/tower/trait.Service.html)
