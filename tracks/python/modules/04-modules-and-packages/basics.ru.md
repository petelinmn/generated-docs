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
updated: 2026-12-24
---

# Модули и пакеты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Управление потоком и функции](../03-control-flow-and-functions/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-environment/basics.ru.md) пакет `shop` запускался из корня проекта, а в [модуле 03](../03-control-flow-and-functions/basics.ru.md) функции магазина жили в одном файле. Пока программа маленькая, этого достаточно. Когда в ней появляются цены, корзина, отчёты и скидки, один файл на тысячу строк становится неуправляемым: трудно найти нужное, нельзя переиспользовать часть, изменения мешают друг другу.

Модуль объясняет, как делить код на файлы-**модули** и каталоги-**пакеты** и как Python находит и загружает их по `import`. К концу читатель умеет:

- подключать код из стандартной библиотеки и из своих файлов разными формами `import`;
- объяснить, что происходит при первом и повторном импорте;
- отличать запуск файла от импорта через `__name__`;
- собрать пакет, запускать его модули через `python -m` и понимать, где Python ищет модули.

## Как устроен импорт

Аналогия: код — библиотека. Модуль — одна книга, пакет — шкаф с книгами, `import` — заказ книги у библиотекаря. Библиотекарь идёт по списку полок в определённом порядке (`sys.path`), берёт первую подходящую книгу, читает её целиком один раз и запоминает, что она выдана (`sys.modules`). На повторный запрос он выдаёт ту же книгу, не перечитывая.

```mermaid
flowchart LR
    I["import shop.cart"] --> C{"в sys.modules?"}
    C -- да --> R["вернуть готовый модуль"]
    C -- нет --> F["найти файл по sys.path"]
    F --> X["выполнить код файла один раз"]
    X --> S["сохранить в sys.modules"]
    S --> R
```

Три понятия:

- **Модуль** — один файл `.py`, объект с именами (функциями, классами, константами), которые в нём определены.
- **Пакет** — каталог с модулями; его имя входит в путь через точку: `shop.cart`.
- **Пространство имён** — набор имён модуля: `math.floor` означает «имя `floor` из пространства имён `math`»; так одноимённые функции из разных модулей не конфликтуют.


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

## Относительные импорты

Внутри пакета модули могут ссылаться друг на друга относительным путём: точка означает «текущий пакет».

`shop/rel.py`:

```python
from .pricing import with_tax
from . import pricing

print(with_tax(10), pricing.TAX)
```

```console
$ python -m shop.rel
12.0 0.2
```

Относительный импорт не зависит от имени самого пакета: при переименовании `shop` файлы не придётся править. Работает он только при запуске как части пакета (`python -m shop.rel`) — не при запуске по пути к файлу.

## Две ловушки: тень стандартной библиотеки и циклический импорт

**Файл с именем стандартного модуля.** Если в каталоге проекта лежит `random.py`, то `import random` найдёт именно его, потому что каталог скрипта идёт первым в `sys.path`:

```python
import random
print(random.randint(1, 6))
```

```text
AttributeError: module 'random' has no attribute 'randint' (consider renaming '.../random.py' since it has the same name as the standard library module named 'random' ...)
```

Решение — переименовать свой файл. Список имён стандартных модулей известен: `random`, `json`, `email`, `test`, `types`, `logging` и другие.

**Циклический импорт.** Модуль `a` импортирует `b`, а `b` — `a`:

`a.py`:

```python
from b import fb

def fa():
    return "a"
```

`b.py`:

```python
from a import fa

def fb():
    return fa()
```

```text
ImportError: cannot import name 'fa' from 'a' (consider renaming '.../a.py' ...)
```

Разбор: при `import a` начинается выполнение `a.py`, на первой строке запускается `b.py`, он просит из `a` имя `fa`, но `a` ещё не дошёл до `def fa`, и имени нет. Исправляют структуру: общую часть выносят в третий модуль, от которого зависят оба. Временное решение — отложенный импорт внутри функции:

`b.py`:

```python
def fb():
    from a import fa
    return fa()
```

```text
a
```

Теперь `import a` проходит, а `fb()` импортирует `a` в момент вызова, когда оба модуля загружены.

## Сценарий: рост магазина

