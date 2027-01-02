---
title: "Окружение и инструменты: продвинутая теория"
lang: ru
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

# Окружение и инструменты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Здесь — то, с чем сталкиваются в рабочем проекте: какой интерпретатор выполняет код, откуда берутся модули, как держать зависимости воспроизводимыми и передавать настройки через окружение.

## Какой интерпретатор работает

На одной машине обычно несколько Python: системный, из установщика, по одному на каждый проект. Первый вопрос при странной ошибке импорта — кто именно выполняет код:

```python
import sys
import sysconfig

print(sys.executable)                         # the running interpreter
print(sys.version.split()[0])
print(sys.prefix != sys.base_prefix)          # True inside a virtual environment
print(sysconfig.get_paths()["purelib"])       # where pip installs packages for it
```

Последняя строка — папка `site-packages`, в которую ставит пакеты `pip` этого интерпретатора. Если пакета там нет, `import` его не найдёт, даже когда `pip install` в другом терминале прошёл успешно.

Редактор тоже выбирает интерпретатор. VS Code, настроенный на другой Python, подчёркивает правильно установленный пакет как отсутствующий: код работает, а подсветка ошибочна. Команда `Python: Select Interpreter` указывает на `.venv` проекта.

## Пути поиска модулей

`import name` просматривает папки из списка `sys.path` по порядку и берёт первое совпадение. Список складывается так:

1. Папка запуска: для `python app.py` — папка, где лежит `app.py`; для `python -m name` и `python -c` — текущая папка.
2. Папки из переменной `PYTHONPATH`.
3. Стандартная библиотека.
4. `site-packages` окружения.

Из порядка следует частая ловушка: файл проекта с именем модуля стандартной библиотеки закрывает настоящий модуль. Рядом лежат `json.py` с одной строкой `print("local json")` и `app.py`:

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

Строка `local json` показывает, что выполнился свой файл. Исправление — переименовать его. Флаг `-P` (или переменная `PYTHONSAFEPATH`) убирает папку запуска из начала списка: `python -P app.py` печатает `[1]`.

`PYTHONPATH` добавляет папки ко всем запускам Python в этом терминале, в том числе к чужим программам. Для разового опыта он удобен, но код проекта лучше устанавливать в окружение как пакет ([модуль 16](../16-packaging/basics.ru.md)).

## Зависимости с uv

Три объекта с разными ролями:

| Объект | Что хранит | Кто меняет | В Git |
|---|---|---|---|
| `pyproject.toml` | прямые зависимости и допустимые диапазоны | человек или `uv add` | да |
| `uv.lock` | точные версии и хэши всех пакетов, включая транзитивные | uv | да |
| `.venv/` | установленные файлы | uv или pip | нет |

Рабочий цикл:

```bash
uv add httpx                 # pyproject.toml + uv.lock + .venv
uv add --dev pytest ruff     # a separate group, not installed by users of the package
uv remove httpx
uv lock --upgrade-package rich   # a newer version inside the allowed range
uv tree                      # who pulled in which package
```

`uv add --dev` создаёт в `pyproject.toml` таблицу `[dependency-groups]`:

```toml
[dependency-groups]
dev = [
    "pytest>=9.2.0",
    "ruff>=0.17.8",
]
```

Инструменты разработки нужны авторам, а не тем, кто запускает программу. При сборке образа их не ставят: `uv sync --no-dev`.

### `sync`, `--locked` и `--frozen`

`uv sync` приводит `.venv` к состоянию `uv.lock`. Это именно приведение: пакет, поставленный мимо проекта, будет удалён.

```bash
uv pip install tqdm
uv sync
```

```text
Uninstalled 1 package in 36ms
 - tqdm==4.70.2
```

| Команда | Если `uv.lock` отстал от `pyproject.toml` | Где нужна |
|---|---|---|
| `uv sync` | обновит `uv.lock` | на своей машине |
| `uv sync --locked` | завершится ошибкой | в CI: забытый коммит lock-файла виден сразу |
| `uv sync --frozen` | не сверяет, ставит по `uv.lock` как есть | сборка образа, где `pyproject.toml` ещё не скопирован целиком |

