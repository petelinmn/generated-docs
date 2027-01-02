---
title: "10 · DMA and power: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 10-dma-and-power
part: 3
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 10 · DMA and power: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A flow without a stop: two half-buffers

An ADC or a microphone does not wait until the program processes a buffer. DMA writes in a circle, and the buffer is divided in two: while one half is being filled, the program reads the other.

`src/bin/halves.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::Ordering::*;
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER1, interrupt};
use panic_semihosting as _;
use portable_atomic::{AtomicI16, AtomicUsize};

const N: usize = 8;
static BUFFER: [AtomicI16; 2 * N] = [const { AtomicI16::new(0) }; 2 * N];
static WRITTEN: AtomicUsize = AtomicUsize::new(0); // all samples since the start

/// In place of the converter with DMA: goes around the buffer and never stops.
#[interrupt]
fn TIMER1() {
    // SAFETY: only this handler clears the event.
    unsafe { (*TIMER1::ptr()).events_compare[0].reset() }
    let n = WRITTEN.load(Relaxed);
    BUFFER[n % (2 * N)].store(200 + (n as i16) % 50, Relaxed);
    WRITTEN.store(n + 1, Release);
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let timer = Peripherals::take().unwrap().TIMER1;
    // SAFETY: 1 MHz, a period of 500 microseconds.
    unsafe {
        timer.prescaler.write(|w| w.prescaler().bits(4));
        timer.cc[0].write(|w| w.bits(500));
        timer.shorts.write(|w| w.compare0_clear().enabled());
        timer.intenset.write(|w| w.compare0().set());
        timer.tasks_start.write(|w| w.bits(1));
        NVIC::unmask(Interrupt::TIMER1);
    }
    let mut half = 0; // how many halves are processed
    while half < 8 {
        while WRITTEN.load(Acquire) < (half + 1) * N { wfi() }
        let first = half % 2 * N;
        let sum: i32 = BUFFER[first..first + N].iter().map(|s| i32::from(s.load(Relaxed))).sum();
        if half == 3 { // a long pause: the writer makes a full circle
            let until = WRITTEN.load(Acquire) + 3 * N;
            while WRITTEN.load(Acquire) < until { wfi() }
        }
        // While the half was read, the writer must not have come back to it.
        let late = WRITTEN.load(Acquire) > (half + 2) * N;
        hprintln!("half {}: {}", half % 2, if late { "overwritten, thrown away" } else if sum > 0 { "ready" } else { "empty" });
        half += 1;
        if late { half = WRITTEN.load(Acquire) / N } // skips to fresh data
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin halves
```

```text
half 0: ready
half 1: ready
half 0: ready
half 1: overwritten, thrown away
half 1: ready
```

- The `WRITTEN` counter grows endlessly, the place in the buffer is the remainder of a division. So not only "where now" is seen but also "how much was missed".
- A half is read when a whole half more has been written.
- After reading the program checks whether the writer has come back. At the fourth half it thought for too long, and the data became a mixture of old and new: they are thrown away.
- The cells are atomic because an interrupt writes. With real DMA reading goes through `read_volatile`, and the events "half" and "end" play the part of `WRITTEN`.

The size of the buffer is chosen by the longest delay of the program: it must be shorter than a half.

## Sleep without missed events

The loop "check and fall asleep" has a gap:

`src/bin/sleep.rs`:

```rust
#![no_std]
#![no_main]

use core::sync::atomic::Ordering::*;
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::{Interrupt, Peripherals, TIMER0, interrupt};
use panic_semihosting as _;
use portable_atomic::{AtomicBool, AtomicU32};

static READY: AtomicBool = AtomicBool::new(false);
static TICKS: AtomicU32 = AtomicU32::new(0);

#[interrupt]
fn RNG() { READY.store(true, Release) } // the data has come

/// Something else wakes the processor up every 20 ms.
#[interrupt]
fn TIMER0() {
    // SAFETY: only this handler clears the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() }
    TICKS.fetch_add(1, Relaxed);
}

/// 1 MHz, an interrupt every `period` microseconds.
fn every(timer: &TIMER0, period: u32) {
    // SAFETY: the values fit the fields.
    unsafe {
        timer.prescaler.write(|w| w.prescaler().bits(4));
        timer.cc[0].write(|w| w.bits(period));
        timer.shorts.write(|w| w.compare0_clear().enabled());
        timer.intenset.write(|w| w.compare0().set());
        timer.tasks_start.write(|w| w.bits(1));
        NVIC::unmask(Interrupt::TIMER0);
    }
}

fn data_comes_now() { NVIC::pend(Interrupt::RNG) }

#[cortex_m_rt::entry]
fn main() -> ! {
    every(&Peripherals::take().unwrap().TIMER0, 20_000);
    // SAFETY: the handlers are ready.
    unsafe { NVIC::unmask(Interrupt::RNG) }

    wfi(); // from the beginning of a period
    let start = TICKS.load(Relaxed);
    while !READY.load(Acquire) {
        data_comes_now(); // between the check and the sleep
        wfi();
    }
    hprintln!("check, then sleep: overslept {}", TICKS.load(Relaxed) > start);

    READY.store(false, Release);
    let start = TICKS.load(Relaxed);
    while !READY.load(Acquire) {
        cortex_m::interrupt::free(|_| {
            data_comes_now();
            if !READY.load(Acquire) { wfi() } // a waiting interrupt wakes up, though its handler cannot run yet
        });
    }
    hprintln!("under the lock: overslept {}", TICKS.load(Relaxed) > start);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin sleep
```

```text
check, then sleep: overslept true
under the lock: overslept false
```

The data came after the check but before `wfi`. The handler has already worked, there is nobody else to wake the processor up, and it sleeps until somebody else's interrupt, here up to 20 ms. In a real program it is a rare inexplicable delay.

In the second variant interrupts are closed during the check. The signal stays waiting, and `wfi` wakes up from a waiting interrupt too, even a closed one. The handler runs right after the section.

Embassy and RTIC do this themselves. The Embassy executor uses the pair `sev`/`wfe`: `wfe` has a memory of one event.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a check and `wfi` without protection | rare delays | the check inside a critical section |
| a half is smaller than the delay of the program | torn data | count by the worst case |
| inputs without a pull in sleep | extra tens of µA | disconnect or pull |
| the sensor is powered all the time | expense in sleep | switch its power with a pin or a sleep command |
| a log through RTT in a product | the chip does not sleep deeply | turn it off in the build |

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Async and Embassy](../08-embassy/overview.en.md)
- [Ownership and borrowing](../../../rust/modules/02-ownership-and-borrowing/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [cortex-m: wfi](https://docs.rs/cortex-m/latest/cortex_m/asm/fn.wfi.html)
- [cortex-m: wfe](https://docs.rs/cortex-m/latest/cortex_m/asm/fn.wfe.html)
- [embassy-executor: source code for cortex-m](https://github.com/embassy-rs/embassy/blob/main/embassy-executor/src/platform/cortex_m.rs)
