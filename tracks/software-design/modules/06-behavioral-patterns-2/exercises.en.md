---
title: "Exercises: behavioural patterns, part 2"
lang: en
track: software-design
kind: module
doc: exercises
slug: 06-behavioral-patterns-2
part: 2
tags: [gof,behavioral-patterns,iterator,chain-of-responsibility,mediator,memento,visitor,interpreter]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: behavioural patterns, part 2

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 A Fibonacci generator

**Task:** write an iterable object `Fibonacci(n)` that yields the first `n` Fibonacci numbers.

**Expected result:** for `n = 6` — `0 1 1 2 3 5`.

<details><summary>Hint</summary>

An `__iter__` method as a generator; swap `a, b = b, a + b` in the loop.

</details>

<details><summary>Solution</summary>

```python
class Fibonacci:
    def __init__(self, n):
        self.n = n

    def __iter__(self):
        a, b = 0, 1
        for _ in range(self.n):
            yield a
            a, b = b, a + b

print(*Fibonacci(6))   # 0 1 1 2 3 5
```

</details>

## 2. 🟢 A password check chain

**Task:** implement a chain of checks: length at least 8, contains a digit. The result is the first violation found or `"ok"`.

**Expected result:** `"short"` for `abc`, `"no digit"` for `abcdefgh`, `"ok"` for `abcdefg1`.

<details><summary>Hint</summary>

A list of functions, each returns an error message or `None`.

</details>

<details><summary>Solution</summary>

```python
def length(pw): return "short" if len(pw) < 8 else None
def digit(pw): return "no digit" if not any(c.isdigit() for c in pw) else None

def check(pw, handlers=(length, digit)):
    for h in handlers:
        result = h(pw)
        if result:
            return result
    return "ok"

print(check("abc"), check("abcdefgh"), check("abcdefg1"))   # short no digit ok
```

</details>

## 3. 🟡 Memento for a counter

**Task:** implement a `Counter` with snapshots: `save()` returns an immutable snapshot, `restore(snapshot)` restores the value.

**Expected result:** after `inc`, `inc`, `save`, `inc`, `restore` the value is `2`.

<details><summary>Hint</summary>

`@dataclass(frozen=True)` for the snapshot.

</details>

<details><summary>Solution</summary>

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Snapshot:
    value: int

class Counter:
    def __init__(self): self.value = 0
    def inc(self): self.value += 1
    def save(self): return Snapshot(self.value)
    def restore(self, s): self.value = s.value

c = Counter()
c.inc(); c.inc()
snap = c.save()
c.inc()
c.restore(snap)
print(c.value)   # 2
```

</details>

## 4. 🟡 A mediator for two lists

**Task:** create a mediator that, when a value is chosen in the first list (`Country`), fills the second (`City`) with the matching cities; the components do not know each other.

**Expected result:** after `country.select("NO")` the `city` has `["Oslo", "Bergen"]`.

<details><summary>Hint</summary>

A component calls `mediator.notify(self, event)`; the mediator updates the second component.

</details>

<details><summary>Solution</summary>

```python
class Mediator:
    CITIES = {"NO": ["Oslo", "Bergen"], "IT": ["Rome"]}

    def __init__(self):
        self.city = None

    def notify(self, country_code):
        self.city.items = self.CITIES.get(country_code, [])

class City:
    def __init__(self): self.items = []

class Country:
    def __init__(self, mediator): self.mediator = mediator
    def select(self, code): self.mediator.notify(code)

mediator = Mediator()
mediator.city = City()
country = Country(mediator)
country.select("NO")
print(mediator.city.items)   # ['Oslo', 'Bergen']
```

</details>

## 5. 🔴 A visitor for expressions

**Task:** there are nodes `Num(value)` and `Add(left, right)`. Implement two operations without changing the nodes: evaluating the value and a string form (`"(1 + 2)"`) — with `singledispatch`.

**Expected result:** for `Add(Num(1), Add(Num(2), Num(3)))` — the value `6` and the string `(1 + (2 + 3))`.

<details><summary>Hint</summary>

For each operation a separate function with `@singledispatch` and registrations for `Num` and `Add`.

</details>

<details><summary>Solution</summary>

```python
from dataclasses import dataclass
from functools import singledispatch

@dataclass
class Num:
    value: int

@dataclass
class Add:
    left: object
    right: object

@singledispatch
def evaluate(node): raise TypeError(type(node).__name__)
@evaluate.register
def _(node: Num): return node.value
@evaluate.register
def _(node: Add): return evaluate(node.left) + evaluate(node.right)

@singledispatch
def show(node): raise TypeError(type(node).__name__)
@show.register
def _(node: Num): return str(node.value)
@show.register
def _(node: Add): return f"({show(node.left)} + {show(node.right)})"

tree = Add(Num(1), Add(Num(2), Num(3)))
print(evaluate(tree), show(tree))   # 6 (1 + (2 + 3))
```

</details>
