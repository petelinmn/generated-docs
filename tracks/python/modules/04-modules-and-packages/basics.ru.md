---
title: "Модули и пакеты: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Модули и пакеты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [03 · Управление потоком и функции](../03-control-flow-and-functions/basics.ru.md). Все примеры запускались на Python 3.15.2; файлы примера лежат в одном каталоге, команда запуска — из него.

## Формы import

```python
import math
from math import sqrt, pi
import statistics as st
from collections import Counter

print(math.floor(3.7), sqrt(16), round(pi, 2))
print(st.mean([2, 4, 9]))
print(Counter("banana").most_common(2))
```

```text
3 4.0 3.14
5
[('a', 3), ('n', 2)]
```

| Форма | Что связывает в текущем модуле |
|---|---|
| `import math` | имя `math` — объект модуля |
| `from math import sqrt` | имя `sqrt` — объект из модуля |
| `import statistics as st` | имя `st` — модуль под другим именем |
| `from collections import Counter as C` | имя `C` |

PEP 8 советует импорты в начале файла, по одному модулю на строку `import`, группами: стандартная библиотека, сторонние пакеты, свои модули. `from m import *` в коде приложения не используют: непонятно, откуда пришли имена.

## Как работает import

Модуль — любой файл `.py`. При первом импорте Python выполняет его код сверху вниз и сохраняет модуль в словаре `sys.modules`:

`greet.py`:

```python
print("greet: module code runs")


def hello(name: str) -> str:
    return f"Hello, {name}!"
```

```python
import sys

import greet
import greet  # the second import takes the module from the cache

print(greet.hello("Ann"))
print("greet" in sys.modules)
```

```text
greet: module code runs
Hello, Ann!
True
```

Строка `greet: module code runs` напечатана один раз: второй `import` взял модуль из кэша. Поэтому на верхнем уровне модуля держат определения (функции, классы, константы), а не действия.

## __name__ и __main__

У каждого модуля есть переменная `__name__`. Если файл запущен как программа, она равна `"__main__"`, если импортирован — имени модуля:

`tools.py`:

```python
def slugify(text: str) -> str:
    return "-".join(text.lower().split())


print(f"tools: __name__ = {__name__!r}")

if __name__ == "__main__":
    print(slugify("Hello Python World"))
```

```console
$ python tools.py
tools: __name__ = '__main__'
hello-python-world
```

```python
import tools

print(tools.slugify("Modules And Packages"))
```

```text
tools: __name__ = 'tools'
modules-and-packages
```

Код под `if __name__ == "__main__":` выполнился только при прямом запуске. Так один файл служит и библиотекой, и скриптом.

## Пакеты

Пакет — каталог с модулями; файл `__init__.py` выполняется при импорте пакета и может быть пустым:

```text
project/
  main.py
  shop/
    __init__.py
    cart.py
    pricing.py
```

`shop/__init__.py`:

```python
"""Shop package."""
```

`shop/pricing.py`:

```python
TAX = 0.2


def with_tax(amount: float) -> float:
    return round(amount * (1 + TAX), 2)
```

`shop/cart.py`:

```python
from shop.pricing import with_tax


class Cart:
    def __init__(self) -> None:
        self.items: list[tuple[str, float]] = []

    def add(self, name: str, price: float) -> None:
        self.items.append((name, price))

    def total(self) -> float:
        return with_tax(sum(price for _, price in self.items))
```

```python
from shop.cart import Cart
import shop.pricing

cart = Cart()
cart.add("book", 10.0)
cart.add("pen", 2.5)
print(cart.total())
print(shop.pricing.TAX)
```

```text
15.0
0.2
```

Имя модуля внутри пакета — путь через точку: `shop.cart`, `shop.pricing`.

## Запуск модуля: python -m

`python -m` запускает модуль по имени, как часть пакета:

`shop/report.py`:

```python
from shop.cart import Cart


def main() -> None:
    cart = Cart()
    cart.add("lamp", 40.0)
    print(f"report: total {cart.total()}")


if __name__ == "__main__":
    main()
```

```console
$ python -m shop.report
report: total 48.0
```

Запуск того же файла по пути ломается: каталогом скрипта становится `shop/`, и пакет `shop` не находится:

```console
$ python shop/report.py
Traceback (most recent call last):
  File "shop\report.py", line 1, in <module>
    from shop.cart import Cart
ModuleNotFoundError: No module named 'shop'
```

## Где Python ищет модули

`sys.path` — список каталогов поиска: первым идёт каталог запущенного скрипта (для `-m` и `-c` — текущий каталог), затем стандартная библиотека и `site-packages` активного окружения:

```python
import sys
from pathlib import Path

print(sys.path[0] == str(Path(__file__).resolve().parent))
print(any(p.endswith("site-packages") for p in sys.path))
```

```text
True
True
```

Сторонние пакеты ставятся в `site-packages` виртуального окружения ([01 · Окружение и инструменты](../01-environment/basics.ru.md)), поэтому их видно без изменения `sys.path`.

## Полезные модули стандартной библиотеки

| Задача | Модуль |
|---|---|
| Пути и файлы | `pathlib`, `shutil` |
| JSON, CSV, TOML | `json`, `csv`, `tomllib` |
| Дата и время | `datetime`, `zoneinfo` |
| Аргументы командной строки | `argparse` |
| Логирование | `logging` |
| Коллекции | `collections`, `itertools`, `heapq` |
| Математика и статистика | `math`, `statistics`, `decimal`, `fractions` |
| Регулярные выражения | `re` |
| Процессы и окружение | `subprocess`, `os`, `sys` |

## Частые ошибки

- Назвать свой файл как модуль стандартной библиотеки (`random.py`, `json.py`, `email.py`).
- Писать действия на верхнем уровне модуля без `if __name__ == "__main__":`.
- Запускать файл из пакета по пути вместо `python -m`.
- `from module import *` в коде приложения.
- Менять `sys.path` вручную вместо установки пакета в окружение.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): относительные импорты, `__all__`, uv, циклические импорты
- [JavaScript: модули](../../../javascript/modules/09-modules/basics.ru.md) — ES-модули для сравнения

## Источники

- [Python Tutorial: Modules](https://docs.python.org/3/tutorial/modules.html)
- [Python Reference: The import system](https://docs.python.org/3/reference/import.html)
- [`__main__` — Top-level code environment](https://docs.python.org/3/library/__main__.html)
- [PEP 8: Imports](https://peps.python.org/pep-0008/#imports)
