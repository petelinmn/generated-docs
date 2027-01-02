---
title: "04 · HAL and GPIO pins: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 04-hal-and-gpio
part: 1
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# 04 · HAL and GPIO pins: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Typestates from the inside

The trick a HAL stands on fits into one file:

`src/bin/state.rs`:

```rust
#![no_std]
#![no_main]

use core::{convert::Infallible, marker::PhantomData};
use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use embedded_hal::digital::{ErrorType, OutputPin};
use nrf51_hal::pac::{GPIO, Peripherals};
use panic_semihosting as _;

struct Input;
struct Output;

/// A pin takes no memory: the number and the mode live in the type.
struct Pin<const N: usize, Mode>(PhantomData<Mode>);

impl<const N: usize> Pin<N, Input> {
    fn into_output(self, gpio: &GPIO) -> Pin<N, Output> {
        gpio.pin_cnf[N].write(|w| w.dir().output());
        Pin(PhantomData)
    }
}

impl<const N: usize> ErrorType for Pin<N, Output> { type Error = Infallible; }

impl<const N: usize> OutputPin for Pin<N, Output> {
    fn set_high(&mut self) -> Result<(), Infallible> {
        // SAFETY: OUTSET changes only the bits with a one; this pin belongs to `self`.
        unsafe { (*GPIO::ptr()).outset.write(|w| w.bits(1 << N)) }
        Ok(())
    }
    fn set_low(&mut self) -> Result<(), Infallible> {
        // SAFETY: the same for OUTCLR.
        unsafe { (*GPIO::ptr()).outclr.write(|w| w.bits(1 << N)) }
        Ok(())
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let gpio = Peripherals::take().unwrap().GPIO;
    let pin: Pin<13, Input> = Pin(PhantomData); // a real HAL gives every pin out only once
    let mut pin = pin.into_output(&gpio);
    pin.set_high().unwrap();
    hprintln!("out: {:#x}, a pin takes {} bytes", gpio.out.read().bits(), size_of_val(&pin));
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin state
```

```text
out: 0x2000, a pin takes 0 bytes
```

- The number of a pin is a constant parameter, the mode is a type parameter. The value takes 0 bytes: the compiler knows everything.
- `into_output(self, …)` destroys the input pin. There is no way back without a new conversion.
- `OutputPin` is implemented only for `Pin<N, Output>`, hence the "no method" error.
- `type Error = Infallible` says that errors are impossible: the compiler throws their handling out.
- Creating `Pin(PhantomData)` is open in the example. In a real HAL a module hides it, and a pin can be got once.

The price of the trick is long types in structures. For an array of pins the type is erased: `.degrade()` turns `P0_13<Output<PushPull>>` into `Pin<Output<PushPull>>` with the number inside, and it takes a byte.

## Reference

| Trait of `embedded-hal` 1.0 | Methods |
|---|---|
| `digital::OutputPin` | `set_high`, `set_low`, `set_state` |
| `digital::StatefulOutputPin` | `is_set_high`, `is_set_low`, `toggle` |
| `digital::InputPin` | `is_high`, `is_low` |
| `delay::DelayNs` | `delay_ns`, `delay_us`, `delay_ms` |
| `pwm::SetDutyCycle` | `max_duty_cycle`, `set_duty_cycle`, `set_duty_cycle_percent` |
| `i2c::I2c` | `read`, `write`, `write_read`, `transaction` |
| `spi::SpiBus`, `spi::SpiDevice` | a whole bus; a device with its own select pin |

| A crate nearby | What it adds |
|---|---|
| `embedded-hal-async` | the same traits with `async` |
| `embedded-hal-nb` | non-blocking methods |
| `embedded-hal-bus` | a common bus for several devices |
| `embedded-io` | streams of bytes: UART, sockets |

| Mode of a pin | What for |
|---|---|
| push-pull | an LED, an input of another chip |
| open-drain | I2C lines, several devices on one wire |
| floating | an input with an external resistor, an analogue signal |
| pull-up, pull-down | buttons, switches |

## Gotchas

- **A pin at a reset** is an input. At that time an external relay must be kept off by a resistor on the board, not by the program.
- **`set_high` of an inverted relay** turns it off: the circuit knows the meaning of a level.
- **`&mut P` implements `OutputPin` too**: a driver can be lent a pin.
- **Reading an output** (`is_set_high`) tells what is written, not what is on the wire.
- **`DelayNs`** promises "not less", not "exactly".
- **A clock without a crystal** is wrong by several percent: UART at a high speed notices it.

## Interview questions

<details>
<summary>How does a HAL differ from a PAC?</summary>


A PAC describes registers, a HAL describes actions, with modes and ownership checked.


</details>

<details>
<summary>What is a typestate?</summary>


The mode is written in the type: a forbidden action does not compile.


</details>

<details>
<summary>How much memory does a pin take in a HAL?</summary>


Usually none.


</details>

<details>
<summary>What is `embedded-hal` for?</summary>


To let a driver of a sensor work with any chip.


</details>

<details>
<summary>Why do methods return a `Result`?</summary>


A pin or a bus may be external and may fail.


</details>

<details>
<summary>What does `Infallible` mean?</summary>


An error of this type does not exist.


</details>

<details>
<summary>What is hysteresis for?</summary>


Not to switch because of noise near a limit.


</details>

<details>
<summary>What is bouncing?</summary>


Repeated closing of contacts during one press.


</details>

<details>
<summary>How to test a driver without a board?</summary>


A fake of the `embedded-hal` traits, tests on a computer.


</details>

<details>
<summary>How to keep different pins in an array?</summary>


Erase the number from the type: `degrade` or something like it.


</details>

## Code review checklist

- Drivers are generic over traits, without HAL types.
- Errors of pins and buses are returned.
- Starting levels of outputs are safe.
- Inputs have a pull.
- There are hysteresis and protection from bouncing.
- Drivers are covered with tests that check the calls.

## Related materials

- [Registers and PAC](../03-registers-and-pac/overview.en.md)
- [Traits and generics](../../../rust/modules/08-traits-and-generics/overview.en.md)

## Sources

- [The Embedded Rust Book: typestate](https://docs.rust-embedded.org/book/static-guarantees/typestate-programming.html)
- [embedded-hal: migration 0.2 → 1.0](https://github.com/rust-embedded/embedded-hal/blob/master/docs/migrating-from-0.2-to-1.0.md)
- [HAL design patterns](https://docs.rust-embedded.org/book/design-patterns/hal/index.html)
