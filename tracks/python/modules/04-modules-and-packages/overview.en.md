---
title: "Modules and packages"
lang: en
track: python
kind: module
doc: overview
slug: 04-modules-and-packages
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-09
---

# Modules and packages

🌐 [Русский](overview.ru.md) · **English**

> How Python finds and loads code from other files: modules, packages, `import`, running with `python -m`, project structure.

## In short

A **module** is a `.py` file, a **package** is a directory of modules (usually with `__init__.py`). `import` finds a module along `sys.path`, runs its code **once** and caches it in `sys.modules`. The `if __name__ == "__main__":` check separates startup code from code that can be imported. A project is conveniently kept in the **src layout** and managed with **uv**.

## Key ideas

- A module runs on first import, after that it comes from the `sys.modules` cache.
- `import m` gives access to current attributes; `from m import x` copies a reference.
- The script directory comes first in `sys.path` — your own `random.py` will shadow the standard module.
- Relative imports (`from . import x`) work only inside a package: run with `python -m`.
- `__init__.py` defines the package's public API, `__all__` — the list for `import *`.
- A circular import is a sign of bad structure; break it.
- Python 3.15 added an explicit `lazy import`.

## Minimal example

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

When `tools` is imported, the line with `slugify("Hello Python World")` does not run. Details are in the [basic theory](basics.en.md#__name__-and-__main__).

## When to use and when not

| Situation | What to do |
|---|---|
| A script grew beyond 200–300 lines | split it into modules by meaning |
| Several related modules | a package with `__init__.py` |
| Code that others install and run | the src layout, `pyproject.toml`, an entry point |
| One small script | one file, no packages |
| Modules import each other | move shared code out, break the cycle |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | import forms, `__name__ == "__main__"`, packages, `python -m`, where Python looks for modules |
| [2. Advanced theory](advanced.en.md) | relative imports, `__all__`, the src layout and uv, entry points, circular imports, namespace packages |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [01 · Environment and tools](../01-environment/overview.en.md), [03 · Control flow and functions](../03-control-flow-and-functions/overview.en.md)
- Next: [05 · OOP](../05-oop/overview.en.md)
- Analogues: [JavaScript: modules](../../../javascript/modules/09-modules/overview.en.md), [C#: the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md) — assemblies and namespaces
- [Go packages and modules](../../../golang/modules/06-packages-and-modules/overview.en.md)
- [Rust modules and crates](../../../rust/modules/06-modules-and-crates/overview.en.md)
- [01 · Project and apps (Django)](../../../django/modules/01-project-and-apps/overview.en.md)
