---
title: "Упаковка и публикация: базовая теория"
lang: ru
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

# Упаковка и публикация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [04 · Модули и пакеты](../04-modules-and-packages/advanced.ru.md#проект-src-раскладка-и-uv). Примеры запускались на Python 3.15.2 и uv 0.13.12; пути и время в выводе сокращены до `…`.

## Проект и pyproject.toml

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

| Поле | Значение |
|---|---|
| `name` | имя пакета (distribution) в PyPI |
| `version` | версия (PEP 440) |
| `requires-python` | поддерживаемые версии Python |
| `dependencies` | зависимости, которые ставятся вместе с пакетом |
| `[project.scripts]` | консольные команды |
| `[build-system]` | бэкенд сборки, здесь `uv_build` |

Код пакета:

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

## Wheel и sdist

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

- **sdist** (`.tar.gz`) — исходники и `pyproject.toml`; при установке из него сначала собирается wheel.
- **wheel** (`.whl`) — zip-архив, готовый к установке: файлы просто раскладываются по местам.

```text
greet/
greet/__init__.py
greet-0.1.0.dist-info/
greet-0.1.0.dist-info/WHEEL
greet-0.1.0.dist-info/entry_points.txt
greet-0.1.0.dist-info/METADATA
greet-0.1.0.dist-info/RECORD
```

Каталог `*.dist-info` — метаданные установки: описание пакета, точки входа и список файлов с хешами.

## Установка и точка входа

Wheel ставится в любое окружение — например, в новое:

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

Строка `greet = "greet:main"` из `[project.scripts]` превратилась в исполняемый файл `greet`, который вызывает `greet.main()`.

## Версия пакета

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

`importlib.metadata` читает метаданные установленных пакетов: версию, зависимости, точки входа. Версию храните в одном месте — в `pyproject.toml`.

## Частые ошибки

- Нет `[build-system]` — инструменты используют устаревший путь сборки через setuptools.
- Версия продублирована в коде и в `pyproject.toml` — и они расходятся.
- Имя пакета в PyPI отличается от имени для `import` — это нормально (`Pillow` → `PIL`), но об этом надо помнить.
- Сборка из корня с «плоской» раскладкой случайно захватывает лишние файлы — src-раскладка помогает.
- Публикация вручную без проверки установки собранного wheel.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): зависимости, lock-файл, публикация
- [04 · Модули и пакеты](../04-modules-and-packages/overview.ru.md)

## Источники

- [Python Packaging User Guide: Writing your pyproject.toml](https://packaging.python.org/en/latest/guides/writing-pyproject-toml/)
- [Python Packaging User Guide: Packaging Python Projects](https://packaging.python.org/en/latest/tutorials/packaging-projects/)
- [uv: Building and publishing a package](https://docs.astral.sh/uv/guides/package/)
- [importlib.metadata](https://docs.python.org/3/library/importlib.metadata.html)
- [Entry points specification](https://packaging.python.org/en/latest/specifications/entry-points/)
