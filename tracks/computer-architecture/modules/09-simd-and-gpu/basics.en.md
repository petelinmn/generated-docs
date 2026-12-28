---
title: "SIMD and GPU: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# SIMD and GPU: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CPU and instructions](../03-cpu-and-instructions/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 06](../06-pipelining/basics.en.md) showed how a processor executes many instructions at once in a pipeline; [module 08](../08-multicore-and-memory-models/basics.en.md) — how several cores work in parallel. Here is the third way: one instruction handles many data items at once. By the end of the module the reader can:

- explain what SIMD, lanes and a vector register are;
- compute the gain from vectorisation taking the loop remainder into account;
- understand why a loop bound by memory does not speed up;
- describe how a GPU differs from a processor and what thread divergence is.

## The model: one stamp on a whole row

**SIMD** (single instruction, multiple data) is a processor instruction that applies one operation to several values packed in a wide **vector register**. The analogy: a cashier rings up one item at a time, while a row of cashiers that got one “ring up” command handles four or eight baskets at once. The cells of a vector are called **lanes**: a 128-bit register holds four 32-bit numbers, a 512-bit register holds sixteen. If the array length is not a multiple of the width, the remainder (the “tail”) is processed by a scalar loop or by a mask. The automatic turning of a loop into vector instructions is **vectorisation**; it is done by the compiler, and in Python by libraries such as NumPy that contain vector code inside. A **GPU** (graphics processing unit) develops the same idea: thousands of simple cores grouped into 32 threads (a warp) execute one instruction over different data; the model is called **SIMT** (single instruction, multiple threads).

```mermaid
flowchart LR
  A["a: 1 2 3 4"] --> ADD["one add instruction<br/>4 lanes"]
  B["b: 10 10 10 10"] --> ADD
  ADD --> R["11 12 13 14"]
```

## Preparation

The code fragment needs Python 3.12 or newer. The numbers in the scenario (0.25 ns per instruction, 16 bytes/ns, 32 threads per warp) are illustrative, not measurements of particular hardware.

## Why it matters

Most computation on images, signals and matrices is one operation over many numbers.

## Lanes

A 128-bit register holds four 32-bit numbers; one instruction adds all four pairs.

Adding two arrays of 8 elements: `a` = 0…7, `b` is eight tens.

| Lanes | Add instructions | What one instruction adds |
|---|---|---|
| 1 | 8 | one pair |
| 4 | 2 | four pairs: (0, 10), (1, 10), (2, 10), (3, 10) |

The result is the same in both cases: 10, 11, …, 17.

## The loop tail

The remainder not divisible by the width is handled separately.

| Elements | Width | Vector iterations | Tail processed one by one |
|---|---|---|---|
| 1003 | 8 | 125 | 3 |

## SIMD in an ordinary register

Several bytes in one integer can also be added in parallel if carries are kept inside borders.

```python
def add_bytes(x, y):
    low = 0x7F7F7F7F
    high = 0x80808080
    return ((x & low) + (y & low)) ^ ((x ^ y) & high)       # carries do not cross byte borders

print(hex(add_bytes(0x01FF1020, 0x01010101)))
```

```text
0x2001121
```

## Beginner mistakes

- ❌ Expecting a speedup equal to the width → ✅ memory, the tail and other code intervene.
- ❌ Forgetting the array remainder → ✅ a scalar loop or a mask.
- ❌ Thinking a plain Python loop gets vectorized → ✅ libraries such as NumPy are needed.

## A scenario: what vectorisation gives and what divergent branches cost

Three calculations. The first counts instructions for adding two arrays of 1003 numbers with a register width of 1, 4, 8 and 16 lanes with a scalar loop for the remainder. The second adds the memory limit: the loop time is set by the slower of computation (0.25 ns per instruction) and data transfer (16 bytes/ns; 12 bytes per element: two reads and a write). The third shows what a condition costs in a GPU warp: 32 threads move in lockstep and if they choose different branches, both are executed.

| Width | Instructions | Speedup |
|---|---|---|
| 1 | 1003 | 1.00 |
| 4 | 253 | 3.96 |
| 8 | 128 | 7.84 |
| 16 | 73 | 13.74 |

