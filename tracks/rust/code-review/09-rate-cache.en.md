---
title: "09 · A rate cache"
lang: en
track: rust
kind: code-review
doc: task
slug: 09-rate-cache
part: 3
tags: [code-review]
versions: "Rust 1.100, edition 2024"
status: draft
updated: 2026-12-16
---


# 09 · A rate cache 🔴

🌐 [Русский](09-rate-cache.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A cache in front of a slow source of rates, shared by many threads. Requirements:

- A key is loaded once, even with concurrent requests.
- A slow load of one key does not delay others.
- A failed load (`None`) is not cached.
- A panic in the loader does not break the cache for everyone else.

## Code

`rate_cache.rs`:

```rust
use std::collections::HashMap;
use std::sync::RwLock;

#[derive(Default)]
pub struct Cache {
    rates: RwLock<HashMap<String, f64>>,
}

impl Cache {
    pub fn get(&self, key: &str, load: impl Fn(&str) -> Option<f64>) -> Option<f64> {
        if let Some(rate) = self.rates.read().unwrap().get(key) {
            Some(*rate)
        } else {
            let mut rates = self.rates.write().unwrap();
            let rate = load(key).unwrap_or(0.0);
            rates.insert(key.to_string(), rate);
            Some(rate)
        }
    }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 14 · blocker · the whole-map lock is held during the load**

While the source is answering, nobody can even read other keys. A panic in `load` poisons the lock and every later `unwrap` panics: the cache is dead until restart. Give each key its own `Mutex` and hold the shared one for the lookup only.

**PR comment:** "Blocker: a slow load stops everyone"

</details>

<details><summary>Problem 2</summary>

**Line 15 · blocker · a failure becomes a rate of 0**

`unwrap_or(0.0)` invents a value, which is cached for ever and returned as `Some`. Return `None` and store nothing.

**PR comment:** "Blocker: a rate of 0 after a transient failure"

</details>

<details><summary>Problem 3</summary>

**Line 16 · important · no re-check after taking the write lock**

Two threads may have missed the key together; the second waits for the lock and loads again. Look the map up again under the lock (here a per-key slot solves it).

**PR comment:** "A double load on concurrent misses"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 11.** It looks like a deadlock: a read lock is taken in `if let` and a write lock in `else`. In edition 2024 the temporaries of the `if let` expression are dropped **before** the `else` block, so this is fine. In edition 2021 it would deadlock.

</details>

<details><summary>Comments that do not count</summary>

Rates never expire, so a TTL is needed. `f64` for money is a separate question. In the fixed version the slots of failed keys accumulate.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/fixed/rate_cache.rs](code/src/fixed/rate_cache.rs), [code/tests/rate_cache.rs](code/tests/rate_cache.rs).

```bash
cd tracks/rust/code-review/code
cargo test --test rate_cache
```

</details>

<details><summary>Related materials</summary>

- [12 · Concurrency](../modules/12-concurrency/overview.en.md)
- [11 · Smart pointers](../modules/11-smart-pointers/overview.en.md)

</details>

<details><summary>Sources</summary>

- [RwLock and poisoning](https://doc.rust-lang.org/std/sync/struct.RwLock.html)
- [if let temporary scope (Rust 2024)](https://doc.rust-lang.org/edition-guide/rust-2024/temporary-if-let-scope.html)

</details>
