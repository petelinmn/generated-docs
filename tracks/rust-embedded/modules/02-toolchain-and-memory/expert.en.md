---
title: "02 · Toolchain and memory: expert"
lang: en
track: rust-embedded
kind: module
doc: expert
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 02 · Toolchain and memory: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Sections of your own

Two tasks that `cortex-m-rt` does not know about: the settings of a particular device must change without building the program again, and the number of restarts must survive a reset.

`memory.x`:

```text
MEMORY
{
  FLASH  : ORIGIN = 0x00000000, LENGTH = 255K
  CONFIG : ORIGIN = 0x0003FC00, LENGTH = 1K /* the last page of Flash */
  RAM    : ORIGIN = 0x20000000, LENGTH = 16K
}

SECTIONS
{
  .config ORIGIN(CONFIG) : { KEEP(*(.config)); } > CONFIG
} INSERT AFTER .rodata;
```

`build.rs`:

```rust
fn main() {
    // The linker looks for memory.x here; without this line a changed file would not cause a new build.
    println!("cargo:rustc-link-search={}", std::env::var("CARGO_MANIFEST_DIR").unwrap());
    println!("cargo:rerun-if-changed=memory.x");
}
```

`src/main.rs`:

```rust
#![no_std]
#![no_main]

use core::mem::MaybeUninit;
use cortex_m::peripheral::SCB;
use cortex_m_semihosting::{debug, hprintln};
use panic_semihosting as _;

/// Settings of this very device: they can be replaced without building the program again.
#[repr(C)]
struct Settings { version: u32, limit: i32 }

#[unsafe(link_section = ".config")]
#[unsafe(no_mangle)]
static SETTINGS: Settings = Settings { version: 1, limit: 250 };

/// `.uninit` is not cleared at the start: it survives a reset but not loss of power.
#[unsafe(link_section = ".uninit.RESTARTS")]
static mut RESTARTS: MaybeUninit<[u32; 2]> = MaybeUninit::uninit();

const MAGIC: u32 = 0xB007_C0DE;

#[cortex_m_rt::entry]
fn main() -> ! {
    let place = (&raw mut RESTARTS).cast::<u32>();
    // SAFETY: one thread, no interrupts use it; any bits are a valid u32.
    let restarts = unsafe {
        let count = if place.read_volatile() == MAGIC { place.add(1).read_volatile() + 1 } else { 0 };
        place.write_volatile(MAGIC);
        place.add(1).write_volatile(count);
        count
    };
    // SAFETY: the page may be written by another tool, so the compiler must not guess the value.
    let settings = unsafe { (&raw const SETTINGS).read_volatile() };
    hprintln!("restarts: {}, limit: {} (version {})", restarts, settings.limit, settings.version);
    if restarts < 2 { SCB::sys_reset() }
    debug::exit(debug::EXIT_SUCCESS);
    loop {}
}
```

```bash
cargo run -q --release
rust-objdump -s -j .config target/thumbv6m-none-eabi/release/sections | tail -1
```

```text
restarts: 0, limit: 250 (version 1)
restarts: 1, limit: 250 (version 1)
restarts: 2, limit: 250 (version 1)
 3fc00 01000000 fa000000                    ........
```

- The last page of Flash is a separate region, `CONFIG`. `INSERT AFTER .rodata` adds a section to the `link.x` script without replacing it.
- `KEEP` forbids the linker to throw out a section nobody refers to.
- `#[unsafe(link_section)]` requires `unsafe`: a mistake in the name of a section breaks the layout of memory silently.
- Nobody touches `.uninit`: after a reset the previous value is there, after switching the power on it is random. That is why the `MAGIC` mark lies nearby.
- The last line of the output is the contents of the page: version 1 and `fa` = 250.

The settings are read through `read_volatile`. Otherwise the compiler has the right to put 250 straight into the code: for it a `static` does not change.

## Reference

| Notation | Meaning |
|---|---|
| `ORIGIN`, `LENGTH` | the beginning and the size of a region |
| `> FLASH` | the address where a section works (VMA) |
| `> RAM AT > FLASH` | works in RAM, is kept in Flash (LMA) |
| `KEEP(...)` | do not throw out |
| `_stack_start` | the beginning of the stack, by default the end of RAM |
| `_stext` | the beginning of `.text`; moved to leave room after the vector table |
| `__sheap` | the first free word of RAM after static data |

| Profile setting | Effect |
|---|---|
| `opt-level = "s"` / `"z"` | smaller size; `"z"` does not unroll loops either |
| `lto = true` | optimization across borders of crates |
| `codegen-units = 1` | a crate is compiled as a whole |
| `panic = "abort"` | the default for `thumb*-none-*` anyway |
| `overflow-checks = true` | overflow is checked in a working build |

## Gotchas

- **An ELF file bigger than Flash** is normal: debug sections are not loaded.
- **Two `memory.x` files**: one in the project, another brought by a HAL. The first one found wins, and the program is built for somebody else's board.
- **Without `rerun-if-changed`** an edit of `memory.x` does not cause a new build.
- **A `static` with a plain number** is put into the code by the compiler; changing it in Flash is useless without `read_volatile`.
- **The stack and a heap** share one gap: a heap adds one more claimant.
- **`{:?}` of big structures** pulls in formatting code for every field.

## Interview questions

<details>
<summary>Why does `.data` take both Flash and RAM?</summary>


Starting values must be kept somewhere without power, and changed in RAM.


</details>

<details>
<summary>How is `.bss` cheaper than `.data`?</summary>


It keeps nothing in Flash: the memory is just cleared.


</details>

<details>
<summary>Who copies `.data`?</summary>


The startup code, `Reset` from `cortex-m-rt`.


</details>

<details>
<summary>How to find out what takes Flash?</summary>


`cargo size` by sections, `cargo nm --size-sort` by names.


</details>

<details>
<summary>What happens at a stack overflow on Cortex-M0?</summary>


The stack begins to write over static data, without an error.


</details>

<details>
<summary>What does `flip-link` change?</summary>


It places the stack under the data: an overflow leaves RAM and causes a failure.


</details>

<details>
<summary>What is `.uninit` for?</summary>


Data survive a reset, because the startup code does not touch them.


</details>

<details>
<summary>Why is there a mark next to such data?</summary>


After switching the power on there is garbage in RAM.


</details>

<details>
<summary>What does `lto` give?</summary>


Removing the extra and inlining functions between crates.


</details>

<details>
<summary>Why are settings read through `read_volatile`?</summary>


The compiler considers a `static` unchanging and puts in the value it knows.


</details>

## Code review checklist

- Tables do not change and lie in Flash.
- There is no recursion and there are no big arrays by value.
- The reserve of the stack is measured, not guessed.
- `flip-link` or memory protection (MPU) is on.
- `.uninit` has a mark.
- CI compares the size with a limit.

## Related materials

- [A program without an operating system](../01-no-std/overview.en.md)
- [Operating systems: memory of a process](../../../operating-systems/overview.en.md)
- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)

## Sources

- [LLD: linker scripts](https://lld.llvm.org/ELF/linker_script.html)
- [cortex-m-rt](https://docs.rs/cortex-m-rt/latest/cortex_m_rt/)
- [Rust Reference: link_section](https://doc.rust-lang.org/reference/abi.html#the-link_section-attribute)
