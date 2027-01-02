---
title: "07 · Debugging: defmt, GDB, HardFault"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 07-debugging
part: 2
levels: [1, 2, 3, 4]
tags: [rust, embedded, debugging, defmt, hardfault, gdb]
versions: "Rust 1.101, defmt 1, panic-probe 1, cortex-m-rt 0.7, QEMU 9.2, GDB из Arm GCC 15.2"
status: draft
updated: 2027-01-01
---

# 07 · Debugging: defmt, GDB, HardFault

🌐 [Русский](overview.ru.md) · **English**

> There is a board with one LED on the desk. It does not work. What is going on inside?

## In brief

The module shows how to look into a working controller: a compact log, stopping in a debugger, analysing a crash and a record of the cause that survives a restart.

## Key ideas

- `defmt` sends numbers of messages, and the texts stay on the computer.
- GDB stops the processor at a line and shows variables.
- HardFault is a crash of the processor; the saved address `pc` points at the guilty instruction.
- `addr2line` turns an address into a file and a line.
- A product without a debugger writes the cause of a panic itself into memory that a reset does not clear.

## Minimal example

`src/bin/log.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m as _;
use cortex_m_semihosting::debug;
use defmt::{Format, debug, error, info, warn};
use defmt_semihosting as _; // where the log goes: on a board it is defmt-rtt
use nrf51_pac as _;
use panic_probe as _;

#[derive(Format)]
enum Fan { Off, On { since: u32 } }

#[derive(Format)]
struct Room { tenths: i32, fan: Fan }

#[cortex_m_rt::entry]
fn main() -> ! {
    info!("started, limit {} tenths", 250);
    debug!("registers: {:#010x}", 0x2000_u32);
    warn!("{}", Room { tenths: 255, fan: Fan::On { since: 12 } });
    error!("sensor {=u8:#x} is silent, fan {}", 0x44, Fan::Off);
    let readings = [215, 221];
    let index = core::hint::black_box(2);
    info!("{}", readings[index]);
    loop {}
}

/// panic-probe ends with this fault; the emulator must stop here.
#[cortex_m_rt::exception]
unsafe fn HardFault(_: &cortex_m_rt::ExceptionFrame) -> ! { debug::exit(debug::EXIT_FAILURE); loop {} }
```

```bash
cargo run --release --bin log 2>/dev/null | sed -b 's/\r$//' | defmt-print -e target/thumbv6m-none-eabi/release/log
```

```text
INFO  started, limit 250 tenths
DEBUG registers: 0x00002000
WARN  Room { tenths: 255, fan: On { since: 12 } }
ERROR sensor 0x44 is silent, fan Off
ERROR panicked at src/bin/log.rs:25:5:
index out of bounds: the len is 2 but the index is 2
```

## When to use it and when not

| Case | Means |
|---|---|
| understanding the flow of a program | `defmt` |
| "why is this value here" | GDB |
| the board froze | a HardFault handler and `addr2line` |
| a crash at a customer's | a black box in `.uninit` or Flash |
| a mistake in the logic | a [test on a computer](../04-hal-and-gpio/advanced.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a defmt log, breakpoints in GDB |
| [2. Advanced](advanced.en.md) | analysing a HardFault, a black box after a panic |
| [3. Expert](expert.en.md) | how defmt works, a reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 07-debugging level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 07-debugging level 6` |

## Related materials

- [Toolchain and memory](../02-toolchain-and-memory/overview.en.md)
- [Interrupts](../05-interrupts/overview.en.md)
- [Observability](../../../observability/overview.en.md)
