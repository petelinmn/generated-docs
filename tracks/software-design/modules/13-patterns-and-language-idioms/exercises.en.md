---
title: "Exercises: patterns and language idioms"
lang: en
track: software-design
kind: module
doc: exercises
slug: 13-patterns-and-language-idioms
part: 3
tags: [design-patterns,idioms,first-class-functions,closure,decorator,iterator,generator,pattern-matching,strategy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: patterns and language idioms

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 A strategy as a function

**Task:** write `apply_all(values, op)` that applies an operation to each element. Pass doubling and "plus one".

**Expected result:** `[2, 4, 6]` and `[2, 3, 4]` for `[1, 2, 3]`.

<details><summary>Hint</summary>

`op` is any function of one argument.

</details>

<details><summary>Solution</summary>

```python
def apply_all(values, op):
    return [op(v) for v in values]

print(apply_all([1, 2, 3], lambda x: x * 2))   # [2, 4, 6]
print(apply_all([1, 2, 3], lambda x: x + 1))   # [2, 3, 4]
```

</details>

## 2. 🟢 A call-counting decorator

**Task:** write a decorator `counted` that counts how many times a function is called and keeps the function's name.

**Expected result:** after two calls `f.calls == 2`, `f.__name__ == "f"`.

<details><summary>Hint</summary>

Keep the counter as an attribute of the wrapper; do not forget `functools.wraps`.

</details>

<details><summary>Solution</summary>

```python
import functools

def counted(fn):
    @functools.wraps(fn)
    def wrapper(*a, **k):
        wrapper.calls += 1
        return fn(*a, **k)
    wrapper.calls = 0
    return wrapper

@counted
def f(): return 1

f(); f()
print(f.calls, f.__name__)   # 2 f
```

</details>

## 3. 🟡 A Visitor through `match`

**Task:** for shapes `Square(side)` and `Triangle(base, height)` write `area` with `match`.

**Expected result:** `Square(3)` → `9`, `Triangle(4, 5)` → `10.0`.

<details><summary>Hint</summary>

Use class patterns: `case Square(side=s)`.

</details>

<details><summary>Solution</summary>

```python
from dataclasses import dataclass

@dataclass
class Square: side: float

@dataclass
class Triangle:
    base: float
    height: float

def area(s):
    match s:
        case Square(side=a): return a * a
        case Triangle(base=b, height=h): return b * h / 2

print(area(Square(3)), area(Triangle(4, 5)))   # 9 10.0
```

</details>

## 4. 🔴 Catch the closure trap

**Task:** create three functions returning 0, 1 and 2 in a loop so that they do not share one variable.

**Expected result:** `[0, 1, 2]`.

<details><summary>Hint</summary>

Bind the value through a default parameter.

</details>

<details><summary>Solution</summary>

```python
fs = [lambda i=i: i for i in range(3)]
print([f() for f in fs])   # [0, 1, 2]
```

</details>
