---
title: "Environment and tools: expert"
lang: en
track: python
kind: module
doc: expert
slug: 01-environment
part: 1
tags: [python, interpreter, sys-path, virtual-environment, pyproject, uv]
versions: "Python 3.12+ (examples: 3.15), uv 0.14"
status: verified
updated: 2027-01-02
---

# Environment and tools: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

This builds on [advanced theory](advanced.en.md). It is a reference for running CPython and uv, with the structure of a virtual environment, the bytecode cache, and the traps.

## Ways to run code

| Command | What runs | `sys.argv[0]` | `sys.path[0]` |
|---|---|---|---|
| `python app.py` | a file | the path as written | the file's folder |
| `python -m pkg.mod` | a module found by import | full path of the module file | the current folder |
| `python -m pkg` | `pkg/__main__.py` | full path of `__main__.py` | the current folder |
| `python pkg` or `python app.zip` | `__main__.py` inside the folder or archive | the path as written | the folder or archive itself |
| `python -c "code"` | a string | `-c` | `''` (the current folder) |
| `python -` | standard input | `-` | `''` |
| `python` | the REPL | `''` | `''` |

Interpreter flags come before the file. Everything after the file name, `-m mod` or `-c code` goes to `sys.argv` unchanged, `--` included. `start.py`:

```python
import sys

print("name:", __name__)
print("spec:", __spec__.name if __spec__ else None)
print("argv tail:", sys.argv[1:])
```

```bash
python start.py -- --fast
python -m start --fast
```

```text
name: __main__
spec: None
argv tail: ['--', '--fast']
name: __main__
spec: start
argv tail: ['--fast']
```

`__name__` equals `__main__` in both cases. The real module name of a `-m` run is kept in `__spec__.name`; thanks to `__spec__` and `__package__` relative imports work there, and they do not when a file is run by its path.

## Interpreter flags

| Flag | Variable | Effect |
|---|---|---|
| `-P` | `PYTHONSAFEPATH` | do not add the launch folder to `sys.path` |
| `-E` | — | ignore `PYTHON*` variables |
| `-s` | `PYTHONNOUSERSITE` | do not add the user `site-packages` |
| `-I` | — | isolation: `-E`, `-P` and `-s` together |
| `-S` | — | do not import `site`: no `site-packages` and no `.pth` files |
| `-i` | `PYTHONINSPECT` | stay in the REPL after the script |
| `-u` | `PYTHONUNBUFFERED` | do not buffer stdout and stderr: container logs show up at once |
| `-O`, `-OO` | `PYTHONOPTIMIZE` | drop `assert`; `-OO` drops docstrings too |
| `-B` | `PYTHONDONTWRITEBYTECODE` | do not write `.pyc` |
| `-W action` | `PYTHONWARNINGS` | warning handling: `error`, `ignore`, `always`, `once` |
| `-v` | `PYTHONVERBOSE` | print every import |
| `-X dev` | `PYTHONDEVMODE` | development mode |
| `-X importtime` | `PYTHONPROFILEIMPORTTIME` | time of every import |
| `-X utf8[=0\|1]` | `PYTHONUTF8` | UTF-8 mode |
| `-X faulthandler` | `PYTHONFAULTHANDLER` | a traceback when the process crashes |
| `-X tracemalloc[=N]` | `PYTHONTRACEMALLOC` | track memory allocations |
| `-X pycache_prefix=PATH` | `PYTHONPYCACHEPREFIX` | put `.pyc` files into a separate tree |
| `-X frozen_modules=[on\|off]` | `PYTHON_FROZEN_MODULES` | modules built into the interpreter |
| `-X lazy_imports=[all\|normal]` | `PYTHON_LAZY_IMPORTS` | lazy imports (3.15) |

Without a matching flag: `PYTHONPATH` (search folders), `PYTHONHOME` (location of the standard library), `PYTHONSTARTUP` (a file executed when the REPL starts), `PYTHONHASHSEED` (fixes string hashes), `PYTHONIOENCODING`, `PYTHONBREAKPOINT`, `PYTHON_COLORS`. `python --help-all` prints the full list; the values in effect are in `sys.flags`.

### Exit codes

