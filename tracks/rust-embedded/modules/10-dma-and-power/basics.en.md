---
title: "10 · DMA and power: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 10-dma-and-power
part: 3
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 10 · DMA and power: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-interrupts/basics.en.md), [ownership](../../../rust/modules/02-ownership-and-borrowing/overview.en.md) · **Time:** ~45 min

## What this module is about

The tea sensor moves to a shelf without a socket: it will work from a CR2032 cell. By the end of the module the reader can:

- give a buffer to a device and get it back;
- explain why a buffer on the stack does not fit;
- count how long a battery will last.

## Model: a porter

A storekeeper can carry boxes one by one. Or they can show a porter a shelf, say "sixty-four boxes" and get on with invoices. The porter will call when it is done.

```mermaid
sequenceDiagram
  participant P as program
  participant D as DMA
  participant B as buffer
  P->>D: here is a buffer, 64 bytes
  loop without the processor
    D->>B: byte after byte
  end
  Note over P: computes or sleeps
  D->>P: done, the buffer is yours
```

**DMA** (direct memory access) is this porter: a block of the chip that writes into memory by itself. The compiler does not know about it. If the shelf is taken away while the porter is working, the boxes fall on the floor.

## Preparation

The files `.cargo/config.toml` and `memory.x` are from [module 01](../01-no-std/basics.en.md).

`Cargo.toml`:

```toml
[package]
name = "dma"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
critical-section = "1"
portable-atomic = { version = "1", features = ["critical-section"] }
nrf51-pac = { version = "0.12", features = ["rt"] }
panic-semihosting = { version = "0.7", features = ["exit"] }
```

The nRF51 chip on the board of the track has DMA only inside some devices, and the emulator does not imitate it. So a timer interrupt plays the porter: every 100 µs it puts one byte into memory. For the program there is no difference: somebody writes into its buffer without asking. Real DMA is shown in the [expert part](expert.en.md).

## A safe channel

`src/lib.rs`:

```rust
#![no_std]

//! Copies bytes into memory by itself, as a DMA channel does. The timer moves one byte
//! every 100 microseconds, past the compiler and its rules.

use core::{marker::PhantomData, mem::ManuallyDrop, sync::atomic::{Ordering::*, compiler_fence}};
use nrf51_pac::{Interrupt, NVIC, TIMER0, interrupt};
use portable_atomic::{AtomicPtr, AtomicUsize};

static PLACE: AtomicPtr<u8> = AtomicPtr::new(core::ptr::null_mut());
static LEFT: AtomicUsize = AtomicUsize::new(0);

#[interrupt]
fn TIMER0() {
    // SAFETY: only this handler clears the event.
    unsafe { (*TIMER0::ptr()).events_compare[0].reset() }
    let left = LEFT.load(Acquire);
    if left == 0 { return }
    let place = PLACE.load(Relaxed);
    // SAFETY: whoever started the channel promised that the memory stays.
    unsafe { place.write_volatile(0xAA) }
    PLACE.store(place.wrapping_add(1), Relaxed);
    LEFT.store(left - 1, Release);
}

pub struct Channel(());

impl Channel {
    pub fn new(timer: TIMER0) -> Self {
        // SAFETY: 1 MHz, a period of 100 microseconds.
        unsafe {
            timer.prescaler.write(|w| w.prescaler().bits(4));
            timer.cc[0].write(|w| w.bits(100));
            timer.shorts.write(|w| w.compare0_clear().enabled());
            timer.intenset.write(|w| w.compare0().set());
            timer.tasks_start.write(|w| w.bits(1));
            NVIC::unmask(Interrupt::TIMER0);
        }
        Self(())
    }

    fn start(&mut self, place: *mut u8, length: usize) {
        PLACE.store(place, Relaxed);
        compiler_fence(Release); // everything written before the start is visible to the device
        LEFT.store(length, Release);
    }

    /// Wrong: a borrow ends when the value is forgotten, the device does not know about it.
    pub fn read_borrowed<'a>(&'a mut self, buffer: &'a mut [u8]) -> Borrowed<'a> {
        self.start(buffer.as_mut_ptr(), buffer.len());
        Borrowed(PhantomData)
    }

    /// Right: the buffer belongs to the transfer until the end and lives forever.
    pub fn read(mut self, buffer: &'static mut [u8]) -> Transfer {
        self.start(buffer.as_mut_ptr(), buffer.len());
        Transfer { channel: ManuallyDrop::new(self), buffer: ManuallyDrop::new(buffer) }
    }
}

pub struct Borrowed<'a>(PhantomData<&'a mut [u8]>);

impl Drop for Borrowed<'_> {
    fn drop(&mut self) { LEFT.store(0, Release) } // stops the device, if it is called at all
}

pub struct Transfer { channel: ManuallyDrop<Channel>, buffer: ManuallyDrop<&'static mut [u8]> }

impl Transfer {
    pub fn left(&self) -> usize { LEFT.load(Acquire) }

    pub fn wait(self) -> (Channel, &'static mut [u8]) {
        while self.left() > 0 { cortex_m::asm::wfi() }
        compiler_fence(Acquire); // what the device wrote is read only after this line
        (ManuallyDrop::into_inner(self.channel), ManuallyDrop::into_inner(self.buffer))
    }
}
```

