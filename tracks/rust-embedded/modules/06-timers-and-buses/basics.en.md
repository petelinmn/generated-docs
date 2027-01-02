---
title: "06 · Timers and buses: UART, I2C, SPI: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 06-timers-and-buses
part: 2
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 06 · Timers and buses: UART, I2C, SPI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-hal-and-gpio/basics.en.md), [module 05](../05-interrupts/basics.en.md) · **Time:** ~45 min

## What this module is about

Until now the temperature of the tea was a number in the code. A real sensor is a separate chip. By the end of the module the reader can:

- choose a bus;
- write a sensor driver from its documentation;
- test it on a computer.

## Model: three ways to talk

- **UART** is a telephone: two partners, each talks over its own wire. The speed is agreed in advance.
- **I2C** is a meeting with a chairperson: on a common line the chairperson calls a number, and one answers.
- **SPI** is a teacher at a blackboard, who beats time and shows whose turn it is to answer. Both sides talk at once.

```mermaid
flowchart LR
  M["controller"] ---|"SDA, SCL"| A["tea sensor 0x44"]
  A --- B["coffee sensor 0x45"]
  M ---|"SCK, MOSI, MISO"| F["Flash"]
  M ---|"CS"| F
  M ---|"TX, RX"| L["computer"]
```

| | UART | I2C | SPI |
|---|---|---|---|
| wires | 2 | 2 for all | 3 and one more for every device |
| usual speed | 115,200 bit/s | 100–400 kbit/s | units and tens of Mbit/s |
| who begins | anyone | the controller | the controller |
| how a device is chosen | in no way | an address, 7 bits | the CS wire |
| is there a confirmation | no | for every byte | no |

## Preparation

The driver is a separate crate, it needs no board:

`Cargo.toml`:

```toml
[package]
name = "sht3x"
version = "0.1.0"
edition = "2024"

[dependencies]
embedded-hal = "1"

[dev-dependencies]
embedded-hal-bus = "0.3"
embedded-hal-mock = { version = "0.11", features = ["eh1"] }
```

## What the documentation says

The SHT3x sensor answers at the address `0x44` or `0x45`. To measure once:

1. write a command of two bytes: `24 00`;
2. wait up to 15 ms;
3. read six bytes: the temperature, its checksum, the humidity, its checksum.

The temperature comes from the formula −45 + 175 · t / 65535, where t is the first two bytes.

## The driver

`src/lib.rs`:

```rust
#![cfg_attr(not(test), no_std)]

use embedded_hal::{delay::DelayNs, i2c::I2c};

#[derive(Debug, PartialEq)]
pub enum Error<E> { Bus(E), Checksum }

#[derive(Debug, PartialEq)]
pub struct Reading { pub tenths: i32, pub humidity: u32 }

/// A sensor of temperature and humidity SHT3x. Knows nothing about the board.
pub struct Sht3x<I> { i2c: I, address: u8 }

impl<I: I2c> Sht3x<I> {
    pub fn new(i2c: I, address: u8) -> Self { Self { i2c, address } }

    pub fn measure(&mut self, delay: &mut impl DelayNs) -> Result<Reading, Error<I::Error>> {
        self.i2c.write(self.address, &[0x24, 0x00]).map_err(Error::Bus)?; // one measurement, high precision
        delay.delay_ms(16);
        let mut answer = [0; 6]; // two numbers, a checksum after each
        self.i2c.read(self.address, &mut answer).map_err(Error::Bus)?;
        let [a, b, c, d, e, f] = answer;
        if crc(&[a, b]) != c || crc(&[d, e]) != f { return Err(Error::Checksum) }
        let (t, h) = (u16::from_be_bytes([a, b]), u16::from_be_bytes([d, e]));
        Ok(Reading {
            tenths: -450 + (i32::from(t) * 1750 + 32767) / 65535, // from the datasheet: -45 + 175 * t / 65535
            humidity: u32::from(h) * 100 / 65535,
        })
    }
}

/// CRC-8 with the polynomial 0x31, as in the datasheet.
fn crc(bytes: &[u8]) -> u8 {
    bytes.iter().fold(0xFF, |crc, b| {
        (0..8).fold(crc ^ b, |crc, _| if crc & 0x80 != 0 { (crc << 1) ^ 0x31 } else { crc << 1 })
    })
}

#[cfg(test)]
mod tests {
    use super::*;
    use core::cell::RefCell;
    use embedded_hal::i2c::ErrorKind::ArbitrationLoss;
    use embedded_hal_bus::i2c::RefCellDevice;
    use embedded_hal_mock::eh1::{delay::NoopDelay, i2c::{Mock, Transaction}};

    fn answer(address: u8, bytes: [u8; 6]) -> [Transaction; 2] {
        [Transaction::write(address, vec![0x24, 0x00]), Transaction::read(address, bytes.to_vec())]
    }

    const WARM: [u8; 6] = [0x66, 0x66, 0x93, 0x80, 0x00, 0xA2];

    #[test]
    fn the_checksum_is_as_in_the_datasheet() { assert_eq!(crc(&[0xBE, 0xEF]), 0x92) }

    #[test]
    fn a_reading() {
        let mut i2c = Mock::new(&answer(0x44, WARM));
        let reading = Sht3x::new(&mut i2c, 0x44).measure(&mut NoopDelay::new());
        assert_eq!(reading, Ok(Reading { tenths: 250, humidity: 50 }));
        i2c.done();
    }

    #[test]
    fn noise_and_a_broken_bus_are_different_errors() {
        let mut noisy = WARM;
        noisy[1] ^= 1;
        let mut i2c = Mock::new(&answer(0x44, noisy));
        assert_eq!(Sht3x::new(&mut i2c, 0x44).measure(&mut NoopDelay::new()), Err(Error::Checksum));
        i2c.done();

        let mut i2c = Mock::new(&[Transaction::write(0x44, vec![0x24, 0x00]).with_error(ArbitrationLoss)]);
        assert_eq!(Sht3x::new(&mut i2c, 0x44).measure(&mut NoopDelay::new()), Err(Error::Bus(ArbitrationLoss)));
        i2c.done();
    }

    #[test]
    fn two_sensors_on_one_bus() {
        let bus = RefCell::new(Mock::new(&[answer(0x44, WARM), answer(0x45, WARM)].concat()));
        let mut tea = Sht3x::new(RefCellDevice::new(&bus), 0x44);
        let mut coffee = Sht3x::new(RefCellDevice::new(&bus), 0x45);
        assert!(tea.measure(&mut NoopDelay::new()).is_ok() && coffee.measure(&mut NoopDelay::new()).is_ok());
        bus.borrow_mut().done();
    }
}
```

