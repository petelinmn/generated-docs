---
title: "Упаковка и публикация: экспертная теория"
lang: ru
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

# Упаковка и публикация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2 и uv 0.13.12.

## Справочник

| Стандарт | О чём |
|---|---|
| PEP 517 | интерфейс между установщиком (frontend) и бэкендом сборки |
| PEP 518 | `[build-system] requires` — зависимости сборки |
| PEP 621 | таблица `[project]` с метаданными |
| PEP 639 | `license` как SPDX-выражение и `license-files` |
| PEP 660 | editable-установки через бэкенд |
| PEP 723 | метаданные в одиночном скрипте |
| PEP 735 | `[dependency-groups]` |
| PEP 751 | стандартный lock-файл `pylock.toml` |
| PEP 440 | версии и спецификаторы |
| PEP 427 / спецификация wheel | формат wheel |

| Бэкенд | Особенности |
|---|---|
| `uv_build` | быстрый, только чистый Python, по умолчанию в `uv init` |
| `hatchling` | расширяемый плагинами (`hatch-vcs`), гибкий выбор файлов |
| `setuptools` | самый старый, C-расширения, `setup.py` для сложных случаев |
| `flit-core` | минималистичный, чистый Python |
| `pdm-backend` | бэкенд PDM |
| `maturin`, `scikit-build-core`, `meson-python` | расширения на Rust, CMake, Meson |

| Поле `[project]` | Назначение |
|---|---|
| `name`, `version`, `description`, `readme` | основное |
| `requires-python` | версии Python |
| `license`, `license-files` | лицензия (SPDX, PEP 639) |
| `authors`, `maintainers`, `keywords`, `classifiers` | для PyPI |
| `urls` | ссылки на репозиторий и документацию |
| `dependencies`, `optional-dependencies` | зависимости и extras |
| `scripts`, `gui-scripts`, `entry-points` | точки входа и плагины |
| `dynamic` | поля, которые вычисляет бэкенд (например, версия из git) |

## Внутреннее устройство

### Как устроена сборка

1. Frontend (`uv build`, `pip`, `python -m build`) читает `[build-system]` и ставит `requires` во временное изолированное окружение.
2. Вызывает хуки бэкенда PEP 517: `build_sdist`, `build_wheel` (а для editable — `build_editable`, PEP 660).
3. Бэкенд кладёт архивы в `dist/`. `uv build` по умолчанию собирает sdist, а wheel — из него: так проверяется, что sdist полон.

### Содержимое wheel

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

`RECORD` перечисляет файлы с хешами SHA-256 — по нему установщик проверяет архив и удаляет пакет. Установка wheel — это распаковка в `site-packages` и создание скриптов по `entry_points.txt`.

### Имя и теги wheel

`greet-0.1.0-py3-none-any.whl` = имя-версия-Python-тег-ABI-тег-платформа. Чистый Python — `py3-none-any`; расширения на C — теги конкретного интерпретатора и платформы:

```python
import sys
import sysconfig

print(sys.implementation.cache_tag, sysconfig.get_platform())
```

```text
cpython-315 win-amd64
```

Поэтому пакеты с C-кодом публикуют много wheel (по платформам), а без подходящего wheel установщик собирает пакет из sdist — нужен компилятор.

### Имена пакетов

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

Имена в индексе нормализуются: регистр, `-`, `_` и `.` не различаются. В имени файла wheel разделители заменены на `_`. Имя для `import` с именем пакета не связано:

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

### Метаданные в скрипте (PEP 723)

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

`uv run` читает блок `# /// script`, создаёт кэшированное окружение с зависимостями и запускает скрипт. Удобно для утилит и прототипов: нет ни `pyproject.toml`, ни ручного venv.

## Подвохи

- **Editable-установка** (`uv sync`, `pip install -e .`) ставит ссылку на исходники: изменения кода видны сразу, но изменения метаданных (точки входа, зависимости) требуют переустановки.
- **Файлы не попали в wheel**: бэкенды по-разному решают, что включать. Проверяйте содержимое архива (`python -m zipfile -l dist/*.whl`).
- **sdist ≠ репозиторий**: в sdist попадает не всё (например, тесты могут отсутствовать) — сборка wheel из sdist это ловит.
- **Версия в `__init__.py` и `pyproject.toml`** расходятся — используйте `importlib.metadata.version()` или `dynamic = ["version"]`.
- **`requires-python` с верхней границей** (`<3.14`) запрещает установку на новых версиях навсегда для уже опубликованных релизов.
- **Конфликт имени с модулем стандартной библиотеки** или популярным пакетом ломает импорт.

## Компромиссы и альтернативы

- **Верхние границы зависимостей**: защищают от будущих несовместимостей, но у библиотек вызывают конфликты разрешения. Обычно их не ставят, а проверяют совместимость в CI.
- **uv / Poetry / PDM / Hatch / pip + pip-tools**: все работают с `pyproject.toml`; uv быстрее и объединяет управление Python, окружениями, lock-файлом и инструментами.
- **`uv.lock` или `pylock.toml`**: `uv.lock` богаче (кросс-платформенный, группы), `pylock.toml` (PEP 751) — стандарт для обмена между инструментами (`uv export --format pylock.toml`).
- **Распространение приложения**: wheel в PyPI, `uv tool install`/`pipx` для CLI, образ Docker для сервисов, `zipapp` или PyInstaller для одиночных файлов.

