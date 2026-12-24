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
updated: 2026-12-24
---

# Modules and packages: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · Control flow and functions](../03-control-flow-and-functions/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-environment/basics.en.md) the `shop` package was run from the project root, and in [module 03](../03-control-flow-and-functions/basics.en.md) the shop's functions lived in one file. While the program is small this is enough. When prices, a cart, reports and discounts appear, a single thousand-line file becomes unmanageable: the needed piece is hard to find, a part cannot be reused, changes get in each other's way.

The module explains how to split code into file-**modules** and directory-**packages** and how Python finds and loads them through `import`. By the end the reader can:

- import code from the standard library and from their own files with different forms of `import`;
- explain what happens on the first and repeated import;
- tell running a file from importing it through `__name__`;
- assemble a package, run its modules through `python -m` and understand where Python looks for modules.

## How import works in outline

An analogy: code is a library. A module is one book, a package is a bookcase, `import` is ordering a book from the librarian. The librarian walks the list of shelves in a fixed order (`sys.path`), takes the first suitable book, reads it entirely once and remembers that it has been issued (`sys.modules`). On a repeated request the same book is handed out without being reread.

```mermaid
flowchart LR
    I["import shop.cart"] --> C{"in sys.modules?"}
    C -- yes --> R["return the ready module"]
    C -- no --> F["find the file along sys.path"]
    F --> X["run the file's code once"]
    X --> S["store in sys.modules"]
    S --> R
```

Three notions:

- **Module** — one `.py` file, an object with the names (functions, classes, constants) defined in it.
- **Package** — a directory of modules; its name enters the path through a dot: `shop.cart`.
- **Namespace** — the set of a module's names: `math.floor` means "the name `floor` from the namespace `math`"; so same-named functions from different modules do not conflict.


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

## Relative imports

Inside a package, modules can refer to each other by a relative path: a dot means "the current package".

`shop/rel.py`:

```python
from .pricing import with_tax
from . import pricing

print(with_tax(10), pricing.TAX)
```

```console
$ python -m shop.rel
12.0 0.2
```

A relative import does not depend on the name of the package itself: renaming `shop` requires no file edits. It works only when run as part of the package (`python -m shop.rel`) — not when run by file path.

## Two traps: shadowing the standard library and a circular import

**A file named like a standard module.** If `random.py` lies in the project directory, `import random` will find exactly it, because the script's directory comes first in `sys.path`:

```python
import random
print(random.randint(1, 6))
```

```text
AttributeError: module 'random' has no attribute 'randint' (consider renaming '.../random.py' since it has the same name as the standard library module named 'random' ...)
```

The fix is to rename your file. The names of standard modules are well known: `random`, `json`, `email`, `test`, `types`, `logging` and others.

**A circular import.** Module `a` imports `b`, and `b` imports `a`:

`a.py`:

```python
from b import fb

def fa():
    return "a"
```

`b.py`:

```python
from a import fa

def fb():
    return fa()
```

```text
ImportError: cannot import name 'fa' from 'a' (consider renaming '.../a.py' ...)
```

Walkthrough: `import a` starts running `a.py`, on the first line `b.py` is started, it asks `a` for the name `fa`, but `a` has not reached `def fa` yet, so the name is missing. The structure is fixed: the common part is moved to a third module on which both depend. A temporary fix is a deferred import inside a function:

`b.py`:

```python
def fb():
    from a import fa
    return fa()
```

```text
a
```

Now `import a` passes, and `fb()` imports `a` at call time, when both modules are loaded.

## A scenario: the shop grows

Start: everything is in `main.py` — prices, cart, report printing. The number of functions grows, and the split follows responsibility:

1. `shop/pricing.py` — price and tax rules, without input-output.
2. `shop/cart.py` — the cart, depends on `pricing`.
3. `shop/report.py` — reports, depends on `cart`; run as `python -m shop.report`.
4. `main.py` — a thin entry point.

Dependencies point one way: `report → cart → pricing`. If `pricing` suddenly needs `cart`, that is a signal that common logic lies in the wrong place — it is moved to a separate module, otherwise a cycle appears. Each module can be tested and changed separately, and reuse (say, `pricing` in another project) does not drag the rest along.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a few related functions | one module | a package is not needed |
| a group of modules of one area | a package with `__init__.py` | a common name and namespace |
| a reusable program and a library in one file | `if __name__ == "__main__":` | code does not run on import |
| running a module from a package | `python -m package.module` | correct imports |
| a reference to a neighbouring module of the package | relative import or absolute `shop.pricing` | does not depend on the current directory |

Comparison with other languages: in [JavaScript](../../../javascript/modules/09-modules/basics.en.md) ES modules are connected statically and describe exports explicitly (`export`), while in Python any name without a leading underscore counts as public, and import runs the module's code while the program works. In C# the role of a namespace is played by `namespace`, and connecting assemblies is done by the project, not by code.

## Try it yourself

1. Add a call `print("cart loaded")` at the top level of `shop/cart.py` and import `shop.cart` twice from `main.py`. How many times is the line printed and why?
2. What happens if in `shop/report.py` you replace `from shop.cart import Cart` with `from .cart import Cart` and run `python shop/report.py`?
3. Create a file `json.py` with `print("mine")` in the project and import the standard `json` from another file. What is printed?

<details>
<summary>Answers</summary>

1. Once: on the second `import` the module is taken from `sys.modules`, the code does not run again.
2. An error `ImportError: attempted relative import with no known parent package`: when run by path the file is not considered part of the package. Through `python -m shop.report` it works.
3. `mine` is printed: `import json` finds your file before the standard one, because the script's directory comes first in `sys.path`; the standard `json` becomes unavailable.

</details>

## Common mistakes

- Naming your file like a standard library module (`random.py`, `json.py`, `email.py`).
- Writing actions at the top level of a module without `if __name__ == "__main__":`.
- Running a file from a package by path instead of `python -m`.
- `from module import *` in application code.
- Changing `sys.path` by hand instead of installing the package into the environment.

## Summary

- A module is a `.py` file, a package is a directory of modules; a package name enters the path through a dot.
- The first `import` runs the module's code and caches it in `sys.modules`; a repeated one takes the ready module.
- `if __name__ == "__main__":` separates running from importing.
- Package code is run through `python -m package.module`; Python looks for modules along `sys.path`, starting from the script's directory.
- Traps: a file named like a standard module and circular imports; dependencies are pointed one way.

**Next:** modules organise code into functions and data but do not yet bind data to behaviour. The [next module](../05-oop/basics.en.md) introduces classes that combine data and methods into one object.

## Related materials

- [Advanced theory](advanced.en.md): relative imports, `__all__`, uv, circular imports
- [JavaScript: modules](../../../javascript/modules/09-modules/basics.en.md) — ES modules for comparison

## Sources

- [Python Tutorial: Modules](https://docs.python.org/3/tutorial/modules.html)
- [Python Reference: The import system](https://docs.python.org/3/reference/import.html)
- [`__main__` — Top-level code environment](https://docs.python.org/3/library/__main__.html)
- [PEP 8: Imports](https://peps.python.org/pep-0008/#imports)