| How the program ended | Code |
|---|---|
| reached the end, `sys.exit()` or `sys.exit(None)` | 0 |
| `sys.exit(3)` | 3 |
| `sys.exit("bad input")` | 1, the string is printed to stderr |
| an unhandled exception | 1 |
| an error in interpreter arguments, or no such file | 2 |

## What happens at startup

1. The interpreter finds its executable and looks for `pyvenv.cfg` next to it or one level up. If the file exists, `sys.prefix` points to the environment, and the standard library is taken from the `home` folder.
2. The initial `sys.path` is built: `PYTHONPATH`, the archive and the folders of the standard library.
3. The `site` module is imported. It adds `site-packages`, then reads the `.pth` files in it: each line is an extra search folder. Development installs (`pip install -e`) work through them.
4. The launch folder goes to the start of `sys.path`, unless `-P` or `-I` is given.
5. The code is compiled to bytecode and runs in the `__main__` module. Imported modules are cached in `__pycache__`, the script itself is not.

`python -m site` prints `sys.path` and the user folders. A slow start is examined with `-X importtime`; sorting by the second column shows the most expensive modules:

```bash
python -X importtime -c "import json" 2>&1 | sort -t'|' -k2 -n | tail -4
```

```text
import time:      2727 |      11093 | site
import time:      1524 |      20114 |     re
import time:      1664 |      23735 |   json.decoder
import time:      1317 |      26766 | json
```

The numbers are microseconds: a module's own time and the time including nested imports. Of the 27 ms spent importing `json`, twenty went to `re` and its dependencies.

## The structure of a virtual environment

```text
.venv/
├── pyvenv.cfg                   # what makes the folder an environment
├── Scripts/  (bin/ on Linux)    # the interpreter, pip, activate, commands of packages
├── Lib/site-packages/           # installed packages (lib/python3.15/site-packages on Linux)
└── Include/
```

```text
home = C:\...\Python315
include-system-site-packages = false
version = 3.15.3
executable = C:\...\Python315\python.exe
command = C:\...\python.exe -m venv C:\...\demo\.venv
```

On Linux and macOS the environment's interpreter is a symbolic link to the base one; on Windows it is a small redirector program. The standard library is not copied. The consequences:

- removing or moving the base Python breaks the environment; updating the patch version in place is usually safe (`python -m venv --upgrade`);
- going from 3.14 to 3.15 needs a new environment: the `site-packages` path and compiled extensions are tied to the version;
- commands in `Scripts/` contain the absolute path of the interpreter. After the `.venv` folder is renamed, `python` itself works, while `pip` and the other commands fail.

| `python -m venv` option | Effect |
|---|---|
| `--system-site-packages` | packages of the base Python are visible |
| `--clear` | empty the folder before creation |
| `--upgrade` | switch to a Python upgraded in place |
| `--upgrade-deps` | update `pip` from PyPI |
| `--without-pip` | do not install `pip` |
| `--prompt NAME` | the name in the terminal prompt |
| `--symlinks`, `--copies` | links or copies of the executable |
| `--without-scm-ignore-files` | do not create a `.gitignore` inside (3.13+) |

## The bytecode cache

On import CPython saves bytecode to `__pycache__/name.cpython-315.pyc`; with `-O` it goes to a separate file, `name.cpython-315.opt-1.pyc`. The `.pyc` header stores the modification time and size of the source. If both match, the source is not read. An edit with the same size and time goes unnoticed:

```python
import os
import pathlib
import py_compile
import subprocess
import sys

source = pathlib.Path("rates.py")


def rate() -> str:
    command = [sys.executable, "-c", "import rates; print(rates.VAT)"]
    return subprocess.run(command, capture_output=True, text=True).stdout.strip()


source.write_bytes(b"VAT = 20\n")
print("first import:", rate())

saved = source.stat()
source.write_bytes(b"VAT = 22\n")                                  # same size
os.utime(source, ns=(saved.st_atime_ns, saved.st_mtime_ns))        # same time
print("edited, same mtime and size:", rate())

mode = py_compile.PycInvalidationMode.CHECKED_HASH
py_compile.compile("rates.py", invalidation_mode=mode)
source.write_bytes(b"VAT = 25\n")
os.utime(source, ns=(saved.st_atime_ns, saved.st_mtime_ns))
print("hash-based cache:", rate())
```

