---
title: "Packaging and publishing: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 16-packaging
part: 2
tags: [packaging,pyproject,wheel,uv,dependencies,pypi,semver]
versions: "Python 3.12+, uv 0.13 (examples: Python 3.15)"
status: draft
updated: 2026-12-04
---

# Packaging and publishing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2 and uv 0.13.12; the specifiers were checked with the `packaging` library (shipped inside pip).

## Version specifiers

```python
from pip._vendor.packaging.specifiers import SpecifierSet

for spec in ["~=1.4.2", "~=1.4", "==1.4.*", ">=1.4,<2", "!=1.5.0"]:
    s = SpecifierSet(spec)
    ok = [v for v in ["1.4.1", "1.4.2", "1.4.9", "1.5.0", "1.9", "2.0"] if s.contains(v)]
    print(f"{spec:<10}", ok)
```

```text
~=1.4.2    ['1.4.2', '1.4.9']
~=1.4      ['1.4.1', '1.4.2', '1.4.9', '1.5.0', '1.9']
==1.4.*    ['1.4.1', '1.4.2', '1.4.9']
>=1.4,<2   ['1.4.1', '1.4.2', '1.4.9', '1.5.0', '1.9']
!=1.5.0    ['1.4.1', '1.4.2', '1.4.9', '1.9', '2.0']
```

| Notation | Meaning |
|---|---|
| `>=1.4` | at least |
| `>=1.4,<2` | a range |
| `~=1.4.2` | compatible release: `>=1.4.2, ==1.4.*` |
| `~=1.4` | `>=1.4, ==1.*` |
| `==1.4.*` | any 1.4.x |
| `!=1.5.0` | exclude a version |
| `===1.4` | strict string match (rarely needed) |

```python
from pip._vendor.packaging.specifiers import SpecifierSet
from pip._vendor.packaging.version import Version

spec = SpecifierSet(">=1.0")
print(list(spec.filter(["1.5", "2.0rc1"])))    # a final release exists: the pre-release is skipped
print(list(spec.filter(["2.0rc1"])))           # only pre-releases: they are allowed
print(list(SpecifierSet(">=2.0rc1").filter(["1.5", "2.0rc1"])))   # requested explicitly
print(Version("1.10") > Version("1.9"), Version("1.0.post1") > Version("1.0"), Version("1.0rc1") < Version("1.0"))
```

```text
['1.5']
['2.0rc1']
['2.0rc1']
True True True
```

Pre-releases (`rc`, `a`, `b`, `dev`) are selected only when no other matching version exists or the specifier explicitly mentions a pre-release; pip and uv behave the same way (uv has `--prerelease`). Versions are compared per PEP 440, not as strings: `1.10 > 1.9`.

## Extras and dependency groups

```console
$ uv add httpx>=0.28
Using CPython 3.15.2 interpreter at: …python.exe
Creating virtual environment at: .venv
Resolved 7 packages in …ms
   Building greet @ file:///…
      Built greet @ file:///…
Prepared 1 package in …ms
Installed 7 packages in …ms
 + anyio==4.16.0
 + certifi==2026.11.20
 + greet==0.1.0 (from file:///…
 + h11==0.16.0
 + httpcore==1.0.9
 + httpx==0.29.0
 + idna==3.21
```

```console
$ uv add --optional fast orjson>=3.10
Resolved 8 packages in …ms
   Building greet @ file:///…
      Built greet @ file:///…
Prepared 1 package in …ms
Uninstalled 1 package in …ms
Installed 2 packages in …ms
 ~ greet==0.1.0 (from file:///…
 + orjson==3.13.0
```

```console
$ uv add --dev pytest
Resolved 14 packages in …ms
   Building greet @ file:///…
      Built greet @ file:///…
Prepared 1 package in …ms
Uninstalled 1 package in …ms
Installed 7 packages in …ms
 + colorama==0.4.6
 ~ greet==0.1.0 (from file:///…
 + iniconfig==2.3.1
 + packaging==26.4
 + pluggy==1.7.0
 + pygments==2.21.0
 + pytest==9.2.0
```

```toml
[project]
name = "greet"
version = "0.1.0"
description = "Add your description here"
readme = "README.md"
requires-python = ">=3.15"
dependencies = [
    "httpx>=0.28",
]

[project.scripts]
greet = "greet:main"

[project.optional-dependencies]
fast = [
    "orjson>=3.10",
]

[build-system]
requires = ["uv_build>=0.13.12,<0.14.0"]
build-backend = "uv_build"

[dependency-groups]
dev = [
    "pytest>=9.2.0",
]
```

