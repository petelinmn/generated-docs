---
title: "Exercises: 02 · Toolchain and memory"
lang: en
track: rust-embedded
kind: module
doc: exercises
slug: 02-toolchain-and-memory
part: 1
tags: [rust, embedded, linker, memory-layout, stack-overflow]
versions: "Rust 1.101, cortex-m-rt 0.7, flip-link 0.1, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Exercises: 02 · Toolchain and memory

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Settings without a new build

**Task:** in the ready file of the program from the expert part change the limit to 300 and the version to 2. Do not touch the source code.

<details>
<summary>Hint</summary>


`rust-objcopy --update-section`, numbers go with the lowest byte first.


</details>

<details>
<summary>Solution</summary>


```bash
cp target/thumbv6m-none-eabi/release/sections new.elf
printf '\x02\x00\x00\x00\x2c\x01\x00\x00' > settings.bin
rust-objcopy --update-section .config=settings.bin new.elf
qemu-system-arm -machine microbit -nographic -semihosting-config enable=on,target=native -kernel new.elf
```

```text
restarts: 0, limit: 300 (version 2)
restarts: 1, limit: 300 (version 2)
restarts: 2, limit: 300 (version 2)
```

`2c 01 00 00` is 300. At a factory a page with the number and the calibration of every device is prepared the same way: the program is the same for all.


</details>

## 2. Count the memory

**Task:** a program has these static data: `[u8; 2048]` of zeros, an unchanging table `[u32; 300]`, an `AtomicU32` with the number 5, `[AtomicU16; 100]` with the number 1. How many bytes of Flash and RAM do they take?

<details>
<summary>Hint</summary>


Sort them by sections.


</details>

<details>
<summary>Solution</summary>

| Data | Section | Flash | RAM |
|---|---|---|---|
| 2048 zeros | `.bss` | 0 | 2048 |
| the table | `.rodata` | 1200 | 0 |
| the counter 5 | `.data` | 4 | 4 |
| a hundred ones | `.data` | 200 | 200 |

In total 1404 bytes of Flash and 2252 bytes of RAM, not counting alignment.

</details>

## 3. Not enough Flash

**Task:** a program takes 270 KB out of 256. Make a list of steps from cheap to expensive.

<details>
<summary>Hint</summary>


First measure, then the settings, then the code.


</details>

<details>
<summary>Solution</summary>

1. Check that `release` is being built, not `debug`.
2. Turn on `opt-level = "s"`, `lto = true`, `codegen-units = 1`; compare with `"z"`.
3. Look at `cargo nm --size-sort`: tables, `f32`/`f64`, formatting of strings.
4. Replace printing through `core::fmt` with `defmt`, fractions with whole numbers.
5. Remove multiplying of generic functions: a thin generic wrapper with an ordinary function inside.
6. Take a chip with more memory: for a small batch it is cheaper than a week of work.

</details>
