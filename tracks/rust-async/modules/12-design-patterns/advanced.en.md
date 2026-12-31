---
title: "12 · Designing asynchronous programs: advanced"
lang: en
track: rust-async
kind: module
doc: advanced
slug: 12-design-patterns
part: 3
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Designing asynchronous programs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Supervision

A background task refreshes the prices. If it panics, the program goes on with the old prices, and nobody notices. A **supervisor** waits for its end and starts it again:

```rust
use std::sync::atomic::{AtomicU32, Ordering};
use std::time::Duration;
use tokio_util::sync::CancellationToken;

static RUNS: AtomicU32 = AtomicU32::new(0);

async fn refresh_prices() {
    let run = RUNS.fetch_add(1, Ordering::SeqCst) + 1;
    if run < 3 {
        panic!("bad answer from the supplier");
    }
    println!("run {run}: prices are fresh");
    std::future::pending::<()>().await;
}

async fn supervise(stop: CancellationToken) {
    let mut pause = Duration::from_millis(10);
    loop {
        let mut task = tokio::spawn(refresh_prices());
        tokio::select! {
            _ = stop.cancelled() => {
                task.abort();
                return;
            }
            result = &mut task => {
                let panicked = result.is_err_and(|error| error.is_panic());
                println!("task ended, panic: {panicked}, restart in {pause:?}");
            }
        }
        tokio::time::sleep(pause).await;
        pause = (pause * 2).min(Duration::from_secs(60));
    }
}

#[tokio::main]
async fn main() {
    std::panic::set_hook(Box::new(|_| {})); // keep the demo output short
    let stop = CancellationToken::new();
    let supervisor = tokio::spawn(supervise(stop.clone()));
    tokio::time::sleep(Duration::from_millis(300)).await;
    stop.cancel();
    supervisor.await.unwrap();
}
```

```text
task ended, panic: true, restart in 10ms
task ended, panic: true, restart in 20ms
run 3: prices are fresh
```

- The pause doubles so that a permanent error does not become an endless flow of restarts.
- Stopping by the token differs from a failure: there is no restart.
- A restart suits tasks without state. If shared state is spoilt, it is more honest to end the process: the orchestrator starts a new one.

## Coalescing equal requests

A price has expired, and a hundred customers go to the supplier at once. One trip is enough:

```rust
use std::collections::HashMap;
use std::sync::atomic::{AtomicU32, Ordering};
use std::sync::{Arc, Mutex};
use std::time::Duration;
use tokio::sync::OnceCell;
use tokio::task::JoinSet;

static CALLS: AtomicU32 = AtomicU32::new(0);

async fn ask_supplier(tea: &str) -> u32 {
    CALLS.fetch_add(1, Ordering::SeqCst);
    tokio::time::sleep(Duration::from_millis(50)).await;
    tea.len() as u32 * 75
}

#[derive(Default)]
struct Prices {
    cells: Mutex<HashMap<String, Arc<OnceCell<u32>>>>,
}

impl Prices {
    async fn get(&self, tea: &str) -> u32 {
        // the lock is held only while the cell is looked up
        let cell = self.cells.lock().unwrap().entry(tea.to_string()).or_default().clone();
        *cell.get_or_init(|| ask_supplier(tea)).await
    }
}

#[tokio::main]
async fn main() {
    let prices = Arc::new(Prices::default());
    let mut customers = JoinSet::new();
    for _ in 0..100 {
        let prices = prices.clone();
        customers.spawn(async move { prices.get("sencha").await });
    }
    let answers = customers.join_all().await;
    println!("{} answers of {}, supplier calls {}", answers.len(), answers[0], CALLS.load(Ordering::SeqCst));
}
```

```text
100 answers of 450, supplier calls 1
```

`OnceCell::get_or_init` runs the initialization once, the others wait for the result. If the initializing future is cancelled, the next waiter picks the work up. The ordinary mutex is held for an instant: it protects the map, not the request. Expiry and removal are added by the `moka` crate.

## A pipeline

Stages connected by bounded channels work at the same time, and the slowest sets the pace: a full queue slows the previous one down. Parallelism is chosen for the slow stage separately, for example with [`buffered`](../06-streams/advanced.en.md).

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Design and idioms (Rust)](../../../rust/modules/20-design-and-idioms/overview.en.md)
- [Rust: web services](../../../rust-web/overview.en.md)

## Sources

- [OnceCell](https://docs.rs/tokio/1/tokio/sync/struct.OnceCell.html)
- [JoinError](https://docs.rs/tokio/1/tokio/task/struct.JoinError.html)
- [moka](https://docs.rs/moka/latest/moka/future/struct.Cache.html)
