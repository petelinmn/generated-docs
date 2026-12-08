---
title: "Complexity analysis: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 01-complexity-analysis
part: 1
tags: [computer-science, algorithms, complexity, big-o, amortized-analysis]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Complexity analysis: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## O, Ω and Θ

| Notation | Meaning | Analogy |
|---|---|---|
| `f = O(g)` | grows no faster than `g` | `≤` |
| `f = Ω(g)` | grows no slower than `g` | `≥` |
| `f = Θ(g)` | grows like `g` | `=` |

Linear search is formally both `O(n)` and `O(n²)`: an upper bound may be loose. In conversation `O` usually means the tightest known bound, that is, `Θ` in meaning.

## Best, average and worst case

These are not synonyms for `Ω`, `Θ`, `O`. The case chooses *which inputs* to consider, the notation *how to bound* the resulting function.

| Operation | Average | Worst |
|---|---|---|
| lookup in `dict` / `set` | `O(1)` | `O(n)` |
| quicksort with a random pivot | `O(n log n)` | `O(n²)` |
| Python's sort (`sorted`) | `O(n log n)` | `O(n log n)` |
| linear search | `Θ(n)` | `Θ(n)` |

"Average" always assumes a distribution of inputs or randomness inside the algorithm. Without that assumption the bound is meaningless.

## Amortized analysis

`list.append` sometimes copies the whole array into a new, larger one. But if capacity grows by a constant factor, copies are rare:

```python
def copies(n):
    capacity, size, copied = 1, 0, 0
    for _ in range(n):
        if size == capacity:
            copied += size      # move everything to the new block
            capacity *= 2
        size += 1
    return copied

for n in (10, 1000, 1_000_000):
    print(n, copies(n))
```

```text
10 15
1000 1023
1000000 1048575
```

There are fewer than `2n` copies in total, so each insertion costs a constant on average — **amortized** `O(1)`. A single insertion can still cost `O(n)`. No probability is involved: the bound holds for any series of insertions.

If capacity grows by a constant amount instead, the work is quadratic:

```python
def copies_add(n, step=10):
    capacity, size, copied = step, 0, 0
    for _ in range(n):
        if size == capacity:
            copied += size
            capacity += step
        size += 1
    return copied

for n in (1000, 10_000, 100_000):
    print(n, copies_add(n))
```

```text
1000 49500
10000 4995000
100000 499950000
```

## Memory

You usually count **extra** memory, beyond the input. It includes the call stack: recursion of depth `n` takes `O(n)` even if it creates no structures.

```python
import tracemalloc

def peak_kib(func):
    tracemalloc.start()
    func()
    peak = tracemalloc.get_traced_memory()[1]
    tracemalloc.stop()
    return peak // 1024

print(peak_kib(lambda: sum([i * i for i in range(1_000_000)])) > 30_000)
print(peak_kib(lambda: sum(i * i for i in range(1_000_000))) < 100)
```

```text
True
True
```

The list takes `O(n)` memory, the generator `O(1)`; both take `O(n)` time.

## Hidden cost of operations

| Code on a `list` of length n | Complexity |
|---|---|
| `a[i]`, `len(a)`, `a.append(x)`, `a.pop()` | `O(1)` (amortized for `append` and `pop`) |
| `x in a`, `a.index(x)`, `a.count(x)` | `O(n)` |
| `a.insert(0, x)`, `a.pop(0)` | `O(n)` |
| `a[i:j]` | `O(j − i)` |
| `a + b` | `O(len(a) + len(b))` |
| `sorted(a)` | `O(n log n)` |

## Best practices

- Say what `n` is and which case the bound is for.
- Estimate the order first, then measure: a profiler shows the constants.
- Budget roughly: about 10⁸ simple operations per second for compiled code and far fewer for pure Python — a rough guide, not a guarantee.

## Common mistakes

- ❌ "Average case is `O(1)`, so it is always fast" → ✅ for untrusted input consider the worst case.
- ❌ Mixing up amortized and probabilistic → ✅ these are different guarantees.
- ❌ Forgetting the cost of comparison and hashing → ✅ for strings of length `L` they cost `O(L)`.

## Comparison with other tracks

C# has the same bounds: `List<T>.Add` is amortized `O(1)`, `Dictionary<TKey, TValue>` is `O(1)` on average, `Contains` on a list is `O(n)`. See [.NET collections](../../../csharp/modules/06-collections-and-generics/overview.en.md).

## Related materials

- Next: [expert theory](expert.en.md)
- [Python performance](../../../python/modules/18-performance/overview.en.md)

## Sources

- [Python: Time complexity](https://docs.python.org/3/builtins/time-complexity.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
