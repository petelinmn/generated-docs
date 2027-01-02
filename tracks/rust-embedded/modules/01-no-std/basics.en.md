---
title: "01 · A program without an operating system: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 01-no-std
part: 1
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# 01 · A program without an operating system: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [modules and crates in Rust](../../../rust/overview.en.md), [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md) · **Time:** ~40 min

## What this module is about

Tea is kept at a certain temperature in the warehouse of an online shop. A small controller with a sensor watches it. A computer with Linux is dear for this and eats much energy. By the end of the module the reader can:

- build a program for a processor without an operating system;
- run it in QEMU;
- read a message about a panic.

## Model: a watchman without a boss

An ordinary program is a worker in a big firm: somebody gave them a desk, opened the door, cleaned up after them. A program in a controller is a watchman at a separate warehouse. They come first, turn the light on themselves and never leave.

```mermaid
flowchart LR
  P["power"] --> R["Reset<br>cortex-m-rt"] --> M["preparing memory"] --> E["main"] --> L["an endless loop"]
```

A **microcontroller** is a processor, memory and external devices in one chip. The program lies in **Flash**: it is kept without power. Variables live in **RAM**.

## Preparation

The board of the track is the BBC micro:bit of the first version: the processor nRF51822 (Cortex-M0), 256 KB of Flash, 16 KB of RAM. There is no need to buy it: QEMU can imitate it.

```bash
rustup target add thumbv6m-none-eabi
```

Install [QEMU](https://www.qemu.org/download/) for the ARM architecture: the program `qemu-system-arm` is needed.

`Cargo.toml`:

```toml
[package]
name = "sensor"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"          # start-up code and the table of interrupts
cortex-m-semihosting = "0.6" # printing through the debugger or QEMU
```

`.cargo/config.toml`:

```toml
[build]
target = "thumbv6m-none-eabi" # Cortex-M0, no operating system

[target.thumbv6m-none-eabi]
runner = "qemu-system-arm -machine microbit -nographic -semihosting-config enable=on,target=native -kernel"
rustflags = ["-C", "link-arg=-Tlink.x"] # the linker script from cortex-m-rt
```

`memory.x`:

```text
MEMORY
{
  FLASH : ORIGIN = 0x00000000, LENGTH = 256K
  RAM   : ORIGIN = 0x20000000, LENGTH = 16K
}
```

The last file tells the linker where this processor has which memory.

## Explanation of the program

The code is in the [overview](overview.en.md), the file `src/bin/hello.rs`.

1. `#![no_std]` turns `std` off. `core` is left: numbers, slices, iterators, `Option`.
2. `#![no_main]` says that there is no ordinary start. `#[entry]` marks the function that `cortex-m-rt` calls.
3. `use cortex_m as _` attaches a crate from which no names are taken: it gives critical sections needed for printing.
4. `-> !` means that the function does not return.
5. `hprintln!` prints through **semihosting**: the processor stops and asks the debugger to show a line. On a board without a debugger such a program hangs, so this means is only for experiments.
6. The temperature is kept in tenths of a degree. This processor computes fractions in software and slowly.

## A panic

`src/bin/broken.rs`:

```rust
#![no_std]
#![no_main]

use core::panic::PanicInfo;
use cortex_m as _; // critical sections, which printing needs
use cortex_m_semihosting::{debug, hprintln};

#[cortex_m_rt::entry]
fn main() -> ! {
    let readings = [215, 221];
    let index = core::hint::black_box(2);
    hprintln!("{}", readings[index]);
    loop {}
}

#[panic_handler]
fn panic(info: &PanicInfo) -> ! {
    hprintln!("{}", info);
    debug::exit(debug::EXIT_FAILURE);
    loop {}
}
```

```bash
cargo run -q --bin broken 2>/dev/null || echo "exit code: $?"
```

```text
panicked at src/bin/broken.rs:12:21:
index out of bounds: the len is 2 but the index is 2
exit code: 1
```

`black_box` hid the number from the compiler, otherwise the mistake would be found when building. There must be exactly one `#[panic_handler]` in a program. In finished devices it records the reason and restarts the device.

## If no_std is forgotten

```bash
cargo build -q --target thumbv6m-none-eabi
```

```text
error[E0463]: can't find crate for `std`
  |
  = note: the `thumbv6m-none-eabi` target may not support the standard library
  = note: `std` is required by `plain` because it does not declare `#![no_std]`

error: cannot resolve a prelude import

error: cannot find macro `println` in this scope
 --> src/main.rs:2:5
  |
2 |     println!("hello");
  |     ^^^^^^^

error: `#[panic_handler]` function required, but not found

For more information about this error, try `rustc --explain E0463`.
error: could not compile `plain` (bin "plain") due to 4 previous errors
```

The first line is the main one: there is no standard library for such a target.

## When to use

| | Rust without an OS | C | MicroPython | Linux |
|---|---|---|---|---|
| memory | kilobytes | kilobytes | from hundreds of KB | tens of MB |
| memory mistakes | caught by the compiler | on the author's conscience | none | depends on the language |
| speed of reaction | microseconds | microseconds | milliseconds | not promised |
| ready drivers | many | the most | many | almost everything |

**Does not fit:** a one-time experiment for an evening. MicroPython gives an answer faster.

## Try it yourself

<details>
<summary>Remove `loop {}` at the end of `main`.</summary>


It does not build: the function promised `!`, and the body ends.


</details>

<details>
<summary>Put the index 1 in `broken.rs`.</summary>


It prints 221, and then the program stays in the loop: stop QEMU with the keys Ctrl+A, then X.


</details>

## Beginner mistakes

- ❌ Building for your own machine → ✅ a target in `.cargo/config.toml`.
- ❌ `f32` for a temperature → ✅ a whole number of tenths.
- ❌ `println!` → ✅ `hprintln!` for experiments, `defmt` or UART for work.
- ❌ Leaving `hprintln!` in a device → ✅ remove it: without a debugger it stops the processor.

## Summary

- Without an OS a program begins with a reset and does not end.
- `core` is enough for most of the logic.
- QEMU replaces a board while real devices are not needed.

**Next:** where every byte of a program goes is in [module 02](../02-toolchain-and-memory/overview.en.md).

## Related materials

- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)
- [unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [The Embedded Rust Book: QEMU](https://docs.rust-embedded.org/book/start/qemu.html)
- [Crate cortex-m-rt](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/)
- [QEMU: micro:bit](https://www.qemu.org/docs/master/system/arm/nrf.html)
