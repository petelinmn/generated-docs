---
title: "Упаковка и публикация: продвинутая теория"
lang: ru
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

# Упаковка и публикация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2 и uv 0.13.12; спецификаторы проверены библиотекой `packaging` (входит в pip).

## Спецификаторы версий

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

| Запись | Смысл |
|---|---|
| `>=1.4` | не ниже |
| `>=1.4,<2` | диапазон |
| `~=1.4.2` | совместимый релиз: `>=1.4.2, ==1.4.*` |
| `~=1.4` | `>=1.4, ==1.*` |
| `==1.4.*` | любая 1.4.x |
| `!=1.5.0` | исключить версию |
| `===1.4` | строгое строковое совпадение (почти не нужно) |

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

Предрелизы (`rc`, `a`, `b`, `dev`) выбираются, только если других подходящих версий нет или спецификатор явно упоминает предрелиз; так же ведут себя pip и uv (у uv есть `--prerelease`). Версии сравниваются по PEP 440, а не как строки: `1.10 > 1.9`.

## Extras и группы зависимостей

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
| Кто ставит | все пользователи | пользователь по желанию: `pip install "greet[fast]"` | только разработчики проекта |
| В метаданных пакета | да | да | нет |
| Пример | `httpx` | `orjson` для ускорения | `pytest`, `ruff`, `mypy` |

`uv sync` по умолчанию ставит группу `dev`; `--no-dev`, `--group`, `--extra`, `--all-extras` управляют набором.

## Lock-файл

`uv.lock` фиксирует точные версии всего дерева зависимостей для всех платформ:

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

- `uv lock` пересчитывает lock-файл, `uv sync` приводит `.venv` в соответствие, `uv lock --upgrade-package httpx` обновляет один пакет.
- Lock-файл коммитят в репозиторий. В wheel и sdist он не попадает: пользователи библиотеки получают только диапазоны из `dependencies`.
- В CI используют `uv sync --locked` — ошибка, если lock-файл устарел.

## Данные пакета

Файлы внутри каталога пакета попадают в wheel:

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

`importlib.resources.files()` находит ресурсы независимо от того, где и как установлен пакет. Пути через `__file__` ломаются для zip-установок и некоторых упаковщиков.

## Версионирование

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

Распространённая схема — **семантическое версионирование** (SemVer): `MAJOR.MINOR.PATCH`, где MAJOR — несовместимые изменения, MINOR — новые возможности, PATCH — исправления. Другие варианты — календарные версии (`2026.12`) и версия из git-тегов через плагины бэкенда (`hatch-vcs`, `setuptools-scm`).

## Публикация

Команды публикации в этом материале не запускались: нужен аккаунт и токен.

```console
$ uv build
$ uv publish --index testpypi        # trial run on test.pypi.org (index configured in pyproject.toml)
$ uv publish                         # PyPI; token via UV_PUBLISH_TOKEN or trusted publishing
```

- Сначала публикуют на **TestPyPI** и ставят оттуда пакет в чистое окружение.
- В CI лучше **trusted publishing** (OIDC): PyPI доверяет конкретному workflow GitHub Actions, токены не хранятся ([CI/CD-трек](../../../cicd/overview.ru.md)).
- Опубликованную версию нельзя заменить: тот же файл не загрузить повторно даже после удаления. Ошибка → новая версия.

## Best practices

- src-раскладка, метаданные только в `pyproject.toml`, версия в одном месте.
- Библиотеки: широкие диапазоны зависимостей, без жёстких `==`.
- Приложения: lock-файл в репозитории, `uv sync --locked` в CI.
- Инструменты разработки — в группах зависимостей, а не в extras.
- Перед публикацией — установка wheel в чистое окружение и запуск тестов против него.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [JavaScript: модули](../../../javascript/modules/09-modules/overview.ru.md)

## Источники

- [Version specifiers](https://packaging.python.org/en/latest/specifications/version-specifiers/)
- [Dependency groups specification](https://packaging.python.org/en/latest/specifications/dependency-groups/)
- [uv: Managing dependencies](https://docs.astral.sh/uv/concepts/projects/dependencies/)
- [uv: Locking and syncing](https://docs.astral.sh/uv/concepts/projects/sync/)
- [importlib.resources](https://docs.python.org/3/library/importlib.resources.html)
- [uv: Publishing your package](https://docs.astral.sh/uv/guides/package/#publishing-your-package)
- [PyPI: Trusted publishers](https://docs.pypi.org/trusted-publishers/)
