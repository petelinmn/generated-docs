---
title: "05 · Interrupts"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 05-interrupts
part: 2
levels: [1, 2, 3, 4]
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 05 · Interrupts

🌐 [Русский](overview.ru.md) · **English**

> There is no need to walk to the door every second to check whether somebody has come. There is a bell for that.

## In brief

The module shows how a device calls the program itself, how a processor sleeps while waiting and how a handler and the main loop do not damage common data.

## Key ideas

- An interrupt stops the program at any place and calls a handler.
- A handler clears the event, does the most necessary and returns.
- `wfi` puts the processor to sleep until an interrupt.
- Reading, changing and writing a common number are three steps; a handler may squeeze in between them.
- A critical section delays interrupts for a short while, a queue does without it.

## Minimal example

`src/bin/tick.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::{AtomicU32, Ordering::Relaxed};
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

static MILLIS: AtomicU32 = AtomicU32::new(0);

/// An interrupt from TIMER0 every millisecond.
fn start_ticks(timer: &TIMER0) {
    timer.prescaler.write(|w| unsafe { w.prescaler().bits(4) }); // 16 MHz / 2^4 = 1 MHz
    timer.cc[0].write(|w| unsafe { w.bits(1000) }); // 1000 steps: a millisecond
    timer.shorts.write(|w| w.compare0_clear().enabled()); // begin again by itself
    timer.intenset.write(|w| w.compare0().set());
    timer.tasks_start.write(|w| unsafe { w.bits(1) });
    // SAFETY: everything the handler uses is ready.
    unsafe { NVIC::unmask(Interrupt::TIMER0) }
}

#[interrupt]
fn TIMER0() {
    // SAFETY: only this handler touches the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() } // "I have seen it"
    MILLIS.store(MILLIS.load(Relaxed) + 1, Relaxed); // the only writer: nothing is lost
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    start_ticks(&p.TIMER0);

    let mut next = 50;
    while next <= 150 {
        while MILLIS.load(Relaxed) < next { wfi() } // sleep until any interrupt
        hprintln!("measure at {} ms", next);
        next += 50;
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin tick
```

```text
measure at 50 ms
measure at 100 ms
measure at 150 ms
```

## When to use it and when not

| Case | Means |
|---|---|
| waiting for an event and saving energy | an interrupt and `wfi` |
| bytes come at any minute | an interrupt and a queue |
| many independent things with waiting | [Embassy](../../overview.en.md#roadmap) |
| priorities and deadlines matter | [RTIC](../../overview.en.md#roadmap) |
| one rare measurement | simple polling |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a handler, the wfi sleep, a critical section |
| [2. Advanced](advanced.en.md) | shared state, a queue without locks |
| [3. Expert](expert.en.md) | priorities, atomics on Cortex-M0, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 05-interrupts level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 05-interrupts level 6` |

## Related materials

- [HAL and GPIO pins](../04-hal-and-gpio/overview.en.md)
- [Atomic types](../../../rust-systems/modules/06-atomics/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)
