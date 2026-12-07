---
title: "Модули и пакеты: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Модули и пакеты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2, проект — через uv 0.13.

## Относительные импорты

Внутри пакета модули ссылаются друг на друга относительно своего места: `.` — текущий пакет, `..` — родительский:

```text
shop/
  __init__.py
  cart.py
  pricing.py
  reports/
    __init__.py
    daily.py
    formatting.py
```

`shop/cart.py`:

```python
from .pricing import with_tax


class Cart:
    def __init__(self) -> None:
        self.items: list[float] = []

    def add(self, price: float) -> None:
        self.items.append(price)

    def total(self) -> float:
        return with_tax(sum(self.items))
```

`shop/reports/daily.py`:

```python
from ..cart import Cart
from . import formatting


def main() -> None:
    cart = Cart()
    cart.add(100.0)
    print(formatting.money(cart.total()))


if __name__ == "__main__":
    main()
```

`shop/reports/formatting.py`:

```python
def money(value: float) -> str:
    return f"{value:,.2f} USD"
```

```console
$ python -m shop.reports.daily
120.00 USD
```

```console
$ python shop/reports/daily.py
Traceback (most recent call last):
  File "shop\reports\daily.py", line 1, in <module>
    from ..cart import Cart
ImportError: attempted relative import with no known parent package
```

Относительный импорт опирается на `__package__` модуля. У скрипта, запущенного по пути, пакета нет — отсюда ошибка. Запускайте модули пакета через `python -m` или через точку входа.

| Абсолютный | Относительный |
|---|---|
| `from shop.pricing import with_tax` | `from .pricing import with_tax` |
| понятно, откуда имя, работает везде | не зависит от имени пакета, удобно при переименовании |

PEP 8 рекомендует абсолютные импорты; явные относительные допустимы внутри пакета.

## __init__.py и __all__

`__init__.py` выполняется при импорте пакета. В нём собирают публичный API, чтобы пользователи писали `from geometry import Circle`, а не знали внутреннюю структуру:

`geometry/__init__.py`:

```python
"""Public API of the package: re-export what users need."""
from .shapes import Circle, Square
from .units import to_cm

__all__ = ["Circle", "Square", "to_cm"]
```

```python
from geometry import *
import geometry

print(Circle(1).area(), Square(3).area(), to_cm(25))
print(sorted(n for n in dir() if not n.startswith("__")))
print(geometry.units._round(2.345))
```

```text
3.14 9 2.5
['Circle', 'Square', 'geometry', 'to_cm']
2.3
```

- `__all__` определяет, что даёт `from geometry import *`: подмодуль `units` и `_round` туда не попали.
- Обычный доступ по атрибуту `__all__` не ограничивает: `geometry.units._round` доступен. Подчёркивание — соглашение «внутреннее», а не защита.

## Проект: src-раскладка и uv

Код, который будут ставить и запускать, оформляют как проект с `pyproject.toml`. uv создаёт заготовку в src-раскладке:

```console
$ uv init --package --author-from none shop-cli
Initialized project `shop-cli` at `…`
```

```text
shop-cli/
  .gitignore
  .python-version
  README.md
  pyproject.toml
  src/shop_cli/__init__.py
```

```toml
[project]
name = "shop-cli"
version = "0.1.0"
description = "Add your description here"
readme = "README.md"
requires-python = ">=3.15"
dependencies = []

[project.scripts]
shop-cli = "shop_cli:main"

[build-system]
requires = ["uv_build>=0.13.12,<0.14.0"]
build-backend = "uv_build"
```

```python
def main() -> None:
    print("Hello from shop-cli!")
```

```console
$ uv run shop-cli
Using CPython 3.15.2 interpreter at: ~\AppData\Local\Python\pythoncore-3.15-64\python.exe
Creating virtual environment at: .venv
   Building shop-cli @ file:///…/shop-cli
      Built shop-cli @ file:///…/shop-cli
Installed 1 package in …ms
Hello from shop-cli!
```

