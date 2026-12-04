---
title: "Packaging and publishing: basics"
lang: en
track: python
kind: module
doc: basics
slug: 16-packaging
part: 2
tags: [packaging,pyproject,wheel,uv,dependencies,pypi,semver]
versions: "Python 3.12+, uv 0.13 (examples: Python 3.15)"
status: draft
updated: 2026-12-04
---

# Packaging and publishing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [04 · Modules and packages](../04-modules-and-packages/advanced.en.md#a-project-the-src-layout-and-uv). The examples were run on Python 3.15.2 and uv 0.13.12; paths and times in the output are shortened to `…`.

## The project and pyproject.toml

```console
$ uv init --package --author-from none greet
Initialized project `greet` at `…\greet`
```

```toml
[project]
name = "greet"
version = "0.1.0"
description = "Add your description here"
readme = "README.md"
requires-python = ">=3.15"
dependencies = []

[project.scripts]
greet = "greet:main"

[build-system]
requires = ["uv_build>=0.13.12,<0.14.0"]
build-backend = "uv_build"
```

| Field | Meaning |
|---|---|
| `name` | the package (distribution) name on PyPI |
| `version` | the version (PEP 440) |
| `requires-python` | supported Python versions |
| `dependencies` | dependencies installed together with the package |
| `[project.scripts]` | console commands |
| `[build-system]` | the build backend, here `uv_build` |

The package code:

```python
"""Greeting library with a command-line entry point."""
from importlib.metadata import version

__version__ = version("greet")


def hello(name: str) -> str:
    return f"Hello, {name}!"


def main() -> None:
    import sys
    name = sys.argv[1] if len(sys.argv) > 1 else "world"
    print(hello(name), f"(greet {__version__})")
```

## Wheel and sdist

```console
$ uv build
Building source distribution...
Building wheel from source distribution...
Successfully built dist\greet-0.1.0.tar.gz
Successfully built dist\greet-0.1.0-py3-none-any.whl
```

```text
.gitignore
greet-0.1.0-py3-none-any.whl
greet-0.1.0.tar.gz
```

- An **sdist** (`.tar.gz`) is the sources and `pyproject.toml`; installing from it builds a wheel first.
- A **wheel** (`.whl`) is a zip archive ready to install: files are simply put in place.

```text
greet/
greet/__init__.py
greet-0.1.0.dist-info/
greet-0.1.0.dist-info/WHEEL
greet-0.1.0.dist-info/entry_points.txt
greet-0.1.0.dist-info/METADATA
greet-0.1.0.dist-info/RECORD
```

The `*.dist-info` directory is the installation metadata: the package description, entry points and the list of files with hashes.

## Installing and the entry point

A wheel can be installed into any environment — for example, a new one:

```console
$ uv venv --python 3.15 env
Using CPython 3.15.2 interpreter at: …python.exe
Creating virtual environment at: env
Activate with: env\Scripts\activate
```

```console
$ uv pip install --python env greet-0.1.0-py3-none-any.whl
Using Python 3.15.2 environment at: env
Resolved 1 package in …ms
Prepared 1 package in …ms
Installed 1 package in …ms
 + greet==0.1.0 (from file:///…
```

```console
$ env/Scripts/greet Ann        # Linux/macOS: env/bin/greet Ann
Hello, Ann! (greet 0.1.0)
```

The line `greet = "greet:main"` from `[project.scripts]` became the `greet` executable that calls `greet.main()`.

## The package version

```python
import greet
from importlib.metadata import entry_points, version

print(greet.hello("Bob"), version("greet"))
print([e.value for e in entry_points(group="console_scripts", name="greet")])
```

```text
Hello, Bob! 0.1.0
['greet:main']
```

`importlib.metadata` reads the metadata of installed packages: the version, dependencies, entry points. Keep the version in one place — `pyproject.toml`.

## Common mistakes

- No `[build-system]` — tools fall back to the legacy setuptools build path.
- The version is duplicated in code and in `pyproject.toml` — and they drift apart.
- The package name on PyPI differs from the name for `import` — that is normal (`Pillow` → `PIL`), but keep it in mind.
- Building from the root with a "flat" layout accidentally picks up extra files — the src layout helps.
- Publishing by hand without checking that the built wheel installs.

## Related materials

- [Advanced theory](advanced.en.md): dependencies, the lock file, publishing
- [04 · Modules and packages](../04-modules-and-packages/overview.en.md)

## Sources

- [Python Packaging User Guide: Writing your pyproject.toml](https://packaging.python.org/en/latest/guides/writing-pyproject-toml/)
- [Python Packaging User Guide: Packaging Python Projects](https://packaging.python.org/en/latest/tutorials/packaging-projects/)
- [uv: Building and publishing a package](https://docs.astral.sh/uv/guides/package/)
- [importlib.metadata](https://docs.python.org/3/library/importlib.metadata.html)
- [Entry points specification](https://packaging.python.org/en/latest/specifications/entry-points/)
