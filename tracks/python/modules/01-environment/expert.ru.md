---
title: "Окружение и инструменты: экспертная теория"
lang: ru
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

# Окружение и инструменты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [продвинутую теорию](advanced.ru.md). Справочник по запуску CPython и uv, устройство виртуального окружения, кэш байт-кода и подвохи.

## Способы запуска

| Команда | Что выполняется | `sys.argv[0]` | `sys.path[0]` |
|---|---|---|---|
| `python app.py` | файл | путь, как он написан | папка файла |
| `python -m pkg.mod` | модуль, найденный импортом | полный путь к файлу модуля | текущая папка |
| `python -m pkg` | `pkg/__main__.py` | полный путь к `__main__.py` | текущая папка |
| `python pkg` или `python app.zip` | `__main__.py` внутри папки или архива | путь, как он написан | сама папка или архив |
| `python -c "code"` | строка | `-c` | `''` (текущая папка) |
| `python -` | стандартный ввод | `-` | `''` |
| `python` | REPL | `''` | `''` |

Флаги интерпретатора стоят до файла. Всё, что после имени файла, `-m mod` или `-c code`, попадает в `sys.argv` без изменений, включая `--`. `start.py`:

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

`__name__` в обоих случаях равен `__main__`. Настоящее имя модуля при запуске через `-m` хранится в `__spec__.name`; благодаря `__spec__` и `__package__` там работают относительные импорты, а при запуске файла по пути — нет.

## Флаги интерпретатора

| Флаг | Переменная | Действие |
|---|---|---|
| `-P` | `PYTHONSAFEPATH` | не добавлять папку запуска в `sys.path` |
| `-E` | — | игнорировать переменные `PYTHON*` |
| `-s` | `PYTHONNOUSERSITE` | не добавлять пользовательский `site-packages` |
| `-I` | — | изоляция: `-E`, `-P` и `-s` вместе |
| `-S` | — | не импортировать `site`: нет `site-packages` и файлов `.pth` |
| `-i` | `PYTHONINSPECT` | остаться в REPL после скрипта |
| `-u` | `PYTHONUNBUFFERED` | не буферизовать stdout и stderr: логи в контейнере видны сразу |
| `-O`, `-OO` | `PYTHONOPTIMIZE` | убрать `assert`; `-OO` убирает и docstring |
| `-B` | `PYTHONDONTWRITEBYTECODE` | не писать `.pyc` |
| `-W action` | `PYTHONWARNINGS` | обработка предупреждений: `error`, `ignore`, `always`, `once` |
| `-v` | `PYTHONVERBOSE` | печатать каждый импорт |
| `-X dev` | `PYTHONDEVMODE` | режим разработки |
| `-X importtime` | `PYTHONPROFILEIMPORTTIME` | время каждого импорта |
| `-X utf8[=0\|1]` | `PYTHONUTF8` | режим UTF-8 |
| `-X faulthandler` | `PYTHONFAULTHANDLER` | трассировка при падении процесса |
| `-X tracemalloc[=N]` | `PYTHONTRACEMALLOC` | учёт выделений памяти |
| `-X pycache_prefix=PATH` | `PYTHONPYCACHEPREFIX` | складывать `.pyc` в отдельное дерево |
| `-X frozen_modules=[on\|off]` | `PYTHON_FROZEN_MODULES` | встроенные в интерпретатор модули |
| `-X lazy_imports=[all\|normal]` | `PYTHON_LAZY_IMPORTS` | отложенные импорты (3.15) |

Без пары-флага: `PYTHONPATH` (папки поиска), `PYTHONHOME` (расположение стандартной библиотеки), `PYTHONSTARTUP` (файл, выполняемый при старте REPL), `PYTHONHASHSEED` (фиксирует хэши строк), `PYTHONIOENCODING`, `PYTHONBREAKPOINT`, `PYTHON_COLORS`. Полный список печатает `python --help-all`; действующие значения лежат в `sys.flags`.

