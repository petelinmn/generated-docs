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
updated: 2026-12-24
---

# Packaging and publishing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Modules and packages](../04-modules-and-packages/advanced.en.md#a-project-the-src-layout-and-uv), [01 · Environment and tools](../01-environment/basics.en.md) · **Time:** ~2.5 h

## What this module is about

The `shop` package from the first modules works on the author's machine: it is run from the project folder with `python -m shop.cli`. For others to use it — a colleague, a server, another project — the code must be packaged: dependencies described, a distribution file built that installs with one command, and a launch command given that works without `python -m`. The module explains how such packaging works and how to check the result.

By the end of the module the reader can:

- describe a package in `pyproject.toml`: name, version, dependencies, commands;
- build an sdist and a wheel and explain how they differ;
- install the built package into a clean environment and run its command;
- specify allowed dependency versions and understand how versions are compared.

## How packaging works

An analogy: packaging is turning a recipe into a ready dish in a container. A recipe (sources) suits someone who can cook; a container (wheel) only needs opening and heating. The label on the container (metadata) says what is inside, which version and what else to buy (dependencies).

```mermaid
flowchart LR
    S["sources + pyproject.toml"] -->|build| D["sdist (.tar.gz) and wheel (.whl)"]
    D -->|publish| I["package index (PyPI)"]
    I -->|pip install| E["clean environment"]
    D -->|pip install file| E
    E --> C["the shopkit command"]
```

Definitions:

- **Distribution** — a built package that can be installed: an sdist or a wheel.
- **Build backend** — a program that builds a distribution from sources (setuptools, hatchling, uv_build).
- **Entry point** — a record that turns a function into a console command.
- **Package index** — a store of distributions from which `pip` downloads them (PyPI by default).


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

## A scenario: building the `shopkit` package with standard tools

The same steps can be done without uv — with tools that every Python has: `venv`, `pip` and `build`. The project structure (the `src` layout: the code lies in `src/` so that it is not accidentally imported from the root):

```text
shopkit/
├── pyproject.toml
└── src/shopkit/
    ├── __init__.py
    └── cli.py
```

`pyproject.toml`:

```toml
[project]
name = "shopkit"
version = "0.1.0"
description = "Small helpers for the demo shop"
requires-python = ">=3.12"
dependencies = ["rich>=13"]

[project.scripts]
shopkit = "shopkit.cli:main"

[build-system]
requires = ["setuptools>=68"]
build-backend = "setuptools.build_meta"

[tool.setuptools.packages.find]
where = ["src"]
```

`src/shopkit/__init__.py`:

```python
"""Helpers for the demo shop."""
from importlib.metadata import version

__version__ = version("shopkit")


def total(prices):
    return round(sum(prices), 2)
```

`src/shopkit/cli.py`:

```python
import sys

from shopkit import __version__, total


def main() -> None:
    prices = [float(x) for x in sys.argv[1:]]
    print(f"total={total(prices)} (shopkit {__version__})")
```

Building, installing into a clean environment and running:

```console
$ python -m pip install build
$ python -m build
Successfully built shopkit-0.1.0.tar.gz and shopkit-0.1.0-py3-none-any.whl
$ python -m venv ../env
$ ../env/Scripts/python -m pip install dist/shopkit-0.1.0-py3-none-any.whl
$ ../env/Scripts/shopkit 10 5.5 3
total=18.5 (shopkit 0.1.0)
$ ../env/Scripts/python -m pip freeze
markdown-it-py==4.4.0
mdurl==0.1.2
Pygments==2.21.1
rich==15.0.0
shopkit @ file:///…/dist/shopkit-0.1.0-py3-none-any.whl#sha256=…
```

On Linux and macOS the environment's interpreter is `../env/bin/python` and the command is `../env/bin/shopkit`.

### Walkthrough

