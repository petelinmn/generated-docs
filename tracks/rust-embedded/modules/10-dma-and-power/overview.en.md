---
title: "10 · DMA and power"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 10-dma-and-power
part: 3
levels: [1, 2, 3, 4]
tags: [rust, embedded, dma, low-power, ownership]
versions: "Rust 1.101, cortex-m 0.7, portable-atomic 1, embassy-nrf 0.11, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 10 · DMA and power

🌐 [Русский](overview.ru.md) · **English**

> A coin cell feeds a controller for two days or for four years. The difference is in what it does while nothing happens.

## In brief

The module shows how to move data without the processor, why the buffer must then belong to the transfer and how to count and reduce the use of energy.

## Key ideas

- DMA copies data between a device and memory by itself; the processor computes or sleeps.
- The buffer is taken until the end of the transfer: the program must not touch or free it.
- Ownership and `'static` guarantee this when building, a borrow does not.
- The average current is decided by sleep, not by work.
- An event between a check and `wfi` can be slept through; there is a simple trick against it.

## Minimal example

`src/bin/transfer.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m::singleton;
use cortex_m_semihosting::{debug, hprintln};
use dma::Channel;
use nrf51_pac::Peripherals;
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let channel = Channel::new(Peripherals::take().unwrap().TIMER0);
    let buffer = singleton!(: [u8; 64] = [0; 64]).unwrap();

    let transfer = channel.read(buffer);
    let mut readings = 0; // the processor is free
    while transfer.left() > 0 { readings += 1; }
    hprintln!("did something else meanwhile: {}", readings > 100);

    let (_channel, buffer) = transfer.wait();
    hprintln!("{} bytes, all in place: {}", buffer.len(), buffer.iter().all(|b| *b == 0xAA));
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin transfer
```

```text
did something else meanwhile: true
64 bytes, all in place: true
```

The `dma` library is from the [basics](basics.en.md).

## When to use it and when not

| Case | Means |
|---|---|
| hundreds of bytes in a row: a screen, sound, an ADC | DMA |
| several bytes of a command | an interrupt or waiting |
| power from a battery | sleep and rare wake-ups |
| power from the mains | just `wfi` in a loop |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | transfers without the processor, battery calculations |
| [2. Advanced](advanced.en.md) | two half-buffers, sleep without a missed event |
| [3. Expert](expert.en.md) | why a borrow does not protect a buffer, real DMA, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 10-dma-and-power level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 10-dma-and-power level 6` |

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [Async and Embassy](../08-embassy/overview.en.md)
- [Ownership and borrowing](../../../rust/modules/02-ownership-and-borrowing/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
