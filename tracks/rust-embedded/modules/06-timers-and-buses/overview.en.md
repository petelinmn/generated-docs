---
title: "06 · Timers and buses: UART, I2C, SPI"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 06-timers-and-buses
part: 2
levels: [1, 2, 3, 4]
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 06 · Timers and buses: UART, I2C, SPI

🌐 [Русский](overview.ru.md) · **English**

> A temperature sensor costs pennies and talks over two wires. What is left is to learn its language.

## In brief

The module shows three buses over which a controller talks to neighbouring chips, and a sensor driver written and tested without the sensor itself.

## Key ideas

- UART is two devices without a common clock; I2C is many devices on two wires; SPI is fast, but takes a wire for every device.
- A driver is written from the documentation of a sensor over the traits of `embedded-hal`.
- A checksum tells interference from a real answer.
- UART bytes are received by an interrupt and put into a queue.
- A common bus is shared with wrappers from `embedded-hal-bus`.

## Minimal example

`src/bin/who.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use embedded_hal::i2c::I2c;
use nrf51_hal::{gpio::p0, pac::Peripherals, twi::{Frequency, Pins, Twi}};
use panic_semihosting as _;

const ACCELEROMETER: u8 = 0x1D; // MMA8653FC on the board micro:bit
const WHO_AM_I: u8 = 0x0D;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let port = p0::Parts::new(p.GPIO);
    let pins = Pins { scl: port.p0_00.into_floating_input().degrade(), sda: port.p0_30.into_floating_input().degrade() };
    let mut i2c = Twi::new(p.TWI0, pins, Frequency::K100);

    let mut id = [0];
    i2c.write_read(ACCELEROMETER, &[WHO_AM_I], &mut id).unwrap(); // the number of a register, then the answer
    hprintln!("WHO_AM_I: {:#x}", id[0]);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin who
```

```text
WHO_AM_I: 0x5a
```

The accelerometer chip on the micro:bit board answered with the number of its model.

## When to use it and when not

| Case | Bus |
|---|---|
| sensors nearby, rare measurements | I2C |
| a screen, external Flash, a fast ADC | SPI |
| a log, a communication module, a computer | UART |
| metres of wire in a workshop | RS-485 or CAN |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | three buses, a sensor driver, reading over I2C |
| [2. Advanced](advanced.en.md) | receiving over UART in an interrupt, a shared bus |
| [3. Expert](expert.en.md) | a stopwatch on a timer, a reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 06-timers-and-buses level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 06-timers-and-buses level 6` |

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [HAL and GPIO pins](../04-hal-and-gpio/overview.en.md)
- [Computer networks](../../../networks/overview.en.md)
