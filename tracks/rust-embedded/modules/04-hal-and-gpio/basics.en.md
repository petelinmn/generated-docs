---
title: "04 · HAL and GPIO pins: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 04-hal-and-gpio
part: 1
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# 04 · HAL and GPIO pins: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-registers-and-pac/basics.en.md), [traits](../../../rust/modules/08-traits-and-generics/overview.en.md) · **Time:** ~35 min

## What this module is about

A PAC gave names to registers, but it allows nonsense: turning on a pin set up as an input, or taking one pin twice. By the end of the module the reader can:

- get a pin and set it up;
- read a button;
- make a pause.

## Model: keys to rooms

A PAC gives one key to a whole floor: the `GPIO` block with all pins. A HAL exchanges it for a bunch: every room has its own key. The key to pin 13 can be given to the fan and the key to pin 17 to the button, and they do not get in each other's way.

```mermaid
flowchart TB
  A["application"] --> D["drivers: a fan, a sensor"]
  D --> E["embedded-hal traits"]
  E --> H["the HAL of the chip: nrf51-hal"]
  H --> P["the PAC: nrf51-pac"]
  P --> R["registers"]
```

The key also says what is behind the door: `P0_13<Output<PushPull>>` is an output, `P0_17<Input<PullUp>>` is an input with a pull.

A **pull** is an inner resistor that pulls a free pin to the power (pull-up) or to the ground (pull-down). Without it an input with a disconnected wire reads random values.

## Preparation

The files `.cargo/config.toml` and `memory.x` are from [module 01](../01-no-std/basics.en.md).

`Cargo.toml`:

```toml
[package]
name = "board"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
panic-semihosting = { version = "0.7", features = ["exit"] }
embedded-hal = "1"
nrf51-hal = "0.19"
thermostat = { path = "../thermostat" }
```

`thermostat` is a crate of our own from the [advanced part](advanced.en.md). If it is still ahead, remove this line.

## An output

The code is in the [overview](overview.en.md).

1. `p0::Parts::new(p.GPIO)` takes the block and returns 32 separate values.
2. `into_push_pull_output(Level::Low)` sets up an output with the needed level at once: the fan does not twitch at the start.
3. `toggle` and `is_set_high` came from the `StatefulOutputPin` trait. The methods return a `Result`: a pin may be on an external chip, and the connection with it may break.
4. `delay_ms` from `DelayNs` waits by counting ticks of a timer.

## An input

`src/bin/input.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use embedded_hal::digital::InputPin;
use nrf51_hal::{gpio::p0, pac::Peripherals};
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let pins = p0::Parts::new(Peripherals::take().unwrap().GPIO);
    // Nothing is connected: the inner resistor decides.
    let mut up = pins.p0_17.into_pullup_input();
    hprintln!("pulled up: {}", up.is_high().unwrap());
    let mut down = up.into_pulldown_input(); // the old value is gone, the type is new
    hprintln!("pulled down: {}", down.is_high().unwrap());
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin input
```

```text
pulled up: true
pulled down: false
```

Nothing is connected to the pin, and the pull decides the answer. A button is usually placed between a pin and the ground: with a pull-up, a press gives a low level.

The second setup took `up` and returned a new value of another type. The old one cannot be used any more.

## A mistake that the compiler finds

`examples/wrong.rs`:

```rust
#![no_std]
#![no_main]

use embedded_hal::digital::OutputPin;
use nrf51_hal::{gpio::p0, pac::Peripherals};
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let pins = p0::Parts::new(Peripherals::take().unwrap().GPIO);
    let mut button = pins.p0_17.into_pullup_input();
    button.set_high().unwrap(); // an input cannot be driven
    loop {}
}
```

```bash
cargo build -q --example wrong
```

```text
error[E0599]: no method named `set_high` found for struct `P0_17<MODE>` in the current scope
  --> examples\wrong.rs:12:12
   |
12 |     button.set_high().unwrap(); // an input cannot be driven
   |            ^^^^^^^^ method not found in `P0_17<Input<PullUp>>`

For more information about this error, try `rustc --explain E0599`.
error: could not compile `board` (example "wrong") due to 1 previous error
```

An input has no `set_high`. On a board such a mistake would look like "it does not work for some reason".

## When to use

| | The HAL of a chip | `embedded-hal` | Arduino-like libraries |
|---|---|---|---|
| what it is | code for a family of chips | a set of traits | functions with numbers of pins |
| the mode of a pin is checked | when building | when building | no |
| moving to another chip | changes in `main` | no changes | often no changes |

**Fits:** almost any application. **Does not fit:** pulses with a precision of tens of nanoseconds; they need a timer and DMA.

## Try it yourself

<details>
<summary>Use `pins.p0_13` twice.</summary>


A build error: the value has already been moved. Two drivers will not share one pin.


</details>

<details>
<summary>Replace `into_pullup_input` with `into_floating_input`.</summary>


In the emulator there will be some constant answer, and on a board it would depend on interference.


</details>

## Beginner mistakes

- ❌ An input without a pull → ✅ `into_pullup_input` or an external resistor.
- ❌ Expecting a press to be `is_high` → ✅ check the circuit: usually it is `is_low`.
- ❌ Importing the type but not the trait → ✅ `use embedded_hal::digital::OutputPin`.
- ❌ Driving a motor right from a pin → ✅ through a transistor or a relay: a pin gives only a few milliamperes.

## Summary

- A HAL gives pins out one by one, with the mode in the type.
- Setting up takes the old value and returns a new one.
- Common methods come from the traits of `embedded-hal`.

**Next:** the program checks everything in a circle; how it can sleep and wake up by an event is in [module 05](../05-interrupts/overview.en.md).

## Related materials

- [Registers and PAC](../03-registers-and-pac/overview.en.md)
- [Traits and generics](../../../rust/modules/08-traits-and-generics/overview.en.md)

## Sources

- [embedded-hal](https://docs.rs/embedded-hal/latest/embedded_hal/)
- [nrf51-hal](https://docs.rs/nrf51-hal/latest/nrf51_hal/)
- [The Embedded Rust Book: portability](https://docs.rust-embedded.org/book/portability/index.html)
