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
updated: 2026-12-08
---

# SIMD and GPU: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Masks instead of branches

All lanes perform both actions and a mask picks the result.

```python
values = [3, -1, 4, -5]
mask = [v < 0 for v in values]                        # all lanes evaluate the condition
negated = [-v for v in values]                        # all lanes compute the branch
result = [n if m else v for v, n, m in zip(values, negated, mask)]    # blend
print(mask, result)
```

```text
[False, True, False, True] [3, 1, 4, 5]
```

## The GPU model

A kernel program runs for every element; threads are bundled into groups that share an instruction.

```python
def launch(kernel, size, group):
    for start in range(0, size, group):              # groups are independent
        for local in range(group):
            if start + local < size:
                kernel(start + local)                 # every thread runs the same code

data = [1, 2, 3, 4, 5]
out = [0] * len(data)

def square(i):
    out[i] = data[i] ** 2

launch(square, len(data), group=4)
print(out)
```

```text
[1, 4, 9, 16, 25]
```

## Thread divergence

If threads of a group take different branches, the branches run one after another.

```python
def utilization(flags):
    useful = work = 0
    for taken in (True, False):                       # both paths run one after another
        active = [f == taken for f in flags]
        if any(active):
            useful += sum(active)
            work += len(flags)
    return useful / work

print(utilization([True] * 32), utilization([True, False] * 16))
```

```text
1.0 0.5
```

## When to offload

The model's numbers are illustrative, the conclusion general: for small sizes launch and transfer cost more than computing.

```python
def seconds(n, cpu_ns=1.0, gpu_ns=0.01, transfer_ns_per_item=0.5, launch_us=10):
    cpu = n * cpu_ns * 1e-9
    gpu = launch_us * 1e-6 + n * (gpu_ns + transfer_ns_per_item) * 1e-9
    return cpu, gpu

for n in (1_000, 100_000, 10_000_000):
    cpu, gpu = seconds(n)
    print(n, "gpu" if gpu < cpu else "cpu")
```

```text
1000 cpu
100000 gpu
10000000 gpu
```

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