### Коды завершения

| Как закончилась программа | Код |
|---|---|
| дошла до конца, `sys.exit()` или `sys.exit(None)` | 0 |
| `sys.exit(3)` | 3 |
| `sys.exit("bad input")` | 1, строка печатается в stderr |
| необработанное исключение | 1 |
| ошибка в аргументах интерпретатора или файла нет | 2 |

## Что происходит при старте

1. Интерпретатор находит свой исполняемый файл и ищет `pyvenv.cfg` рядом с ним или уровнем выше. Если файл есть, `sys.prefix` указывает на окружение, а стандартная библиотека берётся из папки `home`.
2. Складывается начальный `sys.path`: `PYTHONPATH`, архив и папки стандартной библиотеки.
3. Импортируется модуль `site`. Он добавляет `site-packages`, затем читает в нём файлы `.pth`: каждая строка — дополнительная папка поиска. Через них работают установки в режиме разработки (`pip install -e`).
4. В начало `sys.path` ставится папка запуска, если нет `-P` или `-I`.
5. Код компилируется в байт-код и выполняется в модуле `__main__`. Импортированные модули кэшируются в `__pycache__`, сам скрипт — нет.

`python -m site` печатает `sys.path` и пользовательские папки. Долгий старт разбирают флагом `-X importtime`; сортировка по второму столбцу показывает самые дорогие модули:

```bash
python -X importtime -c "import json" 2>&1 | sort -t'|' -k2 -n | tail -4
```

```text
import time:      2727 |      11093 | site
import time:      1524 |      20114 |     re
import time:      1664 |      23735 |   json.decoder
import time:      1317 |      26766 | json
```

Числа — микросекунды: собственное время и время вместе с вложенными импортами. Из 27 мс импорта `json` двадцать заняли `re` и его зависимости.

## Устройство виртуального окружения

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

На Linux и macOS интерпретатор окружения — символическая ссылка на базовый, на Windows — небольшая программа-переходник. Стандартная библиотека не копируется. Отсюда следствия:

- удаление или перенос базового Python ломает окружение; обновление патч-версии на том же месте обычно безопасно (`python -m venv --upgrade`);
- переход с 3.14 на 3.15 требует нового окружения: путь `site-packages` и скомпилированные расширения привязаны к версии;
- команды из `Scripts/` содержат абсолютный путь к интерпретатору. После переименования папки `.venv` сам `python` работает, а `pip` и другие команды завершаются ошибкой.

| Параметр `python -m venv` | Действие |
|---|---|
| `--system-site-packages` | видны пакеты базового Python |
| `--clear` | очистить папку перед созданием |
| `--upgrade` | переключить на обновлённый на месте Python |
| `--upgrade-deps` | обновить `pip` из PyPI |
| `--without-pip` | не ставить `pip` |
| `--prompt NAME` | имя в приглашении терминала |
| `--symlinks`, `--copies` | ссылки или копии исполняемого файла |
| `--without-scm-ignore-files` | не создавать внутри `.gitignore` (3.13+) |

## Кэш байт-кода

При импорте CPython сохраняет байт-код в `__pycache__/имя.cpython-315.pyc`; с `-O` — в отдельном файле `имя.cpython-315.opt-1.pyc`. В заголовке `.pyc` записаны время изменения и размер исходника. Если оба совпали, исходник не читается. Правка с тем же размером и временем останется незамеченной:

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

Режим `CHECKED_HASH` хранит вместо времени хэш исходника и проверяет его при каждом импорте. `UNCHECKED_HASH` не проверяет ничего: он подходит для неизменяемых образов и воспроизводимых сборок. Для целой папки: `python -m compileall --invalidation-mode checked-hash src`.

## Справочник uv

