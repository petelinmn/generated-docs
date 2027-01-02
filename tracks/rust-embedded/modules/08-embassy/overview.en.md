---
title: "08 · Async and Embassy"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 08-embassy
part: 2
levels: [1, 2, 3, 4]
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 08 · Async and Embassy

🌐 [Русский](overview.ru.md) · **English**

> Blinking, measuring and listening to a button at once, without an operating system and without a hand-made state machine.

## In brief

The module shows Embassy: an executor of `async` tasks for controllers, its waiting for time and the means of communication between tasks.

## Key ideas

- Every job is its own `async` task, written in a row, from top to bottom.
- `.await` gives the processor to others; when everybody waits, it sleeps.
- Tasks live in static memory: no heap is needed.
- Communication is channels and signals from `embassy-sync`.
- A task without `.await` holds everybody up.

## Minimal example

`src/bin/two.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_time::{Instant, Timer};
use panic_semihosting as _;

#[embassy_executor::task]
async fn blink(start: Instant) {
    for n in 1..=3 {
        Timer::after_millis(40).await;
        hprintln!("{} ms: lamp {}", start.elapsed().as_millis() / 10 * 10, n);
    }
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    let start = Instant::now();
    spawner.spawn(blink(start).unwrap());
    Timer::after_millis(60).await;
    hprintln!("{} ms: the sensor is ready", start.elapsed().as_millis() / 10 * 10);
    Timer::after_millis(100).await;
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin two
```

```text
40 ms: lamp 1
60 ms: the sensor is ready
80 ms: lamp 2
120 ms: lamp 3
```

## When to use it and when not

| Case | Means |
|---|---|
| many jobs that mostly wait | Embassy |
| one simple job | a loop and `wfi` |
| hard deadlines in microseconds | an interrupt or [RTIC](../../overview.en.md#roadmap) |
| threads and somebody else's C libraries are needed | an RTOS: FreeRTOS, Zephyr |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | tasks, waiting for time, sleep of the processor |
| [2. Advanced](advanced.en.md) | channels, signals, select, timeouts |
| [3. Expert](expert.en.md) | a clock of your own for Embassy, a pool of tasks, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 08-embassy level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 08-embassy level 6` |

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Futures and an executor](../../../rust-async/modules/01-futures-and-executor/overview.en.md)
- [select and cancellation](../../../rust-async/modules/04-select-and-cancellation/overview.en.md)
