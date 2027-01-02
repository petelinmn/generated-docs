---
title: "03 · Registers and PAC: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 03-registers-and-pac
part: 1
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 03 · Registers and PAC: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## A driver of your own: UART

**UART** is a serial port: bytes go along one wire at a speed agreed in advance. A driver owns the block of registers:

`src/lib.rs`:

```rust
#![no_std]

use core::{convert::Infallible, fmt};
use nrf51_pac::UART0;

/// A serial port. Owns the registers: nobody else can touch them.
pub struct Uart(UART0);

impl Uart {
    /// 115200 baud, the transmitting pin is number `tx`.
    pub fn new(uart: UART0, tx: u32) -> Self {
        // SAFETY: any number of a pin is a valid value of this register.
        uart.pseltxd.write(|w| unsafe { w.bits(tx) });
        uart.baudrate.write(|w| w.baudrate().baud115200());
        uart.enable.write(|w| w.enable().enabled());
        // SAFETY: a one starts the task, other bits mean nothing.
        uart.tasks_starttx.write(|w| unsafe { w.bits(1) });
        Self(uart)
    }

    pub fn send(&mut self, byte: u8) {
        self.0.events_txdrdy.reset();
        // SAFETY: the register takes any byte.
        self.0.txd.write(|w| unsafe { w.txd().bits(byte) });
        while self.0.events_txdrdy.read().bits() == 0 {} // until the byte has left
    }
}

impl fmt::Write for Uart {
    fn write_str(&mut self, text: &str) -> fmt::Result {
        text.bytes().for_each(|b| self.send(b));
        Ok(())
    }
}

impl Uart {
    pub fn close(self) -> Result<UART0, Infallible> {
        self.0.enable.reset();
        Ok(self.0)
    }
}
```

`src/bin/uart.rs`:

```rust
#![no_std]
#![no_main]

use core::fmt::Write;
use cortex_m as _;
use cortex_m_semihosting::debug;
use nrf51_pac::Peripherals;
use panic_semihosting as _;
use registers::Uart;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let mut uart = Uart::new(p.UART0, 24);
    writeln!(uart, "tea room: {}.{} C", 21, 4).unwrap();
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin uart
```

```text
tea room: 21.4 C
```

- `Uart` takes `UART0` by value: nobody else can change its registers.
- Tasks and events are a feature of nRF: writing a one into `tasks_…` begins work, a register `events_…` says that it is finished. An event is cleared by hand before sending, otherwise an old one may be taken for a new one.
- Implementing `core::fmt::Write` gives `write!` and `writeln!` at once.
- `close` returns the device: it can be set up again.

## Ownership instead of agreements

`examples/twice.rs`:

```rust
#![no_std]
#![no_main]

use nrf51_pac::Peripherals;
use panic_semihosting as _;
use registers::Uart;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap();
    let _log = Uart::new(p.UART0, 24);
    let _radio = Uart::new(p.UART0, 25); // the same device again
    loop {}
}
```

```bash
cargo build -q --example twice
```

```text
error[E0382]: use of moved value: `p.UART0`
  --> examples\twice.rs:12:28
   |
11 |     let _log = Uart::new(p.UART0, 24);
   |                          ------- value moved here
12 |     let _radio = Uart::new(p.UART0, 25); // the same device again
   |                            ^^^^^^^ value used here after move
   |
   = note: move occurs because `p.UART0` has type `nrf51_pac::UART0`, which does not implement the `Copy` trait

For more information about this error, try `rustc --explain E0382`.
error: could not compile `registers` (example "twice") due to 1 previous error
```

In C two modules could silently set up one port differently. Here it is a build error: a device is an ordinary value, and the rules of ownership apply to it.

## Read, change, write

`modify` is three actions. If an interrupt comes between the reading and the writing and also changes the register, its change is lost. Separate registers like `OUTSET`/`OUTCLR` help, or a critical section from [module 05](../05-interrupts/overview.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| an event is not cleared | sending "is finished" before it began | `reset()` before the task |
| `modify` in the program and in an interrupt | a lost write | separate registers or a critical section |
| waiting for an event without a limit | hanging when a wire breaks | a counter of tries or a timer |
| `write` for a register with other fields | settings are reset | `modify` |
| reading a register "to check" | for some of them reading clears a flag | read the manual |

## Related materials

- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [svd2rust: API](https://docs.rs/svd2rust/latest/svd2rust/#peripheral-api)
- [nRF51 Series Reference Manual](https://docs.nordicsemi.com/bundle/nrf51-series/page/nrf51-series.html)
- [The Embedded Rust Book: peripherals](https://docs.rust-embedded.org/book/peripherals/index.html)
