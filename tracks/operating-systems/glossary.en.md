---
title: "Glossary: Operating systems"
lang: en
track: operating-systems
kind: track
doc: glossary
slug: operating-systems
tags: [operating-systems, glossary]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Glossary: Operating systems

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## Kernel

<!-- match: kernel, kernels -->

The privileged part of the OS: it manages the CPU, memory and devices. [More](modules/01-os-structure/basics.en.md)

## System call

<!-- match: system call, system calls, syscall, syscalls -->

The way a program asks the kernel to perform a privileged operation. [More](modules/01-os-structure/basics.en.md)

## Kernel and user mode

<!-- match: kernel mode, user mode -->

Two CPU privilege levels: the kernel can do everything, user code is restricted. [More](modules/01-os-structure/basics.en.md)

## Microkernel

<!-- match: microkernel, monolithic kernel -->

A kernel with a minimum of functions, the rest in user processes; a monolithic kernel contains everything. [More](modules/01-os-structure/basics.en.md)

## Process

<!-- match: ~process, ~processes -->

A running program with its own address space and resources. [More](modules/02-processes-and-threads/basics.en.md)

## Thread

<!-- match: ~thread, ~threads -->

A unit of execution inside a process; the threads of a process share memory. [More](modules/02-processes-and-threads/basics.en.md)

## PCB

<!-- match: =PCB, process control block -->

A kernel structure holding process state: registers, memory, open files. [More](modules/02-processes-and-threads/basics.en.md)

## Context switch

<!-- match: context switch, context switches -->

Saving one thread's state and loading another's; it costs time and cache contents. [More](modules/02-processes-and-threads/basics.en.md)

## fork

<!-- match: `fork`, `fork()`, `exec` -->

Creates a copy of the process; `exec` replaces its program with another. [More](modules/02-processes-and-threads/basics.en.md)

## Scheduler

<!-- match: scheduler, schedulers -->

The OS component that chooses which thread gets the CPU. [More](modules/03-cpu-scheduling/basics.en.md)

## Time slice

<!-- match: time slice, quantum -->

The maximum time a thread runs before being preempted. [More](modules/03-cpu-scheduling/basics.en.md)

## Preemption

<!-- match: preemptive, preemption -->

The scheduler can interrupt a thread at any moment without waiting for it to yield. [More](modules/03-cpu-scheduling/basics.en.md)

## Starvation

<!-- match: starvation -->

A thread never gets a resource because others keep being chosen before it. [More](modules/03-cpu-scheduling/basics.en.md)

## Race condition

<!-- match: race condition, race conditions, data race, data races -->

The result depends on the order of thread execution when accessing shared data non-atomically. [More](modules/04-synchronization/basics.en.md)

## Critical section

<!-- match: critical section, critical sections -->

A code section that must be run by only one thread at a time. [More](modules/04-synchronization/basics.en.md)

## Mutex

<!-- match: mutex, mutexes -->

A lock held by one thread at a time. [More](modules/04-synchronization/basics.en.md)

## Semaphore

<!-- match: semaphore, semaphores -->

A counter that limits how many threads can access a resource at once. [More](modules/04-synchronization/basics.en.md)

## Condition variable

<!-- match: condition variable, condition variables, monitor -->

Lets a thread wait for a condition while releasing the mutex. [More](modules/04-synchronization/basics.en.md)

## Atomic operation

<!-- match: atomic operation, atomic operations, compare-and-swap -->

An operation that cannot be observed half-done; the basis of lock-free algorithms. [More](modules/04-synchronization/basics.en.md)

## Deadlock

<!-- match: deadlock, deadlocks -->

Several threads wait for each other's resources and cannot proceed. [More](modules/05-deadlocks/basics.en.md)

## Coffman conditions

<!-- match: coffman conditions, hold and wait, circular wait -->

Four conditions that must all hold for a deadlock to be possible. [More](modules/05-deadlocks/basics.en.md)

## Banker's algorithm

<!-- match: banker's algorithm -->

Grants a resource only if the system stays in a safe state. [More](modules/05-deadlocks/basics.en.md)

## Fragmentation

<!-- match: fragmentation -->

Free memory is split into small pieces unusable for large requests. [More](modules/06-memory-management/basics.en.md)

## Page

<!-- match: ~page, ~pages -->

A fixed-size block of virtual memory (usually 4 KiB). [More](modules/07-virtual-memory/basics.en.md)

## Page fault

<!-- match: page fault, page faults -->

An exception when accessing a page that is not in RAM. [More](modules/07-virtual-memory/basics.en.md)

## Swapping

<!-- match: swap, swapping, paging -->

Moving pages between RAM and disk. [More](modules/07-virtual-memory/basics.en.md)

## Page replacement

<!-- match: page replacement, lru -->

A rule for choosing which page to evict when memory is full (LRU and others). [More](modules/07-virtual-memory/basics.en.md)

## Thrashing

<!-- match: thrashing -->

The system spends more time paging than doing useful work. [More](modules/07-virtual-memory/basics.en.md)

## File system

<!-- match: file system, file systems, filesystem -->

A way of organising names, data and metadata on a storage device. [More](modules/08-file-systems/basics.en.md)

## Inode

<!-- match: inode, inodes -->

A structure with a file's metadata and pointers to its blocks; the name is stored separately, in a directory. [More](modules/08-file-systems/basics.en.md)

## Journaling

<!-- match: journaling -->

Changes are written to a journal first so the file system stays consistent after a crash. [More](modules/08-file-systems/basics.en.md)

## File descriptor

<!-- match: file descriptor, file descriptors -->

An integer by which a process refers to an open file, socket or pipe. [More](modules/09-io-and-async/basics.en.md)

## Interrupt

<!-- match: interrupt, interrupts -->

A device-to-CPU signal about an event; the kernel runs a handler. [More](modules/09-io-and-async/basics.en.md)

## DMA

<!-- match: =DMA -->

A device moves data into memory directly, without the CPU. [More](modules/09-io-and-async/basics.en.md)

## epoll

<!-- match: epoll, io_uring, `select`, `poll` -->

Kernel interfaces for waiting on many descriptors; the basis of asynchronous I/O. [More](modules/09-io-and-async/basics.en.md)

## Virtualization

<!-- match: virtualization -->

Running several isolated OSes or environments on one set of hardware. [More](modules/10-virtualization/basics.en.md)

## Hypervisor

<!-- match: hypervisor, hypervisors, kvm -->

Software that creates and runs virtual machines. [More](modules/10-virtualization/basics.en.md)

## Container

<!-- match: container, containers, namespaces, cgroups -->

An isolated process that uses the host kernel; isolation comes from namespaces and cgroups. [More](modules/10-virtualization/basics.en.md)

## Access control

<!-- match: access control, acl, aslr -->

Rules about who can do what with files and resources; ASLR randomises memory layout against exploits. [More](modules/11-security/basics.en.md)

## Sandbox

<!-- match: sandbox, sandboxing, seccomp -->

A restricted environment where untrusted code sees only what is permitted. [More](modules/11-security/basics.en.md)
