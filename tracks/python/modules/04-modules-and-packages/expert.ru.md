---
title: "Модули и пакеты: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Модули и пакеты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Справочник

| Конструкция | Смысл |
|---|---|
| `import a.b.c` | загружает `a`, `a.b`, `a.b.c`; связывает имя `a` |
| `import a.b as x` | связывает `x` с модулем `a.b` |
| `from a.b import c` | `c` — атрибут `a.b` или подмодуль `a.b.c` |
| `from . import x`, `from ..m import y` | относительные импорты внутри пакета |
| `lazy import m`, `lazy from m import x` | ленивый импорт (Python 3.15, PEP 810) |
| `importlib.import_module("a.b")` | импорт по имени-строке |
| `importlib.reload(m)` | перевыполнить код модуля |
| `importlib.util.find_spec("m")` | найти модуль без загрузки (`None`, если нет) |

| Атрибут модуля | Значение |
|---|---|
| `__name__` | полное имя или `"__main__"` |
| `__package__` | пакет для относительных импортов |
| `__file__` | путь к файлу (у namespace-пакетов и встроенных модулей — нет) |
| `__path__` | у пакета — каталоги для поиска подмодулей |
| `__spec__` | `ModuleSpec`: имя, загрузчик, источник |
| `__all__` | имена для `import *` |

| Флаг или переменная | Действие |
|---|---|
| `python -m mod` | запустить модуль как `__main__` |
| `-X importtime` | время импорта каждого модуля |
| `-X lazy_imports=all` / `PYTHON_LAZY_IMPORTS=all` | все импорты верхнего уровня — ленивые |
| `-B` / `PYTHONDONTWRITEBYTECODE` | не писать `.pyc` |
| `PYTHONPATH` | дополнительные каталоги в начало `sys.path` (после каталога скрипта) |

## Внутреннее устройство

Порядок `import x`:

1. Проверить `sys.modules` — если модуль есть, вернуть его.
2. Опросить **finders** из `sys.meta_path` (встроенные модули, замороженные, затем `PathFinder` по `sys.path`); finder возвращает `ModuleSpec`.
3. Создать модуль, **положить его в `sys.modules` до выполнения** — поэтому при цикле виден «частично инициализированный» модуль.
4. **Loader** выполняет код модуля в его пространстве имён; при ошибке модуль удаляется из `sys.modules`.
5. Связать имя в пространстве имён импортирующего модуля.

Свой finder в `sys.meta_path` видит каждый новый импорт:

```python
import sys


class LoggingFinder:
    """Does not load anything: only reports which modules are being imported."""

    def find_spec(self, name, path=None, target=None):
        if name.startswith("json"):
            print("find:", name)
        return None  # let the next finder in sys.meta_path do the work


sys.meta_path.insert(0, LoggingFinder())
import json
import json  # cached: the finder is not asked again
```

```text
find: json
find: json.decoder
find: json.scanner
find: json.encoder
```

Спецификация модуля и его атрибуты:

```python
import importlib.util
import json

spec = importlib.util.find_spec("json")
print(spec.name, spec.parent, spec.submodule_search_locations is not None)
print(json.__name__, json.__package__, json.__file__.endswith("__init__.py"))
print(importlib.util.find_spec("no_such_module"))
```

```text
json json True
json json True
None
```

**Байт-код.** Скомпилированный модуль кэшируется в `__pycache__/<имя>.<cache_tag>.pyc`; по умолчанию `.pyc` проверяется по времени изменения и размеру исходника:

```python
import pathlib
import sys

import mymod

print(sys.implementation.cache_tag)
print(sorted(p.name for p in pathlib.Path("__pycache__").iterdir()))
```

```text
cpython-315
['mymod.cpython-315.pyc']
```

`-X importtime` показывает, сколько времени занял импорт каждого модуля (в микросекундах, собственное и с вложенными; числа зависят от машины):

```console
$ python -X importtime -c "import json"
import time: self [us] | cumulative | imported package
…
import time:       567 |       8397 |   json.decoder
import time:       476 |        476 |   json.encoder
import time:       437 |       9309 | json
```

## Подвохи

### Кэш модулей и reload

```python
import importlib
import sys
from pathlib import Path

Path("settings.py").write_text("LEVEL = 1\n")
import settings
from settings import LEVEL

Path("settings.py").write_text("LEVEL = 2\n")
importlib.invalidate_caches()
print(importlib.import_module("settings") is sys.modules["settings"])  # still cached
importlib.reload(settings)
print(settings.LEVEL, LEVEL)  # reload updates the module, not names copied earlier
```

```text
True
2 1
```

`import_module` вернул тот же объект из кэша. `reload` перевыполнил код в том же объекте модуля, но `LEVEL`, скопированный раньше через `from settings import LEVEL`, остался старым.

