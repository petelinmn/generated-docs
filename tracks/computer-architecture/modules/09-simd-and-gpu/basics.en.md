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
updated: 2026-12-24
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

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries. All numbers are model parameters (0.25 ns per instruction, 16 bytes/ns, 32 threads per warp), not measurements of particular hardware.

## Why it matters

Most computation on images, signals and matrices is one operation over many numbers.

## Lanes

A 128-bit register holds four 32-bit numbers; one instruction adds all four pairs. Below is a model counting instructions.

```python
def simd_add(a, b, width=4):
    result, instructions = [], 0
    for i in range(0, len(a), width):
        result += [x + y for x, y in zip(a[i:i + width], b[i:i + width])]   # one instruction, many lanes
        instructions += 1
    return result, instructions

a, b = list(range(8)), [10] * 8
print(simd_add(a, b, 1)[1], simd_add(a, b, 4)[1], simd_add(a, b, 4)[0])
```

```text
8 2 [10, 11, 12, 13, 14, 15, 16, 17]
```

## The loop tail

The remainder not divisible by the width is handled separately.

```python
def plan(n, width):
    return {"vector_iterations": n // width, "scalar_tail": n % width}

print(plan(1003, 8))
```

```text
{'vector_iterations': 125, 'scalar_tail': 3}
```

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

Three models. The first counts instructions for adding two arrays of 1003 numbers with a register width of 1, 4, 8 and 16 lanes with a scalar loop for the remainder. The second adds the memory limit: the loop time is set by the slower of computation (0.25 ns per instruction) and data transfer (16 bytes/ns; 12 bytes per element: two reads and a write). The third shows what a condition costs in a GPU warp: 32 threads move in lockstep and if they choose different branches, both are executed.

`app.py`:

```python
def simd_cost(n, width):
    """Instructions to add two arrays of n numbers with `width` lanes plus a scalar tail."""
    return n // width + n % width

n = 1003
for width in (1, 4, 8, 16):
    cost = simd_cost(n, width)
    print(f"width {width:2}: {cost:4} instructions, speedup x{n / cost:.2f}")

def time_ns(n, width, lane_ns=0.25, bytes_per_ns=16):
    """A loop is limited by the slower of compute and memory traffic."""
    compute = simd_cost(n, width) * lane_ns
    memory = n * 12 / bytes_per_ns          # read 2 x 4 bytes, write 4 bytes
    return max(compute, memory)

for width in (1, 4, 16):
    print(f"memory-bound model, width {width:2}: {time_ns(n, width):.0f} ns")

def warp_cost(conditions, then_cost=10, else_cost=10):
    """SIMT: threads of a warp run in lockstep; a divergent branch runs both paths."""
    cost = 0
    if any(conditions):
        cost += then_cost
    if not all(conditions):
        cost += else_cost
    return cost

uniform = [True] * 32
divergent = [i % 2 == 0 for i in range(32)]
print("warp, all threads take the same branch:", warp_cost(uniform))
print("warp, half the threads diverge:        ", warp_cost(divergent))
```

```text
width  1: 1003 instructions, speedup x1.00
width  4:  253 instructions, speedup x3.96
width  8:  128 instructions, speedup x7.84
width 16:   73 instructions, speedup x13.74
memory-bound model, width  1: 752 ns
memory-bound model, width  4: 752 ns
memory-bound model, width 16: 752 ns
warp, all threads take the same branch: 10
warp, half the threads diverge:         20
```

### Walkthrough

- Width 4 gives a ×3.96 speedup, not ×4: 1003 = 250 · 4 + 3, and the three remaining elements are processed one by one (253 instructions). Width 16 gives ×13.74, not ×16: the remainder of 11 elements (the “tail”) is a noticeable share. The wider the register and the shorter the array, the bigger the loss.
- In the memory-limited model all three times are 752 ns: computation even without vectors (251 ns) is faster than data arrives from memory. Vectorisation speeds up computation but not the memory bus, so a loop bound by memory gains nothing ([module 05](../05-memory-hierarchy/basics.en.md)).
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
2. Raise `bytes_per_ns` to 64. At what widths does the loop become bound by computation?
3. Make `divergent` such that only one thread takes the other branch. What is the cost of the warp?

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
