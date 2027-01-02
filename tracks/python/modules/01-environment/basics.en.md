---
title: "Environment and tools: basics"
lang: en
track: python
kind: module
doc: basics
slug: 01-environment
part: 1
tags: [python, interpreter, uv, virtual-environment, pyproject, repl, ruff]
versions: "Python 3.12+ (examples run on 3.13, pip 25.2, rich 15.0)"
status: verified
updated: 2027-01-02
---

# Environment and tools: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** none · **Time:** ~1.5 h

## What this module is about

Before writing programs you need to be able to run them without breaking neighbouring projects. The module solves three tasks: install and run an interpreter (the program that reads Python code and executes it), isolate the dependencies of each project, and describe a project in one configuration file.

The running subject area of the whole track is a small online shop: orders, products, prices. This module takes the simplest part of it: a `shop` package with a function that computes an order total.

By the end of the module the reader can:

- run a file, a module and the interactive shell;
- create a virtual environment and install a package into it;
- explain why `python shop/cli.py` and `python -m shop.cli` behave differently;
- describe a project in `pyproject.toml` and check code style with ruff.

## How it all works

An analogy: a Python project is a workshop, and the interpreter and libraries are tools on a bench. If all the projects of a city use one shared bench, upgrading a hammer for one project breaks another. A virtual environment (venv) is a separate bench for each project: its own interpreter link and its own folder of installed packages.

```mermaid
flowchart LR
    S["System: python 3.13"] --> V1["project A .venv: rich 15"]
    S --> V2["project B .venv: rich 12"]
    V1 --> A["project A code"]
    V2 --> B["project B code"]
    P["pyproject.toml"] -. describes .-> V1
```

Three notions used below:

- **Interpreter** — the `python` executable. The reference implementation is called CPython.
- **Package** — a directory with code that can be imported (`import shop`). Not to be confused with a package from PyPI, the catalogue of published libraries from which `pip` installs them.
- **Dependency** — someone else's library that the project needs.

## Running code

Check the interpreter:

```bash
python --version
```

On Windows with the python.org installer the `py -3` launcher also works. The text below uses `python`.

Three ways to run code.

**A file as a script:**

```bash
python hello.py
```

**A module by name** — the `-m` flag looks for a module among installed ones and in the current folder, the way `import` does:

```bash
python -m pytest
python -m shop.cli
```

**The interactive shell (REPL, read–eval–print loop)** — you type an expression and the result is printed at once. It is handy for checking guesses:

```python
>>> 2 + 3
5
>>> prices = [10, 5.5, 3]
>>> sum(prices)
18.5
```

## The shop's first package

Project structure:

```text
demo/
└── shop/
    ├── __init__.py      # an empty file: turns the folder into a package
    ├── pricing.py
    └── cli.py
```

`shop/pricing.py`:

```python
def total(prices):
    return sum(prices)
```

`shop/cli.py`:

```python
import sys

from shop.pricing import total

if __name__ == "__main__":
    prices = [float(x) for x in sys.argv[1:]]
    print(f"Total: {total(prices):.2f}")
```

Run from the `demo` folder:

```bash
python -m shop.cli 10 5.5 3
```

```text
Total: 18.50
```

Now the same file run as a script:

```bash
python shop/cli.py 10 5.5 3
```

```text
  File ".../demo/shop/cli.py", line 3, in <module>
    from shop.pricing import total
ModuleNotFoundError: No module named 'shop'
```

### Walkthrough

- `sys.argv` is the list of command-line arguments; element zero is the script name, hence the slice `[1:]`.
- The condition `if __name__ == "__main__"` is true only if the file is run directly rather than imported. More in [module 04](../04-modules-and-packages/basics.en.md).
- When running a script Python puts the folder containing the script, that is `demo/shop/`, into the module search path (`sys.path`). The `shop` package lies one level up, so `import shop` does not find it. With `-m` the current folder `demo` goes into the path and the import works.
- A practical rule: package code is run through `python -m package.module` from the project root, not by file path.

## Virtual environment

Creating and checking:

```bash
python -m venv .venv
.venv/Scripts/python -c "import sys; print(sys.prefix != sys.base_prefix)"
```

```text
True
```

