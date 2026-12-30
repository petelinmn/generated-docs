---
title: "Exercises: Bit manipulation"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 04b-bit-manipulation
part: 1
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Exercises: Bit manipulation

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Power of two

**Task:** a checking function.

**Expected result:** `True False False`.

<details><summary>Hint</summary>

One set bit.

</details>

<details><summary>Solution</summary>

```python
def is_power_of_two(x: int) -> bool:
    return x > 0 and x & (x - 1) == 0


print(is_power_of_two(64), is_power_of_two(0), is_power_of_two(6))
```

</details>

## 2. 🟡 Permissions

**Task:** describe permissions with `enum.Flag` and check membership.

**Expected result:** `True False`.

<details><summary>Hint</summary>

`Flag` and `auto`.

</details>

<details><summary>Solution</summary>

```python
from enum import Flag, auto


class Permission(Flag):
    READ = auto()
    WRITE = auto()
    DELETE = auto()


role = Permission.READ | Permission.WRITE
print(Permission.WRITE in role, Permission.DELETE in role)
```

</details>

## 3. 🔴 Best basket

**Task:** the largest sum of prices of a set not exceeding the budget, by enumerating masks.

**Expected result:** `1100` for prices `[500, 600, 700]` and budget `1150`.

<details><summary>Hint</summary>

`range(1 << n)`.

</details>

<details><summary>Solution</summary>

```python
def best_basket(prices: list[int], budget: int) -> int:
    best = 0
    for mask in range(1 << len(prices)):
        total = sum(p for i, p in enumerate(prices) if mask >> i & 1)
        if best < total <= budget:
            best = total
    return best


print(best_basket([500, 600, 700], 1150))
```

Good up to n ≈ 20; beyond that use dynamic programming.

</details>
