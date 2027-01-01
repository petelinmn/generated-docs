---
title: "Rust: embedded systems"
lang: en
track: rust-embedded
kind: track
doc: overview
slug: rust-embedded
tags: [rust, embedded, no-std, microcontrollers]
versions: "Rust 1.101, embedded-hal 1.0, Embassy"
default_level: 4
status: draft
updated: 2027-01-02
---

# Rust: embedded systems

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A track about [Rust](../rust/overview.en.md) programs for microcontrollers: running without an operating system, peripherals, interrupts and async. The first modules target the QEMU emulator; a board is only needed for peripherals.

**Prerequisites:** Rust: modules 01–09, 18.

## How to read the track

Read the modules in order: in each, `basics` first, then `advanced`, `expert`, the quiz and exercises as you wish. The running example is the controller of a warehouse sensor for an online shop.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Toolchain | `rustup`, Rust 1.101, edition 2024 |
| Module code | levels 1–4 without `code/`; examples inside the documents |
| Running an example | `rustup target add thumbv6m-none-eabi`, run in QEMU; for a board, `probe-rs` |

## Roadmap

The default detail level of modules is **4** (theory and self-check, without `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · A program without an OS](modules/01-no-std/overview.en.md) — `no_std`, `no_main`, the panic handler, running in QEMU
- [02 · Toolchain and memory](modules/02-toolchain-and-memory/overview.en.md) — targets, the linker, Flash and RAM
- [03 · Registers and PAC](modules/03-registers-and-pac/overview.en.md) — memory-mapped I/O, volatile, generated crates
- [04 · HAL and GPIO](modules/04-hal-and-gpio/overview.en.md) — `embedded-hal`, pins, delays

### Part 2. Advanced topics

- [05 · Interrupts](modules/05-interrupts/overview.en.md) — vectors, critical sections, shared state
- [06 · Timers and buses](modules/06-timers-and-buses/overview.en.md) — UART, I2C, SPI, sensors
- [07 · Debugging](modules/07-debugging/overview.en.md) — `probe-rs`, `defmt`, analysing faults
- [08 · Async and Embassy](modules/08-embassy/overview.en.md) — the executor, tasks, putting the CPU to sleep

### Part 3. Expert topics

- [09 · RTIC](modules/09-rtic/overview.en.md) — priorities, resources, guarantees
- [10 · DMA and power](modules/10-dma-and-power/overview.en.md) — transfers without the CPU, sleep modes
- [11 · Testing and updates](modules/11-testing-and-updates/overview.en.md) — tests on the host and on a board, the bootloader

## Related tracks

- [Rust](../rust/overview.en.md)
- [Computer architecture](../computer-architecture/overview.en.md)

## Sources

- [The Embedded Rust Book](https://docs.rust-embedded.org/book/)
- [Embassy Book](https://embassy.dev/book/)