```text
first import: 20
edited, same mtime and size: 20
hash-based cache: 25
```

The `CHECKED_HASH` mode stores a hash of the source instead of the time and checks it on every import. `UNCHECKED_HASH` checks nothing: it suits immutable images and reproducible builds. For a whole folder: `python -m compileall --invalidation-mode checked-hash src`.

## uv reference

| Command | Effect |
|---|---|
| `uv init [--package \| --bare \| --script]` | create a project, only `pyproject.toml`, or a script |
| `uv add`, `uv remove` | change dependencies, the lock file and the environment |
| `uv sync` | bring `.venv` to the lock file |
| `uv lock [--upgrade \| --upgrade-package X]` | resolve versions again |
| `uv run CMD` | synchronize and run |
| `uv run --with X CMD` | add a package for one run |
| `uv tree` | the dependency tree |
| `uv export` | the lock file in the `requirements.txt` format |
| `uvx TOOL`, `uv tool install TOOL` | a tool in its own environment: once or permanently |
| `uv python install 3.15`, `uv python list` | manage Python versions |
| `uv python pin 3.15` | write the version to `.python-version` |
| `uv venv`, `uv pip …` | a replacement for `venv` and `pip` without a project |
| `uv build`, `uv publish` | build and publish a package |
| `uv cache clean` | empty the shared cache |

uv keeps downloaded packages in a shared cache and attaches them to environments with hard links or file system clones, so a second environment with the same packages is created almost instantly. uv takes the Python version from `--python`, the `UV_PYTHON` variable, `.python-version`, then `requires-python`. If none fits, it downloads one; `UV_PYTHON_DOWNLOADS=never` forbids that.

## Traps

### 1. An activated environment and `uv run`

Activation changes `PATH` and the `VIRTUAL_ENV` variable. `uv run` in a project folder still uses that project's `.venv` and only warns about the mismatch. The `--active` flag tells it to take the activated environment.

### 2. Two Pythons and one pip

The `pip` command is the first one found in `PATH`, and it may belong to another interpreter. `pip --version` prints the path and the Python version it belongs to. `python -m pip` rules the mismatch out.

### 3. `assert` disappears with `-O`

```bash
python -O -c "assert False; print('no assert', __debug__)"
```

```text
no assert False
```

A permission or input check written as `assert` does not run in an optimized launch. Use `if` and `raise` for checks.

### 4. The default encoding

Since Python 3.15 UTF-8 mode is on by default (PEP 686): `open()` without `encoding` reads UTF-8 on every system. Before 3.15, Windows with a Russian locale used `cp1251`:

```bash
python3.15 -c "import sys; print(sys.flags.utf8_mode, open('mod.py').encoding)"
python3.13 -c "import sys; print(sys.flags.utf8_mode, open('mod.py').encoding)"
```

```text
1 utf-8
0 cp1251
```

Code that must also work on older versions needs an explicit `encoding="utf-8"`.

### 5. The system Python on Linux

On Debian, Ubuntu and Fedora, `pip install` outside an environment fails with `externally-managed-environment` (PEP 668): the package manager relies on the system Python. The `--break-system-packages` workaround can break system utilities; use a virtual environment.

### 6. Output does not appear in container logs

When stdout is not a terminal, Python collects output in blocks, and the last lines are lost if the process is killed. `-u` or `PYTHONUNBUFFERED=1` helps.

## Interview questions

<details>
<summary>1. How does <code>python app/cli.py</code> differ from <code>python -m app.cli</code>?</summary>

