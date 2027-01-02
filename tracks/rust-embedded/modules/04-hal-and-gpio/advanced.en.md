---
title: "04 · HAL and GPIO pins: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 04-hal-and-gpio
part: 1
tags: [rust, embedded, hal, gpio, embedded-hal, typestate]
versions: "Rust 1.101, embedded-hal 1.0, nrf51-hal 0.19, embedded-hal-mock 0.11"
status: draft
updated: 2027-01-01
---

# 04 · HAL and GPIO pins: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A driver that does not know the board

The logic of the warehouse does not depend on the chip. So it lives in a separate crate, where only traits are known:

`Cargo.toml`:

```toml
[package]
name = "thermostat"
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

use embedded_hal::digital::{InputPin, OutputPin};

/// Turns a fan on above `on` and off below `off` (tenths of a degree).
pub struct Thermostat<P> { fan: P, off: i32, on: i32 }

impl<P: OutputPin> Thermostat<P> {
    pub fn new(fan: P, off: i32, on: i32) -> Self {
        assert!(off < on, "the gap keeps the fan from twitching");
        Self { fan, off, on }
    }

    pub fn update(&mut self, tenths: i32) -> Result<(), P::Error> {
        if tenths > self.on { self.fan.set_high()? }
        if tenths < self.off { self.fan.set_low()? }
        Ok(()) // between the limits: as it was
    }
}

/// A button that bounces: believes a level that was the same `N` times in a row.
pub struct Button<P, const N: u8> { pin: P, same: u8, pressed: bool }

impl<P: InputPin, const N: u8> Button<P, N> {
    pub fn new(pin: P) -> Self { Self { pin, same: 0, pressed: false } }

    /// Call every few milliseconds. `true` once for every press.
    pub fn poll(&mut self) -> Result<bool, P::Error> {
        let low = self.pin.is_low()?; // the button connects the pin with the ground
        if low == self.pressed { self.same = 0; return Ok(false) }
        self.same += 1;
        if self.same < N { return Ok(false) }
        (self.pressed, self.same) = (low, 0);
        Ok(low)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use embedded_hal_mock::eh1::digital::{Mock, State::{High, Low}, Transaction};

    #[test]
    fn the_fan_does_not_twitch() {
        let pin = Mock::new(&[Transaction::set(High), Transaction::set(Low)]); // exactly these calls
        let mut room = Thermostat::new(pin.clone(), 230, 250);
        for t in [240, 251, 240, 249, 229, 240] { room.update(t).unwrap() }
        pin.clone().done();
    }

    #[test]
    fn a_bounce_is_one_press() {
        let levels = [High, Low, High, Low, Low, Low, Low, High, High, High];
        let pin = Mock::new(&levels.map(Transaction::get));
        let mut button = Button::<_, 3>::new(pin.clone());
        let presses = levels.iter().filter(|_| button.poll().unwrap()).count();
        assert_eq!(presses, 1);
        pin.clone().done();
    }
}
```

- `Thermostat<P: OutputPin>` takes any output: a pin of a chip, an expander on I2C, a fake in a test.
- Two limits instead of one are **hysteresis**: near 25.0 °C the fan does not go on and off every second.
- An error of a pin is not swallowed but returned: the application decides.
- A button **bounces**: the contacts jump for several milliseconds. `Button` believes a level that was repeated `N` times.

## Tests without a board

The first line of the file turns `std` off only outside tests. The tests run on a computer:

```bash
cargo test -q --lib
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

`embedded-hal-mock` checks not only the result but the calls themselves: an extra switching of the fan would fail the test. `done()` makes sure that all expected calls happened.

## The same driver on a board

`src/bin/room.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_hal::{gpio::{Level, p0}, pac::{GPIO, Peripherals}};
use panic_semihosting as _;
use thermostat::Thermostat;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let pins = p0::Parts::new(p.GPIO);
    let mut room = Thermostat::new(pins.p0_13.into_push_pull_output(Level::Low), 230, 250);

    for tenths in [240, 255, 245, 225] {
        room.update(tenths).unwrap();
        // SAFETY: only reading; this is how the example looks at the pin that the thermostat owns.
        let on = unsafe { (*GPIO::ptr()).out.read().pin13().is_high() };
        hprintln!("{}.{} C, fan: {}", tenths / 10, tenths % 10, on);
    }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin room
```

```text
24.0 C, fan: false
25.5 C, fan: true
24.5 C, fan: true
22.5 C, fan: false
```

24.0: the fan is still off; 25.5: it went on; 24.5: it keeps working; 22.5: it went off. Not a line changed in `thermostat`.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| a driver takes a type from a HAL | it suits one chip | a generic over a trait |
| `unwrap` inside a driver | a panic because of a bad contact | return an error |
| `delay_ms` inside polling | everything else waits | count calls or time |
| one limit | a relay clicks and wears out | hysteresis |
| versions 0.2 and 1.0 of `embedded-hal` mixed | "the trait is not implemented" | one version, otherwise `embedded-hal-compat` |

## Related materials

- [Registers and PAC](../03-registers-and-pac/overview.en.md)
- [Traits and generics](../../../rust/modules/08-traits-and-generics/overview.en.md)

## Sources

- [embedded-hal: for driver authors](https://docs.rs/embedded-hal/latest/embedded_hal/#for-driver-authors)
- [embedded-hal-mock](https://docs.rs/embedded-hal-mock/latest/embedded_hal_mock/)
- [awesome-embedded-rust: drivers](https://github.com/rust-embedded/awesome-embedded-rust#driver-crates)
