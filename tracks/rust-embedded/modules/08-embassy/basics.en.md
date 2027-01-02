---
title: "08 · Async and Embassy: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 08 · Async and Embassy: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-interrupts/basics.en.md), [futures and an executor](../../../rust-async/modules/01-futures-and-executor/overview.en.md) · **Time:** ~45 min

## What this module is about

The controller blinks a lamp every 40 ms, measures the temperature once a second and listens to the door. In one loop with time marks this turns into a tangle. By the end of the module the reader can:

- divide a program into tasks;
- wait for time without a busy processor;
- find a task that gets in the way of others.

## Model: one cook, many pots

There is one cook and several dishes. They put a pot on, set a timer and go to the next one. There is no need to wait at the stove. When everything is cooking, they sit down to rest until some timer rings.

```mermaid
flowchart LR
  E["executor"] --> A["task blink"] -->|".await"| E
  E --> B["task main"] -->|".await"| E
  E -->|"all are waiting"| S["sleep wfe"]
  T["timer interrupt"] -->|"wakes a task"| E
```

- An **executor** is the cook: in turn it continues the tasks that have something to do.
- A **task** is a recipe with pauses, an `async fn` with `#[embassy_executor::task]`.
- A **waker** is the timer on a pot: an interrupt tells which task to continue.

Unlike [threads](../../../operating-systems/overview.en.md), tasks have no stacks of their own: each takes exactly as much as its variables need.

## Preparation

`.cargo/config.toml` and `memory.x` are from [module 01](../01-no-std/basics.en.md).

`Cargo.toml`:

```toml
[package]
name = "sensor"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
critical-section = "1"
embassy-executor = { version = "0.10", features = ["platform-cortex-m", "executor-thread"] }
embassy-futures = "0.1"
embassy-sync = "0.9"
embassy-time = { version = "0.5", features = ["tick-hz-1_000_000"] }
embassy-time-driver = { version = "0.2", features = ["tick-hz-1_000_000"] }
embassy-time-queue-utils = { version = "0.3", features = ["generic-queue-8"] }
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
```

Embassy needs a clock. For real boards a HAL brings it: `embassy-nrf`, `embassy-stm32`, `embassy-rp`. For micro:bit in QEMU it is written separately: take `src/lib.rs` from the [expert part](expert.en.md#a-clock-of-your-own) and do not study it yet.

## Two tasks

The code is in the [overview](overview.en.md).

1. `#[embassy_executor::main]` creates an executor and the first task.
2. `start_clock` starts the timer. With a HAL one writes `let p = embassy_nrf::init(Default::default());` instead.
3. `spawner.spawn(blink(start).unwrap())` starts the second task. It begins to work when `main` reaches an `.await`.
4. `Timer::after_millis(40).await` gives the processor away for 40 ms.

The output shows the alternation: 40, 60, 80, 120. Two tasks were waiting at the same time, and the processor slept almost all the time.

## Who does not give the processor away

`src/bin/block.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_futures::yield_now;
use embassy_time::{Instant, Timer};
use panic_semihosting as _;

/// Long calculations. With `polite` it gives others a turn after each part.
async fn report(polite: bool) {
    for _ in 0..10 {
        let part = Instant::now();
        while part.elapsed().as_millis() < 10 {} // a part of the work without a single await
        if polite { yield_now().await }
    }
}

/// How late the pulse of 5 ms comes at worst.
async fn pulse() -> u64 {
    let mut worst = 0;
    for _ in 0..4 {
        let start = Instant::now();
        Timer::after_millis(5).await;
        worst = worst.max(start.elapsed().as_millis() - 5);
    }
    worst
}

#[embassy_executor::main]
async fn main(_spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    for polite in [false, true] {
        let (worst, ()) = embassy_futures::join::join(pulse(), report(polite)).await;
        hprintln!("polite {}: late by more than 50 ms: {}", polite, worst > 50);
    }
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin block
```

```text
polite false: late by more than 50 ms: true
polite true: late by more than 50 ms: false
```

The report computes 10 times for 10 ms. Without `.await` it holds the processor for all 100 ms, and a pulse of 5 ms is late by more than 50. With `yield_now().await` after every part other tasks get a turn.

The executor does not take the processor away by itself: this is **cooperative multitasking**.

## When to use

| | A loop with marks | Embassy | RTIC | FreeRTOS |
|---|---|---|---|---|
| tasks | a hand-made state machine | `async fn` | handlers and `async` | threads |
| memory per task | fields | variables of the task | one stack for all | a stack for every thread |
| interrupts a long task | no | no, a second executor is needed | yes | yes |
| drivers | any | its own and `embedded-hal-async` | any | in C |

**Fits:** sensors, communication, buttons, that is, jobs that wait. **Does not fit:** one continuous computation.

## Try it yourself

<details>
<summary>Replace the waiting in `blink` with `cortex_m::asm::delay(1_000_000)`.</summary>


The lamp blinks in a row, and `main` goes on only after the third time.


</details>

<details>
<summary>Start `blink` twice.</summary>


The second call returns an error: room is set aside for one copy. `pool_size` tells how many are needed.


</details>

## Beginner mistakes

- ❌ `delay_ms` from a HAL inside a task → ✅ `Timer::after_millis(…).await`.
- ❌ Waiting for a flag in an empty loop → ✅ a `Signal` or a channel.
- ❌ A long computation in one piece → ✅ parts and `yield_now().await`.
- ❌ Forgetting `.await` → ✅ do not ignore the warning: without it a future does nothing.

## Summary

- Every job is a separate task, pauses are written as pauses.
- While everybody waits, the processor sleeps.
- Tasks must give the processor away regularly.

**Next:** what to do if something urgent cannot wait for somebody else's `.await` is in [module 09](../../overview.en.md#roadmap).

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Futures and an executor](../../../rust-async/modules/01-futures-and-executor/overview.en.md)
- [select and cancellation](../../../rust-async/modules/04-select-and-cancellation/overview.en.md)

## Sources

- [Embassy book](https://embassy.dev/book/)
- [embassy-executor](https://docs.rs/embassy-executor/latest/embassy_executor/)
- [embassy-time](https://docs.rs/embassy-time/latest/embassy_time/)
