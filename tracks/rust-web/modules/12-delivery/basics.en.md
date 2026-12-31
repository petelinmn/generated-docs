---
title: "12 · Performance and delivery: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 12-delivery
part: 3
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Performance and delivery: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-axum-hyper-tower/basics.en.md), [module 10](../10-reliability/basics.en.md) · **Time:** ~1 h

## What this module is about

The "Tea Stall" service is ready. How many customers does it withstand, how large is the file to carry to the server, and what to change if it is slow? By the end of the module the reader can:

- build a program for release;
- measure it under load and read the result;
- choose settings by numbers and not by advice.

## Model: a racing car

A car is tuned in a workshop: the bonnet is open, sensors hang out, driving is inconvenient. Everything extra is removed for the race. A **debug** build is the car with an open bonnet: it builds fast, checks overflows, keeps data for a debugger. A **release** build is the one that drives.

```mermaid
flowchart LR
  S[sources] -->|cargo build| D[debug: fast to build]
  S -->|cargo build --release| R[release: fast to run]
  R --> I[container image]
  R --> L[load measurement]
```

## Setup

The service for the experiments gives a hundred items in JSON:

```rust
use axum::{Json, Router, routing::get};
use serde::Serialize;

#[derive(Serialize)]
struct Tea {
    id: u32,
    name: &'static str,
}

async fn teas() -> Json<Vec<Tea>> {
    Json((1..=100).map(|id| Tea { id, name: "sencha" }).collect())
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/teas", get(teas));
    let listener = tokio::net::TcpListener::bind("127.0.0.1:3000").await.unwrap();
    axum::serve(listener, app).await.unwrap();
}
```

## Profiles

Build settings are in `Cargo.toml`:

```toml
[profile.small]
inherits = "release"
strip = true         # no symbols
lto = true           # optimize across crates
codegen-units = 1    # slower build, better code

[profile.tiny]
inherits = "small"
opt-level = "z"      # size over speed
panic = "abort"
```

The build command is `cargo build --profile small`.

## Measuring

The load generator: 32 clients request the list for five seconds, each waits for the response and asks again at once.

```rust
use std::time::{Duration, Instant};
use tokio::task::JoinSet;

#[tokio::main]
async fn main() {
    let url = std::env::args().nth(1).expect("url");
    let clients: usize = std::env::args().nth(2).expect("clients").parse().unwrap();
    let client = reqwest::Client::new();
    let end = Instant::now() + Duration::from_secs(5);

    let mut tasks = JoinSet::new();
    for _ in 0..clients {
        let (client, url) = (client.clone(), url.clone());
        tasks.spawn(async move {
            let mut times = Vec::new();
            while Instant::now() < end {
                let start = Instant::now();
                let response = client.get(&url).send().await.unwrap().error_for_status().unwrap();
                response.bytes().await.unwrap();
                times.push(start.elapsed());
            }
            times
        });
    }
    let mut times: Vec<_> = tasks.join_all().await.into_iter().flatten().collect();
    times.sort();
    let at = |share: f64| times[(times.len() as f64 * share) as usize].as_micros();
    println!("{} req/s, p50 {} us, p99 {} us", times.len() / 5, at(0.5), at(0.99));
}
```

Results on one desktop computer with Windows, with the service and the generator on it:

| Profile | File size | Build from scratch | Requests per second | p50 | p99 |
|---|---|---|---|---|---|
| `dev` | 35.5 MB | 24 s | 24,700 | 1.25 ms | 2.4 ms |
| `release` | 1.7 MB | 23 s | 48,800 | 0.63 ms | 1.2 ms |
| `small` | 0.9 MB | 36 s | 49,500 | 0.62 ms | 1.2 ms |
| `tiny` | 0.6 MB | 30 s | 46,800 | 0.66 ms | 1.3 ms |

Walkthrough:

- `dev` and `release` differ twofold, although most of the time goes to the network and the OS. For pure computations it may be tens of times.
- `small` hardly sped this service up but halved the file. A difference of 1–2% is smaller than the spread between runs: no conclusions about speed are drawn from it.
- **p99** is the latency that 99% of requests did not exceed. An average would hide the slow tail.
- The generator took processor time from the service, so the numbers suit comparing profiles and not promises.

A real handler goes to a database, whose milliseconds outweigh everything else. Your own service with your own requests is what must be measured.

## When to use

| Tool | What for |
|---|---|
| `oha`, `wrk` | quickly checking one address |
| k6, Goose | scenarios with several steps |
| `criterion` | one function without a network |
| a profiler | understanding where the time goes |

Compared with [Go](../../../go-web/overview.en.md) the file is usually smaller and the build longer. Compared with [.NET](../../../aspnet-core/modules/19-deployment-and-observability/overview.en.md) and [Python](../../../fastapi/overview.en.md) the server needs no runtime environment.

## Try it yourself

<details>
<summary>Run the generator with 1 client instead of 32. How does p50 change?</summary>


It decreases: requests do not wait for each other. The number of requests per second falls too.


</details>

<details>
<summary>Raise the number of clients to 1000. Does the throughput grow?</summary>


Hardly: the processor is already busy, the latency grows. That is the limit of the service.


</details>

## Beginner mistakes

- ❌ Measuring `cargo run` → ✅ `--release`.
- ❌ Looking only at the average → ✅ p50 and p99.
- ❌ Optimizing before measuring → ✅ a profile first.

## Summary

- The `release` profile is used for a release.
- Additional settings change the size more than the speed.
- Load shows the limit and the latency together.

The track is complete. Neighbouring topics: [Rust: databases](../../../rust-databases/overview.en.md), [asynchrony](../../../rust-async/overview.en.md), [Docker](../../../docker/overview.en.md).

## Related materials

- [Reliability](../10-reliability/overview.en.md)
- [Performance and memory (Rust)](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Image optimization and security](../../../docker/modules/08-image-optimization-and-security/overview.en.md)
- [Deploying ASP.NET Core](../../../aspnet-core/modules/19-deployment-and-observability/overview.en.md)

## Sources

- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [min-sized-rust](https://github.com/johnthagen/min-sized-rust)
- [oha](https://github.com/hatoo/oha)
