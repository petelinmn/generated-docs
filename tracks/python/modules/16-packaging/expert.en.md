---
title: "Packaging and publishing: expert"
lang: en
track: python
kind: module
doc: expert
slug: 16-packaging
part: 2
tags: [packaging,pyproject,wheel,uv,dependencies,pypi,semver]
versions: "Python 3.12+, uv 0.13 (examples: Python 3.15)"
status: draft
updated: 2026-12-04
---

# Packaging and publishing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2 and uv 0.13.12.

## Reference

| Standard | About |
|---|---|
| PEP 517 | the interface between the installer (frontend) and the build backend |
| PEP 518 | `[build-system] requires` — build dependencies |
| PEP 621 | the `[project]` metadata table |
| PEP 639 | `license` as an SPDX expression and `license-files` |
| PEP 660 | editable installs through the backend |
| PEP 723 | metadata in a single-file script |
| PEP 735 | `[dependency-groups]` |
| PEP 751 | the standard lock file `pylock.toml` |
| PEP 440 | versions and specifiers |
| PEP 427 / the wheel specification | the wheel format |

| Backend | Features |
|---|---|
| `uv_build` | fast, pure Python only, the default in `uv init` |
| `hatchling` | extensible with plugins (`hatch-vcs`), flexible file selection |
| `setuptools` | the oldest, C extensions, `setup.py` for complex cases |
| `flit-core` | minimalist, pure Python |
| `pdm-backend` | the PDM backend |
| `maturin`, `scikit-build-core`, `meson-python` | extensions in Rust, CMake, Meson |

| `[project]` field | Purpose |
|---|---|
| `name`, `version`, `description`, `readme` | the basics |
| `requires-python` | Python versions |
| `license`, `license-files` | the license (SPDX, PEP 639) |
| `authors`, `maintainers`, `keywords`, `classifiers` | for PyPI |
| `urls` | links to the repository and documentation |
| `dependencies`, `optional-dependencies` | dependencies and extras |
| `scripts`, `gui-scripts`, `entry-points` | entry points and plugins |
| `dynamic` | fields computed by the backend (for example, the version from git) |

## Internals

### How a build works

1. The frontend (`uv build`, `pip`, `python -m build`) reads `[build-system]` and installs `requires` into a temporary isolated environment.
2. It calls the PEP 517 backend hooks: `build_sdist`, `build_wheel` (and for editable installs `build_editable`, PEP 660).
3. The backend puts the archives into `dist/`. By default `uv build` builds the sdist and the wheel from it: this checks that the sdist is complete.

### Wheel contents

```text
Metadata-Version: 2.3
Name: greet
Version: 0.1.0
Summary: Add your description here
Requires-Python: >=3.15
Description-Content-Type: text/markdown
```

```text
[console_scripts]
greet = greet:main
```

```text
Wheel-Version: 1.0
Generator: uv 0.13.12
Root-Is-Purelib: true
Tag: py3-none-any
```

```text
greet/__init__.py,sha256=cqS0VcfSQkUr9C358hil2D8SCKV57ZuC58Agk1aTNvs,330
greet-0.1.0.dist-info/WHEEL,sha256=kiPuyMTIXtn3KwIlb6zIkrxfbMkdQGyzN-kjAsvva48,81
…
```

`RECORD` lists the files with SHA-256 hashes — the installer uses it to verify the archive and to uninstall the package. Installing a wheel means unpacking into `site-packages` and creating scripts from `entry_points.txt`.

### Wheel name and tags

`greet-0.1.0-py3-none-any.whl` = name-version-Python tag-ABI tag-platform. Pure Python is `py3-none-any`; C extensions get the tags of a specific interpreter and platform:

```python
import sys
import sysconfig

print(sys.implementation.cache_tag, sysconfig.get_platform())
```

```text
cpython-315 win-amd64
```

That is why packages with C code publish many wheels (per platform), and without a matching wheel the installer builds the package from the sdist — a compiler is needed.

### Package names

```python
import re


def normalize(name: str) -> str:                # PEP 503 / name normalization spec
    return re.sub(r"[-_.]+", "-", name).lower()


for n in ["My.Cool_Package", "my-cool-package", "MY__COOL--PACKAGE"]:
    print(f"{n:<18} -> {normalize(n)}")
```

```text
My.Cool_Package    -> my-cool-package
my-cool-package    -> my-cool-package
MY__COOL--PACKAGE  -> my-cool-package
```

Names in the index are normalized: case, `-`, `_` and `.` are not distinguished. In a wheel file name the separators are replaced with `_`. The name for `import` is not tied to the package name:

```python
from importlib.metadata import packages_distributions, version

dists = packages_distributions()            # import name -> distribution names
for module in ["_pytest", "pygments", "hypothesis"]:
    print(module, "->", dists[module])
print("pytest", version("pytest"))
```

```text
_pytest -> ['pytest']
pygments -> ['Pygments']
hypothesis -> ['hypothesis']
pytest 9.2.0
```

### Inline script metadata (PEP 723)

```python
# /// script
# requires-python = ">=3.12"
# dependencies = ["humanize>=4"]
# ///
import humanize

print(humanize.naturalsize(1_500_000), humanize.intcomma(1234567))
```

```console
$ uv run report.py
1.5 MB 1,234,567
```

`uv run` reads the `# /// script` block, creates a cached environment with the dependencies and runs the script. Handy for utilities and prototypes: no `pyproject.toml` and no manual venv.

## Gotchas

