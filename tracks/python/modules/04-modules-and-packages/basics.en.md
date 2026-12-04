---
title: "Modules and packages: basics"
lang: en
track: python
kind: module
doc: basics
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Modules and packages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [03 · Control flow and functions](../03-control-flow-and-functions/basics.en.md). All examples were run on Python 3.15.2; the example files are in one directory, and the run command is issued from it.

## Import forms

```python
import math
from math import sqrt, pi
import statistics as st
from collections import Counter

print(math.floor(3.7), sqrt(16), round(pi, 2))
print(st.mean([2, 4, 9]))
print(Counter("banana").most_common(2))
```

```text
3 4.0 3.14
5
[('a', 3), ('n', 2)]
```

| Form | What it binds in the current module |
|---|---|
| `import math` | the name `math` — the module object |
| `from math import sqrt` | the name `sqrt` — an object from the module |
| `import statistics as st` | the name `st` — the module under another name |
| `from collections import Counter as C` | the name `C` |

PEP 8 advises imports at the top of the file, one module per `import` line, in groups: the standard library, third-party packages, your own modules. `from m import *` is not used in application code: it is unclear where the names came from.

## How import works

A module is any `.py` file. On the first import Python runs its code from top to bottom and stores the module in the `sys.modules` dictionary:

`greet.py`:

```python
print("greet: module code runs")


def hello(name: str) -> str:
    return f"Hello, {name}!"
```

```python
import sys

import greet
import greet  # the second import takes the module from the cache

print(greet.hello("Ann"))
print("greet" in sys.modules)
```

```text
greet: module code runs
Hello, Ann!
True
```

The line `greet: module code runs` is printed once: the second `import` took the module from the cache. That is why the top level of a module holds definitions (functions, classes, constants), not actions.

## __name__ and __main__

Every module has a `__name__` variable. If the file is run as a program, it equals `"__main__"`; if imported — the module name:

`tools.py`:

```python
def slugify(text: str) -> str:
    return "-".join(text.lower().split())


print(f"tools: __name__ = {__name__!r}")

if __name__ == "__main__":
    print(slugify("Hello Python World"))
```

```console
$ python tools.py
tools: __name__ = '__main__'
hello-python-world
```

```python
import tools

print(tools.slugify("Modules And Packages"))
```

```text
tools: __name__ = 'tools'
modules-and-packages
```

The code under `if __name__ == "__main__":` ran only on direct execution. This way one file serves both as a library and a script.

## Packages

A package is a directory of modules; the `__init__.py` file runs when the package is imported and may be empty:

```text
project/
  main.py
  shop/
    __init__.py
    cart.py
    pricing.py
```

`shop/__init__.py`:

```python
"""Shop package."""
```

`shop/pricing.py`:

```python
TAX = 0.2


def with_tax(amount: float) -> float:
    return round(amount * (1 + TAX), 2)
```

`shop/cart.py`:

```python
from shop.pricing import with_tax


class Cart:
    def __init__(self) -> None:
        self.items: list[tuple[str, float]] = []

    def add(self, name: str, price: float) -> None:
        self.items.append((name, price))

    def total(self) -> float:
        return with_tax(sum(price for _, price in self.items))
```

```python
from shop.cart import Cart
import shop.pricing

cart = Cart()
cart.add("book", 10.0)
cart.add("pen", 2.5)
print(cart.total())
print(shop.pricing.TAX)
```

```text
15.0
0.2
```

A module name inside a package is a dotted path: `shop.cart`, `shop.pricing`.

## Running a module: python -m

`python -m` runs a module by name, as part of a package:

`shop/report.py`:

```python
from shop.cart import Cart


def main() -> None:
    cart = Cart()
    cart.add("lamp", 40.0)
    print(f"report: total {cart.total()}")


if __name__ == "__main__":
    main()
```

```console
$ python -m shop.report
report: total 48.0
```

Running the same file by path breaks: the script directory becomes `shop/`, and the `shop` package is not found:

```console
$ python shop/report.py
Traceback (most recent call last):
  File "shop\report.py", line 1, in <module>
    from shop.cart import Cart
ModuleNotFoundError: No module named 'shop'
```

## Where Python looks for modules

`sys.path` is the list of search directories: first comes the directory of the running script (for `-m` and `-c` — the current directory), then the standard library and the `site-packages` of the active environment:

```python
import sys
from pathlib import Path

print(sys.path[0] == str(Path(__file__).resolve().parent))
print(any(p.endswith("site-packages") for p in sys.path))
```

```text
True
True
```

Third-party packages are installed into the `site-packages` of a virtual environment ([01 · Environment and tools](../01-environment/basics.en.md)), so they are visible without changing `sys.path`.

## Useful standard library modules

| Task | Module |
|---|---|
| Paths and files | `pathlib`, `shutil` |
| JSON, CSV, TOML | `json`, `csv`, `tomllib` |
| Date and time | `datetime`, `zoneinfo` |
| Command-line arguments | `argparse` |
| Logging | `logging` |
| Collections | `collections`, `itertools`, `heapq` |
| Math and statistics | `math`, `statistics`, `decimal`, `fractions` |
| Regular expressions | `re` |
| Processes and environment | `subprocess`, `os`, `sys` |

## Common mistakes

- Naming your file like a standard library module (`random.py`, `json.py`, `email.py`).
- Writing actions at the top level of a module without `if __name__ == "__main__":`.
- Running a file from a package by path instead of `python -m`.
- `from module import *` in application code.
- Changing `sys.path` by hand instead of installing the package into the environment.

## Related materials

- [Advanced theory](advanced.en.md): relative imports, `__all__`, uv, circular imports
- [JavaScript: modules](../../../javascript/modules/09-modules/basics.en.md) — ES modules for comparison

## Sources

- [Python Tutorial: Modules](https://docs.python.org/3/tutorial/modules.html)
- [Python Reference: The import system](https://docs.python.org/3/reference/import.html)
- [`__main__` — Top-level code environment](https://docs.python.org/3/library/__main__.html)
- [PEP 8: Imports](https://peps.python.org/pep-0008/#imports)
