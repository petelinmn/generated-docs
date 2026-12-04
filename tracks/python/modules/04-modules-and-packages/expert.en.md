---
title: "Modules and packages: expert"
lang: en
track: python
kind: module
doc: expert
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Modules and packages: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2.

## Reference

| Construct | Meaning |
|---|---|
| `import a.b.c` | loads `a`, `a.b`, `a.b.c`; binds the name `a` |
| `import a.b as x` | binds `x` to the module `a.b` |
| `from a.b import c` | `c` is an attribute of `a.b` or the submodule `a.b.c` |
| `from . import x`, `from ..m import y` | relative imports inside a package |
| `lazy import m`, `lazy from m import x` | a lazy import (Python 3.15, PEP 810) |
| `importlib.import_module("a.b")` | import by a string name |
| `importlib.reload(m)` | rerun the module's code |
| `importlib.util.find_spec("m")` | find a module without loading it (`None` if absent) |

| Module attribute | Value |
|---|---|
| `__name__` | the full name or `"__main__"` |
| `__package__` | the package for relative imports |
| `__file__` | the file path (absent for namespace packages and built-in modules) |
| `__path__` | for a package — the directories to search for submodules |
| `__spec__` | a `ModuleSpec`: name, loader, origin |
| `__all__` | the names for `import *` |

| Flag or variable | Effect |
|---|---|
| `python -m mod` | run a module as `__main__` |
| `-X importtime` | the import time of each module |
| `-X lazy_imports=all` / `PYTHON_LAZY_IMPORTS=all` | all top-level imports are lazy |
| `-B` / `PYTHONDONTWRITEBYTECODE` | do not write `.pyc` |
| `PYTHONPATH` | extra directories at the start of `sys.path` (after the script directory) |

## Internals

The order of `import x`:

1. Check `sys.modules` — if the module is there, return it.
2. Ask the **finders** in `sys.meta_path` (built-in modules, frozen ones, then `PathFinder` along `sys.path`); a finder returns a `ModuleSpec`.
3. Create the module and **put it into `sys.modules` before execution** — which is why a cycle sees a "partially initialized" module.
4. The **loader** executes the module code in its namespace; on an error the module is removed from `sys.modules`.
5. Bind the name in the importing module's namespace.

A custom finder in `sys.meta_path` sees every new import:

```python
import sys


class LoggingFinder:
    """Does not load anything: only reports which modules are being imported."""

    def find_spec(self, name, path=None, target=None):
        if name.startswith("json"):
            print("find:", name)
        return None  # let the next finder in sys.meta_path do the work


sys.meta_path.insert(0, LoggingFinder())
import json
import json  # cached: the finder is not asked again
```

```text
find: json
find: json.decoder
find: json.scanner
find: json.encoder
```

A module's spec and attributes:

```python
import importlib.util
import json

spec = importlib.util.find_spec("json")
print(spec.name, spec.parent, spec.submodule_search_locations is not None)
print(json.__name__, json.__package__, json.__file__.endswith("__init__.py"))
print(importlib.util.find_spec("no_such_module"))
```

```text
json json True
json json True
None
```

**Bytecode.** A compiled module is cached in `__pycache__/<name>.<cache_tag>.pyc`; by default a `.pyc` is validated against the source's modification time and size:

```python
import pathlib
import sys

import mymod

print(sys.implementation.cache_tag)
print(sorted(p.name for p in pathlib.Path("__pycache__").iterdir()))
```

```text
cpython-315
['mymod.cpython-315.pyc']
```

`-X importtime` shows how long each module's import took (in microseconds, self and cumulative; the numbers depend on the machine):

```console
$ python -X importtime -c "import json"
import time: self [us] | cumulative | imported package
…
import time:       567 |       8397 |   json.decoder
import time:       476 |        476 |   json.encoder
import time:       437 |       9309 | json
```

## Gotchas

### The module cache and reload

```python
import importlib
import sys
from pathlib import Path

Path("settings.py").write_text("LEVEL = 1\n")
import settings
from settings import LEVEL

Path("settings.py").write_text("LEVEL = 2\n")
importlib.invalidate_caches()
print(importlib.import_module("settings") is sys.modules["settings"])  # still cached
importlib.reload(settings)
print(settings.LEVEL, LEVEL)  # reload updates the module, not names copied earlier
```

