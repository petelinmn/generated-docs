---
title: "06 · Timers and buses: UART, I2C, SPI: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 06-timers-and-buses
part: 2
tags: [rust, embedded, uart, i2c, spi, timers, embedded-hal]
versions: "Rust 1.101, embedded-hal 1.0, embedded-hal-bus 0.3, nrf51-hal 0.19, heapless 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 06 · Timers and buses: UART, I2C, SPI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Commands over UART

A person types `set 235`, the controller changes the limit. A byte comes every 87 µs, and it may not be waited for in a loop: the program is busy with other things. So receiving lives in an interrupt.

`Cargo.toml`:

```toml
[package]
name = "bus"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
critical-section = "1"
embedded-hal = "1"
heapless = "0.9"
nrf51-hal = "0.19"
panic-semihosting = { version = "0.7", features = ["exit"] }
```

`src/bin/commands.rs`:

```rust
#![no_std]
#![no_main]

use core::{cell::RefCell, fmt::Write};
use cortex_m::{asm::wfi, peripheral::NVIC};
use cortex_m_semihosting::debug;
use critical_section::Mutex;
use heapless::{Vec, spsc::{Producer, Queue}};
use nrf51_hal::pac::{Interrupt, Peripherals, UART0, interrupt};
use panic_semihosting as _;

static RECEIVED: Mutex<RefCell<Option<Producer<'static, u8>>>> = Mutex::new(RefCell::new(None));

/// A byte must be taken before the next ones fill the small buffer of the device.
#[interrupt]
fn UART0() {
    // SAFETY: receiving belongs to this handler, sending to the main loop.
    let uart = unsafe { &*UART0::ptr() };
    critical_section::with(|cs| {
        let mut queue = RECEIVED.borrow_ref_mut(cs);
        while uart.events_rxdrdy.read().bits() != 0 {
            uart.events_rxdrdy.reset();
            let byte = uart.rxd.read().rxd().bits();
            if let Some(queue) = queue.as_mut() { let _ = queue.enqueue(byte); } // full: the byte is lost
        }
    });
}

struct Out<'a>(&'a UART0);

impl Write for Out<'_> {
    fn write_str(&mut self, text: &str) -> core::fmt::Result {
        for byte in text.bytes() {
            self.0.events_txdrdy.reset();
            // SAFETY: the register takes any byte.
            self.0.txd.write(|w| unsafe { w.txd().bits(byte) });
            while self.0.events_txdrdy.read().bits() == 0 {}
        }
        Ok(())
    }
}

fn answer(out: &mut Out, line: &str, limit: &mut i32) -> core::fmt::Result {
    match line.split_once(' ').unwrap_or((line, "")) {
        ("get", "") => writeln!(out, "limit {limit}"),
        ("set", value) => match value.parse() {
            Ok(n @ 0..=400) => { *limit = n; writeln!(out, "ok") }
            _ => writeln!(out, "error: 0..400"),
        },
        ("stop", "") => { debug::exit(debug::EXIT_SUCCESS); Ok(()) } // only for the emulator
        _ => writeln!(out, "error: get, set N"),
    }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    static mut QUEUE: Queue<u8, 64> = Queue::new();
    let uart = Peripherals::take().unwrap().UART0;
    let (writer, mut reader) = QUEUE.split();
    critical_section::with(|cs| RECEIVED.replace(cs, Some(writer)));

    // SAFETY: numbers of pins and ones that start tasks are valid values.
    unsafe {
        uart.pseltxd.write(|w| w.bits(24));
        uart.pselrxd.write(|w| w.bits(25));
        uart.baudrate.write(|w| w.baudrate().baud115200());
        uart.enable.write(|w| w.enable().enabled());
        uart.intenset.write(|w| w.rxdrdy().set());
        NVIC::unmask(Interrupt::UART0);
        uart.tasks_starttx.write(|w| w.bits(1));
        uart.tasks_startrx.write(|w| w.bits(1));
    }

    let (mut out, mut limit, mut line) = (Out(&uart), 250, Vec::<u8, 32>::new());
    loop {
        match reader.dequeue() {
            None => wfi(),
            Some(b'\n') => {
                let text = core::str::from_utf8(&line).unwrap_or("?").trim_end();
                answer(&mut out, text, &mut limit).unwrap();
                line.clear();
            }
            Some(byte) => if line.push(byte).is_err() { line.clear() } // too long: not a command
        }
    }
}
```

```bash

```

```text
$ cargo run --release --bin commands
> get
limit 250
> set 235
ok
> get
limit 235
> set 9999
error: 0..400
> hello
error: get, set N
> stop
```

The lines with `>` were typed on a keyboard, the others are the answers of the controller.

- The handler takes bytes in a loop while there are events: several may have gathered while it was waiting.
- It does not parse the line: that is long. Parsing is done by the main loop.
- A line that is too long is thrown away as a whole. Otherwise its tail would run as a command.
- `n @ 0..=400` checks the borders right in the parsing.
- The answer is written with waiting: while it goes out, the interrupt keeps receiving.

## One bus, two sensors

A driver takes the bus for itself. The second sensor needs it too. The test `two_sensors_on_one_bus` from the [basics](basics.en.md) shows a solution: `RefCellDevice` pretends to be a bus and borrows the real one for the time of an access.

| Wrapper of `embedded-hal-bus` | When |
|---|---|
| `RefCellDevice` | everything is in one main loop |
| `CriticalSectionDevice` | an interrupt uses the bus too |
| `MutexDevice` | there are an operating system and threads |
| `ExclusiveDevice` (SPI) | there is one device on the bus |

For SPI such a wrapper also drives the CS wire: lowers it before an exchange and raises it after.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| two devices with one I2C address | both answer at once | an address select pin or a bus switch |
| receiving UART by polling | lost bytes | an interrupt or DMA |
| a wrong UART speed | garbage instead of text | compare, check the precision of the clock |
| an SPI mode at random | a shift by a bit | CPOL and CPHA from the documentation |
| CS is raised between a command and an answer | the chip forgot the question | one `transaction` |

## Related materials

- [Interrupts](../05-interrupts/overview.en.md)
- [HAL and GPIO pins](../04-hal-and-gpio/overview.en.md)
- [Computer networks](../../../networks/overview.en.md)

## Sources

- [embedded-hal-bus](https://docs.rs/embedded-hal-bus/latest/embedded_hal_bus/)
- [embedded-hal: sharing SPI](https://docs.rs/embedded-hal/latest/embedded_hal/spi/index.html#bus-vs-device)
- [embedded-io](https://docs.rs/embedded-io/latest/embedded_io/)