- **An editable install** (`uv sync`, `pip install -e .`) links to the sources: code changes are visible immediately, but metadata changes (entry points, dependencies) need a reinstall.
- **Files missing from the wheel**: backends decide differently what to include. Check the archive contents (`python -m zipfile -l dist/*.whl`).
- **sdist ≠ the repository**: not everything goes into the sdist (for example, tests may be missing) — building the wheel from the sdist catches this.
- **The version in `__init__.py` and in `pyproject.toml`** drift apart — use `importlib.metadata.version()` or `dynamic = ["version"]`.
- **`requires-python` with an upper bound** (`<3.14`) forbids installation on newer versions forever for releases already published.
- **A name clash with a standard library module** or a popular package breaks imports.

## Trade-offs and alternatives

- **Upper bounds on dependencies**: they protect against future incompatibilities, but in libraries they cause resolution conflicts. Usually they are not set; compatibility is checked in CI instead.
- **uv / Poetry / PDM / Hatch / pip + pip-tools**: all of them work with `pyproject.toml`; uv is faster and combines managing Python, environments, the lock file and tools.
- **`uv.lock` or `pylock.toml`**: `uv.lock` is richer (cross-platform, groups), `pylock.toml` (PEP 751) is the standard for exchange between tools (`uv export --format pylock.toml`).
- **Distributing an application**: a wheel on PyPI, `uv tool install`/`pipx` for CLIs, a Docker image for services, `zipapp` or PyInstaller for single files.

## Interview questions

<details><summary>1. What is a wheel and how does it differ from an sdist?</summary>

A wheel (`.whl`) is a ready-to-install zip archive: files are copied as is, without a build. An sdist (`.tar.gz`) is the sources with `pyproject.toml`; installing from it builds a wheel first. Both are published.

→ [basics](basics.en.md#wheel-and-sdist)

</details>

<details><summary>2. Why `[build-system]` in `pyproject.toml`?</summary>

It tells the installer (frontend) which build backend to install into a temporary environment and call (PEP 517/518): `uv_build`, `hatchling`, `setuptools`…

→ [expert](expert.en.md#how-a-build-works)

</details>

<details><summary>3. What is a `[project.scripts]` entry point?</summary>

A command description: on installation an executable is created that imports the module and calls the function (`greet = "greet:main"`).

→ [basics](basics.en.md#installing-and-the-entry-point)

</details>

<details><summary>4. How do `dependencies` differ from a lock file?</summary>

`dependencies` are the allowed ranges for the package's users; a lock file (`uv.lock`) pins exact versions of the whole tree for a reproducible application or development environment. The lock file does not go into the published package.

→ [advanced](advanced.en.md#the-lock-file)

</details>

<details><summary>5. What does `~=1.4.2` mean?</summary>

Compatible release: `>=1.4.2, ==1.4.*`.

→ [advanced](advanced.en.md#version-specifiers)

</details>

<details><summary>6. How do extras differ from dependency groups?</summary>

Extras (`[project.optional-dependencies]`) are published and installed by users: `pip install greet[fast]`. Groups (`[dependency-groups]`, PEP 735) are for development (tests, linters) and do not go into the package metadata.

→ [advanced](advanced.en.md#extras-and-dependency-groups)

</details>

<details><summary>7. How do you read a data file from a package?</summary>

`importlib.resources.files("pkg").joinpath("file")` — it also works for zip installs, unlike paths built from `__file__`.

→ [advanced](advanced.en.md#package-data)

</details>

<details><summary>8. How do you find the version of an installed package?</summary>

`importlib.metadata.version("name")` — from the installation metadata; do not duplicate the version by hand in code.

→ [basics](basics.en.md#the-package-version)

</details>

<details><summary>9. Why can't you upload the same version to PyPI again?</summary>

A version on PyPI is immutable: a file with the same name cannot be uploaded even after deletion. A new version is needed (for example, `1.0.1` or `1.0.post1`).

→ [advanced](advanced.en.md#publishing)

</details>

<details><summary>10. What is PEP 723?</summary>

Metadata right inside a script (`# /// script`): dependencies and the Python version; `uv run script.py` creates the environment itself.

→ [expert](expert.en.md#inline-script-metadata-pep-723)

</details>

<details><summary>11. What does the `py3-none-any` tag in a wheel name mean?</summary>

Python tag `py3`, ABI `none`, platform `any`: pure Python, works everywhere. Packages with C extensions have tags like `cp315-cp315-win_amd64`.

→ [expert](expert.en.md#wheel-name-and-tags)

</details>

<details><summary>12. Should a library put upper bounds on its dependencies?</summary>

Usually not: `<2` in a library prevents users from upgrading and causes conflicts. Upper bounds make sense when an incompatibility is known; applications pin versions with a lock file.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Modules and packages](../04-modules-and-packages/expert.en.md)
- [Docker track](../../../docker/overview.en.md)

## Sources

- [PEP 517](https://peps.python.org/pep-0517/)
- [pyproject.toml specification](https://packaging.python.org/en/latest/specifications/pyproject-toml/)
- [Binary distribution format (wheel)](https://packaging.python.org/en/latest/specifications/binary-distribution-format/)
- [Platform compatibility tags](https://packaging.python.org/en/latest/specifications/platform-compatibility-tags/)
- [Names and normalization](https://packaging.python.org/en/latest/specifications/name-normalization/)
- [Inline script metadata](https://packaging.python.org/en/latest/specifications/inline-script-metadata/)
- [PEP 751: A file format to record Python dependencies](https://peps.python.org/pep-0751/)
- [uv: Build backend](https://docs.astral.sh/uv/concepts/build-backend/)
- [uv: Running scripts](https://docs.astral.sh/uv/guides/scripts/)