```text
True
2 1
```

`import_module` returned the same object from the cache. `reload` reran the code in the same module object, but `LEVEL`, copied earlier with `from settings import LEVEL`, stayed old.

### from import copies the reference

```python
import config
from config import DEBUG

config.DEBUG = True  # changes the module attribute
print(DEBUG, config.DEBUG, config.show())

DEBUG = "local"      # rebinding a local name changes nothing in config
print(config.show())
```

```text
False True DEBUG=True
DEBUG=True
```

`from config import DEBUG` created a local name referencing `False`. Changing `config.DEBUG` does not touch it. For settings that change at runtime, go through the module: `config.DEBUG`.

### Your file shadows a standard module

```python
import random

print(random.randint(1, 6))
```

```text
Traceback (most recent call last):
  File "main.py", line 3, in <module>
    print(random.randint(1, 6))
          ^^^^^^^^^^^^^^
AttributeError: module 'random' has no attribute 'randint' (consider renaming 'random.py' since it has the same name as the standard library module named 'random' and prevents importing that standard library module)
```

The script directory is first in `sys.path`, so `import random` found the project's `random.py`. Since Python 3.13 the error message hints at the cause.

### A misleading hint on a cycle

The same cycle, but the modules sit right in the script directory rather than in a package:

```python
import orders
```

```text
Traceback (most recent call last):
  File "main.py", line 1, in <module>
    import orders
  File "orders.py", line 1, in <module>
    from customers import Customer
  File "customers.py", line 1, in <module>
    from orders import Order
ImportError: cannot import name 'Order' from 'orders' (consider renaming 'orders.py' if it has the same name as a library you intended to import)
```

For top-level modules Python 3.13+ assumes that the file shadows a library of the same name and suggests renaming it, although the cause is the cycle. In a package (`app.orders`) the message is accurate: `partially initialized module … (most likely due to a circular import)`.

### Module-level __getattr__

A `__getattr__` function at module level (PEP 562) is called when an attribute is not found — for example, to keep an old name with a warning:

`shapes.py`:

```python
import warnings


def area(width: float, height: float) -> float:
    return width * height


def __getattr__(name: str):
    if name == "rect_area":  # the old name stays importable for a while
        warnings.warn("rect_area is deprecated, use area", DeprecationWarning, stacklevel=2)
        return area
    raise AttributeError(f"module {__name__!r} has no attribute {name!r}")
```

```python
import shapes

print(shapes.rect_area(2, 3))
print(shapes.area(2, 3))
shapes.circle_area
```

```text
6
6
main.py:3: DeprecationWarning: rect_area is deprecated, use area
  print(shapes.rect_area(2, 3))
Traceback (most recent call last):
  File "main.py", line 5, in <module>
    shapes.circle_area
  File "shapes.py", line 12, in __getattr__
    raise AttributeError(f"module {__name__!r} has no attribute {name!r}")
AttributeError: module 'shapes' has no attribute 'circle_area'
```

### Lazy imports (Python 3.15)

`lazy import` defers loading until the first access to the name (PEP 810):

```python
lazy import heavy

print("program started")
print(heavy.VALUE)  # the real import happens here, on first use
```

```text
program started
heavy: loading...
42
```

Restrictions: only at the top level of a module — not in functions, classes or `try`; `lazy from m import *` is forbidden; a "no module" error appears on first access, not on the import line.

```python
def load():
    lazy import heavy
```

```text
  File "bad.py", line 2
    lazy import heavy
    ^^^^^^^^^^^^^^^^^
SyntaxError: lazy import not allowed inside functions
```

The mode for the whole application is `-X lazy_imports=all` (or `PYTHON_LAZY_IMPORTS=all`): regular top-level imports become lazy too:

```console
$ python -X lazy_imports=all app.py
after import
```

### The name in import a.b

`import os.path` binds the name `os`, not `path`: you access `os.path.join`. To get a short name — `import os.path as osp` or `from os import path`.

### Side effects on import

Connecting to a database, reading files or network requests at the top level of a module run on every first import — in tests, in `--help`, in tools. Keep them in functions.

## Trade-offs and alternatives