### from import копирует ссылку

```python
import config
from config import DEBUG

config.DEBUG = True  # changes the module attribute
print(DEBUG, config.DEBUG, config.show())

DEBUG = "local"      # rebinding a local name changes nothing in config
print(config.show())
```

```text
False True DEBUG=True
DEBUG=True
```

`from config import DEBUG` создал локальное имя со ссылкой на `False`. Изменение `config.DEBUG` его не трогает. Для настроек, которые меняются во время работы, обращайтесь через модуль: `config.DEBUG`.

### Свой файл закрывает стандартный модуль

```python
import random

print(random.randint(1, 6))
```

```text
Traceback (most recent call last):
  File "main.py", line 3, in <module>
    print(random.randint(1, 6))
          ^^^^^^^^^^^^^^
AttributeError: module 'random' has no attribute 'randint' (consider renaming 'random.py' since it has the same name as the standard library module named 'random' and prevents importing that standard library module)
```

Каталог скрипта первый в `sys.path`, поэтому `import random` нашёл `random.py` проекта. Начиная с Python 3.13 сообщение об ошибке подсказывает причину.

### Сбивающая подсказка при цикле

Тот же цикл, но модули лежат прямо в каталоге скрипта, а не в пакете:

```python
import orders
```

```text
Traceback (most recent call last):
  File "main.py", line 1, in <module>
    import orders
  File "orders.py", line 1, in <module>
    from customers import Customer
  File "customers.py", line 1, in <module>
    from orders import Order
ImportError: cannot import name 'Order' from 'orders' (consider renaming 'orders.py' if it has the same name as a library you intended to import)
```

Для модулей верхнего уровня Python 3.13+ предполагает, что файл закрыл одноимённую библиотеку, и советует переименовать его, хотя причина — цикл. В пакете (`app.orders`) сообщение точное: `partially initialized module … (most likely due to a circular import)`.

### Модульный __getattr__

Функция `__getattr__` на уровне модуля (PEP 562) вызывается, когда атрибут не найден, — например, чтобы оставить старое имя с предупреждением:

`shapes.py`:

```python
import warnings


def area(width: float, height: float) -> float:
    return width * height


def __getattr__(name: str):
    if name == "rect_area":  # the old name stays importable for a while
        warnings.warn("rect_area is deprecated, use area", DeprecationWarning, stacklevel=2)
        return area
    raise AttributeError(f"module {__name__!r} has no attribute {name!r}")
```

```python
import shapes

print(shapes.rect_area(2, 3))
print(shapes.area(2, 3))
shapes.circle_area
```

```text
6
6
main.py:3: DeprecationWarning: rect_area is deprecated, use area
  print(shapes.rect_area(2, 3))
Traceback (most recent call last):
  File "main.py", line 5, in <module>
    shapes.circle_area
  File "shapes.py", line 12, in __getattr__
    raise AttributeError(f"module {__name__!r} has no attribute {name!r}")
AttributeError: module 'shapes' has no attribute 'circle_area'
```

### Ленивые импорты (Python 3.15)

`lazy import` откладывает загрузку до первого обращения к имени (PEP 810):

```python
lazy import heavy

print("program started")
print(heavy.VALUE)  # the real import happens here, on first use
```

```text
program started
heavy: loading...
42
```

Ограничения: только на верхнем уровне модуля — не в функциях, классах и `try`; `lazy from m import *` запрещён; ошибка «нет модуля» появится при первом обращении, а не на строке импорта.

```python
def load():
    lazy import heavy
```

```text
  File "bad.py", line 2
    lazy import heavy
    ^^^^^^^^^^^^^^^^^
SyntaxError: lazy import not allowed inside functions
```

Режим для всего приложения — `-X lazy_imports=all` (или `PYTHON_LAZY_IMPORTS=all`): обычные импорты верхнего уровня тоже становятся ленивыми:

```console
$ python -X lazy_imports=all app.py
after import
```

### Имя import a.b

`import os.path` связывает имя `os`, а не `path`: обращаться нужно `os.path.join`. Чтобы получить короткое имя — `import os.path as osp` или `from os import path`.

### Побочные эффекты при импорте

Подключение к базе, чтение файлов или сетевые запросы на верхнем уровне модуля выполняются при каждом первом импорте — в тестах, в `--help`, в инструментах. Держите их в функциях.

## Компромиссы и альтернативы

- **Один модуль или пакет**: пакет добавляет структуру и публичный API, но и связность; начинайте с модуля.
- **src или плоская раскладка**: src защищает от импорта неустановленного кода; плоская проще для скриптов и прототипов.
- **Абсолютные или относительные импорты**: абсолютные понятнее; относительные переживают переименование пакета.
- **Ленивые импорты**: быстрее старт CLI-утилит; ошибки импорта появляются позже и в неожиданном месте.
- **Namespace-пакеты**: расширяемость через несколько дистрибутивов; поиск медленнее и менее очевиден.