For now the `read` method matters:

1. `read(mut self, …)` takes the channel itself. A second transfer cannot be started over the first one.
2. `&'static mut [u8]` is a buffer that exists all the time the program works and is given away completely for the time of the transfer.
3. `wait` returns both the channel and the buffer. Before that the buffer cannot be read: it is simply not in hand.

The code of the example is in the [overview](overview.en.md). While the bytes were coming, `main` checked the remainder more than a hundred times; it could have slept. `singleton!` from `cortex-m` creates a static buffer and gives `&'static mut` out once.

## A buffer on the stack

`src/bin/local.rs`:

```rust
#![no_std]
#![no_main]

use dma::Channel;
use nrf51_pac::Peripherals;
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let channel = Channel::new(Peripherals::take().unwrap().TIMER0);
    let mut buffer = [0; 64]; // lives on the stack
    let _transfer = channel.read(&mut buffer);
    loop {}
}
```

```bash
cargo build -q --release --bin local
```

```text
error[E0597]: `buffer` does not live long enough
  --> src/bin/local.rs:12:34
   |
11 |     let mut buffer = [0; 64]; // lives on the stack
   |         ---------- binding `buffer` declared here
12 |     let _transfer = channel.read(&mut buffer);
   |                     -------------^^^^^^^^^^^-
   |                     |            |
   |                     |            borrowed value does not live long enough
   |                     argument requires that `buffer` is borrowed for `'static`
13 |     loop {}
14 | }
   | - `buffer` dropped here while still borrowed

