---
title: "08 · HTTP client: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 08-http-client
part: 2
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# 08 · HTTP client: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-extractors-and-responses/basics.en.md), [timeouts](../../../rust-async/modules/05-timeouts-and-shutdown/basics.en.md) · **Time:** ~1 h

## What this module is about

The "Tea Stall" takes purchase prices from a supplier over HTTP. The supplier now answers in 20 ms, now is silent. By the end of the module the reader can:

- make requests and parse responses;
- tell a network error from a bad status;
- avoid hanging together with the supplier.

## Model: the phone on the counter

To ask a price, one does not buy a new phone: the line is connected already, the receiver is picked up again and again. There are three outcomes: they answered to the point, they answered "we know nothing of it", or nobody picked up. In the first two the conversation took place. The last one, without the rule "I wait no more than three seconds", chains you to the phone forever.

```mermaid
flowchart LR
  H[handler] --> S[Supplier: our type]
  S --> C[reqwest::Client]
  C --> P[(connection pool)]
  P --> X[supplier server]
```

## Setup

The project of [module 01](../01-axum-hyper-tower/basics.en.md):

```bash
cargo add reqwest --features json,query
cargo add serde --features derive
cargo add anyhow
cargo add --dev wiremock
```

`wiremock` replaces a real supplier: it is a stub server on a free local port. In the examples below it starts right in `main`, so they need the crate among ordinary dependencies.

## The first request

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

Walkthrough:

- `Client::builder` sets the limits: a second for connecting and three for the whole request including reading the body. **Without `timeout` there is no limit at all.**
- `query` encodes the parameters by itself. Gluing an address from strings is dangerous: an `&` in the name of a tea changes the request.
- `error_for_status` turns 4xx and 5xx into an error, and `json` parses the body into a struct.
- Handlers know only about `Supplier`. Addresses, limits and the format of the foreign API are gathered in one place.

## A status is not an error

```rust
use wiremock::{Mock, MockServer, ResponseTemplate, matchers::any};

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let server = MockServer::start().await;
    let answer = ResponseTemplate::new(500).set_body_string("database is down");
    Mock::given(any()).respond_with(answer).mount(&server).await;

    let response = reqwest::get(server.uri()).await?; // not an error!
    println!("{}: {}", response.status(), response.text().await?);
    Ok(())
}
```

```text
500 Internal Server Error: database is down
```

For `reqwest` the request succeeded: the server answered. A forgotten `error_for_status` leads to strange JSON parsing errors instead of a clear "500".

## A time limit

```rust
use std::time::{Duration, Instant};
use wiremock::{Mock, MockServer, ResponseTemplate, matchers::any};

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let server = MockServer::start().await;
    let slow = ResponseTemplate::new(200).set_delay(Duration::from_secs(2));
    Mock::given(any()).respond_with(slow).mount(&server).await;

    let client = reqwest::Client::builder().timeout(Duration::from_millis(200)).build()?;
    let start = Instant::now();
    let error = client.get(server.uri()).send().await.unwrap_err();
    println!("timeout {}, waited less than a second: {}", error.is_timeout(), start.elapsed().as_secs() < 1);

    // a longer limit for one request
    let response = client.get(server.uri()).timeout(Duration::from_secs(4)).send().await?;
    println!("{}", response.status());
    Ok(())
}
```

```text
timeout true, waited less than a second: true
200 OK
```

The limit is chosen from your own promise: if our response must take no more than a second, waiting three seconds for the supplier is not allowed.

## One client per program

A `Client` is an `Arc` inside: copying it costs nothing. A connection with TLS takes several packet exchanges, and the pool keeps ready ones. `Client::new()` in every handler loses the pool and under load exhausts the ports. The client is put into the [application state](../04-state-and-configuration/basics.en.md).

## When to use

| Criterion | `reqwest` | `hyper` | gRPC (`tonic`) |
|---|---|---|---|
| convenience | high | low | high, by a contract |
| JSON, cookies, proxies | yes | no | — |
| a foreign public API | yes | yes | rarely |
| streams in both directions | limited | yes | yes |

The same tasks in other tracks: [HttpClient in .NET](../../../aspnet-core/modules/13-http-clients/overview.en.md), [Go: web development](../../../go-web/overview.en.md).

## Try it yourself

<details>
<summary>Remove `error_for_status` in the first example. What is the error for `coffee`?</summary>


A parsing error: the body of the 404 response is empty, while JSON was expected.


</details>

<details>
<summary>Stop the server before the request. What does `error.is_connect()` say?</summary>


`true`: the connection was not established, it did not come to HTTP.


</details>

## Beginner mistakes

- ❌ No timeout → ✅ `timeout` in the builder.
- ❌ `Client::new()` for every request → ✅ one client in the state.
- ❌ Showing the text of a foreign error to the user → ✅ a 502 and a log record.

## Summary

- There is one client, the limits are set.
- The status is checked explicitly.
- The external system is hidden behind your own type.

**Next:** how to check the whole service: [module 09](../09-testing/overview.en.md).

## Related materials

- [State and configuration](../04-state-and-configuration/overview.en.md)
- [Timeouts and shutdown](../../../rust-async/modules/05-timeouts-and-shutdown/overview.en.md)
- [HTTP clients in ASP.NET Core](../../../aspnet-core/modules/13-http-clients/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [reqwest](https://docs.rs/reqwest/0.13.6/reqwest/)
- [ClientBuilder::timeout](https://docs.rs/reqwest/0.13.6/reqwest/struct.ClientBuilder.html#method.timeout)
- [wiremock](https://docs.rs/wiremock/0.6.5/wiremock/)
