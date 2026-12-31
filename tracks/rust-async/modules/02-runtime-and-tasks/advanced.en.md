---
title: "02 · Runtime and tasks: advanced"
lang: en
track: rust-async
kind: module
doc: advanced
slug: 02-runtime-and-tasks
part: 1
tags: [rust, tokio, runtime, tasks, spawn-blocking]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 02 · Runtime and tasks: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Runtime flavors

| Flavor | How to create | When |
|---|---|---|
| multi-threaded | `#[tokio::main]` | servers; by default as many threads as cores |
| current thread | `#[tokio::main(flavor = "current_thread")]` | tests, utilities, embedding |

## Send + 'static

On a multi-threaded runtime a task may continue on another thread after any `await`, so `spawn` requires `Send`:

```rust
use std::rc::Rc;

#[tokio::main]
async fn main() {
    let handle = tokio::spawn(async {
        let menu = Rc::new(vec!["sencha"]);
        tokio::task::yield_now().await;
        println!("{menu:?}");
    });
    handle.await.unwrap();
}
```

```text
error: future cannot be sent between threads safely
   --> src/main.rs:5:18
    |
  5 |       let handle = tokio::spawn(async {
    |  __________________^
  6 | |         let menu = Rc::new(vec!["sencha"]);
  7 | |         tokio::task::yield_now().await;
  8 | |         println!("{menu:?}");
  9 | |     });
    | |______^ future created by async block is not `Send`
    |
    = help: within `{async block@src/main.rs:5:31: 5:36}`, the trait `Send` is not implemented for `Rc<Vec<&str>>`
note: future is not `Send` as this value is used across an await
   --> src/main.rs:7:34
    |
  6 |         let menu = Rc::new(vec!["sencha"]);
    |             ---- has type `Rc<Vec<&str>>` which is not `Send`
  7 |         tokio::task::yield_now().await;
    |                                  ^^^^^ await occurs here, with `menu` maybe used later
note: required by a bound in `tokio::spawn`
   --> ~/.cargo/registry/tokio-1.55.1\src\task\spawn.rs:176:21
    |
174 |     pub fn spawn<F>(future: F) -> JoinHandle<F::Output>
175 |     where
176 |         F: Future + Send + 'static,
    |                     ^^^^ required by this bound in `spawn`
```

The `Rc` lives across the `await`, and the whole future stops being `Send`. Replace it with `Arc` or destroy the value before the `await`.

## Bounding concurrency

Ten thousand orders must not produce ten thousand simultaneous requests to the warehouse. A **semaphore** hands out a limited number of permits:

```rust
use std::sync::Arc;
use std::sync::atomic::{AtomicUsize, Ordering};
use std::time::Duration;
use tokio::sync::Semaphore;
use tokio::task::JoinSet;

#[tokio::main]
async fn main() {
    let permits = Arc::new(Semaphore::new(3));
    let running = Arc::new(AtomicUsize::new(0));
    let peak = Arc::new(AtomicUsize::new(0));
    let mut set = JoinSet::new();

    for order in 0..10 {
        let permit = permits.clone().acquire_owned().await.unwrap();
        let (running, peak) = (running.clone(), peak.clone());
        set.spawn(async move {
            let _permit = permit; // released when the task ends
            let now = running.fetch_add(1, Ordering::SeqCst) + 1;
            peak.fetch_max(now, Ordering::SeqCst);
            tokio::time::sleep(Duration::from_millis(20)).await;
            running.fetch_sub(1, Ordering::SeqCst);
            order
        });
    }

    let done = set.join_all().await.len();
    println!("done: {done}, peak: {}", peak.load(Ordering::SeqCst));
}
```

```text
done: 10, peak: 3
```

The permit is taken before `spawn`, so the loop slows itself down.

## Who cancels a task

```rust
use std::time::Duration;
use tokio::task::JoinSet;
use tokio::time::sleep;

struct Report(&'static str);

impl Drop for Report {
    fn drop(&mut self) {
        println!("{} dropped", self.0);
    }
}

#[tokio::main]
async fn main() {
    let detached = tokio::spawn(async {
        sleep(Duration::from_millis(30)).await;
        println!("detached task still ran");
    });
    drop(detached);
    sleep(Duration::from_millis(60)).await;

    let mut set = JoinSet::new();
    set.spawn(async {
        let _report = Report("set task");
        sleep(Duration::from_secs(60)).await;
    });
    sleep(Duration::from_millis(20)).await;
    drop(set); // aborts everything in the set
    sleep(Duration::from_millis(20)).await;
    println!("end");
}
```

```text
detached task still ran
set task dropped
end
```

A dropped `JoinHandle` only detaches the task; a dropped `JoinSet` aborts all its tasks at their next `await`.

## Related materials

- [Futures and the executor](../01-futures-and-executor/overview.en.md)
- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Concurrency (Rust)](../../../rust/modules/12-concurrency/overview.en.md)

## Sources

- [tokio::runtime](https://docs.rs/tokio/1/tokio/runtime/)
- [Semaphore](https://docs.rs/tokio/1/tokio/sync/struct.Semaphore.html)
