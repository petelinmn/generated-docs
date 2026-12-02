---
title: "Exercises: code smells and refactoring"
lang: en
track: software-design
kind: module
doc: exercises
slug: 08-code-smells-and-refactoring
part: 2
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: code smells and refactoring

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 Extract a method

**Task:** the function `summary(nums)` computes a sum, an average and formats a string. Split it into three functions, keeping the result.

**Expected result:** `summary([2, 4, 6])` returns `"sum=12 avg=4.0"` before and after.

<details><summary>Hint</summary>

Extract `total(nums)` and `average(nums)`, and leave the formatting in `summary`.

</details>

<details><summary>Solution</summary>

```python
def total(nums): return sum(nums)
def average(nums): return sum(nums) / len(nums)
def summary(nums): return f"sum={total(nums)} avg={average(nums)}"

print(summary([2, 4, 6]))   # sum=12 avg=4.0
```

</details>

## 2. 🟢 A parameter object

**Task:** the functions `area(w, h)`, `perimeter(w, h)` take a pair of sizes. Introduce a `Size` object and pass it.

**Expected result:** for `Size(3, 4)` — area 12, perimeter 14.

<details><summary>Hint</summary>

`@dataclass(frozen=True)` with fields `w` and `h`.

</details>

<details><summary>Solution</summary>

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Size:
    w: float
    h: float

def area(s): return s.w * s.h
def perimeter(s): return 2 * (s.w + s.h)

s = Size(3, 4)
print(area(s), perimeter(s))   # 12 14
```

</details>

## 3. 🟡 Polymorphism instead of `if`

**Task:** replace the function `speak(animal)` with a chain `if animal == "dog" ... elif "cat"` by classes with a shared method `speak()`.

**Expected result:** `Dog().speak()` — `woof`, `Cat().speak()` — `meow`; adding `Cow` does not require editing existing classes.

<details><summary>Hint</summary>

Each branch becomes a class; the list of animals is traversed in a loop.

</details>

<details><summary>Solution</summary>

```python
class Dog:
    def speak(self): return "woof"
class Cat:
    def speak(self): return "meow"
class Cow:
    def speak(self): return "moo"

print([a.speak() for a in (Dog(), Cat(), Cow())])   # ['woof', 'meow', 'moo']
```

</details>

## 4. 🟡 A characterization test

**Task:** the function `shipping(weight)` returned `5` for a weight below 1, `8` below 5 and `12` for the rest. Without reading the code write a test that pins the behaviour on the values `0, 1, 2, 5, 6`, then rewrite the function with a table of thresholds.

**Expected result:** the rewritten version gives the same results on all values.

<details><summary>Hint</summary>

First save the results of the old function in a dictionary, then compare.

</details>

<details><summary>Solution</summary>

```python
def shipping(weight):
    if weight < 1: return 5
    if weight < 5: return 8
    return 12

golden = {w: shipping(w) for w in (0, 1, 2, 5, 6)}

THRESHOLDS = [(1, 5), (5, 8)]
def shipping_new(weight):
    return next((cost for limit, cost in THRESHOLDS if weight < limit), 12)

print(all(shipping_new(w) == golden[w] for w in golden))   # True
```

</details>

## 5. 🔴 Find the changed behaviour

**Task:** the function `evens(n)` (a loop with a `print` inside) was "refactored" into a generator expression. Explain what changed and fix it.

**Expected result:** a description of the difference and a variant that preserves behaviour.

<details><summary>Hint</summary>

When do side effects execute in a generator?

</details>

<details><summary>Solution</summary>

The loop printed immediately on the call, while a generator expression executes nothing until it is iterated, and only once. To preserve behaviour materialize the result (`list(...)`) or keep the loop if the side effects must happen immediately.

</details>
