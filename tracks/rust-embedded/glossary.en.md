---
title: "Glossary: Rust: embedded systems"
lang: en
track: rust-embedded
kind: track
doc: glossary
slug: rust-embedded
tags: [rust-embedded, glossary]
versions: "Rust 1.101, QEMU 9.2, cortex-m-rt 0.7"
status: draft
updated: 2027-01-01
---

# Glossary: Rust: embedded systems

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## microcontroller

<!-- match: microcontroller, microcontrollers -->

A processor, memory and external devices in one chip. [More](modules/01-no-std/basics.en.md)

## Flash

<!-- match: =Flash -->

Memory that keeps the program without power; written by pages. [More](modules/01-no-std/basics.en.md)

## semihosting

<!-- match: semihosting, `hprintln` -->

Input and output through a debugger or an emulator. [More](modules/01-no-std/basics.en.md)

## panic handler

<!-- match: panic handler, `panic_handler` -->

A function that a program without an OS calls at a panic. [More](modules/01-no-std/basics.en.md)

## vector table

<!-- match: vector table -->

The beginning of Flash: the stack pointer and addresses of handlers. [More](modules/01-no-std/expert.en.md)

## heapless

<!-- match: heapless, `heapless` -->

Collections with a size known when building, without a heap. [More](modules/01-no-std/advanced.en.md)