Те же флаги есть у `uv run`: он перед каждым запуском выполняет `sync`.

## Скрипт с зависимостями без проекта

Одноразовому скрипту не нужен `pyproject.toml`. Зависимости записываются в сам файл, в комментарий установленного формата (PEP 723). `report.py`:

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

uv прочитал заголовок, создал временное окружение в своём кэше и запустил файл в нём. `uv add --script report.py httpx` дописывает зависимость в заголовок. Обычный `python report.py` заголовок не читает: для него это комментарий.

Инструмент, который нужен только как команда, запускается через `uvx`: `uvx ruff check .` ставит его в отдельное окружение и не меняет проект.

## Переменные окружения

Настройки, которые различаются между машинами, передаются через переменные окружения. Синтаксис зависит от оболочки:

| Оболочка | На один запуск | До закрытия терминала |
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

Значение всегда строка: `"0"` и `"false"` истинны в `if`, поэтому числа и флаги преобразуют явно. Проверяемая схема настроек и чтение файлов `.env` разобраны в рецепте [config-management](../../recipes/config-management/overview.ru.md).

Секреты не пишут в `pyproject.toml`, исходники и Git: их передают переменными окружения или через хранилище секретов.

## Режим разработки

`python -X dev` включает проверки, которые по умолчанию выключены: предупреждения о незакрытых файлах, отладку asyncio, отладочные проверки памяти.

```bash
python -X dev -c "open('data.txt', 'w')"
```

```text
<string>:1: ResourceWarning: unclosed file <_io.TextIOWrapper name='data.txt' mode='w' encoding='utf-8'>
ResourceWarning: Enable tracemalloc to get the object allocation traceback
```

Без флага та же команда молчит. Режим полезен локально и в прогоне тестов; в production он только замедляет работу.

## Лучшие практики

- Одно окружение на проект, всегда в `.venv` в корне: его находят редакторы и uv.
- В `requires-python` — минимальная версия, которую проверяют тесты.
- `pyproject.toml` и `uv.lock` в Git, `.venv/` в `.gitignore`.
- В CI — `uv sync --locked`, затем тесты.
- Инструменты разработки — в группе `dev`.
- Установка только через `uv add` или `python -m pip` интерпретатора проекта.

## Частые ошибки

- ❌ Поставить пакет через `uv pip install` и удивиться, что он исчез → ✅ `uv add`: `sync` удаляет всё, чего нет в `uv.lock`.
- ❌ Удалить `uv.lock`, чтобы обновить один пакет → ✅ `uv lock --upgrade-package имя`: остальные версии не изменятся.
- ❌ Назвать файл `random.py`, `json.py` или `types.py` → ✅ имя, которого нет в стандартной библиотеке.
- ❌ Держать `PYTHONPATH` в настройках системы → ✅ установить свой пакет в окружение проекта.
- ❌ `set APP_ENV=dev` в PowerShell (создаёт переменную PowerShell, а не окружения) → ✅ `$env:APP_ENV = "dev"`.

## Связанные материалы

- Глубже: [экспертная теория](expert.ru.md) — флаги интерпретатора, устройство venv и кэш байт-кода.
- Импорты и `sys.path` изнутри: [модуль 04](../04-modules-and-packages/overview.ru.md).
- Сборка и публикация пакета: [модуль 16](../16-packaging/overview.ru.md).
- Аналог в JavaScript: [окружение](../../../javascript/modules/01-environment/overview.ru.md).

## Источники

- [Python: sys.path](https://docs.python.org/3/library/sys.html#sys.path)
- [Python: The initialization of the sys.path module search path](https://docs.python.org/3/library/sys_path_init.html)
- [Python: Development Mode](https://docs.python.org/3/library/devmode.html)
- [uv: project dependencies](https://docs.astral.sh/uv/concepts/projects/dependencies/)
- [uv: locking and syncing](https://docs.astral.sh/uv/concepts/projects/sync/)
- [uv: running scripts](https://docs.astral.sh/uv/guides/scripts/)
- [PEP 723: Inline script metadata](https://peps.python.org/pep-0723/)
