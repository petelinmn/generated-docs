---
title: "05 · Timeouts and shutdown: advanced"
lang: en
track: rust-async
kind: module
doc: advanced
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# 05 · Timeouts and shutdown: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## An overall deadline

A customer does not care at which step the time went: the answer is needed in 150 ms. If each of three steps gets 150 ms, the wait stretches to 450. A **deadline** is a moment in time common to all steps:

```rust
use std::time::Duration;
use tokio::time::{Instant, sleep, timeout_at};

async fn step(name: &str, millis: u64) {
    sleep(Duration::from_millis(millis)).await;
    println!("{name} done");
}

#[tokio::main]
async fn main() {
    let deadline = Instant::now() + Duration::from_millis(150);
    for (name, millis) in [("stock", 60), ("payment", 60), ("receipt", 60)] {
        if timeout_at(deadline, step(name, millis)).await.is_err() {
            println!("{name}: out of time");
            break;
        }
    }
}
```

```text
stock done
payment done
receipt: out of time
```

The third step got the remaining 30 ms and did not make it.

## A tree of tokens

```rust
use tokio_util::sync::CancellationToken;

fn main() {
    let shop = CancellationToken::new();
    let online = shop.child_token();
    let hall = shop.child_token();

    online.cancel();
    println!("online {} hall {} shop {}", online.is_cancelled(), hall.is_cancelled(), shop.is_cancelled());
    shop.cancel();
    println!("online {} hall {} shop {}", online.is_cancelled(), hall.is_cancelled(), shop.is_cancelled());
}
```

```text
online true hall false shop false
online true hall true shop true
```

Cancellation goes from parent to children but not back. This closes one connection without touching the service, and everything at once when the service stops.

## A limit on shutdown

One stuck task must not hold the whole process: the orchestrator will kill it after the allotted time anyway (30 seconds by default in Kubernetes).

```rust
use std::time::Duration;
use tokio::task::JoinSet;
use tokio::time::{sleep, timeout};

#[tokio::main]
async fn main() {
    let mut tasks = JoinSet::new();
    tasks.spawn(async {
        sleep(Duration::from_millis(50)).await;
        "quick"
    });
    tasks.spawn(async {
        sleep(Duration::from_secs(600)).await;
        "stuck"
    });

    let graceful = timeout(Duration::from_millis(200), async {
        while let Some(result) = tasks.join_next().await {
            println!("{} finished", result.unwrap());
        }
    })
    .await;
    if graceful.is_err() {
        println!("time is up, aborting {}", tasks.len());
        tasks.shutdown().await; // abort and wait
    }
    println!("left {}", tasks.len());
}
```

```text
quick finished
time is up, aborting 1
left 0
```

First politely, then by force. `shutdown` aborts the remaining tasks and waits until they are dropped.

## When a timeout is powerless

```rust
use std::time::{Duration, Instant};
use tokio::time::timeout;

async fn grind() {
    std::thread::sleep(Duration::from_millis(300)); // blocks, no await inside
}

#[tokio::main]
async fn main() {
    let start = Instant::now();
    let result = timeout(Duration::from_millis(50), grind()).await;
    println!("timed out: {}, took over 300 ms: {}", result.is_err(), start.elapsed().as_millis() >= 300);
}
```

```text
timed out: false, took over 300 ms: true
```

`timeout` checks the time when it is polled. Synchronous code does not give control back, and the check is postponed. The result came before the check, so `timeout` returned `Ok`: it polls the operation first and only then the timer. Heavy work is moved to [`spawn_blocking`](../02-runtime-and-tasks/advanced.en.md).

## Related materials

- [select! and cancellation](../04-select-and-cancellation/overview.en.md)
- [The runtime and tasks](../02-runtime-and-tasks/overview.en.md)
- [context and synchronization (Go)](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [async/await (C#)](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [timeout_at](https://docs.rs/tokio/1/tokio/time/fn.timeout_at.html)
- [JoinSet::shutdown](https://docs.rs/tokio/1/tokio/task/struct.JoinSet.html#method.shutdown)
- [Termination of Pods](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
