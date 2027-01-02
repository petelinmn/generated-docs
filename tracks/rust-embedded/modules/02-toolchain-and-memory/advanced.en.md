---
title: "02 · Toolchain and memory: advanced"
lang: en
track: rust-embedded
kind: module
doc: advanced
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 02 · Toolchain and memory: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Build profiles

One program, four sets of settings. The number is bytes of Flash:

```bash

```

```text
debug                        11868
release, opt-level 3         6572
release, opt-level s, lto    4944
release, opt-level z, lto    4908
```

The difference between a debug and a working build is more than twofold. `lto` allows the compiler to throw out the extra from all crates at once, `codegen-units = 1` allows it to see a crate as a whole. Between `s` and `z` the difference is usually small: choose by measuring.

`debug = true` in `release` costs nothing: the information stays in the file on the computer, while the [debugger](../../overview.en.md#roadmap) shows lines of the code.

## Stack overflow

The stack grows down, static data lie under it. There is no border between them:

`src/bin/overflow.rs`:

```rust
#![no_std]
#![no_main]

use core::{hint::black_box, sync::atomic::{AtomicU32, Ordering::Relaxed}};
use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

static PRICES: [AtomicU32; 512] = [const { AtomicU32::new(450) }; 512]; // .data, at the beginning of RAM

/// Each call takes about 1 KB of stack.
#[inline(never)]
fn deep(level: u32) -> u32 {
    let buffer = [const { AtomicU32::new(0) }; 250];
    black_box(&buffer)[0].store(level, Relaxed);
    if level == 0 { 0 } else { deep(level - 1) + black_box(&buffer)[1].load(Relaxed) }
}

fn damaged() -> usize { PRICES.iter().filter(|p| p.load(Relaxed) != 450).count() }

#[cortex_m_rt::entry]
fn main() -> ! {
    hprintln!("before: {} wrong prices", damaged());
    black_box(deep(14)); // 15 levels: about 15 KB of 16, and 2 KB belong to the prices
    hprintln!("after: some prices are wrong: {}", damaged() > 0);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin overflow
```

```text
before: 0 wrong prices
after: some prices are wrong: true
```

The program did not fall, did not print an error, but damaged the price list. The compiler cannot check the depth of calls, and the Cortex-M0 processor does not watch the border. This is more dangerous than a panic: wrong prices will be noticed a week later.

## flip-link: the stack at the bottom

[flip-link](https://github.com/knurling-rs/flip-link) is a wrapper over the linker. It swaps the stack and the data: the stack gets the lower part of RAM and grows towards its beginning, where memory ends.

```bash
cargo build -q --release --bin overflow
cargo nm -q --release --bin overflow -- -C | grep -E "_stack_start|PRICES"
RUSTFLAGS="-C link-arg=-Tlink.x -C linker=flip-link" cargo build -q --release --bin overflow
RUSTFLAGS="-C link-arg=-Tlink.x -C linker=flip-link" cargo nm -q --release --bin overflow -- -C | grep -E "_stack_start|PRICES"
```

```text
20000000 d overflow::PRICES
20004000 A _stack_start
200037f0 d overflow::PRICES
200037f0 A _stack_start
before: 0 wrong prices
qemu: fatal: Lockup: can't escalate 3 to HardFault (current priority -1)

R00=1fffff68 R01=000003e8 R02=20000758 R03=00000000
```

`_stack_start` moved from `0x20004000` to `0x200037f0`, and the data are above it. The same mistake now leads the processor out of RAM: it stops (in QEMU it is seen as `Lockup`), and the price list is whole. Install it with `cargo install flip-link` and turn it on with `"-C", "linker=flip-link"` in `rustflags`.

## How much stack is really taken

The trick of "painting": at the start fill the free memory with a mark, then look how far the mark is wiped off.

`src/bin/paint.rs`:

```rust
#![no_std]
#![no_main]

use core::hint::black_box;
use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

const MARK: u32 = 0xAAAA_5555;

unsafe extern "C" { static __sheap: u32; } // from link.x: the first free word of RAM

/// Fills the free part of the stack with a mark.
fn paint() {
    let here = cortex_m::register::msp::read() as usize - 64; // keep away from the live part
    let mut p = (&raw const __sheap).cast_mut();
    while (p as usize) < here {
        // SAFETY: memory between the statics and the stack is used by nobody.
        unsafe { p.write_volatile(MARK); p = p.add(1) }
    }
}

/// The deepest place reached since `paint`.
fn used() -> usize {
    let mut p = &raw const __sheap;
    // SAFETY: reading of RAM; the loop ends at the latest at the live stack.
    while unsafe { p.read_volatile() } == MARK { p = unsafe { p.add(1) } }
    0x2000_4000 - p as usize
}

#[inline(never)]
fn work(level: u32) -> u32 {
    let buffer = black_box([level; 128]);
    if level == 0 { buffer[0] } else { work(level - 1) + buffer[1] }
}

#[cortex_m_rt::entry]
fn main() -> ! {
    paint();
    let quiet = used();
    black_box(work(3));
    hprintln!("at rest: {} bytes", quiet);
    hprintln!("after four levels: {} bytes", used());
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin paint
```

```text
at rest: 96 bytes
after four levels: 4268 bytes
```

Four levels of 512 bytes should take about 2 KB, but took twice as much: the compiler kept two copies of the array in every frame. Such things are seen only by measuring. Painting is left in trial devices, and from time to time the result is sent to the log.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| recursion | the depth is unknown | a loop or an explicit stack in a `static` |
| a big array by value | copies in every frame | a reference or a `static` |
| counting spare RAM only by `.bss` | the stack runs over the data | leave room, measure by painting |
| `opt-level = 3` everywhere | the program does not fit | `s`, and `3` only for the crate that needs it |

## Related materials

- [A program without an operating system](../01-no-std/overview.en.md)
- [Operating systems: memory of a process](../../../operating-systems/overview.en.md)
- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)

## Sources

- [Cargo: profiles](https://doc.rust-lang.org/cargo/reference/profiles.html)
- [flip-link](https://github.com/knurling-rs/flip-link)
- [The Embedded Rust Book: speed vs size](https://docs.rust-embedded.org/book/unsorted/speed-vs-size.html)