- `[project.scripts]` — **точка входа**: команда `shop-cli` вызывает функцию `shop_cli:main`. При установке пакета pip или uv создают исполняемый файл.
- `uv run` создаёт `.venv`, ставит проект в режиме редактирования и запускает команду в окружении.
- **src-раскладка**: пакет лежит в `src/`, поэтому из корня проекта его нельзя случайно импортировать без установки — тесты проверяют то, что реально попадёт к пользователю.
- Зависимости — `uv add httpx`, они попадают в `dependencies` и `uv.lock`.

## Циклические импорты

Модули, импортирующие друг друга, ломаются, если имя нужно во время загрузки:

`app/orders.py`:

```python
from app.customers import Customer


class Order:
    def __init__(self, customer: "Customer") -> None:
        self.customer = customer
```

`app/customers.py`:

```python
from app.orders import Order


class Customer:
    def new_order(self) -> "Order":
        return Order(self)
```

```python
import app.orders
```

```text
Traceback (most recent call last):
  File "main.py", line 1, in <module>
    import app.orders
  File "app\orders.py", line 1, in <module>
    from app.customers import Customer
  File "app\customers.py", line 1, in <module>
    from app.orders import Order
ImportError: cannot import name 'Order' from partially initialized module 'app.orders' (most likely due to a circular import) (app\orders.py)
```

`app.orders` начал загружаться, импортировал `app.customers`, а тот попросил `Order` из ещё не выполненного `app.orders`: модуль уже в `sys.modules`, но «частично инициализирован». Способы разорвать цикл:

- вынести общее в третий модуль;
- `from app import orders` вместо `from app.orders import Order` и обращение `orders.Order` при вызове;
- перенести импорт внутрь функции;
- если имя нужно только для аннотаций — `TYPE_CHECKING`:

`app/orders.py`:

```python
from __future__ import annotations

from typing import TYPE_CHECKING

if TYPE_CHECKING:  # only for type checkers, not at runtime
    from app.customers import Customer


class Order:
    def __init__(self, customer: Customer) -> None:
        self.customer = customer
```

```python
from app.customers import Customer

order = Customer().new_order()
print(type(order).__name__, type(order.customer).__name__)
```

```text
Order Customer
```

## Namespace-пакеты

Каталог без `__init__.py` тоже импортируется — как **namespace-пакет**. Его части могут лежать в разных местах `sys.path`:

```python
import sys

sys.path[:0] = ["core", "extra"]  # two places that both contain plugins/

import plugins.alpha
import plugins.beta

print(plugins.alpha.NAME, "|", plugins.beta.NAME)
print(plugins.__file__, type(plugins.__path__).__name__, len(list(plugins.__path__)))
```

```text
alpha from core | beta from extra
None NamespacePath 2
```

У namespace-пакета нет `__file__`, а `__path__` перечисляет все его каталоги. Так устроены плагины и большие пакеты, разделённые на несколько дистрибутивов. Для обычного кода `__init__.py` лучше: пакет находится однозначно.

## Best practices

- Абсолютные импорты; относительные — только внутри своего пакета.
- Публичный API — в `__init__.py`, внутренние модули — с `_` в имени.
- [Проект](../../projects/cli-tool/overview.ru.md) — в src-раскладке с `pyproject.toml`, запуск — через точку входа или `python -m`.
- Импорты в начале файла; ленивые — только если это измеренно ускоряет запуск.
- Цикл импортов — повод перепроверить границы модулей.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [16 · Упаковка и публикация](../16-packaging/overview.ru.md) — сборка wheel и публикация
- [09 · Аннотации типов](../09-type-hints/overview.ru.md) — `TYPE_CHECKING` и отложенные аннотации

## Источники

- [Python Reference: Package relative imports](https://docs.python.org/3/reference/import.html#package-relative-imports)
- [Python Tutorial: Importing * from a package](https://docs.python.org/3/tutorial/modules.html#importing-from-a-package)
- [uv: Creating projects](https://docs.astral.sh/uv/concepts/projects/init/)
- [Python Packaging User Guide: src layout vs flat layout](https://packaging.python.org/en/latest/discussions/src-layout-vs-flat-layout/)
- [PEP 420: Implicit namespace packages](https://peps.python.org/pep-0420/)
