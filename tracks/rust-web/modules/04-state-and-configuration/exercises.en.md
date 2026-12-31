---
title: "Exercises: 04 · State and configuration"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# Exercises: 04 · State and configuration

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Maintenance mode

**Task:** add a flag to the state that turns on a 503 answer, and a route to toggle it.

<details>
<summary>Solution</summary>


```rust
#[derive(Clone, Default)]
struct AppState {
    closed: Arc<AtomicBool>,
}

async fn toggle(State(state): State<AppState>) -> StatusCode {
    state.closed.fetch_xor(true, Ordering::Relaxed);
    StatusCode::NO_CONTENT
}

async fn orders(State(state): State<AppState>) -> Result<&'static str, StatusCode> {
    if state.closed.load(Ordering::Relaxed) {
        return Err(StatusCode::SERVICE_UNAVAILABLE);
    }
    Ok("open")
}
```

The flag works only in this service instance.


</details>

## 2. All settings errors at once

**Task:** now `load` stops at the first error. How to return a list?

<details>
<summary>Hint</summary>


Parse every field into a `Result` and collect the errors into a vector.


</details>

<details>
<summary>Solution</summary>


```rust
let addr = parse::<SocketAddr>(&get, "TEA_ADDR", Some("127.0.0.1:3000"));
let url = parse::<String>(&get, "DATABASE_URL", None);
match (addr, url) {
    (Ok(addr), Ok(url)) => Ok((addr, url)),
    (addr, url) => Err([addr.err(), url.err()].into_iter().flatten().collect::<Vec<_>>()),
}
```


</details>

## 3. Refreshable prices

**Task:** prices are reread from a file once a minute. Which type to choose for the state?

<details>
<summary>Solution</summary>


`tokio::sync::watch`: a background task sends the new value, a handler takes `borrow().clone()` of an `Arc<Prices>`. `RwLock<Arc<Prices>>` works too: a write replaces the reference, and the lock is held for an instant.


</details>
