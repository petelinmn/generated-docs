---
title: "Environment and tools: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 01-environment
part: 1
tags: [python, sys-path, interpreter-selection, dependencies, environment-variables]
versions: "Python 3.12+ (examples: 3.15), uv 0.14"
status: verified
updated: 2027-01-02
---

# Environment and tools: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

This builds on [basics](basics.en.md). It covers what comes up in a working project: which interpreter runs the code, where modules come from, how to keep dependencies reproducible, and how to pass settings through the environment.

## Which interpreter is running

One machine usually has several Pythons: the system one, one from an installer, one per project. The first question behind a strange import error is who actually runs the code:

```python
import sys
import sysconfig

print(sys.executable)                         # the running interpreter
print(sys.version.split()[0])
print(sys.prefix != sys.base_prefix)          # True inside a virtual environment
print(sysconfig.get_paths()["purelib"])       # where pip installs packages for it
```

The last line is the `site-packages` folder that this interpreter's `pip` installs into. If a package is not there, `import` will not find it, even when `pip install` succeeded in another terminal.

The editor picks an interpreter too. VS Code pointed at a different Python underlines a correctly installed package as missing: the code works, the highlighting is wrong. The `Python: Select Interpreter` command points it at the project's `.venv`.

## Module search paths

`import name` looks through the folders in `sys.path` in order and takes the first match. The list is built like this:

1. The launch folder: for `python app.py` it is the folder that holds `app.py`; for `python -m name` and `python -c` it is the current folder.
2. Folders from the `PYTHONPATH` variable.
3. The standard library.
4. The environment's `site-packages`.

The order leads to a common trap: a project file named after a standard library module hides the real module. Here `json.py` with the single line `print("local json")` sits next to `app.py`:

```python
import json

print(json.dumps([1]))
```

```bash
python app.py
```

```text
local json
Traceback (most recent call last):
  File "app.py", line 3, in <module>
    print(json.dumps([1]))
          ^^^^^^^^^^
AttributeError: module 'json' has no attribute 'dumps' (consider renaming '...\json.py' since it has the same name as the standard library module named 'json' and prevents importing that standard library module)
```

The line `local json` shows that your own file was executed. The fix is to rename it. The `-P` flag (or the `PYTHONSAFEPATH` variable) removes the launch folder from the start of the list: `python -P app.py` prints `[1]`.

`PYTHONPATH` adds folders to every Python run in that terminal, other people's programs included. It is handy for a one-off experiment, but project code is better installed into the environment as a package ([module 16](../16-packaging/basics.en.md)).

## Dependencies with uv

Three objects with different roles:

| Object | What it stores | Who changes it | In Git |
|---|---|---|---|
| `pyproject.toml` | direct dependencies and allowed ranges | a person or `uv add` | yes |
| `uv.lock` | exact versions and hashes of all packages, transitive ones included | uv | yes |
| `.venv/` | installed files | uv or pip | no |

The working cycle:

```bash
uv add httpx                 # pyproject.toml + uv.lock + .venv
uv add --dev pytest ruff     # a separate group, not installed by users of the package
uv remove httpx
uv lock --upgrade-package rich   # a newer version inside the allowed range
uv tree                      # who pulled in which package
```

`uv add --dev` creates a `[dependency-groups]` table in `pyproject.toml`:

```toml
[dependency-groups]
dev = [
    "pytest>=9.2.0",
    "ruff>=0.17.8",
]
```

Development tools are for the authors, not for those who run the program. They are left out when building an image: `uv sync --no-dev`.

### `sync`, `--locked` and `--frozen`

`uv sync` brings `.venv` to the state of `uv.lock`. It really does mean "brings": a package installed behind the project's back is removed.

```bash
uv pip install tqdm
uv sync
```

```text
Uninstalled 1 package in 36ms
 - tqdm==4.70.2
```

| Command | If `uv.lock` lags behind `pyproject.toml` | Where it is needed |
|---|---|---|
| `uv sync` | updates `uv.lock` | on your own machine |
| `uv sync --locked` | fails with an error | in CI: a forgotten lock file commit shows at once |
| `uv sync --frozen` | does not compare, installs from `uv.lock` as is | building an image before the whole `pyproject.toml` is copied |

`uv run` accepts the same flags: it performs a `sync` before every run.