- Two files appeared in `dist/`: the source `shopkit-0.1.0.tar.gz` (sdist) and the ready `shopkit-0.1.0-py3-none-any.whl`. In the wheel's name `py3-none-any` means "any Python 3, not tied to an OS or architecture" — pure Python code.
- Inside the wheel lie only the `shopkit/` directory and `shopkit-0.1.0.dist-info/` with metadata (`METADATA`, `entry_points.txt`, `RECORD`): installation boils down to copying files.
- `pip` installed not only `shopkit` but also its dependency `rich` with its own dependencies (`markdown-it-py`, `mdurl`, `Pygments`): the list in `[project].dependencies` was processed automatically.
- The line `shopkit = "shopkit.cli:main"` became an executable command: `pip` created the file `Scripts/shopkit` (on Linux `bin/shopkit`) that imports `shopkit.cli` and calls `main()`.
- The version `0.1.0` is stored in `pyproject.toml` and read in code through `importlib.metadata.version`: a single source — less chance of divergence.

```python
from importlib.metadata import entry_points, requires, version

print(version("shopkit"), requires("shopkit"))
print([e.value for e in entry_points(group="console_scripts", name="shopkit")])
```

```text
0.1.0 ['rich>=13']
['shopkit.cli:main']
```

## Development mode: editable install

Rebuilding the wheel after each edit is inconvenient. The command `pip install -e .` installs the package "by reference": a pointer to the sources goes into the environment, and changes in `src/` are visible at once without reinstalling:

```console
$ ../env/Scripts/python -m pip install -e .
$ ../env/Scripts/python -c "import shopkit; print(shopkit.__file__)"
…/shopkit/src/shopkit/__init__.py
```

The path leads into the project's `src/`, not into `site-packages`. Development uses the editable mode, and checking before publication uses installing the real wheel into a clean environment: this reveals a file that was forgotten in the build.

## Versions and dependency constraints

Versions are compared by the rules of PEP 440, not as strings:

```python
from packaging.specifiers import SpecifierSet
from packaging.version import Version

print(Version("1.10.0") > Version("1.9.0"), "1.10.0" > "1.9.0", Version("2.0.0rc1") < Version("2.0.0"))
print(Version("13.9.4") in SpecifierSet(">=13,<14"), Version("14.0") in SpecifierSet(">=13,<14"))
print(Version("1.4.2") in SpecifierSet("~=1.4"))
```

```text
True False True
True False
True
```

- As strings `"1.10.0" > "1.9.0"` is false: comparison is character by character, `"1"` is less than `"9"`. Versions must be compared through `Version`.
- The pre-release `2.0.0rc1` is less than the final `2.0.0`.
- `>=13,<14` means "any 13.x": the lower bound guarantees needed features, the upper protects against an incompatible next major release. `~=1.4` means "1.4 and higher but below 2.0".
- The principle of semantic versioning (`MAJOR.MINOR.PATCH`): PATCH — fixes, MINOR — new compatible features, MAJOR — incompatible changes. A library states a **range** of dependency versions, an application additionally pins exact versions in a lock file.

## What to include in a package and how to publish it

A minimal package is code and `pyproject.toml`. For a package that others will use it is useful to add:

- **A README** (`readme = "README.md"`): the first thing a person sees on the package's page; it holds the purpose, installation and a short usage example.
- **A license** (the `license` field): without it the code formally cannot be used.
- **Classifiers and URLs** (`classifiers`, `[project.urls]`): help find the package and go to the repository and documentation.
- **Tests and type checking**: tests lie next to the package but do not go into the wheel; if the package has type annotations, an empty `py.typed` file is added so that checkers take them into account.

Publishing to a public index is an irreversible operation: a version once uploaded to PyPI cannot be replaced, and a name is taken for good. So the order of actions is this: build the package, install it into a clean environment and check the command; then upload to a test index (TestPyPI), install from there and only after that publish to the main one. For uploading an access token with minimal rights is used rather than a password, and it is not stored in the repository — the token is passed through an environment variable or the secrets of an automation system ([CI/CD](../../../cicd/overview.en.md)).

