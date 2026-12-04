---
title: "Modules and packages: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Modules and packages: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2, the project — with uv 0.13.

## Relative imports

Inside a package, modules refer to each other relative to their location: `.` is the current package, `..` the parent:

```text
shop/
  __init__.py
  cart.py
  pricing.py
  reports/
    __init__.py
    daily.py
    formatting.py
```

`shop/cart.py`:

```python
from .pricing import with_tax


class Cart:
    def __init__(self) -> None:
        self.items: list[float] = []

    def add(self, price: float) -> None:
        self.items.append(price)

    def total(self) -> float:
        return with_tax(sum(self.items))
```

`shop/reports/daily.py`:

```python
from ..cart import Cart
from . import formatting


def main() -> None:
    cart = Cart()
    cart.add(100.0)
    print(formatting.money(cart.total()))


if __name__ == "__main__":
    main()
```

`shop/reports/formatting.py`:

```python
def money(value: float) -> str:
    return f"{value:,.2f} USD"
```

```console
$ python -m shop.reports.daily
120.00 USD
```

```console
$ python shop/reports/daily.py
Traceback (most recent call last):
  File "shop\reports\daily.py", line 1, in <module>
    from ..cart import Cart
ImportError: attempted relative import with no known parent package
```

A relative import relies on the module's `__package__`. A script run by path has no package — hence the error. Run package modules with `python -m` or through an entry point.

| Absolute | Relative |
|---|---|
| `from shop.pricing import with_tax` | `from .pricing import with_tax` |
| clear where the name comes from, works everywhere | does not depend on the package name, convenient when renaming |

PEP 8 recommends absolute imports; explicit relative ones are acceptable inside a package.

## __init__.py and __all__

`__init__.py` runs when the package is imported. It collects the public API so that users write `from geometry import Circle` without knowing the internal structure:

`geometry/__init__.py`:

```python
"""Public API of the package: re-export what users need."""
from .shapes import Circle, Square
from .units import to_cm

__all__ = ["Circle", "Square", "to_cm"]
```

```python
from geometry import *
import geometry

print(Circle(1).area(), Square(3).area(), to_cm(25))
print(sorted(n for n in dir() if not n.startswith("__")))
print(geometry.units._round(2.345))
```

```text
3.14 9 2.5
['Circle', 'Square', 'geometry', 'to_cm']
2.3
```

- `__all__` defines what `from geometry import *` gives: the `units` submodule and `_round` did not get in.
- `__all__` does not restrict regular attribute access: `geometry.units._round` is available. The underscore is an "internal" convention, not protection.

## A project: the src layout and uv

Code that will be installed and run is set up as a project with `pyproject.toml`. uv creates a skeleton in the src layout:

```console
$ uv init --package --author-from none shop-cli
Initialized project `shop-cli` at `…`
```

```text
shop-cli/
  .gitignore
  .python-version
  README.md
  pyproject.toml
  src/shop_cli/__init__.py
```

```toml
[project]
name = "shop-cli"
version = "0.1.0"
description = "Add your description here"
readme = "README.md"
requires-python = ">=3.15"
dependencies = []

[project.scripts]
shop-cli = "shop_cli:main"

[build-system]
requires = ["uv_build>=0.13.12,<0.14.0"]
build-backend = "uv_build"
```

```python
def main() -> None:
    print("Hello from shop-cli!")
```

```console
$ uv run shop-cli
Using CPython 3.15.2 interpreter at: C:\Users\petel\AppData\Local\Python\pythoncore-3.15-64\python.exe
Creating virtual environment at: .venv
   Building shop-cli @ file:///…/shop-cli
      Built shop-cli @ file:///…/shop-cli
Installed 1 package in …ms
Hello from shop-cli!
```

- `[project.scripts]` is an **entry point**: the `shop-cli` command calls the `shop_cli:main` function. When the package is installed, pip or uv create an executable.
- `uv run` creates `.venv`, installs the project in editable mode and runs the command in the environment.
- **The src layout**: the package lives in `src/`, so it cannot be accidentally imported from the project root without installation — tests check what will actually reach the user.
- Dependencies — `uv add httpx`; they go into `dependencies` and `uv.lock`.

## Circular imports

Modules that import each other break if a name is needed during loading:

`app/orders.py`:

```python
from app.customers import Customer


class Order:
    def __init__(self, customer: "Customer") -> None:
        self.customer = customer
```

`app/customers.py`:

```python
from app.orders import Order


class Customer:
    def new_order(self) -> "Order":
        return Order(self)
```

```python
import app.orders
```

```text
Traceback (most recent call last):
  File "main.py", line 1, in <module>
    import app.orders
  File "app\orders.py", line 1, in <module>
    from app.customers import Customer
  File "app\customers.py", line 1, in <module>
    from app.orders import Order
ImportError: cannot import name 'Order' from partially initialized module 'app.orders' (most likely due to a circular import) (app\orders.py)
```

`app.orders` started loading, imported `app.customers`, and that one asked for `Order` from the not yet executed `app.orders`: the module is already in `sys.modules`, but is only partially initialized. Ways to break the cycle:

- move shared code into a third module;
- `from app import orders` instead of `from app.orders import Order`, and access `orders.Order` at call time;
- move the import into a function;
- if the name is needed only for annotations — `TYPE_CHECKING`:

`app/orders.py`:

```python
from __future__ import annotations

from typing import TYPE_CHECKING

if TYPE_CHECKING:  # only for type checkers, not at runtime
    from app.customers import Customer


class Order:
    def __init__(self, customer: Customer) -> None:
        self.customer = customer
```

```python
from app.customers import Customer

order = Customer().new_order()
print(type(order).__name__, type(order.customer).__name__)
```

```text
Order Customer
```

## Namespace packages

A directory without `__init__.py` is importable too — as a **namespace package**. Its parts can live in different places on `sys.path`:

```python
import sys

sys.path[:0] = ["core", "extra"]  # two places that both contain plugins/

import plugins.alpha
import plugins.beta

print(plugins.alpha.NAME, "|", plugins.beta.NAME)
print(plugins.__file__, type(plugins.__path__).__name__, len(list(plugins.__path__)))
```

```text
alpha from core | beta from extra
None NamespacePath 2
```

A namespace package has no `__file__`, and `__path__` lists all its directories. Plugins and large packages split into several distributions work this way. For regular code `__init__.py` is better: the package is found unambiguously.

## Best practices

- Absolute imports; relative ones — only inside your own package.
- The public API in `__init__.py`, internal modules with `_` in the name.
- A project in the src layout with `pyproject.toml`; run it through an entry point or `python -m`.
- Imports at the top of the file; lazy ones — only if they measurably speed up startup.
- An import cycle is a reason to recheck module boundaries.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- module 16 of the roadmap (Packaging and publishing) — building a wheel and publishing
- [09 · Type hints](../09-type-hints/overview.en.md) — `TYPE_CHECKING` and deferred annotations

## Sources

- [Python Reference: Package relative imports](https://docs.python.org/3/reference/import.html#package-relative-imports)
- [Python Tutorial: Importing * from a package](https://docs.python.org/3/tutorial/modules.html#importing-from-a-package)
- [uv: Creating projects](https://docs.astral.sh/uv/concepts/projects/init/)
- [Python Packaging User Guide: src layout vs flat layout](https://packaging.python.org/en/latest/discussions/src-layout-vs-flat-layout/)
- [PEP 420: Implicit namespace packages](https://peps.python.org/pep-0420/)
