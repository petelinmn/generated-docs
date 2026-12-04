---
title: "Exercises: Modules and packages"
lang: en
track: python
kind: module
doc: exercises
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Exercises: Modules and packages

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 A module and a script

**Task:** write a `temperature.py` module with a `c_to_f(c)` function; when run directly it prints a table for 0, 37 and 100 °C, and prints nothing when imported.

**Expected result:** `0 -> 32.0`, `37 -> 98.6`, `100 -> 212.0`; the import is silent.

<details><summary>Hint</summary>

`if __name__ == "__main__":`.

</details>

<details><summary>Solution</summary>

```python
def c_to_f(c: float) -> float:
    return round(c * 9 / 5 + 32, 1)


if __name__ == "__main__":
    for c in (0, 37, 100):
        print(f"{c} -> {c_to_f(c)}")
```

```text
0 -> 32.0
37 -> 98.6
100 -> 212.0
```

</details>

## 2. 🟡 A package with relative imports

**Task:** build a `textkit` package with modules `clean.py` (`normalize(s)` — lower case and single spaces) and `stats.py` (`word_count(s)` via `normalize`), a public API in `__init__.py` and a `textkit/__main__.py` module so that `python -m textkit` works.

**Expected result:** `from textkit import word_count` works; `python -m textkit` prints `words: 4`.

<details><summary>Hint</summary>

A package's `__main__.py` runs on `python -m textkit`; inside — `from . import …`.

</details>

<details><summary>Solution</summary>

`textkit/__init__.py`:

```python
from .clean import normalize
from .stats import word_count

__all__ = ["normalize", "word_count"]
```

`textkit/clean.py`:

```python
def normalize(s: str) -> str:
    return " ".join(s.lower().split())
```

`textkit/stats.py`:

```python
from .clean import normalize


def word_count(s: str) -> int:
    return len(normalize(s).split(" ")) if s.strip() else 0
```

`textkit/__main__.py`:

```python
from . import word_count

print("words:", word_count("  Hello   modules AND packages "))
```

```python
import runpy

from textkit import normalize, word_count

print(normalize("  A  b C "), word_count("one two  three"))
runpy.run_module("textkit", run_name="__main__")  # the same as python -m textkit
```

```text
a b c 3
words: 4
```

</details>

## 3. 🟡 Break the cycle

**Task:** the `orders` and `customers` modules import each other with `from … import` and fail. Fix them so that `Customer().new_order()` works and the annotations stay.

**Expected result:** `Order Customer` is printed.

<details><summary>Hint</summary>

The name `Customer` in `orders` is needed only for an annotation: `TYPE_CHECKING`.

</details>

<details><summary>Solution</summary>

`orders.py`:

```python
from __future__ import annotations

from typing import TYPE_CHECKING

if TYPE_CHECKING:  # only for type checkers, not at runtime
    from customers import Customer


class Order:
    def __init__(self, customer: Customer) -> None:
        self.customer = customer
```

`customers.py`:

```python
from orders import Order


class Customer:
    def new_order(self) -> "Order":
        return Order(self)
```

```python
from customers import Customer

order = Customer().new_order()
print(type(order).__name__, type(order.customer).__name__)
```

```text
Order Customer
```

</details>

## 4. 🔴 Plugins by name

**Task:** load plugins from a list of names with `importlib.import_module`; each plugin has a `run(x)` function. A missing plugin must not break the others — report it.

**Expected result:** `double: 10`, `square: 25`, `missing: not found`.

<details><summary>Hint</summary>

`ModuleNotFoundError` is a subclass of `ImportError`; check `e.name` so as not to hide errors inside the plugin itself.

</details>

<details><summary>Solution</summary>

`plugins/__init__.py`:

```python

```

`plugins/double.py`:

```python
def run(x):
    return x * 2
```

`plugins/square.py`:

```python
def run(x):
    return x * x
```

```python
import importlib


def load(name: str):
    full = f"plugins.{name}"
    try:
        return importlib.import_module(full)
    except ModuleNotFoundError as e:
        if e.name != full:  # a missing dependency inside the plugin: do not hide it
            raise
        return None


for name in ("double", "square", "missing"):
    plugin = load(name)
    print(f"{name}: {plugin.run(5) if plugin else 'not found'}")
```

```text
double: 10
square: 25
missing: not found
```

</details>