## Вопросы с собеседований

<details><summary>1. Что происходит при `import x`?</summary>

Python ищет `x` в `sys.modules`; если его там нет — находит модуль через finders в `sys.meta_path` (по `sys.path`), создаёт объект модуля, кладёт его в `sys.modules`, выполняет код модуля и связывает имя `x` в текущем пространстве имён.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>2. Сколько раз выполняется код модуля, если его импортировать дважды?</summary>

Один раз: повторный импорт берёт готовый объект из `sys.modules`. Перевыполнить можно `importlib.reload`.

→ [basics](basics.ru.md#как-работает-import)

</details>

<details><summary>3. Зачем `if __name__ == "__main__":`?</summary>

При запуске файла как скрипта `__name__` равен `"__main__"`, при импорте — имени модуля. Код под проверкой выполняется только при прямом запуске.

→ [basics](basics.ru.md#__name__-и-__main__)

</details>

<details><summary>4. Чем `python -m pkg.mod` отличается от `python pkg/mod.py`?</summary>

`-m` импортирует модуль как часть пакета: в `sys.path[0]` — текущий каталог, работают относительные импорты. Запуск файла кладёт в `sys.path[0]` каталог файла, и пакет для относительных импортов неизвестен.

→ [advanced](advanced.ru.md#относительные-импорты)

</details>

<details><summary>5. Чем `from m import x` отличается от `import m` для изменяемого состояния?</summary>

`from m import x` копирует текущую ссылку в локальное имя; последующее `m.x = …` её не меняет. `import m` и обращение `m.x` всегда видят текущее значение.

→ [expert](expert.ru.md#from-import-копирует-ссылку)

</details>

<details><summary>6. Что делает `__all__`?</summary>

Задаёт список имён для `from pkg import *` и документирует публичный API. На обычный `import` и доступ по атрибуту не влияет.

→ [advanced](advanced.ru.md#__init__py-и-__all__)

</details>

<details><summary>7. Как разорвать циклический импорт?</summary>

Вынести общее в третий модуль, импортировать модуль, а не имя, перенести импорт внутрь функции или для аннотаций использовать `TYPE_CHECKING` и `from __future__ import annotations`.

→ [advanced](advanced.ru.md#циклические-импорты)

</details>

<details><summary>8. Что такое namespace-пакет?</summary>

Пакет без `__init__.py`, собранный из нескольких каталогов на `sys.path`; у него нет `__file__`, а `__path__` — особый объект `NamespacePath`. Используется для плагинов и распределённых по дистрибутивам пакетов.

→ [advanced](advanced.ru.md#namespace-пакеты)

</details>

<details><summary>9. Почему файл `random.py` в проекте ломает `import random`?</summary>

Каталог скрипта стоит первым в `sys.path`, поэтому найдётся ваш файл, а не модуль стандартной библиотеки.

→ [expert](expert.ru.md#свой-файл-закрывает-стандартный-модуль)

</details>

<details><summary>10. Зачем модульный `__getattr__`?</summary>

Вызывается, когда атрибут модуля не найден (PEP 562): ленивые атрибуты, предупреждения об устаревших именах, совместимость.

→ [expert](expert.ru.md#модульный-__getattr__)

</details>

<details><summary>11. Что такое `lazy import` в Python 3.15?</summary>

Явный ленивый импорт (PEP 810): модуль загружается при первом обращении к имени. Разрешён только на верхнем уровне модуля, не в функциях и `try`; режим для всех импортов — `-X lazy_imports=all`.

→ [expert](expert.ru.md#ленивые-импорты-python-315)

</details>

<details><summary>12. Что такое src-раскладка и зачем она?</summary>

Код пакета лежит в `src/<пакет>/`, а не в корне. Тесты и запуск идут против установленного пакета, а не случайно против файлов из текущего каталога — ошибки упаковки видны сразу.

→ [advanced](advanced.ru.md#проект-src-раскладка-и-uv)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [16 · Упаковка и публикация](../16-packaging/overview.ru.md)
- [17 · Модель данных и внутренности](../17-data-model-internals/overview.ru.md)

## Источники

- [Python Reference: The import system](https://docs.python.org/3/reference/import.html)
- [importlib](https://docs.python.org/3/library/importlib.html)
- [PEP 562: Module `__getattr__` and `__dir__`](https://peps.python.org/pep-0562/)
- [PEP 810: Explicit lazy imports](https://peps.python.org/pep-0810/)
- [Command line: -X options](https://docs.python.org/3/using/cmdline.html#cmdoption-X)
