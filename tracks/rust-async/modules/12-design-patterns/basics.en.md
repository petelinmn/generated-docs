---
title: "12 · Designing asynchronous programs: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 12-design-patterns
part: 3
tags: [rust, tokio, actor-model, backpressure, architecture]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# 12 · Designing asynchronous programs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-channels-and-sync/basics.en.md), [module 05](../05-timeouts-and-shutdown/basics.en.md) · **Time:** ~1 h

## What this module is about

The separate tools are known already: channels, cancellation, timeouts, streams. What remains is to assemble from them a "Tea Stall" service that does not fall under a rush of customers and is clear to a new person in the team. By the end of the module the reader can:

- shape an owner task as a handy object;
- set limits and refuse in time;
- separate rules from waiting.

## Model: a shop with a counter

Customers do not enter the warehouse: they talk to the counter. The warehouse handles requests one by one. The counter has a queue for ten people; the eleventh is honestly told "we will not manage today". And the price of tea is computed from a price list, for which nobody has to be waited for.

```mermaid
flowchart LR
  subgraph shell["async shell"]
    H1[handler] --> SH[StockHandle]
    H2[handler] --> SH
    SH -->|bounded queue| A[stock actor]
  end
  subgraph core["sync core"]
    R[total, discounts, checks]
  end
  H1 --> R
  A --> R
```

## Setup

The project of [module 02](../02-runtime-and-tasks/basics.en.md) with `tokio` and `tokio-util`.

## An actor with a handle

In [module 03](../03-channels-and-sync/basics.en.md) customers assembled messages and reply channels themselves. Let us hide that:

```rust
use tokio::sync::{mpsc, oneshot};

enum Message {
    Take { quantity: u32, reply: oneshot::Sender<Result<u32, u32>> },
    Add { quantity: u32 },
}

struct Stock {
    inbox: mpsc::Receiver<Message>,
    left: u32,
}

impl Stock {
    async fn run(mut self) {
        while let Some(message) = self.inbox.recv().await {
            match message {
                Message::Take { quantity, reply } => {
                    let result = self.left.checked_sub(quantity).ok_or(self.left);
                    if let Ok(left) = result {
                        self.left = left;
                    }
                    let _ = reply.send(result);
                }
                Message::Add { quantity } => self.left += quantity,
            }
        }
        println!("stock stopped with {} left", self.left);
    }
}

#[derive(Clone)]
struct StockHandle {
    outbox: mpsc::Sender<Message>,
}

impl StockHandle {
    fn start(left: u32) -> (Self, tokio::task::JoinHandle<()>) {
        let (outbox, inbox) = mpsc::channel(32);
        (Self { outbox }, tokio::spawn(Stock { inbox, left }.run()))
    }

    async fn take(&self, quantity: u32) -> Result<u32, u32> {
        let (reply, answer) = oneshot::channel();
        self.outbox.send(Message::Take { quantity, reply }).await.expect("stock is running");
        answer.await.expect("stock is running")
    }

    async fn add(&self, quantity: u32) {
        self.outbox.send(Message::Add { quantity }).await.expect("stock is running");
    }
}

#[tokio::main]
async fn main() {
    let (stock, task) = StockHandle::start(5);
    let web = stock.clone();
    println!("{:?}", web.take(3).await);
    println!("{:?}", stock.take(3).await);
    stock.add(10).await;
    println!("{:?}", web.take(3).await);

    drop((stock, web)); // the last handle is gone: the actor stops
    task.await.unwrap();
}
```

```text
Ok(2)
Err(2)
Ok(9)
stock stopped with 9 left
```

Walkthrough:

- An **actor** is the struct `Stock` with the loop `run`. The state lies in an ordinary field, there are no locks.
- A **handle** is `StockHandle` with methods. The calling code knows nothing of the channel and sees `stock.take(3).await`.
- A handle is cheap to copy: there is only a sender inside.
- When the last handle is dropped, the channel closes and the actor stops. No separate signal is needed.

## A limit and a refusal