## A script with dependencies and no project

A one-off script does not need `pyproject.toml`. Its dependencies go into the file itself, in a comment of a fixed format (PEP 723). `report.py`:

```python
# /// script
# requires-python = ">=3.12"
# dependencies = ["rich>=13"]
# ///
from importlib.metadata import version

print("rich", version("rich").split(".")[0])
```

```bash
uv run report.py
```

```text
rich 15
```

uv read the header, created a temporary environment in its cache and ran the file there. `uv add --script report.py httpx` adds a dependency to the header. Plain `python report.py` does not read the header: to it this is a comment.

A tool needed only as a command is run with `uvx`: `uvx ruff check .` installs it into a separate environment and leaves the project unchanged.

## Environment variables

Settings that differ between machines are passed through environment variables. The syntax depends on the shell:

| Shell | For one run | Until the terminal is closed |
|---|---|---|
| bash, zsh | `APP_ENV=dev python app.py` | `export APP_ENV=dev` |
| PowerShell | — | `$env:APP_ENV = "dev"` |
| cmd | — | `set APP_ENV=dev` |

```python
import os

os.environ["APP_ENV"] = "dev"                  # normally set by the shell
print(os.environ["APP_ENV"])
print(os.environ.get("APP_DEBUG", "0"))        # a default when the variable is absent
print(type(os.environ.get("APP_ENV")).__name__)
```

```text
dev
0
str
```

The value is always a string: `"0"` and `"false"` are true in an `if`, so numbers and flags are converted explicitly. A validated settings schema and reading `.env` files are covered in the [config-management](../../recipes/config-management/overview.en.md) recipe.

Secrets do not go into `pyproject.toml`, source code or Git: pass them through environment variables or a secret store.

## Development mode

`python -X dev` turns on checks that are off by default: warnings about unclosed files, asyncio debugging, debug checks of memory.

```bash
python -X dev -c "open('data.txt', 'w')"
```

```text
<string>:1: ResourceWarning: unclosed file <_io.TextIOWrapper name='data.txt' mode='w' encoding='utf-8'>
ResourceWarning: Enable tracemalloc to get the object allocation traceback
```

Without the flag the same command is silent. The mode is useful locally and in test runs; in production it only slows things down.

## Best practices

- One environment per project, always in `.venv` at the root: editors and uv find it there.
- In `requires-python`, the minimum version that the tests check.
- `pyproject.toml` and `uv.lock` in Git, `.venv/` in `.gitignore`.
- In CI, `uv sync --locked`, then the tests.
- Development tools in the `dev` group.
- Install only through `uv add` or `python -m pip` of the project's interpreter.

## Common mistakes

- ❌ Install a package with `uv pip install` and wonder why it vanished → ✅ `uv add`: `sync` removes everything that is not in `uv.lock`.
- ❌ Delete `uv.lock` to update one package → ✅ `uv lock --upgrade-package name`: the other versions stay the same.
- ❌ Name a file `random.py`, `json.py` or `types.py` → ✅ a name that the standard library does not use.
- ❌ Keep `PYTHONPATH` in the system settings → ✅ install your package into the project environment.
- ❌ `set APP_ENV=dev` in PowerShell (it creates a PowerShell variable, not an environment one) → ✅ `$env:APP_ENV = "dev"`.

## Related materials

- Deeper: [expert theory](expert.en.md) — interpreter flags, how venv works, and the bytecode cache.
- Imports and `sys.path` from the inside: [module 04](../04-modules-and-packages/overview.en.md).
- Building and publishing a package: [module 16](../16-packaging/overview.en.md).
- The JavaScript counterpart: [environment](../../../javascript/modules/01-environment/overview.en.md).

## Sources

- [Python: sys.path](https://docs.python.org/3/library/sys.html#sys.path)
- [Python: The initialization of the sys.path module search path](https://docs.python.org/3/library/sys_path_init.html)
- [Python: Development Mode](https://docs.python.org/3/library/devmode.html)
- [uv: project dependencies](https://docs.astral.sh/uv/concepts/projects/dependencies/)
- [uv: locking and syncing](https://docs.astral.sh/uv/concepts/projects/sync/)
- [uv: running scripts](https://docs.astral.sh/uv/guides/scripts/)
- [PEP 723: Inline script metadata](https://peps.python.org/pep-0723/)
