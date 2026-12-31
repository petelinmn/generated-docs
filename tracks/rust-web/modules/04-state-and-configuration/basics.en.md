---
title: "04 · State and configuration: basics"
lang: en
track: rust-web
kind: module
doc: basics
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 04 · State and configuration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-middleware/basics.en.md), [`Arc`](../../../rust/modules/11-smart-pointers/basics.en.md) · **Time:** ~1 h

## What this module is about

The "Tea Stall" handlers need a database pool, a mail client and the server address. Creating them for every request is expensive, and global variables get in the way of tests. By the end of the module the reader can:

- pass shared dependencies to handlers;
- choose what goes into an `Arc`;
- read and check settings at startup.

## Model: a shared storeroom

The **state** is a value the application gets once and every handler gets as a copy. What is copied is not the storeroom but the key to it: `Arc` increments a reference counter and points at the same data.

```mermaid
flowchart LR
  E[environment] --> C[Config]
  C --> S[AppState]
  S -->|clone| H1[handler]
  S -->|clone| H2[handler]
  H1 --> P[(shared pool, counters)]
  H2 --> P
```

## Setup

The project of [module 01](../01-axum-hyper-tower/basics.en.md). In addition: `cargo add serde_json anyhow`, and for the client inside the example `cargo add reqwest --features json`.

## State in a handler

```rust
use axum::{Json, Router, extract::State, routing::get};
use std::sync::Arc;
use std::sync::atomic::{AtomicU64, Ordering};

#[derive(Clone)]
struct AppState {
    shop: Arc<str>,
    visits: Arc<AtomicU64>,
}

async fn home(State(state): State<AppState>) -> Json<serde_json::Value> {
    let visit = state.visits.fetch_add(1, Ordering::Relaxed) + 1;
    Json(serde_json::json!({ "shop": *state.shop, "visit": visit }))
}

#[tokio::main]
async fn main() -> anyhow::Result<()> {
    let state = AppState { shop: "Tea Stall".into(), visits: Arc::default() };
    let app = Router::new().route("/", get(home)).with_state(state);

    let listener = tokio::net::TcpListener::bind("127.0.0.1:0").await?;
    let url = format!("http://{}", listener.local_addr()?);
    tokio::spawn(async move { axum::serve(listener, app).await });

    for _ in 0..2 {
        println!("{}", reqwest::get(&url).await?.text().await?);
    }
    Ok(())
}
```

```text
{"shop":"Tea Stall","visit":1}
{"shop":"Tea Stall","visit":2}
```

Walkthrough:

- `AppState` must implement `Clone`: axum copies it for every request.
- `visits` is in an `Arc`, so all copies increment one counter, and the second answer showed `2`.
- `State(state)` is an [extractor](../02-extractors-and-responses/basics.en.md). It does not read the body, so it may stand anywhere except the last place taken by `Json`.
- `PgPool` and `reqwest::Client` already contain an `Arc` inside, a second one is not needed.

If `with_state` is forgotten, the program does not build (the start of the message is shown):

```rust
use axum::{Router, extract::State, routing::get};

#[derive(Clone)]
struct AppState;

async fn home(State(_): State<AppState>) -> &'static str {
    "ok"
}

#[tokio::main]
async fn main() {
    let app = Router::new().route("/", get(home));
    let listener = tokio::net::TcpListener::bind("127.0.0.1:0").await.unwrap();
    axum::serve(listener, app).await.unwrap();
}
```

```text
error[E0277]: the trait bound `for<'a> Router<AppState>: tower_service::Service<IncomingStream<'a, tokio::net::TcpListener>>` is not satisfied
   --> src/main.rs:14:27
    |
 14 |     axum::serve(listener, app).await.unwrap();
    |     -----------           ^^^ the trait `for<'a> tower_service::Service<IncomingStream<'a, tokio::net::TcpListener>>` is not implemented for `Router<AppState>`
    |     |
```

The type `Router<AppState>` means "the state `AppState` is missing". Only a `Router<()>`, which needs nothing, can be served.

## Settings

The address, the connection string and timeouts differ between environments, so they are read from environment variables. The rule: parse everything **at startup** and right into the needed types.

