---
title: "Аннотации типов: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 09-type-hints
part: 2
tags: [type-hints,static-typing,mypy,generics,protocols,typing]
versions: "Python 3.12+ (examples: 3.15), mypy 2.4"
status: draft
updated: 2026-12-04
---

# Аннотации типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [05 · ООП](../05-oop/basics.ru.md). Примеры запускались на Python 3.15.2, проверка типов — mypy 2.4.1 (`uv add --dev mypy`, запуск `uv run mypy app.py`).

## Синтаксис аннотаций

```python
def greet(name: str, times: int = 1) -> str:
    return ", ".join([f"hello, {name}"] * times)


count: int = 0
ratio: float = 0.5           # an int is accepted where float is expected
names: list[str] = ["ann", "bob"]
ages: dict[str, int] = {"ann": 31}
point: tuple[int, int] = (3, 4)
tags: tuple[str, ...] = ("a", "b", "c")   # any length

print(greet("ann", 2))
print(greet("ann", "2"))     # annotations are not checked at runtime!
```

```text
hello, ann, hello, ann
Traceback (most recent call last):
  File "snippet.py", line 13, in <module>
    print(greet("ann", "2"))     # annotations are not checked at runtime!
          ~~~~~^^^^^^^^^^^^
  File "snippet.py", line 2, in greet
    return ", ".join([f"hello, {name}"] * times)
                     ~~~~~~~~~~~~~~~~~~~^~~~~~~
TypeError: can't multiply sequence by non-int of type 'str'
```

| Аннотация | Значит |
|---|---|
| `x: int` | целое (а для `float` подходит и `int`) |
| `list[str]`, `set[int]` | список строк, множество целых |
| `dict[str, int]` | словарь строка → целое |
| `tuple[int, str]` | кортеж ровно из двух элементов |
| `tuple[int, ...]` | кортеж любой длины |
| `-> None` | функция ничего не возвращает |

## Аннотации не проверяются при выполнении

В примере выше `greet("ann", "2")` упал не из-за аннотации, а потому что `list * str` не определено. Аннотации — подсказки; их проверяет статический анализатор:

```python
def greet(name: str, times: int = 1) -> str:
    return ", ".join([f"hello, {name}"] * times)


greet("ann", "2")
total: int = "zero"
names: list[str] = ["ann"]
names.append(42)
```

```console
$ mypy app.py
app.py:5: error: Argument 2 to "greet" has incompatible type "str"; expected "int"  [arg-type]
app.py:6: error: Incompatible types in assignment (expression has type "str", variable has type "int")  [assignment]
app.py:8: error: Argument 1 to "append" of "list" has incompatible type "int"; expected "str"  [arg-type]
Found 3 errors in 1 file (checked 1 source file)
```

mypy нашёл три ошибки, не запуская код. Код ошибки в квадратных скобках (`[arg-type]`) можно использовать для точечного подавления: `# type: ignore[arg-type]`.

Аннотации хранятся в объекте функции:

```python
def area(w: float, h: float = 1.0) -> float:
    return w * h


print(area.__annotations__)
```

```text
{'w': <class 'float'>, 'h': <class 'float'>, 'return': <class 'float'>}
```

## None и объединения

```python
def find_user(users: dict[int, str], uid: int) -> str | None:
    return users.get(uid)


name = find_user({1: "ann"}, 2)
print(name.upper())          # may be None

if name is not None:
    print(name.upper())      # narrowed to str here
```

```console
$ mypy app.py
app.py:6: error: Item "None" of "str | None" has no attribute "upper"  [union-attr]
Found 1 error in 1 file (checked 1 source file)
```

Во время выполнения тот же код падает:

```python
def find_user(users: dict[int, str], uid: int) -> str | None:
    return users.get(uid)


name = find_user({1: "ann"}, 2)
print(name.upper())
```

```text
Traceback (most recent call last):
  File "snippet.py", line 6, in <module>
    print(name.upper())
          ^^^^^^^^^^
AttributeError: 'NoneType' object has no attribute 'upper'
```

`str | None` — «строка или `None`» (старая запись — `Optional[str]`). После проверки `is not None` анализатор **сужает** тип до `str`. Так же работает `isinstance`:

```python
def to_number(value: int | float | str) -> float:
    if isinstance(value, str):       # narrowing by isinstance
        return float(value.replace(",", "."))
    return float(value)


print(to_number(3), to_number(2.5), to_number("1,5"))
```

```text
3.0 2.5 1.5
```

## Any и object

```python
from typing import Any


def load(raw: Any) -> int:
    return raw.whatever()       # Any switches checking off: no error


def load2(raw: object) -> int:
    return raw.whatever()       # object allows nothing without narrowing
```

```console
$ mypy app.py
app.py:9: error: "object" has no attribute "whatever"  [attr-defined]
Found 1 error in 1 file (checked 1 source file)
```

`Any` совместим с любым типом в обе стороны — ошибки не будет, даже если метода нет. `object` принимает что угодно, но использовать значение можно только после сужения. Предпочитайте `object` и конкретные типы.

## Классы

```python
from dataclasses import dataclass


@dataclass
class Item:
    name: str
    price: float
    tags: list[str]


class Cart:
    def __init__(self) -> None:
        self.items: list[Item] = []

    def add(self, item: Item) -> None:
        self.items.append(item)

    def total(self) -> float:
        return sum(i.price for i in self.items)


cart = Cart()
cart.add(Item("pen", 1.5, []))
cart.add("book")
print(cart.total() + "1")
```

```console
$ mypy app.py
app.py:24: error: Argument 1 to "add" of "Cart" has incompatible type "str"; expected "Item"  [arg-type]
app.py:25: error: Unsupported operand types for + ("float" and "str")  [operator]
Found 2 errors in 1 file (checked 1 source file)
```

Класс — тоже тип. Атрибуты экземпляра аннотируют в `__init__` или на уровне класса (как в dataclass).

## Псевдонимы типов

```python
type UserId = int                        # 3.12+: a type alias statement
type Matrix = list[list[float]]
type Json = dict[str, Json] | list[Json] | str | int | float | bool | None   # recursive


def det2(m: Matrix) -> float:
    return m[0][0] * m[1][1] - m[0][1] * m[1][0]


uid: UserId = 7
print(det2([[1, 2], [3, 4]]), UserId.__value__)
```

```text
-2 <class 'int'>
```

Оператор `type` (Python 3.12+) создаёт псевдоним; он вычисляется лениво, поэтому допускает рекурсию (`Json`). В старом коде — `UserId: TypeAlias = int` или просто `UserId = int`.

## Частые ошибки

- Ожидать, что аннотации что-то проверят во время выполнения.
- `def f(x: list = [])` — изменяемое значение по умолчанию остаётся ошибкой независимо от аннотаций.
- `Any` повсюду — проверка фактически выключена.
- Не проверять `None` у результата `dict.get`, `re.match`, `find_*`.
- Писать `List`, `Dict` из `typing` в новом коде — используйте `list`, `dict`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): обобщения, протоколы, сужение типов
- [TypeScript](../../../typescript/overview.ru.md) — похожая идея статической типизации поверх динамического языка

## Источники

- [typing — Support for type hints](https://docs.python.org/3/library/typing.html)
- [mypy: Type hints cheat sheet](https://mypy.readthedocs.io/en/stable/cheat_sheet_py3.html)
- [PEP 484: Type Hints](https://peps.python.org/pep-0484/)
- [PEP 604: Union types as X | Y](https://peps.python.org/pep-0604/)
- [PEP 695: Type Parameter Syntax](https://peps.python.org/pep-0695/)