- **One module or a package**: a package adds structure and a public API, but also coupling; start with a module.
- **src or flat layout**: src protects from importing uninstalled code; flat is simpler for scripts and prototypes.
- **Absolute or relative imports**: absolute are clearer; relative survive renaming the package.
- **Lazy imports**: faster startup of CLI tools; import errors appear later and in an unexpected place.
- **Namespace packages**: extensibility across several distributions; lookup is slower and less obvious.

## Interview questions

<details><summary>1. What happens on `import x`?</summary>

Python looks for `x` in `sys.modules`; if it is not there, it finds the module through the finders in `sys.meta_path` (along `sys.path`), creates a module object, puts it into `sys.modules`, executes the module code and binds the name `x` in the current namespace.

→ [expert](expert.en.md#internals)

</details>

<details><summary>2. How many times does module code run if the module is imported twice?</summary>

Once: a repeated import takes the ready object from `sys.modules`. `importlib.reload` can run it again.

→ [basics](basics.en.md#how-import-works)

</details>

<details><summary>3. Why `if __name__ == "__main__":`?</summary>

When a file is run as a script, `__name__` is `"__main__"`; when imported — the module name. The guarded code runs only on direct execution.

→ [basics](basics.en.md#__name__-and-__main__)

</details>

<details><summary>4. How does `python -m pkg.mod` differ from `python pkg/mod.py`?</summary>

`-m` imports the module as part of a package: `sys.path[0]` is the current directory, relative imports work. Running a file puts the file's directory into `sys.path[0]`, and the package for relative imports is unknown.

→ [advanced](advanced.en.md#relative-imports)

</details>

<details><summary>5. How does `from m import x` differ from `import m` for mutable state?</summary>

`from m import x` copies the current reference into a local name; a later `m.x = …` does not change it. `import m` with `m.x` access always sees the current value.

→ [expert](expert.en.md#from-import-copies-the-reference)

</details>

<details><summary>6. What does `__all__` do?</summary>

It sets the list of names for `from pkg import *` and documents the public API. It does not affect a regular `import` or attribute access.

→ [advanced](advanced.en.md#__init__py-and-__all__)

</details>

<details><summary>7. How do you break a circular import?</summary>

Move shared code into a third module, import the module rather than the name, move the import into a function, or for annotations use `TYPE_CHECKING` and `from __future__ import annotations`.

→ [advanced](advanced.en.md#circular-imports)

</details>

<details><summary>8. What is a namespace package?</summary>

A package without `__init__.py`, assembled from several directories on `sys.path`; it has no `__file__`, and `__path__` is a special `NamespacePath` object. Used for plugins and packages spread across distributions.

→ [advanced](advanced.en.md#namespace-packages)

</details>

<details><summary>9. Why does a `random.py` file in the project break `import random`?</summary>

The script directory comes first in `sys.path`, so your file is found instead of the standard library module.

→ [expert](expert.en.md#your-file-shadows-a-standard-module)

</details>

<details><summary>10. Why a module-level `__getattr__`?</summary>

It is called when a module attribute is not found (PEP 562): lazy attributes, warnings about deprecated names, compatibility.

→ [expert](expert.en.md#module-level-__getattr__)

</details>

<details><summary>11. What is `lazy import` in Python 3.15?</summary>

An explicit lazy import (PEP 810): the module is loaded on first access to the name. Allowed only at the top level of a module, not in functions or `try`; the mode for all imports is `-X lazy_imports=all`.

→ [expert](expert.en.md#lazy-imports-python-315)

</details>

<details><summary>12. What is the src layout and why use it?</summary>

Package code lives in `src/<package>/`, not in the root. Tests and runs go against the installed package rather than accidentally against files from the current directory — packaging errors show up immediately.

→ [advanced](advanced.en.md#a-project-the-src-layout-and-uv)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [16 · Packaging and publishing](../16-packaging/overview.en.md)
- [17 · Data model and internals](../17-data-model-internals/overview.en.md)

## Sources

- [Python Reference: The import system](https://docs.python.org/3/reference/import.html)
- [importlib](https://docs.python.org/3/library/importlib.html)
- [PEP 562: Module `__getattr__` and `__dir__`](https://peps.python.org/pep-0562/)
- [PEP 810: Explicit lazy imports](https://peps.python.org/pep-0810/)
- [Command line: -X options](https://docs.python.org/3/using/cmdline.html#cmdoption-X)
