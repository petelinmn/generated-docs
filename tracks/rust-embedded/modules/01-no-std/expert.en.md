---
title: "01 · A program without an operating system: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 01-no-std
part: 1
tags: [rust, embedded, no-std, qemu, panic-handler]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# 01 · A program without an operating system: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## What happens before main

```bash
cargo build -q --release --bin hello
rust-objdump -s -j .vector_table target/thumbv6m-none-eabi/release/hello | head -6
rust-nm target/thumbv6m-none-eabi/release/hello | grep -E " (Reset|main|__sbss|__ebss|_stack_start|DefaultHandler_|HardFault)$"
```

```text
target/thumbv6m-none-eabi/release/hello:	file format elf32-littlearm
Contents of section .vector_table:
 0000 00400020 c1000000 67030000 61120000  .@. ....g...a...
 0010 00000000 00000000 00000000 00000000  ................
 0020 00000000 00000000 00000000 67030000  ............g...
00000366 T DefaultHandler_
00001260 T HardFault
000000c0 T Reset
2000000c B __ebss
20000000 B __sbss
20004000 A _stack_start
0000016c T main
```

Flash begins with the **vector table**. Numbers are written with the lowest byte first:

- `00400020` → `0x20004000` is the initial stack pointer, the top of RAM;
- `c1000000` → `0xC1` is the address of `Reset`. The function itself lies at `0xC0`, the one in the lowest bit means the Thumb instruction set;
- then come the handlers of NMI and HardFault.

The processor reads the first two words itself. `Reset` from `cortex-m-rt` copies `.data` from Flash to RAM, fills `.bss` with zeros and calls `main`.

`src/bin/before.rs`:

```rust
#![no_std]
#![no_main]

use core::{panic::PanicInfo, sync::atomic::{AtomicU32, Ordering::Relaxed}};
use cortex_m_rt::entry;
use cortex_m as _; // critical sections, which printing needs
use cortex_m_semihosting::{debug, hprintln};

static ZERO: AtomicU32 = AtomicU32::new(0); // .bss: filled with zeros at the start
static LIMIT: AtomicU32 = AtomicU32::new(250); // .data: copied from flash at the start

#[entry]
fn main() -> ! {
    hprintln!("zero: {}, limit: {}", ZERO.load(Relaxed), LIMIT.load(Relaxed));
    hprintln!("they live in RAM: {:p}", &LIMIT);
    let local = 1;
    hprintln!("the stack is at the top: {}", &raw const local as usize > 0x2000_3f00);
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}

#[panic_handler]
fn panic(_: &PanicInfo) -> ! { loop {} }
```

```bash
cargo run -q --release --bin before
```

```text
zero: 0, limit: 250
they live in RAM: 0x20000000
the stack is at the top: true
```

250 lay in Flash and turned out to be in RAM before the first line of `main`. The stack begins at the top and grows down, towards the static variables.

## Reference

| What | Why |
|---|---|
| `#[entry]` | the entry point; a `static mut` inside it becomes a safe `&mut` |
| `#[exception]` | a handler of a processor exception |
| `#[interrupt]` | a handler of a device interrupt |
| `panic-halt` | stop at a panic |
| `panic-semihosting` | print through the debugger |
| `panic-probe` | print through `defmt` |
| `panic-persist` | keep the text until a restart |

| Target | Processors |
|---|---|
| `thumbv6m-none-eabi` | Cortex-M0, M0+ |
| `thumbv7m-none-eabi` | Cortex-M3 |
| `thumbv7em-none-eabi[hf]` | Cortex-M4, M7; `hf` with a unit for fractions |
| `thumbv8m.main-none-eabi[hf]` | Cortex-M33 |
| `riscv32imc-unknown-none-elf` | RISC-V, for example ESP32-C3 |

## Gotchas

- **No `panic_handler`** or two of them are an error of the build and not of the run.
- **`loop {}`** keeps the processor at full speed. In a device there is a `wfi` inside.
- **`#[entry]` renames the function**: it cannot be referred to by the name `main`.
- **An atomic `fetch_add`** does not build on `thumbv6m`: a Cortex-M0 has no such instructions, only `load` and `store`.
- **An exit code** belongs to QEMU and not to a board.
- **A debug build** may not fit into Flash: even for experiments `opt-level = "s"` is set.

## Interview questions

<details>
<summary>How does `core` differ from `std`?</summary>


It does not require an operating system and a heap.


</details>

<details>
<summary>Why `#![no_main]`?</summary>


An ordinary start expects a system that calls the program.


</details>

<details>
<summary>Why does `main` return `!`?</summary>


There is nowhere to return.


</details>

<details>
<summary>What lies at the beginning of Flash?</summary>


The stack pointer and addresses of handlers.


</details>

<details>
<summary>Who fills static variables?</summary>


`Reset` from `cortex-m-rt`.


</details>

<details>
<summary>Why is the address of `Reset` odd?</summary>


The lowest bit means the Thumb mode.


</details>

<details>
<summary>Can a heap be used?</summary>


Yes, with an allocator of your own and a risk of fragmentation.


</details>

<details>
<summary>Why is `f32` avoided on a Cortex-M0?</summary>


There is no unit for fractions: it is slow and takes Flash.


</details>

<details>
<summary>What is semihosting?</summary>


A request to the debugger to do input and output.


</details>

<details>
<summary>What to do at a panic in a device?</summary>


Keep the reason, bring outputs to a safe state, restart.


</details>

## Code review checklist

- A panic leads to a safe state.
- There is no semihosting in the finished build.
- Overflow of buffers is handled.
- Numbers in between fit into the type.
- Big buffers are in a `static`.
- The size of Flash and RAM is checked in CI.

## Related materials

- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)
- [unsafe and FFI](../../../rust/modules/18-unsafe-and-ffi/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)

## Sources

- [The Embedonomicon](https://docs.rust-embedded.org/embedonomicon/)
- [Platform support: thumb targets](https://doc.rust-lang.org/rustc/platform-support/arm-none-eabi.html)
- [Panicking, The Embedded Rust Book](https://docs.rust-embedded.org/book/start/panicking.html)