`sys.path[0]` differs (the file's folder versus the current one), and so does the presence of `__spec__`. With `-m` the `app` package and its `__init__.py` are imported first, and relative imports work. `__name__` is `__main__` in both cases.

</details>

<details>
<summary>2. How does the interpreter know that it is in a virtual environment?</summary>

By the `pyvenv.cfg` file next to the executable or one level up. Neither the `VIRTUAL_ENV` variable nor activation is needed: running the interpreter from `.venv` is enough.

</details>

<details>
<summary>3. How do <code>sys.prefix</code> and <code>sys.base_prefix</code> differ?</summary>

`sys.prefix` points to the current environment, `sys.base_prefix` to the Python installation it was created from. Outside an environment they are equal.

</details>

<details>
<summary>4. Can <code>.venv</code> be copied to another server?</summary>

No. Its commands contain absolute paths, `pyvenv.cfg` refers to the base Python, and binary extensions are built for a specific OS, architecture and version. Move `pyproject.toml` and the lock file instead.

</details>

<details>
<summary>5. Why a lock file if <code>pyproject.toml</code> already has versions?</summary>

`pyproject.toml` holds ranges of direct dependencies. The lock file fixes exact versions and hashes of all packages, transitive ones included: two installs on different days give the same result.

</details>

<details>
<summary>6. How does <code>uv sync --locked</code> differ from <code>--frozen</code>?</summary>

`--locked` checks that `uv.lock` matches `pyproject.toml` and fails on a mismatch. `--frozen` does not compare and installs from the lock file as is.

</details>

<details>
<summary>7. What does the <code>-I</code> flag do, and when is it needed?</summary>

It ignores `PYTHON*` variables and does not add the launch folder or the user `site-packages`. System scripts need it, and so does processing other people's files: a `json.py` planted nearby will not be executed.

</details>

<details>
<summary>8. Does <code>.pyc</code> make a program run faster?</summary>

No, only the import: reading and compiling the source are skipped. The same bytecode is executed. A script run directly is not cached.

</details>

<details>
<summary>9. Why can an edit to a file have no effect?</summary>

The cache is checked by modification time and size: if neither changed, the old `.pyc` is used. More often the cause is different: the wrong file was imported, which `module.__file__` shows.

</details>

<details>
<summary>10. How does <code>uv run --with X</code> differ from <code>uv add X</code>?</summary>

`--with` adds the package to a temporary environment for one run and does not change `pyproject.toml` or `uv.lock`. `uv add` makes it a permanent dependency of the project.

</details>

<details>
<summary>11. What code does a program return after <code>sys.exit("error")</code>?</summary>

1: the string is printed to stderr. A number is returned as is, `None` gives 0. `sys.exit` raises `SystemExit`, so `finally` blocks run.

</details>

## Trade-offs and alternatives

| Tool | Strength | Limitation | When to choose |
|---|---|---|---|
| `venv` + `pip` | present in every Python installation | no lock file and no Python version management | a learning example, a minimal image |
| uv | one fast tool: Python, environments, lock file, build | installed separately | a new project |
| Poetry | a mature lock file and publishing | slower than uv; installing Python is experimental (`poetry python install`, 2.1+) | the project already uses it |
| Conda, Pixi | packages beyond Python: CUDA, GDAL, compilers | their own repositories and format | scientific computing with native dependencies |
| A container | isolates system libraries too | a longer edit cycle | deployment ([Docker track](../../../docker/overview.en.md)) |

## Related materials

- [Basics](basics.en.md) and [advanced theory](advanced.en.md).
- The import mechanism: [module 04](../04-modules-and-packages/expert.en.md).
- Package formats and builds: [module 16](../16-packaging/expert.en.md).
- Counterparts: [JavaScript: environment](../../../javascript/modules/01-environment/overview.en.md), [the .NET platform](../../../csharp/modules/01-dotnet-platform/overview.en.md).

## Sources

- [Python: Command line and environment](https://docs.python.org/3/using/cmdline.html)
- [Python: The initialization of the sys.path module search path](https://docs.python.org/3/library/sys_path_init.html)
- [Python: venv](https://docs.python.org/3/library/venv.html)
- [Python: site](https://docs.python.org/3/library/site.html)
- [Python: py_compile](https://docs.python.org/3/library/py_compile.html)
- [PEP 686: Make UTF-8 mode default](https://peps.python.org/pep-0686/)
- [PEP 668: Externally managed environments](https://peps.python.org/pep-0668/)
- [uv: CLI reference](https://docs.astral.sh/uv/reference/cli/)
- [uv: Python versions](https://docs.astral.sh/uv/concepts/python-versions/)
- [uv: Caching](https://docs.astral.sh/uv/concepts/cache/)
