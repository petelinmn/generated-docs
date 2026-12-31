---
title: "04 · State and configuration: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 04-state-and-configuration
part: 1
tags: [rust, axum, dependency-injection, configuration, shared-state]
versions: "Rust 1.101, axum 0.8"
status: draft
updated: 2026-12-31
---

# 04 · State and configuration: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Reference

| Tool | Purpose | When checked |
|---|---|---|
| `State<T>` | an application dependency | at compile time |
| `Extension<T>` | request data from middleware | at run time, otherwise a 500 |
| `FromRef` | a part of the state | at compile time |
| `from_fn_with_state` | state in middleware | at compile time |
| `with_state` | turns `Router<S>` into a ready one | at compile time |

## Mutable state

| Data | Type |
|---|---|
| a counter | `AtomicU64` |
| a short change of a structure | `std::sync::Mutex` |
| frequent reads, rare replacement as a whole | `RwLock<Arc<T>>` or `watch` |
| a change that waits inside | an owner task ([channels](../../../rust-async/modules/03-channels-and-sync/overview.en.md)) |

In-memory state belongs to one process. With two service instances counters and sessions diverge.

## Secrets

Settings are often printed at startup, and a key gets into the log with them. A wrapper with its own `Debug` prevents that:

```rust
use std::fmt;

#[derive(Clone)]
struct Secret(String);

impl fmt::Debug for Secret {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        f.write_str("***")
    }
}

impl Secret {
    fn expose(&self) -> &str {
        &self.0
    }
}

#[derive(Debug)]
#[allow(dead_code)]
struct Config {
    host: String,
    jwt_key: Secret,
}

fn main() {
    let config = Config { host: "127.0.0.1".into(), jwt_key: Secret("s3cr3t".into()) };
    println!("{config:?}");
    println!("key length {}", config.jwt_key.expose().len());
}
```

```text
Config { host: "127.0.0.1", jwt_key: *** }
key length 6
```

A ready-made option is the `secrecy` crate, which also wipes the memory on drop.

## Gotchas

- `with_state` is called after all routes that need this state.
- Holding a `std::sync::Mutex` guard across an `await` makes the handler non-`Send`, and axum rejects it with a long message about the `Handler` trait. The `#[axum::debug_handler]` attribute cuts it down to the point.
- State without an `Arc` holding a big `HashMap` copies the map for every request.
- A cyclic `Arc` reference between the state and a background task prevents a clean shutdown.

## Interview questions

<details>
<summary>Why must the state be `Clone`?</summary>


Every request gets its own copy.


</details>

<details>
<summary>What goes into an `Arc`?</summary>


Everything heavy and everything that must be shared.


</details>

<details>
<summary>Is `Arc<PgPool>` needed?</summary>


No, the pool already works as a counted reference.


</details>

<details>
<summary>How is `State` better than `Extension`?</summary>


The compiler detects a missing value.


</details>

<details>
<summary>When is `Extension` still needed?</summary>


For data of a particular request added by middleware.


</details>

<details>
<summary>What does `FromRef` do?</summary>


Gets a part of the state from a reference to the whole.


</details>

<details>
<summary>Why are settings read at startup?</summary>


An error is found at once, not on the first request.


</details>

<details>
<summary>Why is `set_var` marked `unsafe`?</summary>


The environment is shared by threads, concurrent reading and writing is a race.


</details>

<details>
<summary>How to pass state to middleware?</summary>


`axum::middleware::from_fn_with_state`.


</details>

<details>
<summary>Why is an in-memory counter inaccurate in production?</summary>


Every service instance has its own, and a restart resets it.


</details>

## Code review checklist

- Pools and clients are created once.
- No environment reads in handlers.
- No lock is held across an `await`.
- Secrets are not visible in `Debug` and the log.
- A handler asks only for the part of the state it needs.

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Channels and synchronization (Rust async)](../../../rust-async/modules/03-channels-and-sync/overview.en.md)
- [Smart pointers (Rust)](../../../rust/modules/11-smart-pointers/overview.en.md)
- [Dependencies (FastAPI)](../../../fastapi/modules/04-dependencies/overview.en.md)

## Sources

- [axum: State](https://docs.rs/axum/0.8/axum/extract/struct.State.html)
- [Extension](https://docs.rs/axum/0.8/axum/struct.Extension.html)
- [debug_handler](https://docs.rs/axum/0.8/axum/attr.debug_handler.html)
- [secrecy](https://docs.rs/secrecy/latest/secrecy/)
