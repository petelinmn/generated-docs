---
title: "01 · A program without an operating system: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 01-no-std
part: 1
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# 01 · A program without an operating system: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Collections without a heap

The files `.cargo/config.toml` and `memory.x` are from the [basic part](basics.en.md). Dependencies:

`Cargo.toml`:

```toml
[package]
name = "data"
version = "0.1.0"
edition = "2024"

[features]
float = []

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
embedded-alloc = "0.7"
heapless = "0.9"
panic-semihosting = { version = "0.7", features = ["exit"] }
```

`src/bin/fixed.rs`:

```rust
#![no_std]
#![no_main]

use core::fmt::Write;
use cortex_m_semihosting::{debug, hprintln};
use heapless::{String, Vec, index_map::FnvIndexMap};
use panic_semihosting as _; // prints a panic and stops QEMU

#[cortex_m_rt::entry]
fn main() -> ! {
    // The size is a part of the type: the memory is known when building.
    let mut log: Vec<i32, 4> = Vec::new();
    for value in [215, 221, 219, 240, 250] {
        if let Err(lost) = log.push(value) {
            hprintln!("no place for {}", lost);
        }
    }

    let mut line: String<16> = String::new();
    write!(line, "t={}", log[0]).unwrap();
    hprintln!("{} ({} of {} bytes)", line, line.len(), line.capacity());
    hprintln!("too long: {:?}", write!(line, " and a long comment"));

    let mut rooms: FnvIndexMap<&str, i32, 4> = FnvIndexMap::new(); // 2, 4, 8, … places
    rooms.insert("tea", 180).unwrap();
    rooms.insert("coffee", 200).unwrap();
    hprintln!("{:?} {:?}", rooms.get("tea"), rooms.get("milk"));

    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin fixed
```

```text
no place for 250
t=215 (5 of 16 bytes)
too long: Err(Error)
Some(180) None
```

The place for a `Vec<i32, 4>` is taken at once and forever. Overflow is an ordinary `Err` that has to be handled: throw away the old, the new or raise an alarm. The program cannot suddenly run out of memory after a month of work.

`panic-semihosting` replaces the panic handler written by hand.

## Fractions

The same translation of a sensor reading in two ways:

`src/bin/float.rs`:

```rust
#![no_std]
#![no_main]

use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

/// The sensor gives 0..1023 for -40..+125 degrees.
#[cfg(not(feature = "float"))]
fn tenths(raw: u16) -> i32 { -400 + i32::from(raw) * 1650 / 1023 }

#[cfg(feature = "float")]
fn tenths(raw: u16) -> i32 { ((-40.0 + f32::from(raw) * 165.0 / 1023.0) * 10.0) as i32 }

#[cortex_m_rt::entry]
fn main() -> ! {
    hprintln!("{}", tenths(core::hint::black_box(381)));
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin float
cp target/thumbv6m-none-eabi/release/float whole.elf
cargo run -q --release --bin float --features float
rust-size whole.elf target/thumbv6m-none-eabi/release/float | awk '{print $1, $2, $3, $6}'
```

```text
214
214
text data bss filename
5372 0 12 whole.elf
7444 0 12 target/thumbv6m-none-eabi/release/float
```

The answer is the same, but `f32` added about 2 KB: a Cortex-M0 has no unit for fractions, and a library does the division. First multiply, then divide, and check that the number in between fits into an `i32`.

## A heap if it is unavoidable

`src/bin/heap.rs`:

```rust
#![no_std]
#![no_main]

extern crate alloc;

use alloc::{format, vec::Vec};
use core::mem::MaybeUninit;
use cortex_m_semihosting::{debug, hprintln};
use embedded_alloc::LlffHeap as Heap;
use panic_semihosting as _;

#[global_allocator]
static HEAP: Heap = Heap::empty();

#[cortex_m_rt::entry]
fn main() -> ! {
    const SIZE: usize = 4096;
    static mut MEMORY: [MaybeUninit<u8>; SIZE] = [MaybeUninit::uninit(); SIZE];
    // SAFETY: called once, before the first allocation; nobody else uses MEMORY.
    unsafe { HEAP.init(&raw mut MEMORY as usize, SIZE) }

    let names: Vec<_> = (1..=3).map(|n| format!("sensor-{n}")).collect();
    hprintln!("{:?}, used {} of {}", names, HEAP.used(), SIZE);

    let big = Vec::<u8>::with_capacity(8000); // more than there is: a panic
    hprintln!("{}", big.len());
    loop {}
}
```

```bash
cargo run -q --release --bin heap 2>/dev/null
```

```text
["sensor-1", "sensor-2", "sensor-3"], used 84 of 4096
panicked at /rustc/…/library/alloc/src/alloc.rs:699:9:
memory allocation of 8000 bytes failed
```

A heap is an ordinary array given to an allocator. Lack of memory is a panic. Big things float among small ones, and in a week the free space may turn out to be split up. That is why a heap is taken for rare cases and allocated at the start.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `unwrap` on `push` | a restart when data flood in | decide what to lose |
| a big array in `main` | stack overflow | `static` |
| `{:?}` and `f32` in printing | kilobytes of Flash | whole numbers and `defmt` |
| a sum in `i16` without widening | overflow | `i32` for the sum |

## Related materials

- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)
- [unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [heapless](https://docs.rs/heapless/latest/heapless/)
- [embedded-alloc](https://docs.rs/embedded-alloc/latest/embedded_alloc/)
- [The Embedded Rust Book: collections](https://docs.rust-embedded.org/book/collections/index.html)