If an instruction takes 0.25 ns and memory delivers 16 bytes per nanosecond, then 1003 elements of 12 bytes (two reads and a write of 4 bytes) need 752 ns at any width: the program is limited by memory, not by computation.

On a GPU the threads of one group (a warp) run together. Let each of the two branches cost 10 units:

| Threads of a 32-thread group | Branches executed | Cost |
|---|---|---|
| all take the same branch | one | 10 |
| half of them diverge | both, one after the other | 20 |

### Walkthrough

- Width 4 gives a ×3.96 speedup, not ×4: 1003 = 250 · 4 + 3, and the three remaining elements are processed one by one (253 instructions). Width 16 gives ×13.74, not ×16: the remainder of 11 elements (the “tail”) is a noticeable share. The wider the register and the shorter the array, the bigger the loss.
- With the memory limit all three times are 752 ns: computation even without vectors (251 ns) is faster than data arrives from memory. Vectorisation speeds up computation but not the memory bus, so a loop bound by memory gains nothing ([module 05](../05-memory-hierarchy/basics.en.md)).
- In a warp where all threads chose one branch the cost is 10; when half of the threads diverge both branches are executed: 20. A graphics processor gets its speed from thousands of threads executing one instruction and loses it when the threads diverge.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| addition, multiplication, filters over arrays | SIMD or NumPy | a Python loop over elements |
| image and sound processing | SIMD, GPU | single computations with branching |
| big matrices and neural network training | GPU | small data: transfer to the GPU costs more than the computation |
| a loop bound by memory | reduce the data volume, improve locality | widening vectors |
| many conditions in a loop | masks, sorting data | divergent branches inside a warp |

Comparison with analogues: Among ways to get parallelism SIMD is the cheapest: no threads and no synchronisation, but processing must be uniform. Multicore ([module 08](../08-multicore-and-memory-models/basics.en.md)) suits different tasks but needs synchronisation; a GPU gives hundreds of times more lanes but data must be transferred over a bus and special libraries used. In [Rust](../../../rust/overview.en.md) and [Go](../../../golang/overview.en.md) vectorisation is done by the compiler and in [Python](../../../python/overview.en.md) it has to be looked for in libraries; the compiler turns loops into vector instructions in the [compilers track](../../../compilers/overview.en.md). GPU use for models is in the [LLM track](../../../llm/overview.en.md).

## Try it yourself

1. Set `n = 1000` and width 16. What is the speedup and how much of it is the tail?
2. Let memory deliver 64 bytes per nanosecond. At what widths does the loop become bound by computation?
3. Let only one thread take the other branch. What is the cost of the warp?

<details>
<summary>Answers</summary>

1. 1000 = 62 · 16 + 8: 62 vector instructions and 8 scalar, 70 in total, speedup ×14.29. The tail is 8 instructions out of 70, more than 10 % of the time.
2. Memory: 1003 × 12 / 64 ≈ 188 ns. Computation: width 1 — 251 ns (still bound by computation), width 4 — 63 ns, width 16 — 18 ns (bound by memory at 188 ns). Only the loop with width 1 stays bound by computation (251 ns); at widths 4 and 16 the time is 188 ns; vectorisation stops helping as soon as the loop is bound by memory.
3. The cost is 20, as with half the threads diverging: one thread in the other branch is enough for the warp to execute both. Divergence is most expensive when rare threads make the whole warp pay for a whole branch.

</details>

## Summary

- SIMD applies one instruction to several values in a vector register: the number of operations per cycle grows.
- The gain is less than the register width: the loop remainder and other code are not vectorised.
- If a loop is bound by memory, widening the vector does not help.
- Vectorisation is done by a compiler or a library (for example NumPy), not by an ordinary Python loop.
- A GPU executes one instruction over thousands of threads; threads of a warp in different branches pay for both branches.

**Next:** how to measure performance and which processor vulnerabilities appeared because of optimisations is in [module 10](../10-performance-and-security/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Bit operations](../01-data-representation/overview.en.md)

## Sources

- [NumPy: CPU/SIMD Optimizations](https://numpy.org/doc/stable/reference/simd/index.html)
- [.NET: Use SIMD-accelerated types](https://learn.microsoft.com/en-us/dotnet/standard/simd)
