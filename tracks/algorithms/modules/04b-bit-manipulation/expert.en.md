---
title: "Bit manipulation: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 04b-bit-manipulation
part: 1
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Bit manipulation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood: negative numbers

Python behaves as if a negative number in two's complement had infinitely many ones on the left.

```python
print(~5, -5 >> 1, 5 >> 1, -1 & 0xFF, 1 << 70)
```

```text
-6 -3 2 255 1180591620717411303424
```

`~x == -x - 1`; a right shift rounds down; there is no overflow. To get the behaviour of a 32-bit signed integer:

```python
def to_signed32(x: int) -> int:
    x &= 0xFFFFFFFF
    return x - (1 << 32) if x >> 31 else x


print(to_signed32(0xFFFFFFFF), to_signed32(1 << 31), to_signed32((2**31 - 1) + 1))
```

```text
-1 -2147483648 -2147483648
```

## Operator precedence

```python
print(1 & 2 == 0, (1 & 2) == 0, 1 + 1 << 2)
```

```text
True True 8
```

In Python `&` binds tighter than comparison, in C and JavaScript looser, and there `x & m == 0` means something else. Addition binds tighter than a shift: `1 + 1 << 2` is `(1 + 1) << 2`.

## DP over masks

```python
def assign(cost: list[list[int]]) -> int:
    n = len(cost)
    best = [float("inf")] * (1 << n)
    best[0] = 0
    for mask in range(1 << n):
        worker = mask.bit_count()
        for job in range(n):
            if not mask >> job & 1 and worker < n:
                nxt = mask | 1 << job
                best[nxt] = min(best[nxt], best[mask] + cost[worker][job])
    return best[-1]


print(assign([[9, 2, 7], [6, 4, 3], [5, 8, 1]]))
```

```text
9
```

The mask is the taken jobs, the number of ones is the index of the next worker. O(2ⁿ·n) instead of O(n!).

## Reference

| Expression | Meaning |
|---|---|
| `x >> i & 1` | bit i |
| `x \| 1 << i` | set |
| `x & ~(1 << i)` | clear |
| `x ^ 1 << i` | toggle |
| `x & -x` | lowest set bit |
| `x & (x - 1)` | without the lowest |
| `(1 << n) - 1` | n ones |
| `x.bit_count()` | number of ones |
| `x.bit_length()` | length without leading zeros |

## Gotchas

- `-1 >> 100` stays `-1`.
- `bin(-5)` gives `-0b101`, not two's complement.
- Counting bits with `bin(x).count("1")` counts the absolute value for negatives.

## Trade-offs and alternatives

Masks are fast and compact but read badly and index badly in databases. `set` and `enum.Flag` are more expressive; `bytearray` and special libraries suit large bit arrays.

## Interview questions

**1. Is it a power of two?**

<details><summary>Answer</summary>

`x > 0 and x & (x - 1) == 0`.

</details>

**2. How do you find the single number?**

<details><summary>Answer</summary>

XOR of all.

</details>

**3. What is two's complement?**

<details><summary>Answer</summary>

`-x = ~x + 1`.

</details>

**4. What is `~7`?**

<details><summary>Answer</summary>

`-8`.

</details>

**5. How many subsets do 10 elements have?**

<details><summary>Answer</summary>

1024.

</details>

**6. How do you count ones?**

<details><summary>Answer</summary>

`bit_count` or clearing the lowest bit in a loop.

</details>

**7. Complexity of enumerating all submasks of all masks?**

<details><summary>Answer</summary>

O(3ⁿ).

</details>

**8. Why is the precedence of `&` dangerous?**

<details><summary>Answer</summary>

In C and JS it is below comparison.

</details>

**9. What does `x & -x` do?**

<details><summary>Answer</summary>

Isolates the lowest bit.

</details>

**10. When does a mask not fit?**

<details><summary>Answer</summary>

When there are many elements or the values are arbitrary.

</details>

## Cheat sheet

- `1 << i` is a mask.
- `& | ^ ~`.
- Always parentheses.

## Related materials

- [Dynamic programming](../11-dynamic-programming/expert.en.md)

## Sources

- [Python: operator precedence](https://docs.python.org/3/reference/expressions.html#operator-precedence)
