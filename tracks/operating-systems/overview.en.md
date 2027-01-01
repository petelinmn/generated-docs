---
title: "Operating systems"
lang: en
track: operating-systems
kind: track
doc: overview
slug: operating-systems
tags: [computer-science, operating-systems, processes, virtual-memory]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-28
---

# Operating systems

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An operating system shares the processor, memory and devices between programs and isolates them from each other. This track covers the principles: processes and threads, scheduling, synchronization, virtual memory and file systems. Hands-on work with a specific system lives in the [Linux](../linux/overview.en.md) track; here the question is why things are built this way.

**Prerequisites:** basic programming; the first modules of [computer architecture](../computer-architecture/overview.en.md) help.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Language of the examples | Python 3.12+ |
| Project manager | [uv](https://docs.astral.sh/uv/) |
| Module code | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Run all module tests | `uv run pytest` inside `code/` |
| Run one example | `uv run python examples/ex01_name.py` |

## Roadmap

Default module detail level: **4** (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · What an operating system does](modules/01-os-structure/overview.en.md) — kernel and user space, system calls, monolithic kernel and microkernel
- [02 · Processes and threads](modules/02-processes-and-threads/overview.en.md) — address space, fork and exec, context switch, green threads
- [03 · CPU scheduling](modules/03-cpu-scheduling/overview.en.md) — FCFS, SJF, round-robin, priorities, MLFQ, the Linux scheduler
- [04 · Synchronization](modules/04-synchronization/overview.en.md) — races, mutexes, semaphores, condition variables, producer-consumer

### Part 2. Advanced topics

- [05 · Deadlocks](modules/05-deadlocks/overview.en.md) — Coffman conditions, prevention, detection, banker's algorithm
- [06 · Memory management](modules/06-memory-management/overview.en.md) — segmentation, paging, fragmentation, allocators
- [07 · Virtual memory](modules/07-virtual-memory/overview.en.md) — demand paging, page replacement, thrashing, copy-on-write, mmap
- [08 · File systems](modules/08-file-systems/overview.en.md) — inodes, directories, journaling, page cache, fsync

### Part 3. Expert topics

- [09 · I/O and asynchrony](modules/09-io-and-async/overview.en.md) — blocking and non-blocking I/O, epoll, io_uring, IOCP
- [10 · Virtualization and containers](modules/10-virtualization/overview.en.md) — hypervisors, hardware support, namespaces and cgroups
- [11 · OS protection and security](modules/11-security/overview.en.md) — access control models, privileges, isolation, memory protection

## Related tracks

- [Linux](../linux/overview.en.md) — practice on a specific operating system
- [Docker](../docker/overview.en.md) — containers are built on kernel mechanisms
- [Computer architecture](../computer-architecture/overview.en.md) — the hardware basis: interrupts, MMU, atomics
- [Database internals](../databases-internals/overview.en.md) — pages, WAL, MVCC, replication and sharding from the inside
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Unity](../unity/overview.en.md)
- [.NET internals](../dotnet-internals/overview.en.md)
- [Go: concurrency](../go-concurrency/overview.en.md)
- [Rust: systems programming](../rust-systems/overview.en.md)
- [07 · Processes and signals (Rust CLI)](../rust-cli/modules/07-processes-and-signals/overview.en.md)

## Sources

- [Operating Systems: Three Easy Pieces](https://pages.cs.wisc.edu/~remzi/OSTEP/)
- [sched(7)](https://man7.org/linux/man-pages/man7/sched.7.html)
- [Linux kernel: memory management](https://docs.kernel.org/mm/index.html)
