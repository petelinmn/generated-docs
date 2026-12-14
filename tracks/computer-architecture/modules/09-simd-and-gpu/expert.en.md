---
title: "SIMD and GPU: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# SIMD and GPU: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**SIMT.** NVIDIA executes threads in groups of 32 (warps), AMD in 32 or 64 (wavefronts). A GPU hides memory latency by switching between groups rather than by prediction.

A **tree reduction** turns `n` sequential additions into `log n` parallel steps.

```python
def parallel_sum(values):
    steps = 0
    while len(values) > 1:
        values = [sum(values[i:i + 2]) for i in range(0, len(values), 2)]    # independent pairs
        steps += 1
    return values[0], steps

print(parallel_sum(list(range(1024))))
```

```text
(523776, 10)
```

## Reference

| Instruction set | Width | Where |
|---|---|---|
| SSE2 | 128 bits | baseline of x86-64 |
| AVX2 | 256 bits | most current x86 |
| AVX-512 | 512 bits | some server and desktop x86 |
| NEON | 128 bits | ARM64 |
| SVE | 128–2048 bits in steps of 128 | some ARM servers |

| | CPU | GPU |
|---|---|---|
| cores | few complex ones | thousands of simple execution units |
| goal | low latency | high throughput |
| branches | predicted | costly divergence |
| memory | large, cached | its own, high bandwidth |

## Gotchas

### A chained dependency

```python
def add_prefix(a, width):
    a = a[:]
    for i in range(0, len(a) - 1, width):
        chunk = a[i:i + width]                         # all lanes read before anyone writes
        for j, v in enumerate(chunk):
            if i + j + 1 < len(a):
                a[i + j + 1] += v
    return a

print(add_prefix([1, 1, 1, 1, 1], 1))
print(add_prefix([1, 1, 1, 1, 1], 4))
```

```text
[1, 2, 3, 4, 5]
[1, 2, 2, 2, 2]
```

Vector execution reads old values and gives a different answer — so a compiler will not vectorize such a loop.

### Summation order

```python
xs = [1e16, 1.0, -1e16, 1.0]
sequential = 0.0
for x in xs:
    sequential += x
lanes = [0.0, 0.0]
for i, x in enumerate(xs):
    lanes[i % 2] += x
print(sequential, lanes[0] + lanes[1])
```

```text
1.0 2.0
```

Two lanes add in a different order and get a different result.

### Single precision

```python
import struct

def f32(x):
    return struct.unpack("f", struct.pack("f", x))[0]       # round to single precision

total = 0.0
for _ in range(100_000):
    total = f32(total + f32(0.1))
print(round(total, 2), round(sum([0.1] * 100_000), 2))
```

```text
9998.56 10000.0
```

### Frequency reduction

On some processors heavy use of wide vectors lowers the clock, so the gain is smaller than expected.

## Trade-offs and alternatives

- **Intrinsics or auto-vectorization:** the former give control but are not portable.
- **Precision or speed:** `float32` and `float16` pack data two to four times denser, losing digits.
- **GPU or CPU:** depends on volume, branching and transfer cost.

## Interview questions

**1. What is SIMD?**

<details><summary>Answer</summary>

Single instruction, multiple data.

</details>

**2. How many float32 fit in an AVX2 register?**

<details><summary>Answer</summary>

8\.

</details>

**3. What prevents auto-vectorization?**

<details><summary>Answer</summary>

Dependencies, possible array aliasing, function calls, complex loop exits.

</details>

**4. What is GPU divergence?**

<details><summary>Answer</summary>

Threads of a group take different paths, which run in turn.

</details>

**5. Why do matrix products suit GPUs?**

<details><summary>Answer</summary>

Many independent identical operations per unit of data moved.

</details>

**6. What is a reduction?**

<details><summary>Answer</summary>

Folding an array into one value with an associative operation.

</details>

**7. SoA or AoS for SIMD?**

<details><summary>Answer</summary>

Struct of arrays: values of a field are contiguous.

</details>

**8. How do you check instruction set support?**

<details><summary>Answer</summary>

Query CPU features at run time.

</details>

**9. What does NumPy give?**

<details><summary>Answer</summary>

Array operations in compiled code, partly vectorized.

</details>

**10. Why is a small GPU job slower?**

<details><summary>Answer</summary>

Launch and copy cost more than the computation.

</details>

## Cheat sheet

| Task trait | Use |
|---|---|
| little data, branches | CPU, scalar |
| large uniform array | SIMD |
| huge matrices | GPU |
| independent distinct tasks | threads |

## Related materials

- [Neural networks and LLMs](../../../llm/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [NVIDIA: CUDA C++ Programming Guide](https://docs.nvidia.com/cuda/cuda-c-programming-guide/index.html)
- [.NET: Use SIMD-accelerated types](https://learn.microsoft.com/en-us/dotnet/standard/simd)
- [Linux kernel: Scalable Vector Extension on AArch64](https://docs.kernel.org/arch/arm64/sve.html)