- `I: I2c` is any bus: a real one, a software one, a fake one.
- The answer is two numbers with the highest byte first, hence `from_be_bytes`.
- **CRC** is a checksum: the sensor computes it the same way. If it does not match, there was interference on the way.
- `Error<E>` tells a failure of the bus from damaged data: in the first case the wire is checked, in the second the measurement is repeated.
- `tenths` is rounded: 32767 is half of the divisor.

```bash
cargo test -q --lib
```

```text
running 4 tests
....
test result: ok. 4 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

The test checks both the bytes on the bus and the answer. The number `0x92` for `BE EF` is taken from the documentation: it confirms that the CRC is computed as in the sensor.

## A real bus

The example in the [overview](overview.en.md) reads the number of the model from register `0x0D` of the accelerometer. `write_read` sends the number of a register and reads the answer without a pause. Such a check is the first thing done with a new board: it shows that the wires, the address and the speed are right.

## When to use

| Need | Choice | Why |
|---|---|---|
| five sensors in one case | I2C | two wires for all |
| a 320×240 screen | SPI | 150 KB per frame |
| a connection with a computer | UART through USB | ready drivers |
| a sensor 20 metres away | RS-485 | I2C is meant for tens of centimetres |

**Does not fit:** writing a driver if it already exists. Look on [crates.io](https://crates.io/keywords/embedded-hal-driver): the version of `embedded-hal` and the presence of tests matter.

## Try it yourself

<details>
<summary>Change `0x66` to `0x67` in the test without changing the sum.</summary>


`measure` returns `Err(Checksum)`.


</details>

<details>
<summary>Swap the writing and the reading in the driver.</summary>


The test fails: the fake expected the command to be written first.


</details>

## Beginner mistakes

- ❌ An address from the documentation shifted by a bit (`0x88`) → ✅ `embedded-hal` expects 7 bits: `0x44`.
- ❌ I2C without pull-up resistors → ✅ usually 4.7 kΩ on SDA and SCL.
- ❌ Reading right after the command → ✅ keep the pause from the documentation.
- ❌ `unwrap` on an answer of a sensor → ✅ repeat and only then raise an alarm.

## Summary

- A bus is chosen by distance, speed and the number of devices.
- A driver is a translation of documentation into code with a check of the sum.
- A test needs not a board but a fake bus.

**Next:** the board is silent, and it is not clear why: [module 07](../07-debugging/overview.en.md).

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [HAL and GPIO pins](../04-hal-and-gpio/overview.en.md)
- [Computer networks](../../../networks/overview.en.md)

## Sources

- [embedded-hal: I2C](https://docs.rs/embedded-hal/latest/embedded_hal/i2c/index.html)
- [embedded-hal: SPI](https://docs.rs/embedded-hal/latest/embedded_hal/spi/index.html)
- [Sensirion SHT3x: documentation](https://sensirion.com/products/catalog/SHT30-DIS-B)
