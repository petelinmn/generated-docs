---
title: "Exercises: behavioural patterns, part 1"
lang: en
track: software-design
kind: module
doc: exercises
slug: 05-behavioral-patterns-1
part: 1
tags: [gof,behavioral-patterns,strategy,observer,command,state,template-method]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: behavioural patterns, part 1

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 A discount strategy

**Task:** implement a price calculation with a discount where the discount method is passed as a function: `no_discount`, `percent(10)`, `fixed(5)`.

**Expected result:** for a price of 100 — 100, 90 and 95.

<details><summary>Hint</summary>

`percent` and `fixed` can be functions that return a function.

</details>

<details><summary>Solution</summary>

```python
def no_discount(price): return price
def percent(p): return lambda price: price * (1 - p / 100)
def fixed(amount): return lambda price: price - amount

def final_price(price, discount): return discount(price)

print(final_price(100, no_discount), final_price(100, percent(10)), final_price(100, fixed(5)))   # 100 90.0 95
```

</details>

## 2. 🟢 A simple observer

**Task:** create a `Counter` with an `increment()` method and subscribers that receive the new value. Subscribe two handlers and unsubscribe one.

**Expected result:** after unsubscribing only the remaining handler receives messages.

<details><summary>Hint</summary>

Keep the subscribers in a list; dispatch over a copy of the list.

</details>

<details><summary>Solution</summary>

```python
class Counter:
    def __init__(self):
        self.value, self._subs = 0, []
    def subscribe(self, f): self._subs.append(f)
    def unsubscribe(self, f): self._subs.remove(f)
    def increment(self):
        self.value += 1
        for f in list(self._subs):
            f(self.value)

a = lambda v: print("a", v)
b = lambda v: print("b", v)
counter = Counter()
counter.subscribe(a); counter.subscribe(b)
counter.increment()          # a 1, b 1
counter.unsubscribe(a)
counter.increment()          # b 2
```

</details>

## 3. 🟡 Undo for a text editor

**Task:** implement a command `DeleteLast(doc, n)` that deletes the last `n` characters, with a correct `undo`.

**Expected result:** after `execute` and `undo` the text is restored.

<details><summary>Hint</summary>

Remember the removed fragment in `execute`.

</details>

<details><summary>Solution</summary>

```python
class Doc:
    def __init__(self, text): self.text = text

class DeleteLast:
    def __init__(self, doc, n): self.doc, self.n, self.removed = doc, n, ""
    def execute(self):
        self.removed = self.doc.text[-self.n:]
        self.doc.text = self.doc.text[:-self.n]
    def undo(self):
        self.doc.text += self.removed

doc = Doc("Hello!")
cmd = DeleteLast(doc, 1)
cmd.execute(); print(doc.text)   # Hello
cmd.undo();    print(doc.text)   # Hello!
```

</details>

## 4. 🟡 Traffic light states

**Task:** model a traffic light with three state classes (`Red`, `Green`, `Yellow`), each returning the next state in `next()`.

**Expected result:** the cycle `Red → Green → Yellow → Red`.

<details><summary>Hint</summary>

A state returns the object of the next state.

</details>

<details><summary>Solution</summary>

```python
class Red:
    name = "Red"
    def next(self): return Green()
class Green:
    name = "Green"
    def next(self): return Yellow()
class Yellow:
    name = "Yellow"
    def next(self): return Red()

state, trail = Red(), []
for _ in range(4):
    trail.append(state.name)
    state = state.next()
print(" -> ".join(trail))   # Red -> Green -> Yellow -> Red
```

</details>

## 5. 🔴 Template Method for a report

**Task:** a base class `Report` with a method `build()`: `header()`, `body()`, `footer()`; `footer()` returns `"--"` by default. Write a subclass that overrides only `body()`.

**Expected result:** a string with the header, the body and the default footer.

<details><summary>Hint</summary>

`build()` calls the steps in order; `body()` is abstract.

</details>

<details><summary>Solution</summary>

```python
from abc import ABC, abstractmethod

class Report(ABC):
    def build(self):
        return "\n".join([self.header(), self.body(), self.footer()])
    def header(self): return "# Report"
    @abstractmethod
    def body(self): ...
    def footer(self): return "--"

class SalesReport(Report):
    def body(self): return "sales: 42"

print(SalesReport().build())
```

</details>
