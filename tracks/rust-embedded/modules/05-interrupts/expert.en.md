---
title: "05 · Interrupts: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 05 · Interrupts: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Priorities

A handler may interrupt another handler if it is more important:

`src/bin/priority.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::{Peripherals, asm::isb, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, interrupt};
use panic_semihosting as _;

/// Cortex-M0 has four levels in the two upper bits; a smaller number is more important.
const HIGH: u8 = 0 << 6;
const LOW: u8 = 2 << 6;

#[interrupt]
fn SWI0() { // interrupts SWI0…SWI5 of nRF51 belong to no device: they are for programs
    hprintln!("  slow work begins");
    NVIC::pend(Interrupt::SWI1);
    isb();
    hprintln!("  slow work ends");
}

#[interrupt]
fn SWI1() { hprintln!("    urgent") }

#[cortex_m_rt::entry]
fn main() -> ! {
    let mut nvic = Peripherals::take().unwrap().NVIC;
    for urgent in [LOW, HIGH] {
        hprintln!("{}", if urgent == LOW { "equal:" } else { "urgent is higher:" });
        // SAFETY: no critical section relies on the priorities.
        unsafe {
            nvic.set_priority(Interrupt::SWI0, LOW);
            nvic.set_priority(Interrupt::SWI1, urgent);
            NVIC::unmask(Interrupt::SWI0);
            NVIC::unmask(Interrupt::SWI1);
        }
        NVIC::pend(Interrupt::SWI0);
        isb();
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin priority
```

```text
equal:
  slow work begins
  slow work ends
    urgent
urgent is higher:
  slow work begins
    urgent
  slow work ends
```

With equal priorities the "urgent" one waits for the end. With a higher one it squeezes in. Cortex-M0 has four levels in the two upper bits; **a smaller number is more important**. `NVIC::pend` calls an interrupt from the program, `isb` lets the processor notice it.

`set_priority` is `unsafe`: code that relied on the order of handlers can be broken without touching it.

## A forgotten event

`src/bin/forgot.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::peripheral::NVIC;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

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
    static mut TIMES: u32 = 0;
    *TIMES += 1; // the event is not cleared: the handler is called again at once
    if *TIMES == 100_000 {
        hprintln!("100000 calls and not one step of main");
        debug::exit(debug::EXIT_SUCCESS);
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    start_ticks(&p.TIMER0);
    for n in 1_u32.. { if n == 20_000_000 { hprintln!("main works") } }
    loop {}
}
```

```bash
cargo run -q --release --bin forgot
```

```text
100000 calls and not one step of main
```

A hundred thousand calls and not one step of `main`. On a board it looks like hanging. The first thing to check is whether the event is cleared, and whether it is the right one.

## No atomic addition

`examples/rmw.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::{AtomicU32, Ordering::Relaxed};
use nrf51_pac as _;
use panic_semihosting as _;

static COUNT: AtomicU32 = AtomicU32::new(0);

#[cortex_m_rt::entry]
fn main() -> ! {
    COUNT.fetch_add(1, Relaxed);
    loop {}
}
```

```bash
cargo build -q --example rmw
```

```text
error[E0599]: no method named `fetch_add` found for struct `Atomic<T>` in the current scope
  --> examples\rmw.rs:12:11
   |
12 |     COUNT.fetch_add(1, Relaxed);
   |           ^^^^^^^^^ method not found in `Atomic<u32>`

```

Cortex-M0 has atomic reading and writing of a word but no instructions for "read and change". The `portable-atomic` crate puts a critical section in:

`src/bin/portable.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac as _;
use panic_semihosting as _;
use portable_atomic::{AtomicU32, Ordering::Relaxed}; // a critical section inside

static COUNT: AtomicU32 = AtomicU32::new(0);

#[cortex_m_rt::entry]
fn main() -> ! {
    COUNT.fetch_add(5, Relaxed);
    hprintln!("{}", COUNT.load(Relaxed));
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin portable
```

```text
5
```

On Cortex-M3 and above the ordinary `fetch_add` and `compare_exchange` work.

## Reference

| Means | Effect |
|---|---|
| `NVIC::unmask`, `NVIC::mask` | allow, forbid one interrupt |
| `NVIC::pend`, `NVIC::unpend` | call from the program, cancel a waiting one |
| `cortex_m::interrupt::free` | a critical section for one core |
| `asm::wfi`, `asm::wfe` | wait for an interrupt, wait for an event |
| `asm::isb`, `asm::dsb` | wait for instructions, wait for writes |
| `#[exception] SysTick` | the system timer of the processor |

| Common data | When |
|---|---|
| atomic `load`/`store` | one writer, one word |
| `Mutex<RefCell<…>>` | a structure, a device |
| `spsc::Queue` | a flow of values one way |
| `portable-atomic` | counters from both sides |
| RTIC resources | priorities matter |

## Gotchas

- **A comparison and `wfi`**: an event between them may be slept through. It is taken apart in [module 10](../10-dma-and-power/overview.en.md).
- **An interrupt during a critical section** is not lost, but several equal ones merge into one.
- **Clearing an event right before the exit**: the write does not reach the device at once, and the handler may be called once more. Clear at the beginning.
- **`critical-section-single-core`** is wrong for two cores (RP2040): an implementation from the HAL of the chip is needed.
- **A big array in a handler** takes stack on top of the stack of `main` and other handlers.
- **Fractions in a handler** on Cortex-M4F force saving the fraction registers: the entry is slower.

## Interview questions

<details>
<summary>What does a processor do at an interrupt?</summary>


Saves some registers on the stack, takes an address from the vector table and runs the handler.


</details>

<details>
<summary>What does `wfi` do?</summary>


Stops the processor until an interrupt.


</details>

<details>
<summary>Why is `wfi` placed in a loop with a condition?</summary>


Any interrupt may wake it up, not only the needed one.


</details>

<details>
<summary>Why is `x += 1` dangerous for common data?</summary>


It is three steps; a handler between them loses a change.


</details>

<details>
<summary>What is a critical section?</summary>


A part during which interrupts are delayed.


</details>

<details>
<summary>How is a critical section worse than a queue?</summary>


It increases the delay of all interrupts.


</details>

<details>
<summary>What is SPSC?</summary>


A queue with one writer and one reader: it works without locks.


</details>

<details>
<summary>Which number means the highest priority on Cortex-M?</summary>


Zero.


</details>

<details>
<summary>Why does `fetch_add` not build for Cortex-M0?</summary>


There are no exclusive access instructions, `LDREX`/`STREX`.


</details>

<details>
<summary>A handler is called endlessly. Why?</summary>


The flag of the event in the device is not cleared.


</details>

## Code review checklist

- The event is cleared as the first action.
- A handler does not wait, print or allocate memory.
- Critical sections are several instructions.
- An interrupt is allowed after the data are ready.
- Overflow of a queue is handled.
- Time is compared through `wrapping_sub`.

## Related materials

- [HAL and GPIO pins](../04-hal-and-gpio/overview.en.md)
- [Atomic types](../../../rust-systems/modules/06-atomics/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [cortex-m: NVIC](https://docs.rs/cortex-m/latest/cortex_m/peripheral/struct.NVIC.html)
- [portable-atomic](https://docs.rs/portable-atomic/latest/portable_atomic/)
- [Rust Platform Support: thumbv6m](https://doc.rust-lang.org/rustc/platform-support/thumbv6m-none-eabi.html)
- [Cortex-M0 Generic User Guide](https://developer.arm.com/documentation/dui0497/latest/)
