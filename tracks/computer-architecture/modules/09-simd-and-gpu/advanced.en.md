---
title: "SIMD and GPU: advanced"
lang: en
track: computer-architecture
kind: module
doc: advanced
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# SIMD and GPU: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Masks instead of branches

All lanes perform both actions and a mask picks the result.

Negating the negative numbers:

| Step | Lane 0 | Lane 1 | Lane 2 | Lane 3 |
|---|---|---|---|---|
| values | 3 | −1 | 4 | −5 |
| mask "below zero" | no | yes | no | yes |
| negated values | −3 | 1 | −4 | 5 |
| selection by the mask | 3 | 1 | 4 | 5 |

## The GPU model

A kernel program runs for every element; threads are bundled into groups that share an instruction.

```mermaid
flowchart TD
    k["kernel: out[i] = data[i] * data[i]"] --> g1["group 1: threads i = 0, 1, 2, 3"]
    k --> g2["group 2: thread i = 4, the other slots are empty"]
```

`data` = 1, 2, 3, 4, 5 gives 1, 4, 9, 16, 25. The groups are independent of each other.

## Thread divergence

If threads of a group take different branches, the branches run one after another.

| A group of 32 threads | Passes | Share of useful work |
|---|---|---|
| all on one branch | 1 | 100% |
| threads alternate between two branches | 2 | 50% |

## When to offload

The conclusion is general: for small sizes launch and transfer cost more than computing.

Illustrative prices: 1 ns per element on the CPU, 0.01 ns on the GPU, 0.5 ns to transfer an element and 10 µs to launch.

| Elements | CPU | GPU | Cheaper |
|---|---|---|---|
| 1000 | 1 µs | about 10.5 µs | CPU |
| 100,000 | 100 µs | about 61 µs | GPU |
| 10,000,000 | 10 ms | about 5.1 ms | GPU |

## Best practices

- Store data densely and field by field.
- Use existing libraries first.
- Minimize transfers between CPU and GPU.

## Common mistakes

- ❌ Copying to the GPU at every step → ✅ keep data there.
- ❌ Dependencies between adjacent iterations → ✅ reformulate the algorithm.

## Comparison with other tracks

Threads give task parallelism, SIMD and GPUs data parallelism; they are combined.

## Related materials

- Next: [expert theory](expert.en.md)
- [Multicore](../08-multicore-and-memory-models/overview.en.md)

## Sources

- [NVIDIA: CUDA C++ Programming Guide](https://docs.nvidia.com/cuda/cuda-c-programming-guide/index.html)
- [NumPy: Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
