---
title: "06 · Timers and buses: UART, I2C, SPI: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 06-timers-and-buses
part: 2
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 06 · Timers and buses: UART, I2C, SPI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## A stopwatch

A timer can not only ring but also measure. The `capture` task copies the counter into a register, and it can be read without stopping the count:

`src/bin/watch.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_hal::pac::{Peripherals, TIMER1};
use panic_semihosting as _;

/// Counts microseconds, up to 65 ms.
struct Watch(TIMER1);

impl Watch {
    fn new(timer: TIMER1) -> Self {
        // SAFETY: 16 MHz / 2^4 = 1 MHz; a one starts the task.
        timer.prescaler.write(|w| unsafe { w.prescaler().bits(4) });
        timer.tasks_start.write(|w| unsafe { w.bits(1) });
        Self(timer)
    }

    fn now(&self) -> u16 {
        // SAFETY: a one copies the counter into the register CC[0]: the counter itself cannot be read.
        self.0.tasks_capture[0].write(|w| unsafe { w.bits(1) });
        self.0.cc[0].read().bits() as u16
    }

    /// Right even if the counter went through zero once.
    fn since(&self, start: u16) -> u16 { self.now().wrapping_sub(start) }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    let watch = Watch::new(Peripherals::take().unwrap().TIMER1);
    for _ in 0..20 { // 100 ms together: the counter overflows on the way
        let start = watch.now();
        while watch.since(start) < 5000 {}
        assert!(watch.since(start) < 60_000);
    }
    hprintln!("20 times 5 ms");
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin watch
```

```text
20 times 5 ms
```

The counter has 16 bits and overflows every 65 ms, that is, inside the measurement. `wrapping_sub` is right anyway while the interval is shorter than a full circle. For long times a handler counts the overflows; the [Embassy clock](../../overview.en.md#roadmap) is built this way.

A capture can also be started by a pin itself: then the length of a pulse is measured without the program, with a precision of a tick. In nRF the GPIO event and the timer task are tied for this through the **PPI** block.

## Reference

| `I2c` trait | What is on the wires |
|---|---|
| `write(a, &[…])` | start, address+W, bytes, stop |
| `read(a, &mut […])` | start, address+R, bytes, stop |
| `write_read(a, …, …)` | a write, a repeated start, a read |
| `transaction(a, &mut […])` | any sequence without a stop inside |

| Error `i2c::ErrorKind` | Probable cause |
|---|---|
| `NoAcknowledge(Address)` | a wrong address, no power |
| `NoAcknowledge(Data)` | the device is busy or does not know the command |
| `ArbitrationLoss` | a second controller on the bus or interference |
| `Bus` | the line is held to the ground |
| `Overrun` | bytes were not taken in time |

| SPI mode | CPOL | CPHA | Read on the edge |
|---|---|---|---|
| 0 | 0 | 0 | rising |
| 1 | 0 | 1 | falling |
| 2 | 1 | 0 | falling |
| 3 | 1 | 1 | rising |

## Gotchas

- **A stuck I2C.** A reset in the middle of a read leaves the sensor holding SDA down. Nine pulses on SCL free the line.
- **Clock stretching**: an I2C device has the right to hold SCL. Without a limit of waiting the program hangs together with it.
- **SPI confirms nothing**: a disconnected chip "answers" `FF FF FF` or zeros. Check the number of the model.
- **UART does not know about losses**: a protocol needs a length and a checksum.
- **Self-heating of a sensor**: frequent measurements make the temperature higher.
- **A write to external Flash or EEPROM** does not end with the last byte: ask whether it is ready.

## Interview questions

<details>
<summary>How does I2C differ from SPI?</summary>


Two wires and addresses against a separate CS and a high speed.


</details>

<details>
<summary>Why does I2C need pull-up resistors?</summary>


Devices can only hold the line to the ground, a resistor pulls it up.


</details>

<details>
<summary>What is a repeated start?</summary>


A new access without a stop: nobody else squeezes in between a question and an answer.


</details>

<details>
<summary>Why does UART require a precise clock?</summary>


There is no common clock wire, the receiver measures the bits itself.


</details>

<details>
<summary>How does `SpiBus` differ from `SpiDevice`?</summary>


The second drives its own CS and shares the bus with others.


</details>

<details>
<summary>What is a CRC in an answer of a sensor for?</summary>


To tell interference from a measurement.


</details>

<details>
<summary>How to test a driver without a sensor?</summary>


With a fake bus and expected bytes.


</details>

<details>
<summary>Why is UART receiving not polled in the main loop?</summary>


The buffer of the receiver is small, bytes get lost.


</details>

<details>
<summary>How to measure the length of a pulse?</summary>


With a timer capture on the edges of the signal.


</details>

<details>
<summary>A sensor stopped answering. What to do?</summary>


Repeat, reset the bus, switch the power of the sensor off and on, report a fault.


</details>

## Code review checklist

- The driver is generic over a trait and returns errors of the bus.
- The CRC and the number of the model are checked.
- Every wait has a limit.
- Pauses are taken from the documentation and have names.
- The length of a line and the borders of numbers are checked.
- An SPI exchange goes in one transaction.

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [HAL and GPIO pins](../04-hal-and-gpio/overview.en.md)
- [Computer networks](../../../networks/overview.en.md)

## Sources

- [Understanding the I2C Bus, TI](https://www.ti.com/lit/an/slva704/slva704.pdf)
- [embedded-hal: i2c::ErrorKind](https://docs.rs/embedded-hal/latest/embedded_hal/i2c/enum.ErrorKind.html)
- [embedded-hal: SPI modes](https://docs.rs/embedded-hal/latest/embedded_hal/spi/struct.Mode.html)