On Linux and macOS the environment's interpreter is `.venv/bin/python`. `True` means the interpreter runs inside a virtual environment, not from the system installation.

Installing a package into exactly this environment — by calling `pip` through the environment's interpreter:

```bash
.venv/Scripts/python -m pip install rich
.venv/Scripts/python -m pip freeze
```

```text
markdown-it-py==4.4.0
mdurl==0.1.2
Pygments==2.21.1
rich==15.0.0
```

Checking isolation:

```bash
.venv/Scripts/python -c "import rich; print(rich.__file__)"
python -c "import rich"
```

```text
.../demo/.venv/Lib/site-packages/rich/__init__.py
ModuleNotFoundError: No module named 'rich'
```

### Walkthrough

- `pip install rich` pulled three more packages — the library's own dependencies. `pip freeze` prints everything installed with exact versions; such a list can be saved as the project's requirements.
- The first call found `rich` in the `.venv/.../site-packages` folder, the second (system Python) did not. Environments are isolated: package versions of one project do not affect another.
- Running `python -m pip` instead of plain `pip` guarantees that the package lands in the environment of exactly the interpreter that was called. The error "I installed the package but the import does not work" most often means that `pip` and `python` belong to different environments.
- Activating the environment (`.venv\Scripts\activate` on Windows, `source .venv/bin/activate` on Linux and macOS) is optional: it is enough to call its interpreter by path. Activation only substitutes it for `python` in the current terminal.

## pyproject.toml

The `pyproject.toml` file describes a project in one place: the name, version, supported Python versions, dependencies, tool settings.

```toml
[project]
name = "demo"
version = "0.1.0"
requires-python = ">=3.12"
dependencies = ["rich>=13"]

[tool.ruff]
line-length = 88
```

The `[project]` section is standard and read by all packaging tools. Sections `[tool.<name>]` are reserved for settings of specific tools (ruff, pytest, mypy). So instead of a scatter of `setup.py`, `requirements.txt` and `.flake8` one file remains.

## uv

uv is a modern project manager: it downloads the needed Python version itself, creates the environment, keeps dependencies in `pyproject.toml` and pins exact versions in the `uv.lock` file.

```bash
uv init shop-uv
cd shop-uv
uv add rich
uv run python -c "from importlib.metadata import version; print(version('rich'))"
```

```text
15.0.0
```

- `uv init` creates a project skeleton: `pyproject.toml`, `README.md`, `.gitignore`, a `src/` folder with a package, and a `.python-version` file with the Python version.
- `uv add` appends a dependency to `pyproject.toml`, updates `uv.lock` and installs the package.
- `uv run` checks that the environment matches the project and runs the command in it.

