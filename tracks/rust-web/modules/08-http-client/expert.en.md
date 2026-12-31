---
title: "08 · HTTP client: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 08-http-client
part: 2
tags: [rust, reqwest, http-client, retry, timeout, resilience]
versions: "Rust 1.101, reqwest 0.13, wiremock 0.6"
status: draft
updated: 2026-12-31
---

# 08 · HTTP client: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Client settings

| Setting | Default | Note |
|---|---|---|
| `timeout` | none | the whole request with the body |
| `connect_timeout` | none | DNS, TCP and TLS |
| `read_timeout` | none | between portions of the body; for long downloads |
| `pool_idle_timeout` | 90 s | less than the server's closing time |
| `pool_max_idle_per_host` | no limit | idle connections kept |
| `redirect` | up to 10 hops | `Policy::none()` for an API |
| proxy | from environment variables | `no_proxy()` turns it off |

## A large response

```rust
use wiremock::{Mock, MockServer, ResponseTemplate, matchers::any};

async fn read_limited(mut response: reqwest::Response, limit: usize) -> anyhow::Result<Vec<u8>> {
    let mut body = Vec::new();
    while let Some(chunk) = response.chunk().await? {
        anyhow::ensure!(body.len() + chunk.len() <= limit, "the answer is longer than {limit} bytes");
        body.extend_from_slice(&chunk);
    }
    Ok(body)
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let server = MockServer::start().await;
    let big = ResponseTemplate::new(200).set_body_bytes(vec![b'x'; 5_000_000]);
    Mock::given(any()).respond_with(big).mount(&server).await;

    let result = read_limited(reqwest::get(server.uri()).await?, 1_000_000).await;
    println!("{}", result.unwrap_err());
    Ok(())
}
```

```text
the answer is longer than 1000000 bytes
```

`bytes()` and `json()` read the whole body into memory. If the server is foreign, a limit is mandatory. The `stream` feature gives `bytes_stream()` for copying into a file.

## An address from the user

If the user sets the address of a request ("give a link to a picture"), they may give `http://169.254.169.254/` or an internal service. This is [SSRF](../../../application-security/modules/06-ssrf/overview.en.md). What is needed: a list of allowed hosts, a ban on redirects, a check of the address **after** DNS (your own `dns_resolver`), a separate network.

## Gotchas

- An unread body does not let an HTTP/1.1 connection return to the pool: read or drop the response deliberately.
- The error "connection closed before message completed" on an idle connection: the server closed it before `pool_idle_timeout` expired.
- On a redirect to another host `reqwest` removes the `Authorization` header, but passes your custom headers with keys on.
- The text of a `reqwest::Error` contains the address, which may hold a key: `error.without_url()`.
- `reqwest::blocking` inside asynchronous code panics.
- The `json` feature is off if the dependency was added with `default-features = false` without it; the TLS implementation is chosen the same way.

## Interview questions

<details>
<summary>Why is the client created once?</summary>


It holds the connection pool and TLS settings.


</details>

<details>
<summary>What is the default timeout of `reqwest`?</summary>


None.


</details>

<details>
<summary>What is jitter and what is it for?</summary>


A random addition to the pause: it spreads clients' retries in time.


</details>

<details>
<summary>Which requests may be retried?</summary>


Idempotent ones; `POST` with an idempotency key.


</details>

<details>
<summary>What does a circuit breaker do?</summary>


After a series of failures it refuses at once and periodically tries again.


</details>

<details>
<summary>How does `timeout` differ from `read_timeout`?</summary>


The former limits the whole request, the latter the pause between portions.


</details>

<details>
<summary>What to answer the client if the supplier is unavailable?</summary>


502 or 504, the previous value from a cache, or a response without that part.


</details>

<details>
<summary>How to check code that calls an external API?</summary>


With an HTTP stub on a local port and an address from the settings.


</details>

<details>
<summary>What is dangerous about an address that came from the user?</summary>


SSRF: a request into the internal network.


</details>

<details>
<summary>Why are retries on all levels harmful?</summary>


The number of requests multiplies exactly when the system is overloaded.


</details>

## Code review checklist

- The client is shared, time limits are set.
- The status is checked.
- Only safe requests are retried, with jitter and a limit.
- Addresses and keys do not get into the log.
- The size of a foreign response is limited.

## Related materials

- [State and configuration](../04-state-and-configuration/overview.en.md)
- [Timeouts and shutdown](../../../rust-async/modules/05-timeouts-and-shutdown/overview.en.md)
- [HTTP clients in ASP.NET Core](../../../aspnet-core/modules/13-http-clients/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [ClientBuilder](https://docs.rs/reqwest/0.13.6/reqwest/struct.ClientBuilder.html)
- [reqwest::redirect](https://docs.rs/reqwest/0.13.6/reqwest/redirect/index.html)
- [OWASP: SSRF prevention](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html)
