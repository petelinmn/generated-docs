---
title: "Exercises: designing for testability"
lang: en
track: software-design
kind: module
doc: exercises
slug: 14-designing-for-testability
part: 3
tags: [testability,test-double,seam,pure-function,functional-core,dependency-injection,stub,spy,mock]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: designing for testability

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 Replace randomness

**Task:** the function `roll()` returns a random number from 1 to 6. Rewrite it so a test can set the result.

**Expected result:** `roll(lambda: 4)` returns `4`.

<details><summary>Hint</summary>

Pass the generator as a parameter; by default `random.randint`.

</details>

<details><summary>Solution</summary>

```python
import random

def roll(rng=lambda: random.randint(1, 6)):
    return rng()

print(roll(lambda: 4))   # 4
print(1 <= roll() <= 6)  # True
```

</details>

## 2. 🟢 A spy for notifications

**Task:** write a spy for a notifier and check that placing an order sent exactly one notification.

**Expected result:** `spy.calls == ["order 7"]`.

<details><summary>Hint</summary>

The spy keeps a list of calls.

</details>

<details><summary>Solution</summary>

```python
class SpyNotifier:
    def __init__(self): self.calls = []
    def notify(self, text): self.calls.append(text)

def place_order(order_id, notifier):
    notifier.notify(f"order {order_id}")

spy = SpyNotifier()
place_order(7, spy)
print(spy.calls)   # ['order 7']
```

</details>

## 3. 🟡 Extract a pure core

**Task:** a function reads numbers from a string, sums them and prints. Extract a pure function `parse_and_sum(text)` and leave printing in the shell.

**Expected result:** `parse_and_sum("1 2 3")` → `6`.

<details><summary>Hint</summary>

`sum(int(x) for x in text.split())`.

</details>

<details><summary>Solution</summary>

```python
def parse_and_sum(text):
    return sum(int(x) for x in text.split())

# imperative shell
print(parse_and_sum("1 2 3"))   # 6
```

</details>

## 4. 🔴 A fake instead of a mock

**Task:** write an in-memory repository (a fake) and use it to check that a saved user is found by identifier.

**Expected result:** after `save`, `get(1)` returns the saved value.

<details><summary>Hint</summary>

A dictionary inside the class.

</details>

<details><summary>Solution</summary>

```python
class InMemoryUsers:
    def __init__(self): self._data = {}
    def save(self, id, name): self._data[id] = name
    def get(self, id): return self._data.get(id)

repo = InMemoryUsers()
repo.save(1, "Ann")
print(repo.get(1), repo.get(2))   # Ann None
```

</details>
