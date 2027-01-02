---
title: "08 · Async and Embassy: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 08 · Async and Embassy: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Channels, signals and select

One task measures, another watches the door, the third decides:

`src/bin/fan.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_futures::select::{Either, select};
use embassy_sync::{blocking_mutex::raw::CriticalSectionRawMutex, channel::Channel, signal::Signal};
use embassy_time::{Duration, Ticker, Timer};
use panic_semihosting as _;

static READINGS: Channel<CriticalSectionRawMutex, i32, 4> = Channel::new();
static DOOR: Signal<CriticalSectionRawMutex, bool> = Signal::new();

#[embassy_executor::task]
async fn measure() {
    let mut ticker = Ticker::every(Duration::from_millis(20));
    for tenths in [215, 252, 241, 228] { // in place of the sensor
        ticker.next().await;
        READINGS.send(tenths).await;
    }
}

#[embassy_executor::task]
async fn door() {
    Timer::after_millis(50).await; // in place of the button
    DOOR.signal(true);
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    spawner.spawn(measure().unwrap());
    spawner.spawn(door().unwrap());
    let (mut on, mut seen) = (false, 0);
    while seen < 4 {
        match select(READINGS.receive(), DOOR.wait()).await {
            Either::First(tenths) => {
                on = if tenths > 250 { true } else if tenths < 230 { false } else { on };
                seen += 1;
                hprintln!("{}.{} C, fan {}", tenths / 10, tenths % 10, if on { "on" } else { "off" });
            }
            Either::Second(open) => hprintln!("door open: {}", open),
        }
    }
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin fan
```

```text
21.5 C, fan off
25.2 C, fan on
door open: true
24.1 C, fan on
22.8 C, fan off
```

- A `Channel` keeps up to four values and loses nothing: with a full channel `send` waits.
- A `Signal` keeps one last value. For the state of a door it is enough: nobody needs the old one.
- `select` waits for both events and goes on with the first one. The second wait is cancelled, but the data stay in the channel: `receive` has not taken them yet.
- A `Ticker` keeps the rhythm. `Timer::after` in a loop would count the pause from the end of the work and lag little by little.
- The parameter `CriticalSectionRawMutex` allows writing into the channel from an interrupt. If all tasks are on one executor, `NoopRawMutex` is enough.

| Means | Keeps | When |
|---|---|---|
| `Channel` | a queue | commands, readings |
| `Signal` | the last value | "something new has appeared" |
| `Watch` | the last one, for many readers | settings |
| `PubSubChannel` | a queue for every subscriber | events for many |
| `Mutex` | access to a resource | a common bus across `.await` |

## A limit of waiting

`src/bin/timeout.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use embassy_executor::Spawner;
use embassy_sync::{blocking_mutex::raw::CriticalSectionRawMutex, signal::Signal};
use embassy_time::{Duration, Timer, with_timeout};
use panic_semihosting as _;

static ANSWER: Signal<CriticalSectionRawMutex, i32> = Signal::new();

#[embassy_executor::task]
async fn slow_sensor() {
    Timer::after_millis(70).await;
    ANSWER.signal(215);
}

#[embassy_executor::main]
async fn main(spawner: Spawner) {
    sensor::start_clock(nrf51_pac::Peripherals::take().unwrap().TIMER0);
    spawner.spawn(slow_sensor().unwrap());
    for attempt in 1..=3 {
        match with_timeout(Duration::from_millis(30), ANSWER.wait()).await {
            Ok(tenths) => hprintln!("attempt {}: {} tenths", attempt, tenths),
            Err(_) => hprintln!("attempt {}: no answer", attempt),
        }
    }
    debug::exit(debug::EXIT_SUCCESS);
}
```

```bash
cargo run -q --release --bin timeout
```

```text
attempt 1: no answer
attempt 2: no answer
attempt 3: 215 tenths
```

The sensor answers in 70 ms, the limit is 30. Two attempts ended with nothing, the third one made it. Every access to the outer world must have a limit: a wire may fall off.

`with_timeout` cancels a future, that is, drops it. Whether this is safe depends on the driver: an operation with DMA must stop the transfer in `Drop`. More is in the [module on cancellation](../../../rust-async/modules/04-select-and-cancellation/overview.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a `Mutex` from `embassy-sync` is held across a long wait | the others stand still | take it for one operation |
| `select` in a loop with `read_exact` | a cancelled read loses bytes | a separate task and a channel |
| a `Signal` for commands | the second command erases the first | a `Channel` |
| `try_send(…).unwrap()` | a panic at a flood | decide what to lose |
| a task has ended | the job silently stopped being done | `-> !` and `loop` |

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Futures and an executor](../../../rust-async/modules/01-futures-and-executor/overview.en.md)
- [select and cancellation](../../../rust-async/modules/04-select-and-cancellation/overview.en.md)

## Sources

- [embassy-sync](https://docs.rs/embassy-sync/latest/embassy_sync/)
- [embassy-futures: select](https://docs.rs/embassy-futures/latest/embassy_futures/select/index.html)
- [embedded-hal-async](https://docs.rs/embedded-hal-async/latest/embedded_hal_async/)
