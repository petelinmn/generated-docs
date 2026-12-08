---
title: "Complexity analysis: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 01-complexity-analysis
part: 1
tags: [computer-science, algorithms, complexity, big-o, amortized-analysis]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Complexity analysis: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

### Formal definitions

- `f(n) = O(g(n))`: there exist `c > 0` and `n₀` such that `0 ≤ f(n) ≤ c·g(n)` for all `n ≥ n₀`.
- `f(n) = Ω(g(n))`: the same with `f(n) ≥ c·g(n) ≥ 0`.
- `f(n) = Θ(g(n))`: both `O` and `Ω`.
- `f(n) = o(g(n))`: `f/g → 0` (strictly slower). `ω` is the reverse.

### Model of computation

Bounds are usually given in the RAM model: arithmetic on a machine word and access by address cost `O(1)`. A real machine differs: there are [caches and a memory hierarchy](../../../computer-architecture/overview.en.md), and Python integers are unbounded, so operations on big numbers are not constant.

### How a `list` grows in CPython

CPython grows the list buffer with a headroom of about 1/8 plus a constant, not by doubling. Growth is still geometric, so `append` stays amortized `O(1)`. The exact sizes are an implementation detail.

```python
import sys

items, last, resized_at = [], sys.getsizeof([]), []
for i in range(30):
    items.append(i)
    if sys.getsizeof(items) != last:
        last = sys.getsizeof(items)
        resized_at.append(len(items))
print(resized_at)
```

```text
[1, 5, 9, 17, 25]
```

## Reference

### Properties

| Rule | Example |
|---|---|
| a constant factor is dropped | `O(3n) = O(n)` |
| a sum is the maximum | `O(n² + n log n) = O(n²)` |
| the base of a logarithm does not matter | `O(log₂ n) = O(log₁₀ n)` |
| the base of an exponent matters | `2ⁿ = o(3ⁿ)` |
| powers of a logarithm are below any power of `n` | `log¹⁰⁰ n = o(n^0.01)` |

### Useful sums

| Sum | Order | Where it appears |
|---|---|---|
| `1 + 2 + … + n` | `Θ(n²)` | nested loop up to `i` |
| `1 + 2 + 4 + … + n` | `Θ(n)` | array doubling |
| `n + n/2 + n/3 + … + 1` | `Θ(n log n)` | sieve, loop with step `i` |
| `log 1 + … + log n` | `Θ(n log n)` | `n` insertions into a balanced tree |

### Master theorem

For `T(n) = a·T(n/b) + f(n)`, `a ≥ 1`, `b > 1`, compare `f(n)` with `n^(log_b a)`:

| Case | Condition | Result |
|---|---|---|
| 1 | `f` is polynomially smaller | `Θ(n^(log_b a))` |
| 2 | `f = Θ(n^(log_b a))` | `Θ(n^(log_b a) · log n)` |
| 3 | `f` is polynomially larger and `a·f(n/b) ≤ c·f(n)` for `c < 1` | `Θ(f(n))` |

Examples: binary search `T(n/2) + O(1)` is `O(log n)`; merge sort `2T(n/2) + O(n)` is `O(n log n)`; Karatsuba multiplication `3T(n/2) + O(n)` is `O(n^1.585)`. The theorem does not apply to `T(n−1) + …` or unequal parts.

### Amortized analysis methods

- **Aggregate:** count the cost of the whole series and divide by the number of operations.
- **Accounting:** cheap operations "save up" credit for expensive ones.
- **Potential:** amortized cost = actual cost + change in the structure's potential.

## Gotchas

### Recursive Fibonacci is exponential

```python
calls = 0

def fib(n):
    global calls
    calls += 1
    return n if n < 2 else fib(n - 1) + fib(n - 2)

for n in (10, 20, 30):
    calls = 0
    fib(n)
    print(n, calls)
```

```text
10 177
20 21891
30 2692537
```

The call tree grows as `Θ(φⁿ)`, `φ ≈ 1.618`; the stack depth is only `O(n)`.

### Slices in recursion

```python
copied = 0

def total(items):
    global copied
    if not items:
        return 0
    rest = items[1:]          # copies the tail
    copied += len(rest)
    return items[0] + total(rest)

total(list(range(500)))
print(copied)
```

```text
124750
```

It looks like `O(n)` and is really `O(n²)`. Pass an index instead of a slice.

### Collisions destroy `O(1)`