Internal company packages do not need a public index: they are kept in a private index or installed straight from a repository (`pip install git+https://…`).

## When to use what

| Task | Solution | Why |
|---|---|---|
| share code within a team | a wheel or installing from a repository | no public index needed |
| publish a library | sdist + wheel to PyPI | `pip install` for everyone |
| a command run from the terminal | `[project.scripts]` | without `python -m` |
| developing a package | `pip install -e .` | changes are visible at once |
| a check before release | installing the wheel into a clean environment | forgotten files and dependencies show up |
| pinning exact versions of an application | a lock file (uv, pip-tools) | a reproducible build |
| a one-off script | do not package | excessive |

Comparison with other languages: a wheel is an analogue of a NuGet package in C# ([C#](../../../csharp/overview.en.md)) and an npm tarball; `pyproject.toml` corresponds to `.csproj` and `package.json`. The difference: in Python building is done by a replaceable backend rather than a platform's single tool.

## Try it yourself

1. What happens if `rich` is removed from `dependencies` in the wheel but the code still imports `rich`?
2. How to change the version to `0.2.0` so that `__version__` in the code updates without edits to the sources?
3. Install the wheel, then run `pip install -e .` in the same environment. Where will `shopkit` be imported from?
4. Why is `Version("2.0.0rc1") < Version("2.0.0")`, and will `pip install "pkg>=1"` install a pre-release?

<details>
<summary>Answers</summary>

1. Building and installing pass, but running `shopkit` fails with `ModuleNotFoundError: No module named 'rich'` if the environment has no `rich`: a dependency must be declared in `dependencies`, otherwise `pip` will not install it.
2. Change `version = "0.2.0"` in `pyproject.toml` and rebuild (or reinstall in editable mode): `importlib.metadata.version("shopkit")` reads the installed version's metadata.
3. From the project's `src/`: the editable install replaces the ordinary one, so source changes are visible at once.
4. Pre-releases count as less than the final (`rc` is a release candidate). By default `pip` does not install pre-releases unless they are requested explicitly (`--pre`) or the version is specified exactly.

</details>

## Common mistakes

- No `[build-system]` — tools fall back to the legacy setuptools build path.
- The version is duplicated in code and in `pyproject.toml` — and they drift apart.
- The package name on PyPI differs from the name for `import` — that is normal (`Pillow` → `PIL`), but keep it in mind.
- Building from the root with a "flat" layout accidentally picks up extra files — the src layout helps.
- Publishing by hand without checking that the built wheel installs.

## Summary

- A package is described in `pyproject.toml`: name, version, dependencies, commands and the build backend.
- Building yields an sdist (sources) and a wheel (a ready-to-install archive); a wheel is installed by copying files.
- `[project.scripts]` turns a function into a console command; the version is kept in one place.
- Before publishing, the wheel is installed into a clean environment and the command is run; for development — `pip install -e .`.
- Versions are compared by PEP 440, and dependency ranges are set with `>=` and `<` or `~=`.

**Next:** so far code is organised through functions, classes and packages, but Python lets you change the behaviour of classes and attributes themselves. [Module 17](../17-data-model-internals/overview.en.md) covers the data model: descriptors, `__slots__`, metaclasses and memory layout.

## Related materials

- [Advanced theory](advanced.en.md): dependencies, the lock file, publishing
- [04 · Modules and packages](../04-modules-and-packages/overview.en.md)

## Sources

- [Python Packaging User Guide: Writing your pyproject.toml](https://packaging.python.org/en/latest/guides/writing-pyproject-toml/)
- [Python Packaging User Guide: Packaging Python Projects](https://packaging.python.org/en/latest/tutorials/packaging-projects/)
- [uv: Building and publishing a package](https://docs.astral.sh/uv/guides/package/)
- [importlib.metadata](https://docs.python.org/3/library/importlib.metadata.html)
- [Entry points specification](https://packaging.python.org/en/latest/specifications/entry-points/)
