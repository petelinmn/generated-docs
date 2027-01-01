---
title: "01 · A program without an operating system"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 01-no-std
part: 1
levels: [1, 2, 3, 4]
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# 01 · A program without an operating system

🌐 [Русский](overview.ru.md) · **English**

> No files, no threads, no `main` in the usual sense. The power goes on, and the processor runs your function until the power goes off.

## In brief

The module shows a first Rust program for a microcontroller and runs it in the QEMU emulator, without a board.

## Key ideas

- `#![no_std]` means only `core`, without an operating system.
- `#![no_main]` and `#[entry]` are an entry point from `cortex-m-rt`.
- `main` returns `!`: there is nowhere to go.
- A panic handler is written or attached by yourself.
- There is little memory, so sizes are known when building.

## Minimal example

`src/bin/hello.rs`:

```rust
#![no_std] // no operating system: no files, threads and heap
#![no_main] // nobody calls an ordinary `main` here

use core::panic::PanicInfo;
use cortex_m_rt::entry;
use cortex_m as _; // critical sections, which printing needs
use cortex_m_semihosting::{debug, hprintln};

/// Tenths of a degree: the processor has no fractions.
const READINGS: [i32; 4] = [215, 221, 219, 240];

#[entry]
fn main() -> ! {
    let sum: i32 = READINGS.iter().sum();
    let average = sum / READINGS.len() as i32;
    hprintln!("average: {}.{} C", average / 10, average % 10);

    debug::exit(debug::EXIT_SUCCESS); // stops QEMU; a real board goes on
    loop {} // there is nowhere to return
}

#[panic_handler]
fn panic(info: &PanicInfo) -> ! {
    hprintln!("{}", info);
    debug::exit(debug::EXIT_FAILURE);
    loop {}
}
```

```bash
cargo run -q --bin hello
```

```text
average: 22.3 C
```

## When to use it and when not

| Case | Means |
|---|---|
| a sensor, a relay, a battery, kilobytes of memory | Rust without an OS |
| a network, files, a screen are needed | Linux on a single-board computer |
| a ready library only in C | C or a tie through [FFI](../../../rust-systems/modules/04-ffi/overview.en.md) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | no_std, no_main, a panic handler, running in QEMU |
| [2. Advanced](advanced.en.md) | data without a heap, fractions, a heap if wanted |
| [3. Expert](expert.en.md) | what happens before main, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 01-no-std level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 01-no-std level 6` |

## Related materials

- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)
- [unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
