---
title: "Exercises: 04 · HAL and GPIO pins"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 04-hal-and-gpio
part: 1
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# Exercises: 04 · HAL and GPIO pins

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. An inverted relay

**Task:** a relay is turned on by a low level. Make a wrapper `Inverted<P>` that implements `OutputPin` itself and a function that blinks the code of an error. Test it without a board.

<details>
<summary>Hint</summary>


The wrapper needs two implementations: `ErrorType` and `OutputPin`.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "signal"
version = "0.1.0"
edition = "2024"

[dependencies]
embedded-hal = "1"

[dev-dependencies]
embedded-hal-mock = { version = "0.11", features = ["eh1"] }
```

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

use embedded_hal::{delay::DelayNs, digital::{ErrorType, OutputPin}};

/// A relay that is on when the pin is low.
pub struct Inverted<P>(pub P);

impl<P: ErrorType> ErrorType for Inverted<P> { type Error = P::Error; }

impl<P: OutputPin> OutputPin for Inverted<P> {
    fn set_high(&mut self) -> Result<(), P::Error> { self.0.set_low() }
    fn set_low(&mut self) -> Result<(), P::Error> { self.0.set_high() }
}

/// Blinks the code of an error: `code` short flashes.
pub fn blink<P: OutputPin>(led: &mut P, delay: &mut impl DelayNs, code: u8) -> Result<(), P::Error> {
    for _ in 0..code {
        led.set_high()?;
        delay.delay_ms(200);
        led.set_low()?;
        delay.delay_ms(300);
    }
    Ok(())
}

#[cfg(test)]
mod tests {
    use super::*;
    use embedded_hal_mock::eh1::{delay::NoopDelay, digital::{Mock, State::{High, Low}, Transaction}};

    #[test]
    fn two_flashes_of_an_inverted_led() {
        let set = Transaction::set;
        let pin = Mock::new(&[set(Low), set(High), set(Low), set(High)]);
        blink(&mut Inverted(pin.clone()), &mut NoopDelay::new(), 2).unwrap();
        pin.clone().done();
    }
}
```

```bash
cargo test -q --lib
```

```text
running 1 test
.
test result: ok. 1 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

The rest of the program writes `set_high` when it wants to turn something on. The knowledge of the circuit stayed in one place, where the pin is created.


</details>

## 2. Protection from frequent starts

**Task:** a compressor may not be started more often than once in three minutes. Add this to the thermostat without reading the time inside the driver.

<details>
<summary>Hint</summary>


Pass the elapsed time as a parameter.


</details>

<details>
<summary>Solution</summary>

```rust
pub fn update(&mut self, tenths: i32, passed_ms: u32) -> Result<(), P::Error> {
    self.rest_ms = self.rest_ms.saturating_sub(passed_ms);
    if tenths > self.on && !self.running && self.rest_ms == 0 {
        self.fan.set_high()?;
        self.running = true;
    }
    if tenths < self.off && self.running {
        self.fan.set_low()?;
        self.running = false;
        self.rest_ms = 180_000;
    }
    Ok(())
}
```

The `running` field changes after a successful write: after an error the next call tries again. The time comes from outside, so a test of three minutes lasts microseconds. At the start it is reasonable to begin with `rest_ms = 180_000`: it is unknown when the compressor worked before the reset.

</details>

## 3. Take a driver apart

**Task:** what prevents this driver from being used on another board and tested?

```rust
pub struct Door { pin: P0_17<Input<PullUp>>, timer: Timer<TIMER0> }

impl Door {
    pub fn is_open(&mut self) -> bool {
        self.timer.delay_ms(20);
        self.pin.is_high().unwrap()
    }
}
```

<details>
<summary>Hint</summary>


Types, the delay, the error.


</details>

<details>
<summary>Solution</summary>

1. Types of a particular HAL and a particular pin: `P: InputPin` and `D: DelayNs` are needed.
2. The driver took a whole timer for the sake of a pause. A delay is borrowed: `delay: &mut impl DelayNs`.
3. A pause before one reading does not protect from bouncing: one must read several times.
4. `unwrap` turns a failure of the connection into a panic. Return `Result<bool, P::Error>`.
5. "Open = a high level" is a property of the circuit: move it into a wrapper or a parameter.

</details>
