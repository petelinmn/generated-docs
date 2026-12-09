---
title: "Glossary: Computer architecture"
lang: en
track: computer-architecture
kind: track
doc: glossary
slug: computer-architecture
tags: [computer-architecture, glossary]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Glossary: Computer architecture

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Bit and byte

<!-- match: ~bit, ~bits, ~byte, ~bytes -->

A bit is one binary digit (0 or 1); a byte is eight bits. [More](modules/01-data-representation/basics.en.md)

## Two's complement

<!-- match: two's complement, twos complement -->

A way to write signed integers so that addition and subtraction work the same for positive and negative values. [More](modules/01-data-representation/basics.en.md)

## Endianness

<!-- match: little-endian, big-endian, endianness, little endian, big endian -->

The order in which a multi-byte number's bytes sit in memory: least significant first (little-endian) or most significant first (big-endian). [More](modules/01-data-representation/basics.en.md)

## IEEE 754

<!-- match: ieee 754, ieee-754, floating point, floating-point -->

The floating-point standard: sign, exponent, mantissa; not every decimal fraction is exactly representable. [More](modules/01-data-representation/basics.en.md)

## Logic gate

<!-- match: logic gate, logic gates -->

An element that computes a Boolean function: AND, OR, NOT, NAND, XOR. [More](modules/02-digital-logic/basics.en.md)

## Flip-flop

<!-- match: flip-flop, flip-flops, latch -->

A circuit that stores one bit; registers and memory are built from them. [More](modules/02-digital-logic/basics.en.md)

## Register

<!-- match: ~register, ~registers -->

The fastest memory inside the processor, holding operands and results. [More](modules/03-cpu-and-instructions/basics.en.md)

## ISA

<!-- match: =ISA, instruction set architecture, instruction set -->

The interface between software and the processor: instructions, registers, addressing modes. [More](modules/03-cpu-and-instructions/basics.en.md)

## RISC and CISC

<!-- match: =RISC, =CISC, risc-v -->

RISC uses a small set of simple instructions; CISC a rich set of complex ones, as in x86. [More](modules/03-cpu-and-instructions/basics.en.md)

## Program counter

<!-- match: program counter, instruction pointer, `rip` -->

The register holding the address of the next instruction to execute. [More](modules/03-cpu-and-instructions/basics.en.md)

## Fetch-decode-execute

<!-- match: fetch-decode-execute, instruction cycle -->

The processor fetches an instruction, decodes it, executes it and writes back the result. [More](modules/03-cpu-and-instructions/basics.en.md)

## Assembly

<!-- match: assembly, assembler -->

A text notation for machine instructions. [More](modules/04-assembly-and-calls/basics.en.md)

## Stack frame

<!-- match: stack frame, stack frames, call stack -->

The area of the stack where a function keeps arguments, locals and the return address. [More](modules/04-assembly-and-calls/basics.en.md)

## Calling convention

<!-- match: calling convention, abi -->

The rules for passing arguments, returning values and saving registers between functions. [More](modules/04-assembly-and-calls/basics.en.md)

## Memory hierarchy

<!-- match: memory hierarchy -->

Registers, caches, RAM, disk: the faster the level, the smaller and costlier it is. [More](modules/05-memory-hierarchy/basics.en.md)

## Cache

<!-- match: ~cache, ~caches -->

A small fast memory that keeps copies of recently used data. [More](modules/05-memory-hierarchy/basics.en.md)

## Cache line

<!-- match: cache line, cache lines -->

The smallest unit transferred between cache and memory (usually 64 bytes). [More](modules/05-memory-hierarchy/basics.en.md)

## Locality

<!-- match: locality -->

Programs touch nearby addresses and reuse recent data; caches depend on this. [More](modules/05-memory-hierarchy/basics.en.md)

## Pipeline

<!-- match: pipeline, pipelining -->

Instructions run in overlapping stages, like an assembly line. [More](modules/06-pipelining/basics.en.md)

## Hazard

<!-- match: hazard, hazards, data hazard, control hazard -->

A situation in which the next instruction cannot proceed in the pipeline: a data, structural or control dependency. [More](modules/06-pipelining/basics.en.md)

## Branch prediction

<!-- match: branch prediction, branch predictor -->

Guessing the outcome of a conditional branch so the pipeline does not stall. [More](modules/06-pipelining/basics.en.md)

## Out-of-order execution

<!-- match: out-of-order, superscalar -->

The processor executes independent instructions in a different order but commits results in order. [More](modules/06-pipelining/basics.en.md)

## Virtual memory

<!-- match: virtual memory -->

Each process sees its own address space; the OS and hardware map it onto physical memory. [More](modules/07-virtual-memory/basics.en.md)

## Page table

<!-- match: page table, page tables -->

An OS structure that maps virtual pages to physical frames. [More](modules/07-virtual-memory/basics.en.md)

## TLB

<!-- match: =TLB -->

A cache of address translations that avoids walking the page table on every access. [More](modules/07-virtual-memory/basics.en.md)

## Page fault

<!-- match: page fault, page faults -->

An exception when a page is not in memory; the OS loads it or kills the process. [More](modules/07-virtual-memory/basics.en.md)

## Cache coherence

<!-- match: cache coherence, mesi -->

The guarantee that cores see a consistent value for the same address. [More](modules/08-multicore-and-memory-models/basics.en.md)

## Memory model

<!-- match: memory model, memory barrier, memory ordering -->

The rules for the order in which one thread's writes become visible to others; barriers fix the order explicitly. [More](modules/08-multicore-and-memory-models/basics.en.md)

## False sharing

<!-- match: false sharing -->

Independent variables in one cache line slow each other down on different cores. [More](modules/08-multicore-and-memory-models/basics.en.md)

## SIMD

<!-- match: =SIMD, avx, sse, vector instructions -->

One instruction processes several values at once. [More](modules/09-simd-and-gpu/basics.en.md)

## GPU

<!-- match: =GPU, graphics card -->

A processor with thousands of simple cores for massively parallel computation. [More](modules/09-simd-and-gpu/basics.en.md)

## Amdahl's law

<!-- match: amdahl's law, amdahl -->

Speedup is limited by the fraction of the program that cannot be parallelised. [More](modules/10-performance-and-security/basics.en.md)

## Spectre

<!-- match: spectre, meltdown -->

A class of attacks that use speculative execution to leak data through side channels. [More](modules/10-performance-and-security/basics.en.md)

## Side channel

<!-- match: side channel, side-channel, timing attack -->

Information leakage through timing, cache or power use rather than direct access. [More](modules/10-performance-and-security/basics.en.md)