| | `dependencies` | `[project.optional-dependencies]` (extras) | `[dependency-groups]` (PEP 735) |
|---|---|---|---|
| Who installs | all users | a user on demand: `pip install "greet[fast]"` | only the project's developers |
| In the package metadata | yes | yes | no |
| Example | `httpx` | `orjson` for speed | `pytest`, `ruff`, `mypy` |

`uv sync` installs the `dev` group by default; `--no-dev`, `--group`, `--extra`, `--all-extras` control the set.

## The lock file

`uv.lock` pins exact versions of the whole dependency tree for all platforms:

```toml
[[package]]
name = "httpx"
version = "0.29.0"
source = { registry = "https://pypi.org/simple" }
dependencies = [
    { name = "anyio" },
    { name = "certifi" },
    { name = "httpcore" },
    { name = "idna" },
…
```

```console
$ uv tree --depth 2 --no-dev
Resolved 14 packages in …ms
greet v0.1.0
├── httpx v0.29.0
│   ├── anyio v4.16.0
│   ├── certifi v2026.11.20
│   ├── httpcore v1.0.9
│   └── idna v3.21
└── orjson v3.13.0 (extra: fast)
```

- `uv lock` recomputes the lock file, `uv sync` brings `.venv` in line with it, `uv lock --upgrade-package httpx` upgrades one package.
- The lock file is committed to the repository. It does not go into the wheel or the sdist: users of a library only get the ranges from `dependencies`.
- CI uses `uv sync --locked` — an error if the lock file is out of date.

## Package data

Files inside the package directory go into the wheel:

```python
from importlib.resources import files


def formal(name: str) -> str:
    template = files("greet").joinpath("templates/formal.txt").read_text(encoding="utf-8")
    return template.strip().format(name=name)
```

```text
greet/
greet/__init__.py
greet/formal.py
greet/templates/
greet/templates/formal.txt
```

```console
$ uv run python -c "from greet.formal import formal; print(formal('Ann'))"
Good day, Ann.
```

`importlib.resources.files()` finds resources regardless of where and how the package is installed. Paths built from `__file__` break for zip installs and some bundlers.

## Versioning

```console
$ uv version --bump minor --no-sync
Resolved 14 packages in …ms
greet 0.1.0 => 0.2.0
```

```console
$ uv version --bump patch --no-sync
Resolved 14 packages in …ms
greet 0.2.0 => 0.2.1
```

```console
$ uv version --short
0.2.1
```

A common scheme is **semantic versioning** (SemVer): `MAJOR.MINOR.PATCH`, where MAJOR means incompatible changes, MINOR — new features, PATCH — fixes. Other options are calendar versions (`2026.12`) and a version from git tags through backend plugins (`hatch-vcs`, `setuptools-scm`).

## Publishing

The publishing commands were not run for this material: they need an account and a token.

```console
$ uv build
$ uv publish --index testpypi        # trial run on test.pypi.org (index configured in pyproject.toml)
$ uv publish                         # PyPI; token via UV_PUBLISH_TOKEN or trusted publishing
```

- Publish to **TestPyPI** first and install the package from there into a clean environment.
- In CI **trusted publishing** (OIDC) is better: PyPI trusts a specific GitHub Actions workflow, no tokens are stored ([CI/CD track](../../../cicd/overview.en.md)).
- A published version cannot be replaced: the same file cannot be uploaded again even after deletion. A mistake → a new version.

## Best practices

- The src layout, metadata only in `pyproject.toml`, the version in one place.
- Libraries: wide dependency ranges, no strict `==`.
- Applications: the lock file in the repository, `uv sync --locked` in CI.
- Development tools go in dependency groups, not in extras.
- Before publishing — install the wheel into a clean environment and run the tests against it.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [JavaScript: modules](../../../javascript/modules/09-modules/overview.en.md)

## Sources

- [Version specifiers](https://packaging.python.org/en/latest/specifications/version-specifiers/)
- [Dependency groups specification](https://packaging.python.org/en/latest/specifications/dependency-groups/)
- [uv: Managing dependencies](https://docs.astral.sh/uv/concepts/projects/dependencies/)
- [uv: Locking and syncing](https://docs.astral.sh/uv/concepts/projects/sync/)
- [importlib.resources](https://docs.python.org/3/library/importlib.resources.html)
- [uv: Publishing your package](https://docs.astral.sh/uv/guides/package/#publishing-your-package)
- [PyPI: Trusted publishers](https://docs.pypi.org/trusted-publishers/)
