---
title: "Glossary: Rust: systems programming"
lang: en
track: rust-systems
kind: track
doc: glossary
slug: rust-systems
tags: [rust-systems, glossary]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Glossary: Rust: systems programming

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Raw pointer

<!-- match: raw pointer, raw pointers -->

An address without compiler checks: `*const T` or `*mut T`. [More](modules/02-raw-pointers/basics.en.md)

## UB

<!-- match: UB, undefined behaviour -->

A violation of rules after which nothing is promised about the behaviour of the program. [More](modules/02-raw-pointers/basics.en.md)

## Miri

<!-- match: Miri -->

An executor of Rust programs that finds undefined behaviour. [More](modules/02-raw-pointers/basics.en.md)

## Double free

<!-- match: double free -->

Returning the same memory twice. [More](modules/02-raw-pointers/advanced.en.md)

## Provenance

<!-- match: provenance -->

Knowledge of which piece of memory a pointer may access. [More](modules/02-raw-pointers/expert.en.md)

## Alignment

<!-- match: alignment -->

The number by which the address of a value must be divisible. [More](modules/01-memory-layout/basics.en.md)

## Padding

<!-- match: padding -->

Empty bytes between fields and at the end of a structure for the sake of alignment. [More](modules/01-memory-layout/basics.en.md)

## Niche

<!-- match: niche, niches -->

An impossible value of a type with which Rust marks `None`. [More](modules/01-memory-layout/advanced.en.md)

## Cache line

<!-- match: cache line, cache lines -->

A piece of memory (usually 64 bytes) that a processor loads as a whole. [More](modules/01-memory-layout/expert.en.md)

## Invariant

<!-- match: invariant -->

A condition that holds between any two calls of a type. [More](modules/03-safe-abstractions/basics.en.md)

## Soundness

<!-- match: soundness, sound -->

The property that safe code cannot cause undefined behaviour. [More](modules/03-safe-abstractions/basics.en.md)

## PhantomData

<!-- match: PhantomData -->

A zero-sized field that tells the compiler about ownership or a borrow. [More](modules/03-safe-abstractions/advanced.en.md)

## Variance

<!-- match: variance, covariant, invariant in -->

Whether a type with another lifetime may be put inside a generic one. [More](modules/03-safe-abstractions/expert.en.md)

## FFI

<!-- match: FFI -->

Calling functions written in another language. [More](modules/04-ffi/basics.en.md)

## ABI

<!-- match: ABI -->

An agreement about a binary call: registers, the stack, the layout of types. [More](modules/04-ffi/expert.en.md)

## Opaque type

<!-- match: opaque type -->

A type whose contents are hidden: only a pointer is seen outside. [More](modules/04-ffi/advanced.en.md)

## Aliasing

<!-- match: aliasing -->

Several ways to one place in memory. [More](modules/05-aliasing-and-miri/basics.en.md)

## UnsafeCell

<!-- match: UnsafeCell -->

The only type whose contents may be changed behind a shared reference. [More](modules/05-aliasing-and-miri/basics.en.md)

## Stacked Borrows

<!-- match: Stacked Borrows -->

A model of rules for references: a stack of permissions for every byte. [More](modules/05-aliasing-and-miri/expert.en.md)

## Tree Borrows

<!-- match: Tree Borrows -->

A softer model of rules for references: a tree of the origin of pointers. [More](modules/05-aliasing-and-miri/expert.en.md)

## Atomic

<!-- match: atomic, atomics -->

A number whose operations are indivisible for all threads. [More](modules/06-atomics/basics.en.md)

## Data race

<!-- match: data race -->

Unordered accesses of threads to one place, one of which is a write. [More](modules/06-atomics/basics.en.md)

## Release and Acquire

<!-- match: =Release, =Acquire -->

A pair of orderings: whoever has seen the write sees everything done before it. [More](modules/06-atomics/basics.en.md)

## loom

<!-- match: loom -->

A library that goes through all orders of threads' work. [More](modules/06-atomics/expert.en.md)

## System call

<!-- match: system call, system calls -->

A request of a program to the kernel of the operating system. [More](modules/08-os-interfaces/basics.en.md)

## File descriptor

<!-- match: descriptor, descriptors -->

The number of an open file, socket or pipe in a process. [More](modules/08-os-interfaces/basics.en.md)

## fsync

<!-- match: `fsync`, `sync_all`, `sync_data` -->

A call that waits until the data of a file are on the disk. [More](modules/08-os-interfaces/basics.en.md)

## mmap

<!-- match: `mmap` -->

Mapping of a file into memory: pages are read at a touch. [More](modules/08-os-interfaces/advanced.en.md)

## epoll

<!-- match: epoll, `epoll_wait` -->

A Linux mechanism that reports which of many descriptors are ready. [More](modules/08-os-interfaces/expert.en.md)

## Allocator

<!-- match: allocator, allocators -->

Code that gives memory to a program and takes it back. [More](modules/07-allocators/basics.en.md)

## Arena

<!-- match: arena, arenas -->

A block of memory given out in a row and freed as a whole. [More](modules/07-allocators/advanced.en.md)

## Object pool

<!-- match: pool, slab -->

A set of cells of one size that are used again. [More](modules/07-allocators/advanced.en.md)

## Memory fragmentation

<!-- match: fragmentation -->

There is free memory, but it is split or lost in rounding. [More](modules/07-allocators/expert.en.md)

## black_box

<!-- match: `black_box` -->

A function that keeps the compiler from throwing the measured work away. [More](modules/10-simd-and-performance/basics.en.md)

## SoA

<!-- match: SoA -->

A structure of arrays: each field has an array of its own. [More](modules/10-simd-and-performance/basics.en.md)

## SIMD

<!-- match: SIMD -->

One processor instruction on several numbers at once. [More](modules/10-simd-and-performance/basics.en.md)

## Autovectorisation

<!-- match: autovectorisation -->

The compiler itself turns an ordinary loop into SIMD instructions. [More](modules/10-simd-and-performance/advanced.en.md)

## no_std

<!-- match: `no_std` -->

A crate mode without the standard library: `core` and, if wanted, `alloc` are available. [More](modules/11-no-std-and-runtime/basics.en.md)

## core

<!-- match: `core` -->

The part of the standard library that needs neither an OS nor a heap. [More](modules/11-no-std-and-runtime/basics.en.md)

## Panic handler

<!-- match: panic handler, `panic_handler` -->

The function that a panic calls in a program without `std`. [More](modules/11-no-std-and-runtime/advanced.en.md)

## Entry point

<!-- match: entry point, `_start` -->

The address from which the kernel starts running a program. [More](modules/11-no-std-and-runtime/advanced.en.md)

## Lock-free

<!-- match: lock-free -->

A property of a structure: stopping one thread does not stop the others. [More](modules/09-lock-free/basics.en.md)

## SPSC

<!-- match: SPSC -->

A queue with one writing and one reading thread. [More](modules/09-lock-free/basics.en.md)

## False sharing

<!-- match: false sharing -->

Different data in one cache line, because of which cores hinder each other. [More](modules/09-lock-free/basics.en.md)

## Epochs

<!-- match: epochs -->

A way to free memory when everyone who could see it has left. [More](modules/09-lock-free/advanced.en.md)

## ABA

<!-- match: ABA -->

A value changed and came back, and the comparison did not notice. [More](modules/09-lock-free/expert.en.md)