uv is installed separately: `python -m pip install uv` or the [installer](https://docs.astral.sh/uv/getting-started/installation/). The rest of the module does not depend on it: the same steps work through `venv` and `pip`.

## Ruff

Ruff is a fast linter (checks code for typical errors and style violations) and formatter (brings the layout to a uniform shape) in one program.

```bash
python -m pip install ruff
python -m ruff check .
python -m ruff format .
```

`check` reports problems, for example an unsorted import block. `format` rewrites files itself. Ruff does not run the code and does not replace tests ([module 12](../12-testing-pytest/basics.en.md)): it finds classes of errors visible without execution.

## A scenario: handing a project to a colleague

The shop project works on the author's machine. A colleague clones the repository and wants to run it. What they have: the sources and a file listing dependencies. What they lack: the `.venv` folder — it is not stored in Git and is not carried between machines, because it contains paths and binary files tied to a specific computer.

The author's steps:

```bash
.venv/Scripts/python -m pip freeze > requirements.txt
```

The colleague's steps, in the project root:

```bash
python -m venv .venv
.venv/Scripts/python -m pip install -r requirements.txt
.venv/Scripts/python -m shop.cli 1 2
```

```text
Total: 3.00
```

The new environment is built from the list, and `pip freeze` in it prints the same set of packages with the same versions as the author's. The command keeps working without edits: the code does not depend on where the environment lies.

### What matters here

- The list contains both direct dependencies (`rich`) and transitive ones (`mdurl`, `Pygments`, `markdown-it-py`). Exact versions of all packages are needed so that the result does not change with whichever new releases came out between installations.
- If only `rich` is pinned without a version, the colleague gets a different version half a year later and behaviour may differ. So `pyproject.toml` states an allowed range (`rich>=13`), and exact versions are kept in a separate file: `requirements.txt` or `uv.lock`.
- The `pip freeze` list includes everything installed in the environment, development tools like ruff among them. For cleanliness they are moved to a separate dependency group.

### How to tell the environment is "the wrong one"

Signs that the wrong interpreter runs or a package was installed to the wrong place: `ModuleNotFoundError` for a package that was just installed; `pip --version` shows a path outside `.venv`; `sys.prefix` equals `sys.base_prefix`. The check takes seconds: `python -c "import sys; print(sys.executable)"` shows which interpreter actually executes the code.

## When to use what

| Situation | Fits | Why |
|---|---|---|
| quickly check an expression | REPL | instant response, nothing is created |
| a one-off script without dependencies | `python script.py` | the system interpreter is enough |
| a project with dependencies | venv + pip or uv | version isolation |
| running package code | `python -m package.module` | correct imports |
| a reproducible build for a team | uv with `uv.lock` | exact versions for everyone |

| Approach | Isolation | Version pinning | Downloads Python | When to choose |
|---|---|---|---|---|
| `venv` + `pip` | yes | manual (`pip freeze`) | no | standard library, nothing to install |
| uv | yes | `uv.lock` | yes | a new project, teamwork |
| system Python | no | no | no | only for scripts without dependencies |

Competing managers (poetry, conda, pipenv) solve the same tasks; conda is especially common in scientific computing, where more than Python packages are needed.

## Common beginner mistakes

- ❌ Installing packages into the system Python → ✅ create an environment per project.
- ❌ Running the `pip` of one environment and the `python` of another → ✅ call `python -m pip`.
- ❌ Committing `.venv/` to Git → ✅ add it to `.gitignore`: the environment is restored from `pyproject.toml`.
- ❌ Running `python shop/cli.py` in a package with imports → ✅ `python -m shop.cli` from the project root.
- ❌ Not specifying `requires-python` → ✅ record the minimum version so that installing on an old Python ends with a clear error.

## Try it yourself

1. Add a function `discount(total, percent)` to `shop/pricing.py` and call it from `cli.py`. What happens if the file is run as a script rather than through `-m`?
2. Create a second environment `.venv2` and install another version of `rich` into it (`rich==13.9.4`). What does `pip freeze` show in each?
3. Run `python -c "import sys; print(sys.path)"` from the `demo` folder and from another folder. How do the lists differ?

<details>
<summary>Answers</summary>

1. The result is the same as in the walkthrough: the script does not see the `shop` package, `ModuleNotFoundError`. Through `python -m shop.cli` it works: the project root goes into `sys.path`.
2. Each environment keeps its own copy: `.venv` will have 15.0.0, `.venv2` — 13.9.4. The installations do not affect each other.
3. With `-c` the first element of the list is an empty string, that is the current folder: so from `demo` the `shop` package imports, and from another folder it does not.

</details>

## Summary

- Code is run as a script, as a module (`-m`) or in the REPL; package code through `-m` from the project root.
- A virtual environment is an isolated interpreter and set of packages per project.
- `python -m pip` installs packages into the environment of exactly this interpreter.
- `pyproject.toml` is the single file describing a project and tool settings.
- uv combines installing Python, the environment and version pinning; ruff checks and formats code.

**Next:** the environment is ready, but so far it only computes numbers from a list. The [next module](../02-types-and-data-structures/basics.en.md) covers data types: what an object is, how mutable differs from immutable and how to choose between a list, a dictionary and a set.

## Related materials

- Next: [advanced theory](advanced.en.md).
- Next module: [types and data structures](../02-types-and-data-structures/overview.en.md).
- Packaging a project into a publishable package — [module 16](../16-packaging/overview.en.md).

## Sources

- [Python tutorial: virtual environments](https://docs.python.org/3/tutorial/venv.html)
- [Python command-line interface](https://docs.python.org/3/using/cmdline.html)
- [uv projects](https://docs.astral.sh/uv/guides/projects/)
- [Ruff](https://docs.astral.sh/ruff/)
