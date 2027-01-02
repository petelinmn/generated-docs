---
title: "Exercises: 06 · Timers and buses: UART, I2C, SPI"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 06-timers-and-buses
part: 2
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Exercises: 06 · Timers and buses: UART, I2C, SPI

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. External Flash on SPI

**Task:** write a driver: the command `9F` reads three bytes of the number, `05` reads a status byte whose lowest bit means "busy". Make a wait with a limit of tries and test it.

<details>
<summary>Hint</summary>


A command and an answer must be one transaction.


</details>

<details>
<summary>Solution</summary>


`Cargo.toml`:

```toml
[package]
name = "flash-chip"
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

use embedded_hal::{delay::DelayNs, spi::{Operation, SpiDevice}};

#[derive(Debug, PartialEq)]
pub enum Error<E> { Bus(E), Timeout }

/// An external flash chip with the usual commands.
pub struct Flash<S>(pub S);

impl<S: SpiDevice> Flash<S> {
    /// The maker and the model.
    pub fn id(&mut self) -> Result<[u8; 3], Error<S::Error>> {
        let mut id = [0; 3];
        // One transaction: the chip is selected from the command to the last byte.
        self.0.transaction(&mut [Operation::Write(&[0x9F]), Operation::Read(&mut id)]).map_err(Error::Bus)?;
        Ok(id)
    }

    /// Erasing takes up to hundreds of milliseconds: asks, but not forever.
    pub fn wait(&mut self, delay: &mut impl DelayNs, tries: u32) -> Result<(), Error<S::Error>> {
        for _ in 0..tries {
            let mut status = [0];
            self.0.transaction(&mut [Operation::Write(&[0x05]), Operation::Read(&mut status)]).map_err(Error::Bus)?;
            if status[0] & 1 == 0 { return Ok(()) }
            delay.delay_ms(1);
        }
        Err(Error::Timeout)
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    use embedded_hal_mock::eh1::{delay::NoopDelay, spi::{Mock, Transaction as T}};

    fn exchange(command: u8, answer: &[u8]) -> [T<u8>; 4] {
        [T::transaction_start(), T::write(command), T::read_vec(answer.to_vec()), T::transaction_end()]
    }

    #[test]
    fn reads_the_id() {
        let mut spi = Mock::new(&exchange(0x9F, &[0xEF, 0x40, 0x18]));
        assert_eq!(Flash(&mut spi).id(), Ok([0xEF, 0x40, 0x18]));
        spi.done();
    }

    #[test]
    fn a_hung_chip_does_not_hang_the_program() {
        let mut spi = Mock::new(&[exchange(0x05, &[1]), exchange(0x05, &[1])].concat());
        assert_eq!(Flash(&mut spi).wait(&mut NoopDelay::new(), 2), Err(Error::Timeout));
        spi.done();
    }
}
```

```bash
cargo test -q --lib
```

```text
running 2 tests
..
test result: ok. 2 passed; 0 failed; 0 ignored; 0 measured; 0 filtered out; finished in 0.01s
```

The fake checks both the beginning and the end of a transaction, that is, the work of CS. A test of a hung chip is almost impossible to do on real hardware.


</details>

## 2. The format of a message

**Task:** controllers send readings over UART. Design a message so that the receiver finds its beginning after a break, notices interference and does not take garbage for a length.

<details>
<summary>Hint</summary>


What happens if the mark of the beginning occurs inside the data?


</details>

<details>
<summary>Solution</summary>

One of the variants:

| Field | Bytes | What for |
|---|---|---|
| data after COBS | 2…N | there are no zeros inside |
| the end, `00` | 1 | the beginning of the next message is always found |

Before COBS encoding: a type (1 byte), the number of the message (1 byte), data, CRC-16.

- A zero can only be an end: after a break the receiver waits for the nearest zero and goes on.
- The CRC catches interference, the number catches lost and repeated messages.
- The length is not sent: garbage does not force waiting for 65,535 bytes.

In Rust these are ready crates: `postcard` with `to_slice_crc32` and COBS.

</details>

## 3. How long polling takes

**Task:** eight SHT3x sensors on I2C at 100 kbit/s. A measurement takes 15 ms. How long does polling one by one last, and how to make it faster?

<details>
<summary>Hint</summary>


A byte on I2C is 9 ticks. Count the transfer and the waiting separately.


</details>

<details>
<summary>Solution</summary>

A write is an address and 2 bytes, a read is an address and 6 bytes: 10 bytes × 9 ticks = 90 ticks, or 0.9 ms. Together with the waiting it is about 16 ms, for eight sensors 128 ms.

Waiting takes almost all the time. Send the command to all eight, wait 15 ms once and collect the answers: 7.2 + 15 ≈ 22 ms. After that there is almost no point in speeding the bus up to 400 kbit/s.

SHT3x has only two addresses, so eight sensors also need a bus switch, for example TCA9548A.

</details>
