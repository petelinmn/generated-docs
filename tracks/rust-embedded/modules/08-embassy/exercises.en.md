---
title: "Exercises: 08 · Async and Embassy"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Exercises: 08 · Async and Embassy

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. A button without bouncing

**Task:** write `stable_level`: the function returns the level of a button when it has not changed for 20 ms. A separate task plays the contacts.

<details>
<summary>Hint</summary>


`select` between a new edge and a timer.


</details>

<details>
<summary>Solution</summary>


`src/bin/button.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_futures::select::{Either, select};
use embassy_sync::{blocking_mutex::raw::CriticalSectionRawMutex, signal::Signal};
use embassy_time::Timer;
use panic_semihosting as _;

static EDGE: Signal<CriticalSectionRawMutex, bool> = Signal::new();

/// Returns a level only after it has been still for 20 ms.
async fn stable_level() -> bool {
    let mut level = EDGE.wait().await;
    loop {
        match select(EDGE.wait(), Timer::after_millis(20)).await {
            Either::First(new) => level = new, // bounced again: wait from the beginning
            Either::Second(()) => return level,
        }
    }
}

#[embassy_executor::task]
async fn contacts() {
    for (pause, level) in [(10, true), (2, false), (3, true), (60, false), (4, true), (4, false)] {
        Timer::after_millis(pause).await;
        EDGE.signal(level);
    }
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    spawner.spawn(contacts().unwrap());
    for _ in 0..2 { hprintln!("pressed: {}", stable_level().await) }
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin button
```

```text
pressed: true
pressed: false
```

Every new edge begins the count again. Compare with `Button` from [module 04](../04-hal-and-gpio/advanced.en.md): there the same is written as a counter of calls.


</details>

## 2. A sensor with repeats

**Task:** write a function that makes up to three attempts of reading, each not longer than 30 ms, with a pause of 10 ms between them.

<details>
<summary>Hint</summary>


The function is `async`, `with_timeout` is inside.


</details>

<details>
<summary>Solution</summary>

```rust
async fn read_patiently<F>(mut read: impl FnMut() -> F) -> Option<i32>
where
    F: Future<Output = Result<i32, BusError>>,
{
    for _ in 0..3 {
        if let Ok(Ok(tenths)) = with_timeout(Duration::from_millis(30), read()).await {
            return Some(tenths);
        }
        Timer::after_millis(10).await;
    }
    None
}
```

`Ok(Ok(…))`: the outer result tells whether it was in time, the inner one whether the sensor answered. The longest time is known in advance: 3 × 40 = 120 ms, and it is compared with the watchdog.

</details>

## 3. Divide into tasks

**Task:** a controller reads a sensor once a second, drives a fan, receives commands over UART, shows the state on a screen and keeps a watchdog. Suggest tasks and connections.

<details>
<summary>Hint</summary>


One task is one wait and one owner of a device.


</details>

<details>
<summary>Solution</summary>

| Task | Waits for | Owns | Connection |
|---|---|---|---|
| measure | a `Ticker` of 1 s | the sensor, I2C | a `Watch` with the temperature |
| control | the temperature or the limit | the fan | a `Watch` with the state |
| commands | UART bytes | the UART | a `Signal` with a new limit |
| screen | a new state | the screen | reads the `Watch` |
| watchdog | a `Ticker` of 2 s | the watchdog | checks the marks of the others |

A screen is usually slow: a separate task does not hold up the fan, and a `Watch` lets it skip intermediate values. If the screen is on the same I2C, the bus is shared through a `Mutex` from `embassy-sync` or `I2cDevice` from `embassy-embedded-hal`.

</details>
