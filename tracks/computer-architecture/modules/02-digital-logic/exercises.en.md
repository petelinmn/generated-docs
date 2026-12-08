---
title: "Exercises: digital logic"
lang: en
track: computer-architecture
kind: module
doc: exercises
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: digital logic

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 XOR from four NANDs

**Task:** implement XOR using NAND only.

**Expected result:**

```text
[0, 1, 1, 0]
```

<details><summary>Hint</summary>

The first NAND is reused twice.

</details>

<details><summary>Solution</summary>

```python
def NAND(a, b): return 1 - (a & b)

def xor_nand(a, b):
    m = NAND(a, b)
    return NAND(NAND(a, m), NAND(b, m))          # four gates

print([xor_nand(a, b) for a in (0, 1) for b in (0, 1)])
```

```text
[0, 1, 1, 0]
```

The shared intermediate signal saves a gate.

</details>

## 2. 🟡 Comparator

**Task:** compare two unsigned numbers bit by bit.

**Expected result:**

```text
less greater equal
```

<details><summary>Hint</summary>

Start from the top bit.

</details>

<details><summary>Solution</summary>

```python
def compare(a, b, width=8):
    for i in range(width - 1, -1, -1):            # most significant bit decides
        x, y = a >> i & 1, b >> i & 1
        if x != y:
            return "greater" if x else "less"
    return "equal"

print(compare(5, 9), compare(200, 100), compare(7, 7))
```

```text
less greater equal
```

The first difference decides.

</details>

## 3. 🔴 Shift-and-add multiplication

**Task:** multiply using only shifts and addition.

**Expected result:**

```text
143 65025
```

<details><summary>Hint</summary>

Each set bit of the multiplier adds the shifted multiplicand.

</details>

<details><summary>Solution</summary>

```python
def multiply(a, b, width=8):
    result = 0
    for i in range(width):
        if b >> i & 1:
            result += a << i                 # shift and add
    return result

print(multiply(13, 11), multiply(255, 255))
```

```text
143 65025
```

Hardware multipliers add partial products in parallel.

</details>