## Вопросы с собеседований

<details><summary>1. Что такое wheel и чем он отличается от sdist?</summary>

Wheel (`.whl`) — готовый к установке zip-архив: файлы копируются как есть, без сборки. Sdist (`.tar.gz`) — исходники с `pyproject.toml`, при установке из него сначала собирается wheel. Публикуют оба.

→ [basics](basics.ru.md#wheel-и-sdist)

</details>

<details><summary>2. Зачем `[build-system]` в `pyproject.toml`?</summary>

Он говорит установщику (frontend), какой бэкенд сборки поставить во временное окружение и вызвать (PEP 517/518): `uv_build`, `hatchling`, `setuptools`…

→ [expert](expert.ru.md#как-устроена-сборка)

</details>

<details><summary>3. Что такое точка входа `[project.scripts]`?</summary>

Описание команды: при установке создаётся исполняемый файл, который импортирует модуль и вызывает функцию (`greet = "greet:main"`).

→ [basics](basics.ru.md#установка-и-точка-входа)

</details>

<details><summary>4. Чем `dependencies` отличаются от lock-файла?</summary>

`dependencies` — допустимые диапазоны для пользователей пакета; lock-файл (`uv.lock`) фиксирует точные версии всего дерева для воспроизводимой среды приложения или разработки. В опубликованный пакет lock-файл не попадает.

→ [advanced](advanced.ru.md#lock-файл)

</details>

<details><summary>5. Что значит `~=1.4.2`?</summary>

Совместимый релиз: `>=1.4.2, ==1.4.*`.

→ [advanced](advanced.ru.md#спецификаторы-версий)

</details>

<details><summary>6. Чем extras отличаются от групп зависимостей?</summary>

Extras (`[project.optional-dependencies]`) публикуются и ставятся пользователями: `pip install greet[fast]`. Группы (`[dependency-groups]`, PEP 735) — для разработки (тесты, линтеры), в метаданные пакета не попадают.

→ [advanced](advanced.ru.md#extras-и-группы-зависимостей)

</details>

<details><summary>7. Как прочитать файл данных из пакета?</summary>

`importlib.resources.files("pkg").joinpath("file")` — работает и для zip-установок, в отличие от путей через `__file__`.

→ [advanced](advanced.ru.md#данные-пакета)

</details>

<details><summary>8. Как узнать версию установленного пакета?</summary>

`importlib.metadata.version("name")` — по метаданным установки; не дублируйте версию вручную в коде.

→ [basics](basics.ru.md#версия-пакета)

</details>

<details><summary>9. Почему нельзя повторно загрузить ту же версию на PyPI?</summary>

Версия на PyPI неизменяема: файл с тем же именем загрузить нельзя даже после удаления. Нужна новая версия (например, `1.0.1` или `1.0.post1`).

→ [advanced](advanced.ru.md#публикация)

</details>

<details><summary>10. Что такое PEP 723?</summary>

Метаданные прямо в скрипте (`# /// script`): зависимости и версия Python; `uv run script.py` сам создаёт окружение.

→ [expert](expert.ru.md#метаданные-в-скрипте-pep-723)

</details>

<details><summary>11. Что означает тег `py3-none-any` в имени wheel?</summary>

Python-тег `py3`, ABI `none`, платформа `any`: чистый Python, подходит везде. Пакеты с C-расширениями имеют теги вроде `cp315-cp315-win_amd64`.

→ [expert](expert.ru.md#имя-и-теги-wheel)

</details>

<details><summary>12. Стоит ли ставить верхние границы на зависимости библиотеки?</summary>

Обычно нет: `<2` у библиотеки мешает пользователям обновляться и порождает конфликты. Верхние границы уместны, когда несовместимость известна; приложения фиксируют версии lock-файлом.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Модули и пакеты](../04-modules-and-packages/expert.ru.md)
- [Docker-трек](../../../docker/overview.ru.md)

## Источники

- [PEP 517](https://peps.python.org/pep-0517/)
- [pyproject.toml specification](https://packaging.python.org/en/latest/specifications/pyproject-toml/)
- [Binary distribution format (wheel)](https://packaging.python.org/en/latest/specifications/binary-distribution-format/)
- [Platform compatibility tags](https://packaging.python.org/en/latest/specifications/platform-compatibility-tags/)
- [Names and normalization](https://packaging.python.org/en/latest/specifications/name-normalization/)
- [Inline script metadata](https://packaging.python.org/en/latest/specifications/inline-script-metadata/)
- [PEP 751: A file format to record Python dependencies](https://peps.python.org/pep-0751/)
- [uv: Build backend](https://docs.astral.sh/uv/concepts/build-backend/)
- [uv: Running scripts](https://docs.astral.sh/uv/guides/scripts/)
