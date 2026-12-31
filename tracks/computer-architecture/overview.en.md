---
title: "Computer architecture"
lang: en
track: computer-architecture
kind: track
doc: overview
slug: computer-architecture
tags: [computer-science, computer-architecture, cpu, memory-hierarchy]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-28
---

# Computer architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Computer architecture explains what really happens underneath your code: how numbers and text become bits, how a processor executes instructions and why memory access often matters more than the number of operations. This knowledge helps you understand performance, overflows, `float` rounding and concurrency bugs.

**Prerequisites:** basic programming in any language.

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

- [01 · Data representation](modules/01-data-representation/overview.en.md) — number systems, two's complement, IEEE 754, byte order, Unicode and UTF-8
- [02 · Digital logic](modules/02-digital-logic/overview.en.md) — gates, combinational circuits, adder, flip-flops, registers
- [03 · CPU and instruction sets](modules/03-cpu-and-instructions/overview.en.md) — fetch-execute cycle, registers, RISC and CISC, x86-64, ARM64, RISC-V
- [04 · Assembly and function calls](modules/04-assembly-and-calls/overview.en.md) — stack, frames, calling conventions, what branches and loops compile to

### Part 2. Advanced topics

- [05 · Memory hierarchy and caches](modules/05-memory-hierarchy/overview.en.md) — cache lines, associativity, locality, misses, false sharing
- [06 · Pipelining and branch prediction](modules/06-pipelining/overview.en.md) — stages, hazards, predictor, speculative and out-of-order execution
- [07 · Virtual memory and I/O](modules/07-virtual-memory/overview.en.md) — MMU, page tables, TLB, interrupts, DMA

### Part 3. Expert topics

- [08 · Multicore and memory models](modules/08-multicore-and-memory-models/overview.en.md) — cache coherence, reordering, barriers, atomic operations
- [09 · SIMD and GPU](modules/09-simd-and-gpu/overview.en.md) — vector instructions, GPU execution model, when it pays off
- [10 · Performance measurement and hardware vulnerabilities](modules/10-performance-and-security/overview.en.md) — performance counters, profiling, Spectre and Meltdown

## Related tracks

- [Operating systems](../operating-systems/overview.en.md) — the OS manages the processor and memory described here
- [Compilers](../compilers/overview.en.md) — what turns code into instructions
- [Rust](../rust/overview.en.md) — a language where memory layout is explicit
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Observability](../observability/overview.en.md)
- [Unity](../unity/overview.en.md)
- [Rust: systems programming](../rust-systems/overview.en.md)
- [Rust: embedded systems](../rust-embedded/overview.en.md)

## Sources

- [RISC-V specifications](https://riscv.org/specifications/ratified/)
- [Intel 64 and IA-32 manuals](https://www.intel.com/content/www/us/en/developer/articles/technical/intel-sdm.html)
- [Python: floating-point arithmetic](https://docs.python.org/3/tutorial/floatingpoint.html)
