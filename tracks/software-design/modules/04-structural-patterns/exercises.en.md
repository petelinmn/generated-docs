---
title: "Exercises: structural patterns"
lang: en
track: software-design
kind: module
doc: exercises
slug: 04-structural-patterns
part: 1
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: structural patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the examples from the [basics](basics.en.md).

## 1. 🟢 A payment adapter

**Task:** the application expects an interface `charge(amount_in_rubles)`, while a third-party class accepts `pay(kopecks)`. Write an adapter.

**Expected result:** `charge(12.5)` calls `pay(1250)`.

<details><summary>Hint</summary>

Keep the foreign object in a field and convert the units (`round(amount * 100)`). See `st_adapter` in the [basics](basics.en.md#adapter--adapting-an-interface).

</details>

<details><summary>Solution</summary>

```python
class VendorGateway:
    def pay(self, kopecks: int) -> None:
        print(f"paid {kopecks}")

class GatewayAdapter:
    def __init__(self, gateway: VendorGateway) -> None:
        self._gateway = gateway

    def charge(self, amount: float) -> None:
        self._gateway.pay(round(amount * 100))

GatewayAdapter(VendorGateway()).charge(12.5)   # paid 1250
```

</details>

## 2. 🟢 The size of a tree

**Task:** implement a composite "note" and "folder of notes": a `count()` method returns the number of notes in the whole subtree.

**Expected result:** for a folder with two notes and a nested folder with one — `3`.

<details><summary>Hint</summary>

For a leaf `count()` returns 1, for a folder — the sum over the children.

</details>

<details><summary>Solution</summary>

```python
class Note:
    def count(self) -> int:
        return 1

class NoteFolder:
    def __init__(self, *children) -> None:
        self.children = children

    def count(self) -> int:
        return sum(child.count() for child in self.children)

print(NoteFolder(Note(), Note(), NoteFolder(Note())).count())   # 3
```

</details>

## 3. 🟡 A logging decorator

**Task:** wrap any object that has a `save(data)` method with a decorator that prints `saving <data>` before the call and `saved` after. Then add a second decorator that counts calls.

**Expected result:** both decorators work with each other and with the original object unchanged.

<details><summary>Hint</summary>

A decorator implements the same interface (`save`) and holds `inner`.

</details>

<details><summary>Solution</summary>

```python
class Repo:
    def save(self, data):
        print(f"repo got {data}")

class Logged:
    def __init__(self, inner): self.inner = inner
    def save(self, data):
        print(f"saving {data}")
        self.inner.save(data)
        print("saved")

class Counted:
    def __init__(self, inner): self.inner, self.calls = inner, 0
    def save(self, data):
        self.calls += 1
        self.inner.save(data)

repo = Counted(Logged(Repo()))
repo.save("x")
print(repo.calls)   # 1
```

</details>

## 4. 🟡 A lazy proxy

**Task:** write a virtual proxy for a "heavy report": the object is created only on first access, not when the proxy is created.

**Expected result:** after creating the proxy the counter of created reports is `0`, after the first `render()` — `1`, after the second — still `1`.

<details><summary>Hint</summary>

Keep `None` and create the real object inside the method on the first call.

</details>

<details><summary>Solution</summary>

```python
created = []

class HeavyReport:
    def __init__(self):
        created.append(1)
    def render(self):
        return "report"

class LazyReport:
    def __init__(self):
        self._real = None
    def render(self):
        if self._real is None:
            self._real = HeavyReport()
        return self._real.render()

lazy = LazyReport()
print(len(created))     # 0
lazy.render()
lazy.render()
print(len(created))     # 1
```

</details>

## 5. 🔴 A transparent proxy with `len`

**Task:** extend a `__getattr__` proxy so that `proxy.count(2)`, `len(proxy)` and `for x in proxy` all work.

**Expected result:** for `Proxy([1, 2, 2])` — `count(2) == 2`, `len(proxy) == 3`, iteration yields `1, 2, 2`.

<details><summary>Hint</summary>

Special methods must be defined in the proxy class itself.

</details>

<details><summary>Solution</summary>

```python
class Proxy:
    def __init__(self, target):
        self._target = target
    def __getattr__(self, name):
        return getattr(self._target, name)
    def __len__(self):
        return len(self._target)
    def __iter__(self):
        return iter(self._target)

proxy = Proxy([1, 2, 2])
print(proxy.count(2), len(proxy), list(proxy))   # 2 3 [1, 2, 2]
```

</details>
