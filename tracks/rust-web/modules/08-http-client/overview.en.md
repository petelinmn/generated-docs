---
title: "08 · HTTP client"
lang: en
track: rust-web
kind: module
doc: overview
slug: 08-http-client
part: 2
levels: [1, 2, 3, 4]
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# 08 · HTTP client

🌐 [Русский](overview.ru.md) · **English**

> A service rarely lives alone: it asks suppliers, payment systems, neighbours. `reqwest` makes a request simple, while timeouts, sensible retries and a timely refusal make it reliable.

## In short

The module shows `reqwest`, checking the status, time limits, retries, a circuit breaker and testing with a `wiremock` stub.

## Key ideas

- A `Client` holds a connection pool: one per program.
- Without an explicit timeout `reqwest` waits for a response endlessly.
- A 500 response is not an error until `error_for_status` is called.
- Temporary failures are retried, and only for safe operations.
- The client of an external system is hidden behind your own type.

## Minimal example

```rust
use serde::Deserialize;
use std::time::Duration;
use wiremock::matchers::{method, path, query_param};
use wiremock::{Mock, MockServer, ResponseTemplate};

#[derive(Debug, Deserialize)]
struct Price {
    tea: String,
    kopecks: u32,
}

struct Supplier {
    http: reqwest::Client,
    base: String,
}

impl Supplier {
    fn new(base: String) -> reqwest::Result<Self> {
        let http = reqwest::Client::builder()
            .connect_timeout(Duration::from_secs(1))
            .timeout(Duration::from_secs(3))
            .user_agent("tea-stall/1.0")
            .build()?;
        Ok(Self { http, base })
    }

    async fn price(&self, tea: &str) -> reqwest::Result<Price> {
        self.http
            .get(format!("{}/prices", self.base))
            .query(&[("tea", tea)])
            .send()
            .await?
            .error_for_status()? // 4xx and 5xx become errors
            .json()
            .await
    }
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    // a stand-in for the supplier's server on a free local port
    let server = MockServer::start().await;
    Mock::given(method("GET"))
        .and(path("/prices"))
        .and(query_param("tea", "mint & lime"))
        .respond_with(ResponseTemplate::new(200).set_body_string(r#"{"tea":"mint & lime","kopecks":45000}"#))
        .mount(&server)
        .await;

    let supplier = Supplier::new(server.uri())?;
    println!("{:?}", supplier.price("mint & lime").await?);
    let error = supplier.price("coffee").await.unwrap_err();
    println!("status {:?}, timeout {}", error.status(), error.is_timeout());
    Ok(())
}
```

```text
Price { tea: "mint & lime", kopecks: 45000 }
status Some(404), timeout false
```

## When to use it and when not

| Situation | Choice |
|---|---|
| calling an HTTP API from a service | `reqwest` |
| a proxy, full control over the body | `hyper` |
| internal calls by a contract | gRPC, `tonic` |
| the action is not needed immediately | a message queue |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | reqwest: requests, statuses, timeouts, one client per program |
| [2. Advanced](advanced.en.md) | retries with a pause, an idempotency key, a circuit breaker, tests with a stub |
| [3. Expert](expert.en.md) | the pool, redirects, streaming bodies, SSRF, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-web 08-http-client level 5` |
| 6. Tests | not created yet — `/learn rust-web 08-http-client level 6` |

## Related materials

- [State and configuration](../04-state-and-configuration/overview.en.md)
- [Timeouts and shutdown](../../../rust-async/modules/05-timeouts-and-shutdown/overview.en.md)
- [HTTP clients in ASP.NET Core](../../../aspnet-core/modules/13-http-clients/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [08 · HTTP client (Go web)](../../../go-web/modules/08-http-client/overview.en.md)
