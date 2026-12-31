---
title: "11 · Diagnostics and performance: advanced"
lang: en
track: rust-async
kind: module
doc: advanced
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# 11 · Diagnostics and performance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A deadlock

```rust
use std::sync::Arc;
use std::time::Duration;
use tokio::sync::Mutex;
use tokio::time::{sleep, timeout};

async fn transfer(name: &str, from: &Mutex<i32>, to: &Mutex<i32>) {
    let mut from = from.lock().await;
    sleep(Duration::from_millis(20)).await;
    match timeout(Duration::from_millis(200), to.lock()).await {
        Ok(mut to) => {
            *from -= 1;
            *to += 1;
            println!("{name}: moved");
        }
        Err(_) => println!("{name}: holds one lock, cannot get the other"),
    }
}

#[tokio::main]
async fn main() {
    let shop = Arc::new(Mutex::new(5));
    let warehouse = Arc::new(Mutex::new(5));
    tokio::join!(
        transfer("shop to warehouse", &shop, &warehouse),
        transfer("warehouse to shop", &warehouse, &shop),
    );
}
```

```text
shop to warehouse: holds one lock, cannot get the other
warehouse to shop: moved
```

Each task holds what the other needs. Without the `timeout` both would wait forever, using no processor and logging nothing. The remedies in order of preference:

1. take locks in one order, for example by ascending account number;
2. keep everything under one lock;
3. give the state to an [owner task](../03-channels-and-sync/basics.en.md);
4. a waiting limit, as insurance and not a solution.

A connection pool has the same trap: a task holds one connection and asks for a second.

## Runtime metrics

```rust
use std::time::Duration;
use tokio::runtime::Handle;

#[tokio::main(worker_threads = 2)]
async fn main() {
    let metrics = Handle::current().metrics();
    println!("workers {}", metrics.num_workers());

    let tasks: Vec<_> = (0..100)
        .map(|_| tokio::spawn(tokio::time::sleep(Duration::from_millis(50))))
        .collect();
    println!("alive {}", metrics.num_alive_tasks());
    for task in tasks {
        task.await.unwrap();
    }
    tokio::time::sleep(Duration::from_millis(10)).await;
    println!("alive {}, waiting in the global queue {}", metrics.num_alive_tasks(), metrics.global_queue_depth());
}
```

```text
workers 2
alive 100
alive 0, waiting in the global queue 0
```

The number of live tasks is the most useful indicator: if it grows, a limit is missing somewhere or tasks do not finish. The depth of the global queue tells that there are too few threads. The other metrics (the share of busy time of threads, the distribution of poll times) are opened by the flag `--cfg tokio_unstable`.

## tokio-console

A separate program shows the tasks as a live table: how many times polled, how long busy and how long waiting. It needs the crate `console-subscriber`, the line `console_subscriber::init()` and a build with `RUSTFLAGS="--cfg tokio_unstable"`. Task names are given like this:

```rust
let task = tokio::task::Builder::new()
    .name("price-refresh")
    .spawn(refresh_prices())?;
```

It warns about tasks that do not yield the thread, have lost their `Waker` or wake themselves.

> ⚠️ Verify: `tokio-console` is described from the documentation and was not run in this module.

## Related materials

- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Performance and memory (Rust)](../../../rust/modules/19-performance-and-memory/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [RuntimeMetrics](https://docs.rs/tokio/1/tokio/runtime/struct.RuntimeMetrics.html)
- [tokio-console](https://github.com/tokio-rs/console)
- [Shared state](https://tokio.rs/tokio/tutorial/shared-state)
