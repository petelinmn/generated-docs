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
updated: 2026-12-24
---

# Упаковка и публикация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Модули и пакеты](../04-modules-and-packages/advanced.ru.md#проект-src-раскладка-и-uv), [01 · Окружение и инструменты](../01-environment/basics.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

Пакет `shop` из первых модулей работает на машине автора: его запускают из папки проекта командой `python -m shop.cli`. Чтобы им пользовались другие — коллега, сервер, другой проект — код нужно упаковать: описать зависимости, собрать файл-дистрибутив, который ставится одной командой, и дать команду запуска, которая работает без `python -m`. Модуль объясняет, как устроена такая упаковка и как проверить результат.

К концу модуля читатель умеет:

- описать пакет в `pyproject.toml`: имя, версию, зависимости, команды;
- собрать sdist и wheel и объяснить, чем они различаются;
- установить собранный пакет в чистое окружение и запустить его команду;
- задавать допустимые версии зависимостей и понимать, как сравниваются версии.

## Как устроена упаковка

Аналогия: упаковка — это превращение рецепта в готовое блюдо в контейнере. Рецепт (исходники) подходит тому, кто умеет готовить; контейнер (wheel) достаточно вскрыть и разогреть. Этикетка на контейнере (метаданные) говорит, что внутри, какая версия и что нужно докупить (зависимости).

```mermaid
flowchart LR
    S["исходники + pyproject.toml"] -->|сборка| D["sdist (.tar.gz) и wheel (.whl)"]
    D -->|публикация| I["индекс пакетов (PyPI)"]
    I -->|pip install| E["чистое окружение"]
    D -->|pip install файл| E
    E --> C["команда shopkit"]
```

Определения:

- **Дистрибутив (distribution)** — собранный пакет, который можно установить: sdist или wheel.
- **Бэкенд сборки (build backend)** — программа, которая собирает дистрибутив из исходников (setuptools, hatchling, uv_build).
- **Точка входа (entry point)** — запись, превращающая функцию в консольную команду.
- **Индекс пакетов** — хранилище дистрибутивов, откуда их скачивает `pip` (по умолчанию PyPI).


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

## Сценарий: собрать пакет `shopkit` стандартными средствами

Те же шаги можно выполнить без uv — инструментами, которые есть у любого Python: `venv`, `pip` и `build`. Структура проекта (`src`-раскладка: код лежит в `src/`, чтобы случайно не импортировать его из корня):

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

Сборка, установка в чистое окружение и запуск:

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

В Linux и macOS интерпретатор окружения — `../env/bin/python`, команда — `../env/bin/shopkit`.

### Разбор

- В `dist/` появились два файла: исходный `shopkit-0.1.0.tar.gz` (sdist) и готовый `shopkit-0.1.0-py3-none-any.whl`. В имени wheel `py3-none-any` означает «любой Python 3, без привязки к ОС и архитектуре» — чистый Python-код.
- Внутри wheel лежат только каталог `shopkit/` и `shopkit-0.1.0.dist-info/` с метаданными (`METADATA`, `entry_points.txt`, `RECORD`): установка сводится к копированию файлов.
- `pip` установил не только `shopkit`, но и его зависимость `rich` с её собственными зависимостями (`markdown-it-py`, `mdurl`, `Pygments`): список в `[project].dependencies` обработан автоматически.
- Строка `shopkit = "shopkit.cli:main"` стала исполняемой командой: `pip` создал файл `Scripts/shopkit` (на Linux — `bin/shopkit`), который импортирует `shopkit.cli` и вызывает `main()`.
- Версия `0.1.0` хранится в `pyproject.toml`, а в коде читается через `importlib.metadata.version`: единственный источник — меньше шансов на расхождение.

```python
from importlib.metadata import entry_points, requires, version

print(version("shopkit"), requires("shopkit"))
print([e.value for e in entry_points(group="console_scripts", name="shopkit")])
```

```text
0.1.0 ['rich>=13']
['shopkit.cli:main']
```

## Режим разработки: editable-установка

Пересобирать wheel после каждой правки неудобно. Команда `pip install -e .` ставит пакет «по ссылке»: в окружение попадает указатель на исходники, и изменения в `src/` видны сразу без повторной установки:

```console
$ ../env/Scripts/python -m pip install -e .
$ ../env/Scripts/python -c "import shopkit; print(shopkit.__file__)"
…/shopkit/src/shopkit/__init__.py
```

Путь ведёт в `src/` проекта, а не в `site-packages`. Для разработки пользуются editable-режимом, а для проверки перед публикацией — установкой настоящего wheel в чистое окружение: так обнаруживается файл, который забыли включить в сборку.

## Версии и ограничения зависимостей

Версии сравниваются по правилам PEP 440, а не как строки:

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

- Как строки `"1.10.0" > "1.9.0"` ложно: сравнивается посимвольно, `"1"` меньше `"9"`. Версии нужно сравнивать через `Version`.
- Предварительная версия `2.0.0rc1` меньше финальной `2.0.0`.
- `>=13,<14` — «любая 13.x»: нижняя граница гарантирует нужные возможности, верхняя защищает от несовместимого следующего большого релиза. `~=1.4` означает «1.4 и выше, но ниже 2.0».
- Принцип семантического версионирования (`MAJOR.MINOR.PATCH`): PATCH — исправления, MINOR — новые совместимые возможности, MAJOR — несовместимые изменения. Библиотека указывает **диапазон** версий зависимостей, приложение дополнительно фиксирует точные версии в lock-файле.

## Что включить в пакет и как его публиковать

