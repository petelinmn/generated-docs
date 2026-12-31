---
title: "01 · axum, hyper and Tower"
lang: en
track: rust-web
kind: module
doc: overview
slug: 01-axum-hyper-tower
part: 1
levels: [1, 2, 3, 4]
tags: [rust, axum, hyper, tower, web]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# 01 · axum, hyper and Tower

🌐 [Русский](overview.ru.md) · **English**

> hyper implements HTTP, Tower describes a "service" and the layers around it, axum gives routes and convenient handlers on top of both.

## In short

The module covers what an axum application consists of, how to run it and how to check it without a network.

## Key ideas

- A handler is an ordinary `async fn`.
- `Router` matches a path and a method to a handler and is itself a Tower service.
- Handler arguments are extracted from the request.
- The return value becomes the response.
- `oneshot` checks the application without opening a port.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| an HTTP API | axum |
| a proxy, own protocol handling | hyper |
| shared logic around services | Tower layers |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `Router`, handlers, running, checking without a network |
| [2. Advanced](advanced.en.md) | `Service`, layers, nested routes, 404 and 405 |
| [3. Expert](expert.en.md) | path syntax, handler constraints, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 01-axum-hyper-tower level 5` |
| 6. Tests | not created yet — `/learn rust-web 01-axum-hyper-tower level 6` |

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Web services (Rust)](../../../rust/modules/15-web-services/overview.en.md)
- [net/http inside (Go)](../../../go-web/modules/01-net-http/overview.en.md)
- [ASP.NET Core](../../../aspnet-core/overview.en.md)
