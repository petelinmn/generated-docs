---
title: "04 · HAL and GPIO pins"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 04-hal-and-gpio
part: 1
levels: [1, 2, 3, 4]
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# 04 · HAL and GPIO pins

🌐 [Русский](overview.ru.md) · **English**

> A pin set up as an input cannot be turned on. In C this is found with an oscilloscope, in Rust when building.

## In brief

The module shows how to use a ready HAL layer and how to write drivers that do not know which board they work on.

## Key ideas

- A HAL (hardware abstraction layer) turns registers into values: a pin, a timer, a port.
- The mode of a pin is written in its type: an input has no `set_high` method.
- `embedded-hal` is common traits: `OutputPin`, `InputPin`, `DelayNs`, `I2c`, `SpiDevice`.
- A driver over these traits works on any board and is tested on a computer.
- Modes take no memory and no time.

## Minimal example

`src/bin/fan.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use embedded_hal::{delay::DelayNs, digital::{OutputPin, StatefulOutputPin}};
use nrf51_hal::{gpio::{Level, p0}, pac::Peripherals, timer::Timer};
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let pins = p0::Parts::new(p.GPIO); // one register block became 32 separate values
    let mut fan = pins.p0_13.into_push_pull_output(Level::Low);
    let mut timer = Timer::new(p.TIMER0);

    for _ in 0..3 {
        fan.toggle().unwrap();
        hprintln!("the fan works: {}", fan.is_set_high().unwrap());
        timer.delay_ms(20);
    }
    fan.set_low().unwrap();
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin fan
```

```text
the fan works: true
the fan works: false
the fan works: true
```

## When to use it and when not

| Case | Means |
|---|---|
| an ordinary application | the HAL of your chip |
| a driver of a sensor or a relay | traits of `embedded-hal` |
| the HAL does not have the feature | a [PAC](../03-registers-and-pac/overview.en.md) |
| the program waits for many events at once | [Embassy](../../overview.en.md#roadmap) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | pins as values, input and output, delays |
| [2. Advanced](advanced.en.md) | a driver over embedded-hal, tests without a board |
| [3. Expert](expert.en.md) | how typestates work, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 04-hal-and-gpio level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 04-hal-and-gpio level 6` |

## Related materials

- [Registers and PAC](../03-registers-and-pac/overview.en.md)
- [Traits and generics](../../../rust/modules/08-traits-and-generics/overview.en.md)
