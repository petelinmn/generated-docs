---
title: "02 · Toolchain and memory"
lang: en
track: rust-embedded
kind: module
doc: overview
slug: 02-toolchain-and-memory
part: 1
levels: [1, 2, 3, 4]
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# 02 · Toolchain and memory

🌐 [Русский](overview.ru.md) · **English**

> A 4 KB variable is a trifle for a computer and a quarter of all the memory of a controller. Here it pays to know where every byte lies.

## In brief

The module shows what parts a program for a controller consists of, how much they take and what happens when there is not enough room.

## Key ideas

- Code and constants live in Flash, changing data in RAM.
- `.data` takes room twice: the starting values lie in Flash, the variables themselves in RAM.
- `cargo size` shows the size of sections, `cargo nm` the size of every name.
- The `release` profile with `opt-level = "s"` and `lto` makes a program several times smaller.
- Stack overflow damages somebody else's data silently; `flip-link` turns it into a visible failure.

## Minimal example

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

The program is from the [basics](basics.en.md). `.vector_table`, `.text`, `.rodata` and the starting values of `.data` get into Flash, `.data` and `.bss` into RAM.

## When to use it and when not

| Case | Means |
|---|---|
| the program does not fit into Flash | `cargo size`, `cargo nm`, profile settings |
| strange data after long work | checking the stack, `flip-link` |
| data must live apart from the program | a section of your own in `memory.x` |
| there is plenty of memory | default settings |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | sections, Flash and RAM, the size of a program |
| [2. Advanced](advanced.en.md) | build profiles, stack overflow, flip-link |
| [3. Expert](expert.en.md) | sections of your own, settings in a separate page, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-embedded 02-toolchain-and-memory level 5` |
| 6. Tests | not created yet — `/learn rust-embedded 02-toolchain-and-memory level 6` |

## Related materials

- [A program without an operating system](../01-no-std/overview.en.md)
- [Operating systems: memory of a process](../../../operating-systems/overview.en.md)
- [Rust without the standard library](../../../rust-systems/modules/11-no-std-and-runtime/overview.en.md)