```rust
use std::net::SocketAddr;
use std::str::FromStr;
use std::time::Duration;

#[derive(Debug)]
struct Config {
    addr: SocketAddr,
    database_url: String,
    timeout: Duration,
}

fn parse<T: FromStr>(
    get: &impl Fn(&str) -> Option<String>,
    name: &str,
    default: Option<&str>,
) -> Result<T, String>
where
    T::Err: std::fmt::Display,
{
    let value = get(name)
        .or(default.map(String::from))
        .ok_or_else(|| format!("{name} is not set"))?;
    value.parse().map_err(|e| format!("{name}={value}: {e}"))
}

impl Config {
    fn load(get: impl Fn(&str) -> Option<String>) -> Result<Self, String> {
        Ok(Config {
            addr: parse(&get, "TEA_ADDR", Some("127.0.0.1:3000"))?,
            database_url: parse(&get, "DATABASE_URL", None)?,
            timeout: Duration::from_secs(parse(&get, "TEA_TIMEOUT_SECS", Some("5"))?),
        })
    }
}

fn main() {
    // in the service: Config::load(|name| std::env::var(name).ok())
    let good = |name: &str| (name == "DATABASE_URL").then(|| "postgres://db/tea".to_string());
    let config = Config::load(good).unwrap();
    println!("{} {} {:?}", config.addr, config.database_url, config.timeout);

    println!("{}", Config::load(|_| None).unwrap_err());
    let bad = |name: &str| {
        Some(if name == "TEA_ADDR" { "localhost".into() } else { "1".to_string() })
    };
    println!("{}", Config::load(bad).unwrap_err());
}
```

```text
127.0.0.1:3000 postgres://db/tea 5s
DATABASE_URL is not set
TEA_ADDR=localhost: invalid socket address syntax
```

Walkthrough:

- Without `DATABASE_URL` the service does not start and names the variable. Otherwise the error would appear on the first database request.
- `localhost` does not parse as a `SocketAddr`, and the message holds the name, the value and the reason.
- `load` takes a reading function instead of touching the environment itself. So the check does not change process variables: in edition 2024 `std::env::set_var` is marked `unsafe` because the environment is shared by all threads.

## When to use

| Way | Pros | Cons |
|---|---|---|
| `State` | checked by the compiler, easy to replace | the state type is visible in signatures |
| `Extension` | does not change the router type | a forgotten value is a 500 at run time |
| `static` with `OnceLock` | reachable from anywhere | shared by all tests, a hidden dependency |

In Go the same role is played by [the fields of a server struct](../../../go-web/modules/01-net-http/overview.en.md), in FastAPI by [`Depends`](../../../fastapi/modules/04-dependencies/overview.en.md).

## Try it yourself

<details>
<summary>Replace `Arc<AtomicU64>` with `u64` and increment it in the handler. What does the second request return?</summary>


`1` again: every request changes its own copy.


</details>

<details>
<summary>Remove `#[derive(Clone)]` from `AppState`. What happens?</summary>


A compile error: the router state must implement `Clone`.


</details>

## Beginner mistakes

- ❌ A new connection pool in a handler → ✅ one pool in the state.
- ❌ `std::env::var` inside a handler → ✅ settings read at startup.
- ❌ `Arc<PgPool>` → ✅ `PgPool` is already cheap to clone.

## Summary

- Shared dependencies live in `State`.
- A reference is copied, not the data.
- The compiler catches missing state.
- Wrong settings stop the launch with a clear message.

**Next:** how to answer errors uniformly: [module 05](../05-errors-and-validation/overview.en.md).

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Channels and synchronization (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.en.md)
- [Smart pointers (Rust)](../../../rust/modules/11-smart-pointers/overview.en.md)
- [Dependencies (FastAPI)](../../../fastapi/modules/04-dependencies/overview.en.md)

## Sources

- [axum: State](https://docs.rs/axum/0.8/axum/extract/struct.State.html)
- [axum: sharing state with handlers](https://docs.rs/axum/0.8/axum/index.html#sharing-state-with-handlers)
- [std::env::set_var](https://doc.rust-lang.org/std/env/fn.set_var.html)
