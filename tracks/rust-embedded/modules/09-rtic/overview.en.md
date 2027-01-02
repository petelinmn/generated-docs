---
title: "09 · RTIC: priorities and resources"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 09-rtic
part: 3
levels: [1, 2, 3, 4]
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 09 · RTIC: priorities and resources

🌐 [Русский](overview.ru.md) · **English**

> Who is more important is decided in advance, common data are protected exactly as much as needed, and all of it is checked when building.

## In brief

The module shows RTIC: a program as a set of tasks with priorities, where a macro places the locks itself and proves that there will be no deadlock.

## Key ideas

- A task is an interrupt handler of a device or an `async fn` started from the program.
- An important task interrupts a less important one at once, without waiting for an `.await`.
- `shared` is common data, accessed through `lock`; `local` is data of one task, without locks.
- A lock delays tasks only up to the needed priority: more important ones keep working.
- A deadlock is impossible by construction.

## Minimal example

`src/bin/app.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    use cortex_m_semihosting::{debug, hprintln};
    use nrf51_pac::TIMER0;

    #[shared]
    struct Shared { limit: i32, alarms: u32 }

    #[local]
    struct Local { timer: TIMER0, tick: usize }

    #[init]
    fn init(cx: init::Context) -> (Shared, Local) {
        let timer = cx.device.TIMER0;
        // SAFETY: 1 MHz, a period of 10 ms, the counter goes back to zero by itself.
        unsafe {
            timer.prescaler.write(|w| w.prescaler().bits(4));
            timer.cc[0].write(|w| w.bits(10_000));
            timer.shorts.write(|w| w.compare0_clear().enabled());
            timer.intenset.write(|w| w.compare0().set());
            timer.tasks_start.write(|w| w.bits(1));
        }
        (Shared { limit: 250, alarms: 0 }, Local { timer, tick: 0 })
    }

    /// Hardware calls it. Short: takes a reading and passes it on.
    #[task(binds = TIMER0, local = [timer, tick], priority = 3)]
    fn measure(cx: measure::Context) {
        cx.local.timer.events_compare[0].reset();
        const READINGS: [i32; 4] = [215, 252, 241, 262]; // in place of the sensor
        if let Some(&tenths) = READINGS.get(*cx.local.tick) {
            check::spawn(tenths).unwrap();
        } else {
            finish::spawn().ok();
        }
        *cx.local.tick += 1;
    }

    /// Software calls it: `measure` with `spawn`.
    #[task(shared = [limit, alarms], priority = 2)]
    async fn check(mut cx: check::Context, tenths: i32) {
        let limit = cx.shared.limit.lock(|limit| *limit);
        if tenths > limit {
            cx.shared.alarms.lock(|alarms| *alarms += 1);
            hprintln!("{} is above {}", tenths, limit);
        }
    }

    #[task(shared = [alarms], priority = 1)]
    async fn finish(mut cx: finish::Context) {
        hprintln!("alarms: {}", cx.shared.alarms.lock(|alarms| *alarms));
        debug::exit(debug::EXIT_SUCCESS);
    }
}
```

```bash
cargo run -q --release --bin app
```

```text
252 is above 250
262 is above 250
alarms: 2
```

## When to use it and when not

| Case | Means |
|---|---|
| there are deadlines that may not be missed | RTIC |
| jobs mostly wait for communication and sensors | [Embassy](../08-embassy/overview.en.md) |
| one interrupt and a main loop | a [critical section](../05-interrupts/overview.en.md) |
| a changing number of tasks | an RTOS |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | tasks with priorities, shared and local data |
| [2. Advanced](advanced.en.md) | channels, a busy task, short locks |
| [3. Expert](expert.en.md) | the priority ceiling, a comparison with Embassy, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 09-rtic level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 09-rtic level 6` |

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Async and Embassy](../08-embassy/overview.en.md)
- [Operating systems: scheduling](../../../operating-systems/overview.en.md)
