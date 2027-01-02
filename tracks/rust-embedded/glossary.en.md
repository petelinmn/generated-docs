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

## I2C

<!-- match: =I2C, `I2c` -->

A bus of two wires: the controller calls devices by addresses. [More](modules/06-timers-and-buses/basics.en.md)

## SPI

<!-- match: =SPI, `SpiDevice`, `SpiBus` -->

A fast bus with a common clock and a separate select wire for every device. [More](modules/06-timers-and-buses/basics.en.md)

## CRC

<!-- match: =CRC -->

A checksum: shows that data were damaged on the way. [More](modules/06-timers-and-buses/basics.en.md)

## timer capture

<!-- match: timer capture, `tasks_capture` -->

A copy of the counter at the moment of an event: durations are measured this way without stopping the count. [More](modules/06-timers-and-buses/expert.en.md)

## defmt

<!-- match: defmt, `defmt` -->

A log for controllers: numbers of messages go over the wire, the texts stay on the computer. [More](modules/07-debugging/basics.en.md)

## HardFault

<!-- match: =HardFault -->

A processor crash: an instruction cannot be run. [More](modules/07-debugging/advanced.en.md)

## RTT

<!-- match: =RTT -->

A buffer in RAM that a debugger reads without stopping the processor. [More](modules/07-debugging/basics.en.md)

## watchdog

<!-- match: watchdog, watchdog timer -->

Restarts the chip if the program has not confirmed for a long time that it works. [More](modules/07-debugging/advanced.en.md)

## probe-rs

<!-- match: probe-rs, `probe-rs` -->

A tool that flashes a chip, runs a program and shows the log. [More](modules/07-debugging/basics.en.md)

## Embassy

<!-- match: =Embassy -->

A set of crates for `async` on controllers: an executor, time, channels, HALs. [More](modules/08-embassy/basics.en.md)

## cooperative multitasking

<!-- match: cooperative multitasking -->

A task gives the processor away by itself; it cannot be taken away. [More](modules/08-embassy/basics.en.md)

## Signal

<!-- match: `Signal` -->

An Embassy cell with one last value and waiting for a new one. [More](modules/08-embassy/advanced.en.md)

## time driver

<!-- match: time driver, time drivers -->

Ties the Embassy clock to a timer of the chip. [More](modules/08-embassy/expert.en.md)

## RTIC

<!-- match: =RTIC -->

A framework for real-time programs: tasks with priorities right on the interrupts of the processor. [More](modules/09-rtic/basics.en.md)

## priority ceiling

<!-- match: priority ceiling -->

The highest priority among the tasks that use a resource. [More](modules/09-rtic/expert.en.md)

## priority inversion

<!-- match: priority inversion -->

An important task waits for an unimportant one preempted by a middle one. [More](modules/09-rtic/expert.en.md)

## RTIC resource

<!-- match: `#[shared]`, `#[local]` -->

Data of tasks: common ones require `lock`, personal ones do not. [More](modules/09-rtic/basics.en.md)

## DMA

<!-- match: =DMA, =EasyDMA -->

A block of a chip that moves data between a device and memory without the processor. [More](modules/10-dma-and-power/basics.en.md)

## half-buffer

<!-- match: half-buffer, half-buffers -->

A half of a circular buffer: the program reads one while DMA writes into the other. [More](modules/10-dma-and-power/advanced.en.md)

## average current

<!-- match: average current -->

The charge per working cycle divided by its length; the life of a battery is counted by it. [More](modules/10-dma-and-power/basics.en.md)

## compiler_fence

<!-- match: `compiler_fence` -->

Forbids the compiler to move memory accesses across this point. [More](modules/10-dma-and-power/expert.en.md)

## bootloader

<!-- match: bootloader, bootloaders -->

A small program that starts first and chooses a version of the firmware. [More](modules/11-testing-and-updates/basics.en.md)

## slot

<!-- match: slot, slots -->

A part of Flash for one whole version of a program. [More](modules/11-testing-and-updates/basics.en.md)

## rollback

<!-- match: rollback -->

A return to the previous version if the new one has not confirmed that it works. [More](modules/11-testing-and-updates/advanced.en.md)

## VTOR

<!-- match: =VTOR -->

A register with the address of the vector table; Cortex-M0 does not have it. [More](modules/11-testing-and-updates/expert.en.md)
