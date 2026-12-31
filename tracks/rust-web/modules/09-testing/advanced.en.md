---
title: "09 · Testing a service: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 09-testing
part: 2
tags: [rust, axum, testing, integration-tests, tower]
versions: "Rust 1.101, axum 0.8, tower 0.5"
status: draft
updated: 2026-12-31
---

# 09 · Testing a service: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A real server

The client address, a graceful shutdown, WebSocket and compression show only on a connection:

```rust
use axum::{Router, extract::ConnectInfo, routing::get};
use std::net::SocketAddr;
use std::time::Duration;
use tokio::net::TcpListener;
use tokio_util::sync::CancellationToken;

fn app() -> Router {
    Router::new()
        .route("/ip", get(|ConnectInfo(peer): ConnectInfo<SocketAddr>| async move { peer.ip().to_string() }))
        .route("/slow", get(|| async {
            tokio::time::sleep(Duration::from_millis(200)).await;
            "tea"
        }))
}

#[cfg(test)]
mod tests {
    use super::*;

    struct TestServer {
        base: String,
        stop: CancellationToken,
        task: tokio::task::JoinHandle<std::io::Result<()>>,
    }

    async fn start() -> TestServer {
        let listener = TcpListener::bind("127.0.0.1:0").await.unwrap(); // a free port
        let base = format!("http://{}", listener.local_addr().unwrap());
        let stop = CancellationToken::new();
        let service = app().into_make_service_with_connect_info::<SocketAddr>();
        let server = axum::serve(listener, service).with_graceful_shutdown(stop.clone().cancelled_owned());
        TestServer { base, stop, task: tokio::spawn(async move { server.await }) }
    }

    #[tokio::test]
    async fn the_client_address_is_known() {
        let server = start().await;
        let ip = reqwest::get(format!("{}/ip", server.base)).await.unwrap().text().await.unwrap();
        assert_eq!(ip, "127.0.0.1");
    }

    #[tokio::test]
    async fn shutdown_waits_for_a_request() {
        let server = start().await;
        let request = tokio::spawn(reqwest::get(format!("{}/slow", server.base)));
        tokio::time::sleep(Duration::from_millis(80)).await; // the request is inside
        server.stop.cancel();
        assert_eq!(request.await.unwrap().unwrap().text().await.unwrap(), "tea");
        server.task.await.unwrap().unwrap();
    }
}
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.23s
```

Walkthrough:

- Port `0` asks the system to choose a free one, so tests do not disturb each other or a running service.
- The listener is open before `spawn`: a request does not arrive before the server, and no `sleep` is needed before it.
- The second test proves that a started request lives to its response.

With `oneshot` the extractor `ConnectInfo` would return 500: there is no address. The layer `MockConnectInfo` supplies it.

## The contract with the client

```rust
use axum::{Json, Router, routing::get};
use serde::Serialize;

#[derive(Serialize)]
#[serde(rename_all = "camelCase")]
struct Order {
    id: u32,
    total_kopecks: u32,
    comment: Option<String>,
}

fn app() -> Router {
    Router::new().route("/orders/1", get(|| async {
        Json(Order { id: 1, total_kopecks: 45000, comment: None })
    }))
}

#[cfg(test)]
mod tests {
    use super::*;
    use axum::{body::Body, http::Request};
    use http_body_util::BodyExt;
    use tower::ServiceExt;

    #[tokio::test]
    async fn field_names_are_a_promise() {
        let request = Request::get("/orders/1").body(Body::empty()).unwrap();
        let response = app().oneshot(request).await.unwrap();
        assert_eq!(response.headers()["content-type"], "application/json");
        let body = response.into_body().collect().await.unwrap().to_bytes();
        // written by hand, not taken from Order
        assert_eq!(body, r#"{"id":1,"totalKopecks":45000,"comment":null}"#);
    }
}
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.00s
```

The expected text is written by hand. When compared with `serde_json::to_string(&order)`, renaming a field changes both sides, and the test notices nothing. For large responses snapshots (`insta`) are handy: the difference is confirmed deliberately.

## Checking middleware

A layer is checked on a tiny application with one route, and the order of layers on the real `app()`. A useful check: every route except the listed ones answers 401 without a login.

## The database

Tests with a database are the subject of the testing module of the track [Rust: databases](../../../rust-databases/overview.en.md): each test has its own database or a rolled back transaction.

## Related materials

- [HTTP client](../08-http-client/overview.en.md)
- [Testing asynchronous code](../../../rust-async/modules/09-testing-async/overview.en.md)
- [Testing (Rust)](../../../rust/modules/07-testing/overview.en.md)
- [Integration tests in ASP.NET Core](../../../aspnet-core/modules/15-integration-testing/overview.en.md)

## Sources

- [MockConnectInfo](https://docs.rs/axum/0.8/axum/extract/connect_info/struct.MockConnectInfo.html)
- [insta](https://docs.rs/insta/latest/insta/)
- [axum::serve](https://docs.rs/axum/0.8/axum/fn.serve.html)
