---
title: "03 · Registers and PAC"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 03-registers-and-pac
part: 1
levels: [1, 2, 3, 4]
tags: [rust, embedded, registers, pac, mmio, volatile]
versions: "Rust 1.101, nrf51-pac 0.12, cortex-m 0.7, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 03 · Registers and PAC

🌐 [Русский](overview.ru.md) · **English**

> To turn a fan on, a program writes a number into memory. Only it is not memory but a wire.

## In brief

The module shows how a processor drives external devices through addresses and how a PAC crate replaces addresses with checked names.

## Key ideas

- Registers of devices are seen as memory cells with special addresses.
- A register is read and written only with `read_volatile` and `write_volatile`.
- A PAC (peripheral access crate) is generated from a description of a chip: every register and field has a name and a type.
- `Peripherals::take()` gives the devices out once: a register has one owner.
- All of it disappears when building: one write instruction remains.

## Minimal example

`src/bin/pac.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::{debug, hprintln};
use nrf51_pac::Peripherals;
use panic_semihosting as _;

#[cortex_m_rt::entry]
fn main() -> ! {
    let p = Peripherals::take().unwrap(); // the only copy
    hprintln!("a second time: {}", Peripherals::take().is_some());

    let gpio = p.GPIO;
    gpio.pin_cnf[13].write(|w| w.dir().output()); // a field has names instead of bits
    gpio.outset.write(|w| w.pin13().set());
    hprintln!("on: {}", gpio.out.read().pin13().is_high());

    // `modify` reads, changes one field and writes everything back.
    gpio.pin_cnf[13].modify(|_, w| w.drive().h0h1());
    hprintln!("still an output: {}", gpio.pin_cnf[13].read().dir().is_output());

    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin pac
```

```text
a second time: false
on: true
still an output: true
```

## When to use it and when not

| Case | Means |
|---|---|
| there is a HAL for the chip and it is enough | a HAL, [module 04](../04-hal-and-gpio/overview.en.md) |
| a feature that the HAL does not have is needed | a PAC |
| there is not even a PAC | a register block of your own or `svd2rust` |
| a learning experiment | bare addresses |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | registers at addresses, volatile, names from a PAC |
| [2. Advanced](advanced.en.md) | a UART driver of your own, owning a device |
| [3. Expert](expert.en.md) | the price of abstractions, a register block by hand, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 03-registers-and-pac level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 03-registers-and-pac level 6` |

## Related materials

- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