Начало: всё в `main.py` — цены, корзина, печать отчёта. Растёт число функций, и разделение идёт по ответственности:

1. `shop/pricing.py` — правила цен и налога, без ввода-вывода.
2. `shop/cart.py` — корзина, зависит от `pricing`.
3. `shop/report.py` — отчёты, зависит от `cart`; запускается как `python -m shop.report`.
4. `main.py` — тонкая точка входа.

Зависимости направлены в одну сторону: `report → cart → pricing`. Если `pricing` вдруг понадобится `cart`, это сигнал, что общая логика лежит не там — её выносят в отдельный модуль, иначе появится цикл. Каждый модуль можно тестировать и менять отдельно, а повторное использование (скажем, `pricing` в другом проекте) не тянет остальное.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| немного связанных функций | один модуль | пакет не нужен |
| группа модулей одной области | пакет с `__init__.py` | общее имя и пространство имён |
| переиспользуемая программа и библиотека в одном файле | `if __name__ == "__main__":` | код не выполняется при импорте |
| запуск модуля из пакета | `python -m пакет.модуль` | корректные импорты |
| ссылка на соседний модуль пакета | относительный импорт или абсолютный `shop.pricing` | не зависит от текущего каталога |

Сравнение с другими языками: в [JavaScript](../../../javascript/modules/09-modules/basics.ru.md) модули ES подключаются статически и описывают экспорт явно (`export`), в Python публичным считается любое имя без подчёркивания в начале, а импорт выполняет код модуля во время работы программы. В C# роль пространства имён играет `namespace`, а подключением сборок занимается проект, а не код.

## Попробуйте сами

1. Добавьте в `shop/cart.py` вызов `print("cart loaded")` на верхнем уровне и импортируйте `shop.cart` дважды из `main.py`. Сколько раз выведется строка и почему?
2. Что произойдёт, если в `shop/report.py` заменить `from shop.cart import Cart` на `from .cart import Cart` и запустить `python shop/report.py`?
3. Создайте в проекте файл `json.py` с `print("mine")` и импортируйте стандартный `json` из другого файла. Что выведется?

<details>
<summary>Ответы</summary>

1. Один раз: при втором `import` модуль берётся из `sys.modules`, код не выполняется повторно.
2. Ошибка `ImportError: attempted relative import with no known parent package`: при запуске по пути файл не считается частью пакета. Через `python -m shop.report` работает.
3. Выведется `mine`: `import json` найдёт ваш файл раньше стандартного, потому что каталог скрипта идёт первым в `sys.path`; стандартный `json` окажется недоступным.

</details>

## Частые ошибки

- Назвать свой файл как модуль стандартной библиотеки (`random.py`, `json.py`, `email.py`).
- Писать действия на верхнем уровне модуля без `if __name__ == "__main__":`.
- Запускать файл из пакета по пути вместо `python -m`.
- `from module import *` в коде приложения.
- Менять `sys.path` вручную вместо установки пакета в окружение.

## Итоги

- Модуль — файл `.py`, пакет — каталог с модулями; имя пакета входит в путь через точку.
- Первый `import` выполняет код модуля и кэширует его в `sys.modules`; повторный берёт готовый.
- `if __name__ == "__main__":` отделяет запуск от импорта.
- Код пакета запускают через `python -m пакет.модуль`; Python ищет модули по `sys.path`, начиная с каталога скрипта.
- Ловушки: файл с именем стандартного модуля и циклические импорты; зависимости направляют в одну сторону.

**Дальше:** модули организуют код в функции и данные, но ещё не связывают данные с поведением. [Следующий модуль](../05-oop/basics.ru.md) вводит классы, которые объединяют данные и методы в один объект.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): относительные импорты, `__all__`, uv, циклические импорты
- [JavaScript: модули](../../../javascript/modules/09-modules/basics.ru.md) — ES-модули для сравнения

## Источники

- [Python Tutorial: Modules](https://docs.python.org/3/tutorial/modules.html)
- [Python Reference: The import system](https://docs.python.org/3/reference/import.html)
- [`__main__` — Top-level code environment](https://docs.python.org/3/library/__main__.html)
- [PEP 8: Imports](https://peps.python.org/pep-0008/#imports)
