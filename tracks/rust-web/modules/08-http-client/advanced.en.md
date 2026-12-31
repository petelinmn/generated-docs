---
title: "08 · HTTP client: advanced"
lang: en
track: rust-web
kind: module
doc: advanced
slug: 08-http-client
part: 2
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# 08 · HTTP client: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Retries

```rust
use reqwest::{Client, Response, StatusCode, header::RETRY_AFTER};
use std::time::Duration;
use wiremock::{Mock, MockServer, ResponseTemplate, matchers::any};

fn worth_retrying(result: &reqwest::Result<Response>) -> bool {
    match result {
        Ok(response) => {
            let status = response.status();
            status == StatusCode::TOO_MANY_REQUESTS || status.is_server_error()
        }
        Err(error) => error.is_timeout() || error.is_connect(),
    }
}

fn pause(attempt: u32, result: &reqwest::Result<Response>) -> Duration {
    let asked = result
        .as_ref()
        .ok()
        .and_then(|response| response.headers().get(RETRY_AFTER)?.to_str().ok()?.parse().ok());
    if let Some(seconds) = asked {
        return Duration::from_secs(seconds);
    }
    let limit = 50 * 2u64.pow(attempt); // 50, 100, 200 ms
    let mut byte = [0u8; 1];
    let _ = getrandom::fill(&mut byte); // jitter: clients must not return together
    Duration::from_millis(limit * u64::from(byte[0]) / 255)
}

async fn get_with_retry(client: &Client, url: &str, attempts: u32) -> reqwest::Result<Response> {
    let mut attempt = 0;
    loop {
        let result = client.get(url).send().await;
        attempt += 1;
        if attempt == attempts || !worth_retrying(&result) {
            return result;
        }
        println!("attempt {attempt} failed");
        tokio::time::sleep(pause(attempt - 1, &result)).await;
    }
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let server = MockServer::start().await;
    Mock::given(any()).respond_with(ResponseTemplate::new(503)).up_to_n_times(2).mount(&server).await;
    Mock::given(any()).respond_with(ResponseTemplate::new(200)).mount(&server).await;

    let client = Client::new();
    println!("{}", get_with_retry(&client, &server.uri(), 4).await?.status());
    println!("requests received: {}", server.received_requests().await.unwrap().len());
    Ok(())
}
```

```text
attempt 1 failed
attempt 2 failed
200 OK
requests received: 3
```

Walkthrough:

- What may pass by itself is retried: a broken connection, a time limit, 429 and 5xx. A 400 response stays 400 a second later.
- The pause doubles and is multiplied by a random number (**jitter**). Without it all clients return at the same time and bring the server down again.
- The `Retry-After` header matters more than your own formula.
- The number of attempts is limited, and the total time is worth limiting with `tokio::time::timeout` outside as well.

### May `POST` be retried

A time limit does not tell whether the action was done. Retrying "charge the money" may charge twice. The way out is an **idempotency key**: the client creates a random key before the first attempt and sends the same key with every retry, and the server recognizes the request and returns the previous response. Without server support `POST` is not retried.

## A circuit breaker

When the supplier is down for an hour, retries only add waiting. A **circuit breaker** refuses at once after several failures in a row and tries again after a pause:

```rust
use std::sync::Mutex;
use std::time::{Duration, Instant};

#[derive(Debug, PartialEq)]
enum Refused {
    Open,
    Failed,
}

struct Breaker {
    limit: u32,
    rest: Duration,
    state: Mutex<(u32, Option<Instant>)>, // failures in a row, when opened
}

impl Breaker {
    async fn call<T, E>(&self, work: impl Future<Output = Result<T, E>>) -> Result<T, Refused> {
        {
            let mut state = self.state.lock().unwrap();
            if let Some(opened) = state.1 {
                if opened.elapsed() < self.rest {
                    return Err(Refused::Open); // do not even try
                }
                state.1 = Some(Instant::now()); // let one probe through
            }
        }
        let result = work.await;
        let mut state = self.state.lock().unwrap();
        match result {
            Ok(value) => {
                *state = (0, None);
                Ok(value)
            }
            Err(_) => {
                state.0 += 1;
                if state.0 >= self.limit {
                    state.1 = Some(Instant::now());
                }
                Err(Refused::Failed)
            }
        }
    }
}

#[tokio::main]
async fn main() {
    let breaker = Breaker { limit: 2, rest: Duration::from_millis(100), state: Mutex::default() };
    for _ in 0..3 {
        println!("{:?}", breaker.call(async { Err::<(), _>("no answer") }).await);
    }
    tokio::time::sleep(Duration::from_millis(120)).await;
    println!("{:?}", breaker.call(async { Ok::<_, &str>("price") }).await);
    println!("{:?}", breaker.call(async { Ok::<_, &str>("price") }).await);
}
```

```text
Err(Failed)
Err(Failed)
Err(Open)
Ok("price")
Ok("price")
```

The order of layers, retries outside or inside the breaker, is a deliberate decision. Usually every attempt is inside the breaker, and the retry stops on seeing `Open`. Ready implementations: Tower layers and the `failsafe` crate.

## Checking with a stub

`wiremock` is good in tests too: `Mock::expect(1)` demands exactly one call, and `set_delay` checks a timeout. The address of the server is passed to `Supplier::new`: that is why it is not hard-coded.

## Related materials

- [State and configuration](../04-state-and-configuration/overview.en.md)
- [Timeouts and shutdown](../../../rust-async/modules/05-timeouts-and-shutdown/overview.en.md)
- [HTTP clients in ASP.NET Core](../../../aspnet-core/modules/13-http-clients/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [AWS: timeouts, retries and backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/)
- [Retry-After](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Retry-After)
- [Mock](https://docs.rs/wiremock/0.6.5/wiremock/struct.Mock.html)