Минимальный пакет — код и `pyproject.toml`. Для пакета, которым будут пользоваться другие, полезно добавить:

- **README** (`readme = "README.md"`): первое, что видит человек на странице пакета; в нём — назначение, установка и короткий пример использования.
- **Лицензию** (поле `license`): без неё формально нельзя использовать код.
- **Классификаторы и URL** (`classifiers`, `[project.urls]`): помогают найти пакет и перейти к репозиторию и документации.
- **Тесты и проверку типов**: тесты лежат рядом с пакетом, но не попадают в wheel; если в пакете есть аннотации типов, добавляют пустой файл `py.typed`, чтобы анализаторы их учитывали.

Публикация в общедоступный индекс — необратимая операция: версию, однажды загруженную на PyPI, нельзя заменить, а имя занимается навсегда. Поэтому порядок действий таков: собрать пакет, поставить его в чистое окружение и проверить команду; затем загрузить в тестовый индекс (TestPyPI), установить оттуда и только после этого публиковать в основной. Для загрузки используют токен доступа с минимальными правами, а не пароль, и не хранят его в репозитории — токен передают через переменную окружения или секреты системы автоматизации ([CI/CD](../../../cicd/overview.ru.md)).

Для внутренних пакетов компании публичный индекс не нужен: их хранят в приватном индексе или ставят прямо из репозитория (`pip install git+https://…`).

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| поделиться кодом внутри команды | wheel или установка из репозитория | не нужен публичный индекс |
| опубликовать библиотеку | sdist + wheel в PyPI | `pip install` для всех |
| команда, запускаемая из терминала | `[project.scripts]` | без `python -m` |
| разработка пакета | `pip install -e .` | изменения видны сразу |
| проверка перед выпуском | установка wheel в чистое окружение | видны забытые файлы и зависимости |
| фиксация точных версий приложения | lock-файл (uv, pip-tools) | воспроизводимая сборка |
| одноразовый скрипт | не упаковывать | избыточно |

Сравнение с другими языками: wheel — аналог пакета NuGet в C# ([C#](../../../csharp/overview.ru.md)) и tarball из npm; `pyproject.toml` соответствует `.csproj` и `package.json`. Отличие: в Python сборкой занимается сменный бэкенд, а не единственный инструмент платформы.

## Попробуйте сами

1. Что произойдёт, если из wheel убрать `rich` из `dependencies`, а код всё же импортирует `rich`?
2. Как изменить версию до `0.2.0` так, чтобы значение `__version__` в коде обновилось без правок исходников?
3. Установите wheel, затем выполните `pip install -e .` в том же окружении. Откуда будет импортироваться `shopkit`?
4. Почему `Version("2.0.0rc1") < Version("2.0.0")`, и будет ли `pip install "pkg>=1"` устанавливать предрелиз?

<details>
<summary>Ответы</summary>

1. Сборка и установка пройдут, а запуск `shopkit` упадёт с `ModuleNotFoundError: No module named 'rich'`, если в окружении нет `rich`: зависимость нужно объявлять в `dependencies`, иначе её не поставит `pip`.
2. Изменить `version = "0.2.0"` в `pyproject.toml` и пересобрать (или переустановить editable-режим): `importlib.metadata.version("shopkit")` читает метаданные установленной версии.
3. Из `src/` проекта: editable-установка заменяет обычную, поэтому изменения исходников видны сразу.
4. Предварительные версии считаются меньше финальной (`rc` — release candidate). `pip` по умолчанию не ставит предрелизы, если их не запросить явно (`--pre`) или версия не указана точно.

</details>

## Частые ошибки

- Нет `[build-system]` — инструменты используют устаревший путь сборки через setuptools.
- Версия продублирована в коде и в `pyproject.toml` — и они расходятся.
- Имя пакета в PyPI отличается от имени для `import` — это нормально (`Pillow` → `PIL`), но об этом надо помнить.
- Сборка из корня с «плоской» раскладкой случайно захватывает лишние файлы — src-раскладка помогает.
- Публикация вручную без проверки установки собранного wheel.

## Итоги

- Пакет описывается в `pyproject.toml`: имя, версия, зависимости, команды и бэкенд сборки.
- Сборка даёт sdist (исходники) и wheel (готовый к установке архив); wheel ставится копированием файлов.
- `[project.scripts]` превращает функцию в консольную команду; версию храним в одном месте.
- Перед публикацией wheel ставят в чистое окружение и запускают команду; для разработки — `pip install -e .`.
- Версии сравнивают по PEP 440, а диапазоны зависимостей задают `>=` и `<` или `~=`.

**Дальше:** пока код организован через функции, классы и пакеты, но Python позволяет изменять само поведение классов и атрибутов. [Модуль 17](../17-data-model-internals/overview.ru.md) разбирает модель данных: дескрипторы, `__slots__`, метаклассы и устройство памяти.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): зависимости, lock-файл, публикация
- [04 · Модули и пакеты](../04-modules-and-packages/overview.ru.md)

## Источники

- [Python Packaging User Guide: Writing your pyproject.toml](https://packaging.python.org/en/latest/guides/writing-pyproject-toml/)
- [Python Packaging User Guide: Packaging Python Projects](https://packaging.python.org/en/latest/tutorials/packaging-projects/)
- [uv: Building and publishing a package](https://docs.astral.sh/uv/guides/package/)
- [importlib.metadata](https://docs.python.org/3/library/importlib.metadata.html)
- [Entry points specification](https://packaging.python.org/en/latest/specifications/entry-points/)
