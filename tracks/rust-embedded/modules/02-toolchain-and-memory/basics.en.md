---
title: "02 · Toolchain and memory: basics"
lang: en
track: rust-embedded
kind: module
doc: basics
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 02 · Toolchain and memory: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-no-std/basics.en.md) · **Time:** ~35 min

## What this module is about

The controller of the tea warehouse starts. Now it needs a table of corrections and a log of readings, and there are only 256 KB of Flash and 16 KB of RAM. By the end of the module the reader can:

- say where a variable will get;
- measure a program;
- find what takes the room.

## Model: a storeroom and a desk

Flash is a storeroom: there is a lot of room, goods lie there without light too, but it is inconvenient to change them. RAM is a desk: small, fast and empty once the power is off. Before the day begins, `Reset` brings from the storeroom to the desk whatever is going to change.

```mermaid
flowchart LR
  subgraph F["Flash, 256 KB"]
    V[".vector_table"] --- T[".text: code"] --- R[".rodata: constants"] --- D0["starting values of .data"]
  end
  subgraph M["RAM, 16 KB"]
    D[".data"] --- B[".bss: zeros"] --- G["free"] --- S["the stack, grows down"]
  end
  D0 -->|"copied by Reset"| D
```

A **section** is a part of a program with the same fate. The **linker** collects sections from all libraries and places them at the addresses from `memory.x`.

| Section | What is in it | Flash | RAM |
|---|---|---|---|
| `.text` | machine code | yes | no |
| `.rodata` | constants, strings, unchanging `static` | yes | no |
| `.data` | changing `static` with a non-zero beginning | yes | yes |
| `.bss` | changing `static` that begin with zero | no | yes |

## Preparation

The files `.cargo/config.toml` and `memory.x` are from [module 01](../01-no-std/basics.en.md). Two programs are needed for measuring:

```bash
rustup component add llvm-tools
cargo install cargo-binutils
```

`Cargo.toml`:

```toml
[package]
name = "memory"
version = "0.1.0"
edition = "2024"

[dependencies]
cortex-m = { version = "0.7", features = ["critical-section-single-core"] }
cortex-m-rt = "0.7"
cortex-m-semihosting = "0.6"
panic-semihosting = { version = "0.7", features = ["exit"] }

[profile.release]
opt-level = "s"
lto = true
codegen-units = 1
debug = true # only in the file on the computer, not in Flash
```

## Where a variable got

`src/bin/places.rs`:

```rust
#![no_std]
#![no_main]

use core::{hint::black_box, sync::atomic::{AtomicU32, Ordering::Relaxed}};
use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

static TABLE: [u16; 512] = [7; 512]; // never changes: .rodata, only Flash
static LIMIT: AtomicU32 = AtomicU32::new(250); // begins with a number: .data, Flash and RAM
static COUNT: AtomicU32 = AtomicU32::new(0); // begins with zero: .bss, only RAM
static LOG: [AtomicU32; 256] = [const { AtomicU32::new(0) }; 256]; // .bss, 1 KB

#[cortex_m_rt::entry]
fn main() -> ! {
    COUNT.store(TABLE[black_box(3)].into(), Relaxed);
    LOG[black_box(5)].store(LIMIT.load(Relaxed), Relaxed);
    let local = COUNT.load(Relaxed); // the stack

    hprintln!("TABLE in Flash: {}", (&raw const TABLE as usize) < 0x4_0000);
    hprintln!("LIMIT in RAM:   {}", LIMIT.as_ptr() as usize >= 0x2000_0000);
    hprintln!("LOG: {}, local in the last 256 bytes of RAM: {}", LOG[5].load(Relaxed), &raw const local as usize > 0x2000_3f00);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release --bin places
```

```text
TABLE in Flash: true
LIMIT in RAM:   true
LOG: 250, local in the last 256 bytes of RAM: true
```

- `TABLE` never changes and lies in Flash: 1 KB of RAM is saved.
- `LIMIT` changes and begins with 250: a copy in Flash and room in RAM.
- `COUNT` and `LOG` begin with zeros: there is nothing to keep in Flash, `Reset` just clears the memory.
- `local` lives on the stack at the very top of RAM.

`black_box` does not let the compiler work out the answer in advance and throw the table away.

## How much it takes

```bash
cargo size -q --release --bin places -- -A | grep -E "section|vector_table|\.text|\.rodata|\.data|\.bss|uninit"
```

```text
section              size        addr
.vector_table         192         0x0
.text                3112        0xc0
.rodata              1636       0xce8
.data                   4  0x20000000
.bss                 1040  0x20000004
.uninit                 0  0x20000414
```

The second column is bytes. `.bss` has 1040 bytes: 1024 are the log, the rest is the counter and service data. The four bytes in `.data` are `LIMIT`.

A list of names shows who took the room:

```bash
cargo nm -q --release --bin places -- -C --print-size --size-sort | tail -5
```

```text
000005ec 00000170 t <core::fmt::Formatter>::pad_integral
00000b5a 00000186 t compiler_builtins::int::specialized_div_rem::u32_div_rem (.llvm.6640816133511423907)
00000350 0000029c t <core::fmt::Formatter>::pad
20000004 00000400 b places::LOG
00000ce8 00000400 r places::TABLE
```

The columns: address, size (hexadecimal), kind, name. The letter `r` is a constant, `b` is `.bss`, `t` is code. The biggest are at the bottom. The same table in a `static mut` or in a cell would get into `.data` and take 1 KB of RAM.

## When to use

| Question | Means | What it gives |
|---|---|---|
| will the program fit | `cargo size -- -A` | sizes of sections |
| who took the room | `cargo nm -- --size-sort` | the size of every name |
| what instructions came out | `cargo objdump -- -d` | a disassembler |
| which crates are to blame | [cargo-bloat](https://github.com/RazrFalcon/cargo-bloat) | a summary by crates |

**Does not fit:** the size of the file on a disk. An ELF file contains debug information, which does not get into the controller.

## Try it yourself

<details>
<summary>Change the type of `TABLE` to `[AtomicU16; 512]` with the number 7.</summary>


The table becomes changeable and moves into `.data`: `.rodata` shrinks by 1 KB, `.data` grows by 1 KB.


</details>

<details>
<summary>Begin `LOG` with ones instead of zeros.</summary>


1 KB moves from `.bss` into `.data` and now takes Flash too.


</details>

<details>
<summary>Increase `LOG` to 5000 elements.</summary>


It does not build: the linker says that `.bss` does not fit into RAM.


</details>

## Beginner mistakes

- ❌ Looking at the size of the file → ✅ at the output of `cargo size`.
- ❌ A table in a changeable variable → ✅ an unchanging `static`.
- ❌ A big buffer in a function → ✅ a `static`: then the linker reports the lack of room.
- ❌ Checking the size once before a release → ✅ in CI at every change.

## Summary

- What does not change lies in Flash and spends no RAM.
- A non-zero beginning costs room in both memories.
- A lack of room for `static` is found when building, a lack of stack is found in work.

**Next:** how numbers at special addresses turn a fan on is in [module 03](../03-registers-and-pac/overview.en.md).

## Related materials

- [A program without an operating system](../01-no-std/overview.en.md)
- [Operating systems: memory of a process](../../../operating-systems/overview.en.md)
- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)

## Sources

- [cortex-m-rt: memory.x](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/#memoryx)
- [cargo-binutils](https://github.com/rust-embedded/cargo-binutils)
- [Embedonomicon: memory layout](https://docs.rust-embedded.org/embedonomicon/memory-layout.html)