For more information about this error, try `rustc --explain E0597`.
error: could not compile `dma` (bin "local") due to 1 previous error
```

The function ends, another one takes the stack, and the DMA goes on writing. The compiler does not let such a buffer in.

## How long a battery will last

The controller repeats one cycle: woke up, measured, sent, fell asleep. The average current is the sum of "current × time" over a cycle divided by the length of the cycle.

`Cargo.toml`:

```toml
[package]
name = "battery"
version = "0.1.0"
edition = "2024"
```

`src/main.rs`:

```rust
/// A part of the work that repeats: current in microamperes, time in milliseconds.
struct Phase { name: &'static str, ua: f64, ms: f64 }

fn report(title: &str, period_ms: f64, sleep_ua: f64, phases: &[Phase]) {
    let busy: f64 = phases.iter().map(|p| p.ms).sum();
    let charge = |p: &Phase| p.ua * p.ms; // microamperes times milliseconds
    let total = phases.iter().map(charge).sum::<f64>() + sleep_ua * (period_ms - busy);
    let average = total / period_ms;
    println!("{title}: {average:.0} uA on average, {:.0} days from 220 mAh", 220_000.0 / average / 24.0);
    for p in phases { println!("  {:<8} {:>3.0} %", p.name, 100.0 * charge(p) / total) }
    println!("  {:<8} {:>3.0} %", "sleep", 100.0 * sleep_ua * (period_ms - busy) / total);
}

fn main() {
    let measure = || Phase { name: "sensor", ua: 1500.0, ms: 16.0 };
    let send = || Phase { name: "radio", ua: 10_000.0, ms: 3.0 };
    report("always awake", 1000.0, 4000.0, &[measure(), send()]);
    report("sleeps, every second", 1000.0, 5.0, &[measure(), send()]);
    report("sleeps, every minute", 60_000.0, 5.0, &[measure(), send()]);
    report("a resistor eats 30 uA", 60_000.0, 35.0, &[measure(), send()]);
}
```

```bash
cargo run -q
```

```text
always awake: 3978 uA on average, 2 days from 220 mAh
  sensor     1 %
  radio      1 %
  sleep     99 %
sleeps, every second: 59 uA on average, 156 days from 220 mAh
  sensor    41 %
  radio     51 %
  sleep      8 %
sleeps, every minute: 6 uA on average, 1554 days from 220 mAh
  sensor     7 %
  radio      8 %
  sleep     85 %
a resistor eats 30 uA: 36 uA on average, 255 days from 220 mAh
  sensor     1 %
  radio      1 %
  sleep     97 %
```

The numbers of the example are round; real ones are taken from the documentation of the chip and checked with an ammeter.

- Without sleep the battery lasts for two days.
- With sleep the main expense is the sensor and the radio. So the next step is to wake up less often.
- With one measurement a minute the work costs almost nothing: sleep takes 85%.
- One resistor that lets 30 µA through shortens the time six times. Code will not help here any more.

Four years is a number on paper: the cell itself loses charge and gives less in the cold.

## When to use

| | Waiting | An interrupt per byte | DMA |
|---|---|---|---|
| the processor during a transfer | busy | wakes up for every byte | free |
| setup | simple | medium | complex |
| pays off from | 1–4 bytes | rare bytes | tens of bytes in a row |

**Does not fit:** DMA for the sake of three bytes of a command. The setup takes longer than the transfer itself.

## Try it yourself

<details>
<summary>Read `buffer[0]` before calling `transfer.wait()`.</summary>


A build error: the buffer has been moved into the transfer.


</details>

<details>
<summary>Change the period of sending to 10 minutes.</summary>


The average current almost does not change: 5 µA of sleep already give almost everything. From here on the current of sleep must be reduced.


</details>

## Beginner mistakes

- ❌ A DMA buffer on the stack → ✅ a `static` or `singleton!`.
- ❌ Reading a buffer during a transfer → ✅ wait and get it back.
- ❌ Counting a battery by the working current → ✅ by the average over a cycle.
- ❌ Forgetting the power LED → ✅ it eats more than the whole chip in sleep.

## Summary

- DMA frees the processor but requires giving the buffer away.
- The type of a transfer owns the buffer, and the compiler finds mistakes.
- Sleep and the frequency of wake-ups decide the life of a battery.

**Next:** there are a hundred controllers already, and a mistake was found in each: [module 11](../11-testing-and-updates/overview.en.md).

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Async and Embassy](../08-embassy/overview.en.md)
- [Ownership and borrowing](../../../rust/modules/02-ownership-and-borrowing/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [The Embedonomicon: DMA](https://docs.rust-embedded.org/embedonomicon/dma.html)
- [cortex_m::singleton](https://docs.rs/cortex-m/latest/cortex_m/macro.singleton.html)
- [embassy-nrf: UARTE](https://docs.embassy.dev/embassy-nrf/)
