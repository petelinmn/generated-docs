---
title: "09 · RTIC: priorities and resources: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 09-rtic
part: 3
tags: [rust, embedded, rtic, real-time, priorities]
versions: "Rust 1.101, rtic 2.4, rtic-sync 1.6, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 09 · RTIC: priorities and resources: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A channel between tasks

A common cell keeps one value. If there are many readings, a channel from `rtic-sync` passes them:

`src/bin/channel.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    use cortex_m_semihosting::{debug, hprintln};
    use rtic_sync::{channel::{Receiver, Sender}, make_channel};

    #[shared]
    struct Shared {}

    #[local]
    struct Local {}

    #[init]
    fn init(_: init::Context) -> (Shared, Local) {
        let (to_report, readings) = make_channel!(i32, 2);
        report::spawn(readings).unwrap();
        measure::spawn(to_report).unwrap();
        (Shared {}, Local {})
    }

    #[task(priority = 2)]
    async fn measure(_: measure::Context, mut to_report: Sender<'static, i32, 2>) {
        for tenths in [215, 216, 218, 221] {
            hprintln!("measured {}", tenths);
            to_report.send(tenths).await.unwrap(); // full: gives the processor away
        }
    } // the sender is dropped: the receiver learns about it

    #[task(priority = 1)]
    async fn report(_: report::Context, mut readings: Receiver<'static, i32, 2>) {
        while let Ok(tenths) = readings.recv().await { hprintln!("    reported {}", tenths) }
        hprintln!("no more readings");
        debug::exit(debug::EXIT_SUCCESS);
    }
}
```

```bash
cargo run -q --release --bin channel
```

```text
measured 215
measured 216
measured 218
measured 221
    reported 215
    reported 216
    reported 218
    reported 221
no more readings
```

The capacity of the channel is 2. `measure` is more important, so it manages to put two readings in while `report` waits. At the third one `send` stops and gives the processor away.

Then preemption is seen: `report` took the first reading, room appeared in the channel, and `measure` squeezed in at once, before `report` had time to print. That is why "measured 221" stands before "reported 215".

The sender is dropped, so `recv` returns an error, and the receiver knows that there will be no more data.

## The task is busy

`src/bin/full.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0])]
mod app {
    use cortex_m_semihosting::{debug, hprintln};

    #[shared]
    struct Shared {}

    #[local]
    struct Local {}

    #[init]
    fn init(_: init::Context) -> (Shared, Local) {
        hprintln!("first: {:?}", send::spawn(215));
        hprintln!("second: {:?}", send::spawn(252)); // the first one has not started yet
        (Shared {}, Local {})
    }

    #[task(priority = 1)]
    async fn send(_: send::Context, tenths: i32) { hprintln!("sent {}", tenths); }

    #[idle]
    fn idle(_: idle::Context) -> ! {
        hprintln!("idle: now {:?}", send::spawn(216));
        debug::exit(debug::EXIT_SUCCESS);
        loop { cortex_m::asm::wfi() }
    }
}
```

```bash
cargo run -q --release --bin full
```

```text
first: Ok(())
second: Err(252)
sent 215
sent 216
idle: now Ok(())
```

There is room for one copy of a task. Until the first one has begun, a second start returns `Err` with the same value: it is not lost, one can decide what to do with it. After the end the room is free.

`#[idle]` is the least important task: it works when the others have nothing to do. Without it RTIC itself puts the processor to sleep.

## How long to hold a lock

`src/bin/late.rs`:

```rust
#![no_std]
#![no_main]

use panic_semihosting as _;

#[inline(always)]
fn micros(timer: &nrf51_pac::TIMER1) -> u16 {
    // SAFETY: a one copies the counter into CC[0].
    timer.tasks_capture[0].write(|w| unsafe { w.bits(1) });
    timer.cc[0].read().bits() as u16
}

#[rtic::app(device = nrf51_pac, dispatchers = [SWI0, SWI1])]
mod app {
    use crate::micros;
    use cortex_m_semihosting::{debug, hprintln};
    use nrf51_pac::{Interrupt, TIMER1};

    #[shared]
    struct Shared { total: u32 }

    #[local]
    struct Local { timer: TIMER1 }

    #[init]
    fn init(cx: init::Context) -> (Shared, Local) {
        let timer = cx.device.TIMER1;
        timer.prescaler.write(|w| unsafe { w.prescaler().bits(4) });
        timer.tasks_start.write(|w| unsafe { w.bits(1) });
        slow::spawn().unwrap();
        (Shared { total: 0 }, Local { timer })
    }

    #[task(shared = [total], local = [timer], priority = 1)]
    async fn slow(mut cx: slow::Context) {
        let work = |timer: &TIMER1| { let start = micros(timer); while micros(timer).wrapping_sub(start) < 3000 {} };
        hprintln!("the whole work under the lock");
        cx.shared.total.lock(|total| {
            rtic::pend(Interrupt::RADIO);
            rtic::pend(Interrupt::RNG);
            work(cx.local.timer);
            hprintln!("  slow: end of the lock");
            *total += 1;
        });
        hprintln!("only the change under the lock");
        rtic::pend(Interrupt::RADIO);
        work(cx.local.timer);
        hprintln!("  slow: end of the work");
        cx.shared.total.lock(|total| *total += 1);
        debug::exit(debug::EXIT_SUCCESS);
    }

    #[task(binds = RADIO, shared = [total], priority = 2)]
    fn user_of_total(mut cx: user_of_total::Context) {
        cx.shared.total.lock(|total| *total += 1);
        hprintln!("  radio: uses total");
    }

    #[task(binds = RNG, priority = 3)]
    fn stranger(_: stranger::Context) { hprintln!("  rng: does not use total"); }
}
```

```bash
cargo run -q --release --bin late
```

```text
the whole work under the lock
  rng: does not use total
  slow: end of the lock
  radio: uses total
only the change under the lock
  radio: uses total
  slow: end of the work
```

While `slow` holds `total`, the `RADIO` handler waits: it uses `total` too, and its priority is 2. But `RNG` with priority 3 passes at once, though a critical section from module 05 would have stopped everybody. If only the change itself is under the lock, nobody waits.

All tasks with a priority up to and including the most important user of the resource are closed, even if they do not need the resource. On Cortex-M0 RTIC turns their interrupts off one by one, with a mask, on Cortex-M3 and above it writes the limit into the `BASEPRI` register.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a computation inside `lock` | an important task is late | copy, compute, write |
| `spawn().unwrap()` on a frequent event | a panic when the task is busy | handle `Err` or take a channel |
| an endless loop without `.await` in a software task | all tasks of this and lower priorities stand still | wait or end |
| data are hidden in a `static mut` | there are no checks | a resource |
| a big `init` | interrupts are closed all this time | only setup, work goes to tasks |

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Async and Embassy](../08-embassy/overview.en.md)
- [Operating systems: scheduling](../../../operating-systems/overview.en.md)

## Sources

- [RTIC: software tasks](https://rtic.rs/2/book/en/by-example/software_tasks.html)
- [RTIC: channels](https://rtic.rs/2/book/en/by-example/channel.html)
- [rtic-sync](https://docs.rs/rtic-sync/latest/rtic_sync/)