| Команда | Действие |
|---|---|
| `uv init [--package \| --bare \| --script]` | создать проект, только `pyproject.toml` или скрипт |
| `uv add`, `uv remove` | изменить зависимости, lock-файл и окружение |
| `uv sync` | привести `.venv` к lock-файлу |
| `uv lock [--upgrade \| --upgrade-package X]` | пересчитать версии |
| `uv run CMD` | синхронизировать и запустить |
| `uv run --with X CMD` | добавить пакет на один запуск |
| `uv tree` | дерево зависимостей |
| `uv export` | lock-файл в формате `requirements.txt` |
| `uvx TOOL`, `uv tool install TOOL` | инструмент в своём окружении: разово или постоянно |
| `uv python install 3.15`, `uv python list` | управление версиями Python |
| `uv python pin 3.15` | записать версию в `.python-version` |
| `uv venv`, `uv pip …` | замена `venv` и `pip` без проекта |
| `uv build`, `uv publish` | собрать и опубликовать пакет |
| `uv cache clean` | очистить общий кэш |

uv хранит скачанные пакеты в общем кэше и подключает их к окружениям жёсткими ссылками или копированием на уровне файловой системы, поэтому второе окружение с теми же пакетами создаётся почти мгновенно. Версию Python uv берёт из `--python`, переменной `UV_PYTHON`, `.python-version`, затем из `requires-python`. Если подходящей нет, он её скачает; `UV_PYTHON_DOWNLOADS=never` это запрещает.

## Подвохи

### 1. Активированное окружение и `uv run`

Активация меняет `PATH` и переменную `VIRTUAL_ENV`. `uv run` в папке проекта всё равно использует `.venv` этого проекта и лишь предупреждает о расхождении. Флаг `--active` велит взять активированное окружение.

### 2. Два Python и один pip

Команда `pip` — первая найденная в `PATH`, и она может принадлежать другому интерпретатору. `pip --version` печатает путь и версию Python, к которым относится. `python -m pip` исключает расхождение.

### 3. `assert` исчезает с `-O`

```bash
python -O -c "assert False; print('no assert', __debug__)"
```

```text
no assert False
```

Проверка прав или входных данных через `assert` в оптимизированном запуске не выполняется. Для проверок используют `if` и `raise`.

### 4. Кодировка по умолчанию

С Python 3.15 режим UTF-8 включён по умолчанию (PEP 686): `open()` без `encoding` читает UTF-8 на любой системе. До 3.15 на Windows с русской локалью бралась `cp1251`:

```bash
python3.15 -c "import sys; print(sys.flags.utf8_mode, open('mod.py').encoding)"
python3.13 -c "import sys; print(sys.flags.utf8_mode, open('mod.py').encoding)"
```

```text
1 utf-8
0 cp1251
```

Коду, который должен работать и на старых версиях, нужен явный `encoding="utf-8"`.

### 5. Системный Python в Linux

В Debian, Ubuntu и Fedora `pip install` без окружения завершается ошибкой `externally-managed-environment` (PEP 668): системным Python пользуется пакетный менеджер. Обход `--break-system-packages` может сломать системные утилиты; нужно виртуальное окружение.

### 6. Вывод не появляется в логах контейнера

Когда stdout — не терминал, Python накапливает вывод блоками, и при аварийном завершении последние строки теряются. Помогает `-u` или `PYTHONUNBUFFERED=1`.

## Вопросы с собеседований

<details>
<summary>1. Чем <code>python app/cli.py</code> отличается от <code>python -m app.cli</code>?</summary>

Отличается `sys.path[0]` (папка файла против текущей) и наличие `__spec__`. При `-m` сначала импортируется пакет `app` с его `__init__.py`, работают относительные импорты. `__name__` в обоих случаях — `__main__`.

</details>

<details>
<summary>2. Как интерпретатор понимает, что он в виртуальном окружении?</summary>

По файлу `pyvenv.cfg` рядом с исполняемым файлом или уровнем выше. Переменная `VIRTUAL_ENV` и активация для этого не нужны: достаточно запустить интерпретатор из `.venv`.

</details>

