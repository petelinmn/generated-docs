---
title: "05 · Interrupts: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 05 · Interrupts: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-hal-and-gpio/basics.en.md), [atomic types](../../../rust-systems/modules/06-atomics/overview.en.md) · **Time:** ~45 min

## What this module is about

The controller checks the temperature in a circle, millions of times a second, and drains the battery. One measurement a minute is enough for tea. By the end of the module the reader can:

- get an interrupt from a timer;
- put the processor to sleep;
- count events safely.

## Model: a doorbell

A storekeeper writes an invoice. The bell rings. They put the pen where they stopped, open the door, take a box and finish the same line.

```mermaid
sequenceDiagram
  participant M as main
  participant C as processor
  participant T as timer
  M->>C: wfi, sleeping
  T->>C: event
  C->>C: remembers the place in main
  C->>C: runs TIMER0()
  C->>M: goes on
```

An **interrupt** is such a bell. A **handler** is the function that the processor calls. Their addresses lie in the [vector table](../01-no-std/expert.en.md). Which bells are heard is decided by the **NVIC** block: every interrupt must be allowed.

## Preparation

The files `.cargo/config.toml` and `memory.x` are from [module 01](../01-no-std/basics.en.md).

`Cargo.toml`:

```toml
[package]
name = "interrupts"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
critical-section = "1"
heapless = "0.9"
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
portable-atomic = { version = "1", features = ["critical-section"] }
```

## A clock on a timer

The code is in the [overview](overview.en.md).

1. The timer counts microseconds: 16 MHz divided by 2⁴.
2. Having reached 1000, it creates the `compare0` event and begins again because of the `shorts` setting.
3. `intenset` allows the timer to ring, `NVIC::unmask` allows the processor to hear. Both are needed.
4. `#[interrupt] fn TIMER0()` ties a function to an interrupt by its name. A mistake in the name does not build.
5. First of all the handler clears the event. Otherwise it is called again as soon as it returns.
6. `wfi` (wait for interrupt) stops the processor. Any interrupt wakes it up, so the condition is checked again in a loop.

## Why a common counter lies

A handler and `main` add one to the same number:

`src/bin/lost.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::{AtomicU32, Ordering::Relaxed};
use cortex_m::peripheral::NVIC;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

static TICKS: AtomicU32 = AtomicU32::new(0); // how many times the handler worked
static BARE: AtomicU32 = AtomicU32::new(0);
static GUARDED: AtomicU32 = AtomicU32::new(0);

#[inline(never)]
fn next(n: u32) -> u32 { n + 1 } // some computing between reading and writing

fn add(cell: &AtomicU32) { cell.store(next(cell.load(Relaxed)), Relaxed) } // three steps, not one

/// An interrupt from TIMER0 every 50 microseconds.
fn start_ticks(timer: &TIMER0) {
    timer.prescaler.write(|w| unsafe { w.prescaler().bits(4) }); // 16 MHz / 2^4 = 1 MHz
    timer.cc[0].write(|w| unsafe { w.bits(50) });
    timer.shorts.write(|w| w.compare0_clear().enabled()); // begin again by itself
    timer.intenset.write(|w| w.compare0().set());
    timer.tasks_start.write(|w| unsafe { w.bits(1) });
    // SAFETY: everything the handler uses is ready.
    unsafe { NVIC::unmask(Interrupt::TIMER0) }
}

#[interrupt]
fn TIMER0() {
    // SAFETY: only this handler touches the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() }
    add(&TICKS);
    add(&BARE);
    add(&GUARDED);
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    start_ticks(&p.TIMER0);

    let mut steps = 0;
    while TICKS.load(Relaxed) < 500 { // until the handler has worked 500 times
        steps += 1;
        add(&BARE);
        critical_section::with(|_| add(&GUARDED)); // the handler waits
    }
    cortex_m::interrupt::disable();
    let expected = steps + TICKS.load(Relaxed);
    hprintln!("bare: something is lost: {}", BARE.load(Relaxed) < expected);
    hprintln!("guarded: exact: {}", GUARDED.load(Relaxed) == expected);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin lost
```

```text
bare: something is lost: true
guarded: exact: true
```

Adding is reading, summing and writing. If an interrupt came after the reading, `main` writes its old number over the new one, and the step of the handler is lost.

`critical_section::with` delays interrupts while the closure runs. They are not lost, they wait. A **critical section** must be short: while it runs, nobody hears the bells.

`MILLIS` from the overview needs no section: only the handler writes, and `main` reads.

## When to use

| | Polling | An interrupt | DMA |
|---|---|---|---|
| who waits | the processor | the device | the device |
| sleep | no | yes | yes |
| complexity | small | common data | ownership of a buffer |
| when | rare and simple | an event, a byte | many bytes in a row |

**Does not fit:** long work inside a handler. Let it leave a mark, and `main` does the work.

## Try it yourself

<details>
<summary>Remove `wfi()` from the minimal example.</summary>


The output is the same, but the processor is busy all the time: on a battery it is a difference of hundreds of times.


</details>

<details>
<summary>Remove `NVIC::unmask`.</summary>


The program falls asleep forever: the event is there, but the processor was not told about it.


</details>

## Beginner mistakes

- ❌ Not clearing the event → ✅ `reset()` as the first line of a handler.
- ❌ `hprintln!` in a handler of a product → ✅ a mark or a queue.
- ❌ `wfi()` without a loop → ✅ `while !ready { wfi() }`.
- ❌ A `static mut` for two → ✅ an atomic type or a critical section.

## Summary

- A device calls the program itself, the processor may sleep.
- An interrupt must be allowed both in the device and in the NVIC.
- Changing a common number is protected by a critical section.

**Next:** the devices to talk to, UART, I2C and SPI, are in [module 06](../06-timers-and-buses/overview.en.md).

## Related materials

- [HAL and GPIO pins](../04-hal-and-gpio/overview.en.md)
- [Atomic types](../../../rust-systems/modules/06-atomics/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [The Embedded Rust Book: interrupts](https://docs.rust-embedded.org/book/start/interrupts.html)
- [cortex-m-rt: interrupt](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/attr.interrupt.html)
- [critical-section](https://docs.rs/critical-section/latest/critical_section/)
