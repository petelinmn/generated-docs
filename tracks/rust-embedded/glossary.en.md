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

## device register

<!-- match: device register, device registers, registers of devices -->

A cell with a special address: reading and writing it drive a device. [More](modules/03-registers-and-pac/basics.en.md)

## PAC

<!-- match: =PAC, `svd2rust` -->

A crate with names of all registers of a chip, generated from the maker's description. [More](modules/03-registers-and-pac/basics.en.md)

## volatile

<!-- match: volatile, `read_volatile`, `write_volatile` -->

A memory access that the compiler may not throw out or merge. [More](modules/03-registers-and-pac/basics.en.md)

## GPIO

<!-- match: =GPIO -->

General-purpose pins: each can be made an input or an output. [More](modules/03-registers-and-pac/basics.en.md)

## UART

<!-- match: =UART -->

A serial port: bytes along one wire at a given speed. [More](modules/03-registers-and-pac/advanced.en.md)

## linker

<!-- match: linker -->

Collects sections from all libraries and places them at addresses. [More](modules/02-toolchain-and-memory/basics.en.md)

## section

<!-- match: `.data`, `.bss`, `.rodata`, `.text` -->

A part of a program with the same fate: code, constants, changing data. [More](modules/02-toolchain-and-memory/basics.en.md)

## flip-link

<!-- match: flip-link, `flip-link` -->

A wrapper over the linker: it places the stack under the data, and an overflow causes a failure. [More](modules/02-toolchain-and-memory/advanced.en.md)

## .uninit

<!-- match: `.uninit` -->

A region of RAM that the startup code does not clear: it survives a reset. [More](modules/02-toolchain-and-memory/expert.en.md)

## interrupt

<!-- match: interrupt, interrupts -->

A signal of a device at which the processor leaves the current work and calls a handler. [More](modules/05-interrupts/basics.en.md)

## critical section

<!-- match: critical section, critical sections, `critical_section` -->

A part of code during which interrupts are delayed. [More](modules/05-interrupts/basics.en.md)

## wfi

<!-- match: `wfi` -->

An instruction that stops the processor until an interrupt. [More](modules/05-interrupts/basics.en.md)

## NVIC

<!-- match: =NVIC -->

A block of Cortex-M that allows interrupts and compares their priorities. [More](modules/05-interrupts/basics.en.md)

## SPSC

<!-- match: =SPSC, `spsc` -->

A queue with one writer and one reader, works without locks. [More](modules/05-interrupts/advanced.en.md)

## HAL

<!-- match: =HAL, `embedded-hal` -->

A layer that turns registers of a chip into values with clear methods. [More](modules/04-hal-and-gpio/basics.en.md)

## typestate

<!-- match: typestate, typestates, `PhantomData` -->

The mode is written in the type: a forbidden action does not compile. [More](modules/04-hal-and-gpio/expert.en.md)

## pull

<!-- match: pull-up, pull-down -->

A resistor that decides the level of a free pin. [More](modules/04-hal-and-gpio/basics.en.md)

## hysteresis

<!-- match: hysteresis -->

Two limits instead of one: between them the state does not change. [More](modules/04-hal-and-gpio/advanced.en.md)

## bouncing

<!-- match: bouncing, bounces -->

Repeated closing of contacts during one press. [More](modules/04-hal-and-gpio/advanced.en.md)
