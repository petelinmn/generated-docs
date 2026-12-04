---
title: "Упражнения: Модули и пакеты"
lang: ru
track: python
kind: module
doc: exercises
slug: 04-modules-and-packages
part: 1
tags: [modules,packages,import-system,python-m,src-layout,uv,circular-imports,lazy-imports]
versions: "Python 3.12+ (examples: 3.15), uv 0.13"
status: draft
updated: 2026-12-04
---

# Упражнения: Модули и пакеты

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Модуль и скрипт

**Задача:** напишите модуль `temperature.py` с функцией `c_to_f(c)`; при прямом запуске он печатает таблицу для 0, 37 и 100 °C, а при импорте ничего не печатает.

**Ожидаемый результат:** `0 -> 32.0`, `37 -> 98.6`, `100 -> 212.0`; импорт молчит.

<details><summary>Подсказка</summary>

`if __name__ == "__main__":`.

</details>

<details><summary>Решение</summary>

```python
def c_to_f(c: float) -> float:
    return round(c * 9 / 5 + 32, 1)


if __name__ == "__main__":
    for c in (0, 37, 100):
        print(f"{c} -> {c_to_f(c)}")
```

```text
0 -> 32.0
37 -> 98.6
100 -> 212.0
```

</details>

## 2. 🟡 Пакет с относительными импортами

**Задача:** соберите пакет `textkit` с модулями `clean.py` (`normalize(s)` — нижний регистр и один пробел) и `stats.py` (`word_count(s)` через `normalize`), публичным API в `__init__.py` и модулем `textkit/__main__.py`, чтобы работал `python -m textkit`.

**Ожидаемый результат:** `from textkit import word_count` работает; `python -m textkit` печатает `words: 4`.

<details><summary>Подсказка</summary>

`__main__.py` пакета выполняется при `python -m textkit`; внутри — `from . import …`.

</details>

<details><summary>Решение</summary>

`textkit/__init__.py`:

```python
from .clean import normalize
from .stats import word_count

__all__ = ["normalize", "word_count"]
```

`textkit/clean.py`:

```python
def normalize(s: str) -> str:
    return " ".join(s.lower().split())
```

`textkit/stats.py`:

```python
from .clean import normalize


def word_count(s: str) -> int:
    return len(normalize(s).split(" ")) if s.strip() else 0
```

`textkit/__main__.py`:

```python
from . import word_count

print("words:", word_count("  Hello   modules AND packages "))
```

```python
import runpy

from textkit import normalize, word_count

print(normalize("  A  b C "), word_count("one two  three"))
runpy.run_module("textkit", run_name="__main__")  # the same as python -m textkit
```

```text
a b c 3
words: 4
```

</details>

## 3. 🟡 Разорвать цикл

**Задача:** модули `orders` и `customers` импортируют друг друга через `from … import` и падают. Исправьте так, чтобы `Customer().new_order()` работал, а аннотации остались.

**Ожидаемый результат:** печатается `Order Customer`.

<details><summary>Подсказка</summary>

Имя `Customer` в `orders` нужно только для аннотации: `TYPE_CHECKING`.

</details>

<details><summary>Решение</summary>

`orders.py`:

```python
from __future__ import annotations

from typing import TYPE_CHECKING

if TYPE_CHECKING:  # only for type checkers, not at runtime
    from customers import Customer


class Order:
    def __init__(self, customer: Customer) -> None:
        self.customer = customer
```

`customers.py`:

```python
from orders import Order


class Customer:
    def new_order(self) -> "Order":
        return Order(self)
```

```python
from customers import Customer

order = Customer().new_order()
print(type(order).__name__, type(order.customer).__name__)
```

```text
Order Customer
```

</details>

## 4. 🔴 Плагины по имени

**Задача:** загрузите плагины из списка имён через `importlib.import_module`; у каждого плагина функция `run(x)`. Несуществующий плагин не должен ломать остальные — сообщите о нём.

**Ожидаемый результат:** `double: 10`, `square: 25`, `missing: not found`.

<details><summary>Подсказка</summary>

`ModuleNotFoundError` — подкласс `ImportError`; проверяйте `e.name`, чтобы не скрыть ошибки внутри самого плагина.

</details>

<details><summary>Решение</summary>

`plugins/__init__.py`:

```python

```

`plugins/double.py`:

```python
def run(x):
    return x * 2
```

`plugins/square.py`:

```python
def run(x):
    return x * x
```

```python
import importlib


def load(name: str):
    full = f"plugins.{name}"
    try:
        return importlib.import_module(full)
    except ModuleNotFoundError as e:
        if e.name != full:  # a missing dependency inside the plugin: do not hide it
            raise
        return None


for name in ("double", "square", "missing"):
    plugin = load(name)
    print(f"{name}: {plugin.run(5) if plugin else 'not found'}")
```

```text
double: 10
square: 25
missing: not found
```

</details>
