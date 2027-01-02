---
title: "05 · Interrupts: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 05-interrupts
part: 2
tags: [rust, embedded, interrupts, critical-section, atomics, nvic]
versions: "Rust 1.101, cortex-m 0.7, critical-section 1, heapless 0.9, portable-atomic 1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 05 · Interrupts: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Giving a device to a handler

To do without `unsafe`, the timer is moved into a common cell:

`src/bin/share.rs`:

```rust
#![no_std]
#![no_main]

use core::cell::RefCell;
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use critical_section::Mutex;
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

/// What the handler and the main loop share.
struct Alarm { timer: TIMER0, left: u32, fired: bool }

static ALARM: Mutex<RefCell<Option<Alarm>>> = Mutex::new(RefCell::new(None));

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
    critical_section::with(|cs| {
        let mut alarm = ALARM.borrow_ref_mut(cs);
        let Some(alarm) = alarm.as_mut() else { return };
        alarm.timer.events_compare[0].reset(); // no unsafe: the timer is ours
        alarm.left = alarm.left.saturating_sub(1);
        alarm.fired |= alarm.left == 0;
    });
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    critical_section::with(|cs| {
        start_ticks(&p.TIMER0);
        ALARM.replace(cs, Some(Alarm { timer: p.TIMER0, left: 30, fired: false }));
    });
    while !critical_section::with(|cs| ALARM.borrow_ref(cs).as_ref().is_some_and(|a| a.fired)) { wfi() }
    hprintln!("the door has been open for 30 ms");
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin share
```

```text
the door has been open for 30 ms
```

Three layers, and each has its own job:

- `critical_section::Mutex` lets in only with a pass, `cs`, which exists only inside a critical section;
- `RefCell` gives `&mut` from inside a `static`;
- `Option` is empty until `main` has prepared the timer.

This is not a lock of an operating system: nobody waits for anybody, interrupts are just delayed.

## A queue without locks

A handler puts readings in, the main loop takes them out:

`src/bin/queue.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use core::cell::RefCell;
use critical_section::Mutex;
use heapless::spsc::{Producer, Queue};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;

static WRITER: Mutex<RefCell<Option<Producer<'static, u32>>>> = Mutex::new(RefCell::new(None));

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
    static mut WRITER_HERE: Option<Producer<'static, u32>> = None; // #[interrupt] makes it &mut
    static mut NUMBER: u32 = 0;
    // SAFETY: only this handler touches the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() }

    if WRITER_HERE.is_none() { *WRITER_HERE = critical_section::with(|cs| WRITER.take(cs)) } // once
    if let Some(writer) = WRITER_HERE {
        *NUMBER += 1;
        if writer.enqueue(*NUMBER).is_err() { /* full: this reading is lost, the handler goes on */ }
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    static mut QUEUE: Queue<u32, 8> = Queue::new(); // #[entry] makes it &'static mut
    let p = Peripherals::take().unwrap();
    let (writer, mut reader) = QUEUE.split(); // after this no locks are needed
    critical_section::with(|cs| WRITER.replace(cs, Some(writer)));
    start_ticks(&p.TIMER0);

    let (mut sum, mut count) = (0, 0);
    while count < 20 {
        match reader.dequeue() {
            Some(n) => { sum += n; count += 1 }
            None => wfi(),
        }
    }
    hprintln!("{} readings, sum {}, lost: {}", count, sum, sum != 210);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin queue
```

```text
20 readings, sum 210, lost: false
```

- `split()` divides the queue into a writer and a reader. Each changes only its own pointer, so no section is needed. Hence the name **SPSC**: a single producer, a single consumer.
- A `static mut` inside `#[interrupt]` and `#[entry]` is a safe feature of these macros: the variable is seen by one function.
- The capacity of a queue of 8 places is 7: one place tells a full queue from an empty one.
- The handler decides what to do when it is full. Here the new reading is lost, but the handler does not wait.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a long critical section | missed UART bytes | a section of several instructions |
| waiting inside a handler | a deadlock with `main` | only an attempt: `enqueue`, `try_…` |
| `borrow_ref_mut` twice | a panic of `RefCell` | one borrow per section |
| allowing an interrupt before the data are ready | the handler sees `None` | `unmask` the last |
| a counter of milliseconds in `u32` is compared with `<` | a mistake in 49 days | `wrapping_sub` |

## Related materials

- [HAL and GPIO pins](../04-hal-and-gpio/overview.en.md)
- [Atomic types](../../../rust-systems/modules/06-atomics/overview.en.md)
- [Operating systems](../../../operating-systems/overview.en.md)

## Sources

- [The Embedded Rust Book: concurrency](https://docs.rust-embedded.org/book/concurrency/index.html)
- [heapless::spsc](https://docs.rs/heapless/latest/heapless/spsc/index.html)
- [critical_section::Mutex](https://docs.rs/critical-section/latest/critical_section/struct.Mutex.html)
