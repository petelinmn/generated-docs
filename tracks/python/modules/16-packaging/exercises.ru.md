---
title: "Упражнения: Упаковка и публикация"
lang: ru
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

# Упражнения: Упаковка и публикация

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Нормализация имён

**Задача:** напишите `normalize(name)` по правилам индекса (регистр и `-_.` не различаются) и `wheel_name(name, version)` для чистого Python-пакета.

**Ожидаемый результат:** `my-cool-package` и `my_cool_package-1.2.0-py3-none-any.whl`.

<details><summary>Подсказка</summary>

`re.sub(r"[-_.]+", "-", name).lower()`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Выбор версии

**Задача:** функция `best_match(spec, available)` возвращает наибольшую подходящую версию или `None`; сравнение — по PEP 440, не строкам (используйте `packaging`, он есть внутри pip или ставится отдельно).

**Ожидаемый результат:** `1.10.2`, `2.0.0`, `None`.

<details><summary>Подсказка</summary>

`max(..., key=Version, default=None)`; предрелиз `2.0.0rc1` подходит под `>=2,<2.1`, но `max` всё равно выберет `2.0.0`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Разбор PEP 723

**Задача:** напишите `parse_script_metadata(source)`, которая находит блок `# /// script … # ///` и возвращает его содержимое как словарь (через `tomllib`).

**Ожидаемый результат:** `{'requires-python': '>=3.12', 'dependencies': ['httpx', 'rich>=13']}`.

<details><summary>Подсказка</summary>

Уберите префикс `# ` у строк внутри блока.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Повышение версии

**Задача:** реализуйте `bump(version, part)` для SemVer (`major`/`minor`/`patch`) с обнулением младших частей и ошибкой для неизвестной части.

**Ожидаемый результат:** `patch 1.4.3`, `minor 1.5.0`, `major 2.0.0`, `unknown part: build`.

<details><summary>Подсказка</summary>

`match part:` с тремя ветками.

</details>

<details><summary>Решение</summary>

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
