---
title: "Exercises: Packaging and publishing"
lang: en
track: python
kind: module
doc: exercises
slug: 16-packaging
part: 2
tags: [packaging,pyproject,wheel,uv,dependencies,pypi,semver]
versions: "Python 3.12+, uv 0.13 (examples: Python 3.15)"
status: draft
updated: 2026-12-04
---

# Exercises: Packaging and publishing

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Name normalization

**Task:** write `normalize(name)` by the index rules (case and `-_.` are not distinguished) and `wheel_name(name, version)` for a pure Python package.

**Expected result:** `my-cool-package` and `my_cool_package-1.2.0-py3-none-any.whl`.

<details><summary>Hint</summary>

`re.sub(r"[-_.]+", "-", name).lower()`.

</details>

<details><summary>Solution</summary>

```python
import re


def normalize(name: str) -> str:
    return re.sub(r"[-_.]+", "-", name).lower()


def wheel_name(name: str, version: str, tag: str = "py3-none-any") -> str:
    return f"{normalize(name).replace('-', '_')}-{version}-{tag}.whl"


print(normalize("My.Cool_Package"))
print(wheel_name("My.Cool_Package", "1.2.0"))
```

```text
my-cool-package
my_cool_package-1.2.0-py3-none-any.whl
```

</details>

## 2. 🟡 Picking a version

**Task:** a function `best_match(spec, available)` returns the highest matching version or `None`; comparison follows PEP 440, not strings (use `packaging`, it is inside pip or installed separately).

**Expected result:** `1.10.2`, `2.0.0`, `None`.

<details><summary>Hint</summary>

`max(..., key=Version, default=None)`; the `2.0.0rc1` pre-release matches `>=2,<2.1`, but `max` still picks `2.0.0`.

</details>

<details><summary>Solution</summary>

```python
from pip._vendor.packaging.specifiers import SpecifierSet
from pip._vendor.packaging.version import Version


def best_match(spec: str, available: list[str]) -> str | None:
    matching = [v for v in available if SpecifierSet(spec).contains(v)]
    return max(matching, key=Version, default=None)


available = ["1.9.0", "1.10.2", "2.0.0rc1", "2.0.0", "2.1.0"]
print(best_match("~=1.9", available))
print(best_match(">=2,<2.1", available))
print(best_match(">=3", available))
```

```text
1.10.2
2.0.0
None
```

</details>

## 3. 🟡 Parsing PEP 723

**Task:** write `parse_script_metadata(source)` that finds the `# /// script … # ///` block and returns its content as a dict (via `tomllib`).

**Expected result:** `{'requires-python': '>=3.12', 'dependencies': ['httpx', 'rich>=13']}`.

<details><summary>Hint</summary>

Strip the `# ` prefix from the lines inside the block.

</details>

<details><summary>Solution</summary>

```python
def parse_script_metadata(source: str) -> dict[str, str]:
    """Extract the TOML text of a PEP 723 `# /// script` block."""
    import tomllib
    lines, inside = [], False
    for line in source.splitlines():
        if line == "# /// script":
            inside = True
        elif line == "# ///" and inside:
            return tomllib.loads("\n".join(lines))
        elif inside:
            lines.append(line[2:] if line.startswith("# ") else line[1:])
    return {}


SCRIPT = """# /// script
# requires-python = ">=3.12"
# dependencies = ["httpx", "rich>=13"]
# ///
print("hi")
"""
print(parse_script_metadata(SCRIPT))
```

```text
{'requires-python': '>=3.12', 'dependencies': ['httpx', 'rich>=13']}
```

</details>

## 4. 🔴 Bumping a version

**Task:** implement `bump(version, part)` for SemVer (`major`/`minor`/`patch`), resetting the lower parts and raising an error for an unknown part.

**Expected result:** `patch 1.4.3`, `minor 1.5.0`, `major 2.0.0`, `unknown part: build`.

<details><summary>Hint</summary>

`match part:` with three branches.

</details>

<details><summary>Solution</summary>

```python
def bump(version: str, part: str) -> str:
    major, minor, patch = (int(x) for x in version.split("."))
    match part:
        case "major":
            return f"{major + 1}.0.0"
        case "minor":
            return f"{major}.{minor + 1}.0"
        case "patch":
            return f"{major}.{minor}.{patch + 1}"
    raise ValueError(f"unknown part: {part}")


for part in ["patch", "minor", "major"]:
    print(part, bump("1.4.2", part))
try:
    bump("1.4.2", "build")
except ValueError as e:
    print(e)
```

```text
patch 1.4.3
minor 1.5.0
major 2.0.0
unknown part: build
```

</details>