```rust
use std::sync::Arc;
use std::sync::atomic::{AtomicU32, Ordering};
use std::time::Duration;
use tokio::sync::Semaphore;
use tokio::task::JoinSet;

#[tokio::main]
async fn main() {
    let ovens = Arc::new(Semaphore::new(3));
    let busy = Arc::new(AtomicU32::new(0));
    let refused = Arc::new(AtomicU32::new(0));
    let peak = Arc::new(AtomicU32::new(0));

    let mut orders = JoinSet::new();
    for _ in 0..10 {
        let (ovens, busy, refused, peak) = (ovens.clone(), busy.clone(), refused.clone(), peak.clone());
        orders.spawn(async move {
            let Ok(_permit) = ovens.try_acquire() else {
                refused.fetch_add(1, Ordering::SeqCst); // answer 503 at once
                return;
            };
            peak.fetch_max(busy.fetch_add(1, Ordering::SeqCst) + 1, Ordering::SeqCst);
            tokio::time::sleep(Duration::from_millis(100)).await;
            busy.fetch_sub(1, Ordering::SeqCst);
        });
    }
    orders.join_all().await;
    println!("at once {}, refused {}", peak.load(Ordering::SeqCst), refused.load(Ordering::SeqCst));
}
```

```text
at once 3, refused 7
```

There are three ovens, so three orders are being made and seven are refused at once. A **semaphore** gives out a limited number of permits; `try_acquire` does not wait.

Why not queue everyone? If more work arrives than the system can do, the queue grows without end. The customer has left, and their order is still being made. A quick refusal saves time for those who will be served. A small queue is useful for short bursts.

## A synchronous core

```rust
// The core: no async, no Tokio, tested with plain #[test].
fn total(prices: &[u32], discount_percent: u32) -> u32 {
    let sum: u32 = prices.iter().sum();
    sum - sum * discount_percent / 100
}

// The shell: waits for data, calls the core, sends the result.
async fn checkout(ids: &[u32]) -> u32 {
    let prices = load_prices(ids).await;
    total(&prices, 10)
}

async fn load_prices(ids: &[u32]) -> Vec<u32> {
    tokio::task::yield_now().await;
    ids.iter().map(|id| id * 100).collect()
}

fn main() {
    // A synchronous program can own a runtime and call the async part.
    let runtime = tokio::runtime::Builder::new_current_thread().enable_all().build().unwrap();
    println!("{}", runtime.block_on(checkout(&[1, 2, 3])));
}
```

```text
540
```

Walkthrough:

- `total` waits for nothing, so it is not `async`. An ordinary test checks it, and any code can call it.
- `checkout` is the shell: get the data, call the core, give the result.
- `async` spreads upwards: only an asynchronous function can call an asynchronous one. The thinner the shell, the less code is affected.
- A synchronous program need not become asynchronous as a whole: `block_on` runs one part.

## When to use

| Criterion | An actor | `Arc<Mutex<…>>` | No shared state |
|---|---|---|---|
| waiting inside an operation | natural | the lock is held long | — |
| order and cancellation | a queue | not defined | — |
| amount of code | more | little | the least |
| bottleneck | one task | the lock | none |

Check the last column first: often the state lives in a database and need not be kept in the program.

## Try it yourself

<details>
<summary>Replace `try_acquire()` with `acquire().await`. What changes in the output?</summary>


`refused 0`: all ten wait for their turn, but the last ones take about 400 ms instead of 100.


</details>

<details>
<summary>Keep a copy of the handle inside the actor itself. Does it stop?</summary>


No: one sender is always alive, and the channel does not close. `WeakSender` exists for such cases.


</details>

## Beginner mistakes

- ❌ Everything `async` just in case → ✅ only what waits.
- ❌ `spawn` in a loop without a limit → ✅ a semaphore or `buffer_unordered`.
- ❌ An actor for a counter → ✅ `AtomicU64`.

## Summary

- A handle turns a channel into a handy object.
- A limit and a refusal protect from overload.
- Rules live in a synchronous core.
- The lifetime of a task is tied to its owner.

**Next:** the track's techniques in a real service: [Rust: web services](../../../rust-web/overview.en.md), and in working with data: [Rust: databases](../../../rust-databases/overview.en.md).

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Design and idioms (Rust)](../../../rust/modules/20-design-and-idioms/overview.en.md)
- [Rust: web services](../../../rust-web/overview.en.md)

## Sources

- [Alice Ryhl: actors with Tokio](https://ryhl.io/blog/actors-with-tokio/)
- [Semaphore](https://docs.rs/tokio/1/tokio/sync/struct.Semaphore.html)
- [Tokio: bridging with sync code](https://tokio.rs/tokio/topics/bridging)