```python
class Key:
    comparisons = 0

    def __init__(self, value):
        self.value = value

    def __hash__(self):
        return 42                 # every key collides

    def __eq__(self, other):
        Key.comparisons += 1
        return self.value == other.value

for n in (100, 200, 400):
    Key.comparisons = 0
    table = {Key(i): i for i in range(n)}
    print(n, Key.comparisons)
```

```text
100 5039
200 20089
400 80131
```

Doubling the number of keys quadruples the work: building became `O(n²)`.

### A nested loop is not always quadratic

```python
def geometric(n):
    ops, i = 0, 1
    while i < n:
        for _ in range(i):
            ops += 1
        i *= 2
    return ops

print(geometric(1024), geometric(1_000_000))
```

```text
1023 1048575
```

The inner loops form a geometric progression, `Θ(n)` in total.

## Trade-offs and alternatives

- **Memory for time:** hash table, prefix sums, memoization.
- **Preprocessing against queries:** sorting once in `O(n log n)` and searching in `O(log n)` pays off with many queries.
- **Asymptotics against constants:** on short arrays insertion sort beats the "fast" algorithms, so hybrid sorts use it for small runs.
- **Measurements:** a benchmark answers "how much", analysis answers "what happens next".

## Interview questions

**1. How does `O` differ from `Θ`?**

<details><summary>Answer</summary>

`O` is only an upper bound, `Θ` is both upper and lower.

</details>

**2. Is an `O(n)` algorithm always faster than an `O(n²)` one?**

<details><summary>Answer</summary>

No. It is only guaranteed to win for large enough `n`.

</details>

**3. What is amortized `O(1)`?**

<details><summary>Answer</summary>

Any series of `k` operations costs `O(k)`, although a single one may be expensive.

</details>

**4. How does an amortized bound differ from an average one?**

<details><summary>Answer</summary>

Amortized is guaranteed for any sequence. Average relies on an input distribution or randomness.

</details>

**5. What is the complexity of building a binary heap from an array?**

<details><summary>Answer</summary>

`O(n)` when built bottom-up (`heapq.heapify`), not `O(n log n)`: most nodes are near the leaves.

</details>

**6. What is the complexity of `x in a` for `list`, `set`, `dict`?**

<details><summary>Answer</summary>

`list` is `O(n)`; `set` and `dict` (by key) are `O(1)` on average and `O(n)` in the worst case.

</details>

**7. How much memory does recursive `fib(n)` take?**

<details><summary>Answer</summary>

`O(n)`: only one branch is on the stack at a time, although there are exponentially many calls.

</details>

**8. Can a comparison sort be faster than `O(n log n)` in the worst case?**

<details><summary>Answer</summary>

No: it must tell `n!` permutations apart, so the comparison tree is at least `log₂(n!) = Θ(n log n)` high. Non-comparison sorts (counting, radix) get around the bound.

</details>

**9. Loop `for i in 1..n: for j in range(0, n, i)` — what is the complexity?**

<details><summary>Answer</summary>

`Θ(n log n)` — the harmonic series.

</details>

**10. Is primality testing by trial division up to the square root polynomial?**

<details><summary>Answer</summary>

No. It is `O(√N)` in the value `N`, but the input takes `b = log N` bits, so it is `O(2^(b/2))`. Such algorithms are called pseudo-polynomial.

</details>

**11. What is the complexity of concatenating a string in a loop?**

<details><summary>Answer</summary>

If a new string is created each time, `O(n²)` character copies. CPython sometimes extends the string in place, but do not rely on it; use `"".join(parts)`.

</details>

## Cheat sheet

| You see | Think |
|---|---|
| halving | `log n` |
| one pass | `n` |
| sort + pass | `n log n` |
| all pairs | `n²` |
| all subsets | `2ⁿ` |
| all permutations | `n!` |

## Related materials

- [Theory of computation: complexity classes](../../../theory-of-computation/overview.en.md)
- [Computer architecture](../../../computer-architecture/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: Time complexity](https://docs.python.org/3/builtins/time-complexity.html)
- [Python: heapq](https://docs.python.org/3/library/heapq.html)
- [CPython: listobject.c](https://github.com/python/cpython/blob/main/Objects/listobject.c)
- [Python: Programming FAQ, string concatenation](https://docs.python.org/3/faq/programming.html#what-is-the-most-efficient-way-to-concatenate-many-strings-together)