<details>
<summary>3. Чем отличаются <code>sys.prefix</code> и <code>sys.base_prefix</code>?</summary>

`sys.prefix` указывает на текущее окружение, `sys.base_prefix` — на установку Python, из которой оно создано. Вне окружения они равны.

</details>

<details>
<summary>4. Можно ли скопировать <code>.venv</code> на другой сервер?</summary>

Нет. Команды содержат абсолютные пути, `pyvenv.cfg` ссылается на базовый Python, а бинарные расширения собраны под конкретную ОС, архитектуру и версию. Переносят `pyproject.toml` и lock-файл.

</details>

<details>
<summary>5. Зачем lock-файл, если в <code>pyproject.toml</code> указаны версии?</summary>

В `pyproject.toml` — диапазоны прямых зависимостей. Lock-файл фиксирует точные версии и хэши всех пакетов, включая транзитивные: две установки в разные дни дают одно и то же.

</details>

<details>
<summary>6. Чем <code>uv sync --locked</code> отличается от <code>--frozen</code>?</summary>

`--locked` проверяет, что `uv.lock` соответствует `pyproject.toml`, и завершается ошибкой при расхождении. `--frozen` не сверяет и ставит по lock-файлу как есть.

</details>

<details>
<summary>7. Что делает флаг <code>-I</code> и когда он нужен?</summary>

Игнорирует переменные `PYTHON*`, не добавляет папку запуска и пользовательский `site-packages`. Нужен системным скриптам и при обработке чужих файлов: подложенный рядом `json.py` не будет выполнен.

</details>

<details>
<summary>8. Ускоряет ли <code>.pyc</code> выполнение программы?</summary>

Нет, только импорт: пропускаются чтение и компиляция исходника. Выполняется тот же байт-код. Скрипт, запущенный напрямую, не кэшируется.

</details>

<details>
<summary>9. Почему правка файла может не подействовать?</summary>

Кэш проверяется по времени изменения и размеру: если они не изменились, используется старый `.pyc`. Чаще причина другая — импортирован не тот файл: это показывает `module.__file__`.

</details>

<details>
<summary>10. Чем <code>uv run --with X</code> отличается от <code>uv add X</code>?</summary>

`--with` добавляет пакет во временное окружение на один запуск и не меняет `pyproject.toml` и `uv.lock`. `uv add` делает его постоянной зависимостью проекта.

</details>

<details>
<summary>11. Какой код вернёт программа после <code>sys.exit("error")</code>?</summary>

1: строка печатается в stderr. Число возвращается как есть, `None` даёт 0. `sys.exit` возбуждает `SystemExit`, поэтому блоки `finally` выполняются.

</details>

## Компромиссы и альтернативы

| Инструмент | Сильная сторона | Ограничение | Когда выбрать |
|---|---|---|---|
| `venv` + `pip` | есть в каждой установке Python | нет lock-файла и управления версиями Python | учебный пример, минимальный образ |
| uv | один быстрый инструмент: Python, окружения, lock-файл, сборка | отдельная установка | новый проект |
| Poetry | зрелый lock-файл и публикация | медленнее uv; установка Python — экспериментальная (`poetry python install`, 2.1+) | проект уже на нём |
| Conda, Pixi | пакеты не только Python: CUDA, GDAL, компиляторы | свои репозитории и формат | научные расчёты с нативными зависимостями |
| Контейнер | изолирует и системные библиотеки | дольше цикл правки | развёртывание ([трек Docker](../../../docker/overview.ru.md)) |

## Связанные материалы

- [Базовая](basics.ru.md) и [продвинутая теория](advanced.ru.md).
- Механизм импорта: [модуль 04](../04-modules-and-packages/expert.ru.md).
- Форматы пакетов и сборка: [модуль 16](../16-packaging/expert.ru.md).
- Аналоги: [JavaScript: окружение](../../../javascript/modules/01-environment/overview.ru.md), [платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md).

## Источники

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
