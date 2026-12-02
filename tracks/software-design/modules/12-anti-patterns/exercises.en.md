---
title: "Exercises: anti-patterns"
lang: en
track: software-design
kind: module
doc: exercises
slug: 12-anti-patterns
part: 3
tags: [anti-pattern,god-object,anemic-model,service-locator,golden-hammer,over-engineering,inheritance,exception-handling]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: anti-patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 Find the swallowed exception

**Task:** the function `read_int(s)` returns `0` on any error. Rewrite it so that `"abc"` raises `ValueError` and `"0"` returns `0`.

**Expected result:** `read_int("0")` → `0`, `read_int("abc")` → an error.

<details><summary>Hint</summary>

Remove `except Exception: return 0`.

</details>

<details><summary>Solution</summary>

```python
def read_int(s):
    return int(s)       # let ValueError propagate: it is the honest signal

print(read_int("0"))    # 0
try:
    read_int("abc")
except ValueError as e:
    print(e)            # invalid literal for int() with base 10: 'abc'
```

</details>

## 2. 🟢 Replace inheritance with composition

**Task:** the class `Queue(list)` provides `push` and `pop_front`. Rewrite it so that only these operations and `len` are visible outside.

**Expected result:** the new queue has no `insert` method.

<details><summary>Hint</summary>

Keep the list in a field and implement `__len__`.

</details>

<details><summary>Solution</summary>

```python
class Queue:
    def __init__(self): self._items = []
    def __len__(self): return len(self._items)
    def push(self, x): self._items.append(x)
    def pop_front(self): return self._items.pop(0)

q = Queue()
q.push(1); q.push(2)
print(q.pop_front(), len(q), hasattr(q, "insert"))   # 1 1 False
```

</details>

## 3. 🟡 Move the rule into the entity

**Task:** `Wallet` is a set of fields, and `WalletService.spend(wallet, amount)` checks the balance. Make it impossible to write an invalid spend bypassing the method.

**Expected result:** `spend(50)` with a balance of 10 raises an error, the balance stays 10.

<details><summary>Hint</summary>

Close the field and give `Wallet` itself a `spend` method.

</details>

<details><summary>Solution</summary>

```python
class Wallet:
    def __init__(self, balance): self._balance = balance
    @property
    def balance(self): return self._balance
    def spend(self, amount):
        if amount > self._balance:
            raise ValueError("insufficient funds")
        self._balance -= amount

w = Wallet(10)
try:
    w.spend(50)
except ValueError as e:
    print(e, w.balance)   # insufficient funds 10
```

</details>

## 4. 🔴 Split a God Object

**Task:** `ReportManager` computes a total, saves it and sends an email. Split it so that saving and the email can be replaced in a test.

**Expected result:** the scenario runs with fake storage and a fake notifier, printing the calls.

<details><summary>Hint</summary>

Pass the dependencies through the constructor.

</details>

<details><summary>Solution</summary>

```python
class Report:
    def __init__(self, store, notifier):
        self.store, self.notifier = store, notifier
    def run(self, values):
        total = sum(values)
        self.store(total)
        self.notifier(total)
        return total

calls = []
r = Report(store=lambda t: calls.append(f"saved {t}"), notifier=lambda t: calls.append(f"mailed {t}"))
print(r.run([1, 2, 3]), calls)   # 6 ['saved 6', 'mailed 6']
```

</details>
