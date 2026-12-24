---
title: "Аннотации типов: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 09-type-hints
part: 2
tags: [type-hints,static-typing,mypy,generics,protocols,typing]
versions: "Python 3.12+ (examples: 3.15), mypy 2.4"
status: draft
updated: 2026-12-04
---

# Аннотации типов: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Python 3.15.2, mypy 2.4.1.

## Справочник

| Конструкция | Версия | Назначение |
|---|---|---|
| `list[int]`, `dict[K, V]` | 3.9 | встроенные обобщения |
| `X \| Y` | 3.10 | объединение |
| `ParamSpec`, `Concatenate`, `TypeAlias`, `TypeGuard` | 3.10 | сигнатуры декораторов, псевдонимы, сужение |
| `Self`, `LiteralString`, `Never`, `assert_never`, `reveal_type`, `TypeVarTuple`, `Required`/`NotRequired` | 3.11 | — |
| `def f[T]()`, `class C[T]`, `type X = …`, `@override` | 3.12 | PEP 695, PEP 698 |
| `TypeIs`, `ReadOnly`, значения по умолчанию у параметров типа | 3.13 | PEP 742, 705, 696 |
| ленивые аннотации, `annotationlib` | 3.14 | PEP 649/749 |

| Тип | Значит |
|---|---|
| `Any` | отключение проверки |
| `object` | любой объект, без операций до сужения |
| `Never` / `NoReturn` | функция не возвращает управление |
| `Literal["a", 1]` | конкретные значения |
| `Final` | нельзя переприсвоить |
| `ClassVar[int]` | атрибут класса, не экземпляра |
| `Annotated[T, meta]` | тип с метаданными для библиотек |
| `Callable[[A, B], R]`, `Callable[..., R]` | функция |
| `type[C]` | сам класс `C` или подкласс |
| `NewType("UserId", int)` | отдельный тип без затрат во время выполнения |

## Внутреннее устройство

- **Ленивые аннотации (PEP 649/749, Python 3.14).** Аннотации больше не вычисляются при определении функции или класса: компилятор создаёт функцию `__annotate__`, которая вычисляет их при первом обращении к `__annotations__`. Поэтому ссылка вперёд работает без кавычек и без `from __future__ import annotations`:

```python
class Node:
    def link(self, other: Node) -> Node:      # Node is not defined yet at this point
        return other


import annotationlib
print(annotationlib.get_annotations(Node.link, format=annotationlib.Format.STRING))
print(Node.link.__annotations__)
```

```text
{'other': 'Node', 'return': 'Node'}
{'other': <class '__main__.Node'>, 'return': <class '__main__.Node'>}
```

- **Чтение аннотаций во время выполнения** — `typing.get_type_hints` (разрешает строки) и `get_origin`/`get_args` (разбор обобщений). Так работают dataclasses, pydantic, FastAPI:

```python
from typing import Annotated, get_type_hints, get_origin, get_args


class Config:
    port: Annotated[int, "1..65535"]
    hosts: list[str]
    debug: "bool"                        # a string (forward) annotation


hints = get_type_hints(Config, include_extras=True)
print(hints)
print(get_origin(hints["hosts"]), get_args(hints["hosts"]))
print(get_args(hints["port"]))
```

```text
{'port': typing.Annotated[int, '1..65535'], 'hosts': list[str], 'debug': <class 'bool'>}
<class 'list'> (<class 'str'>,)
(<class 'int'>, '1..65535')
```

- **Обобщения стираются**: `list[int]` во время выполнения — это `list` с метаданными (`types.GenericAlias`); `isinstance` с ним не работает:

```python
try:
    isinstance([1], list[int])
except TypeError as e:
    print("TypeError:", e)
print(isinstance([1], list))
```

```text
TypeError: isinstance() argument 2 cannot be a parameterized generic
True
```

- **Статический анализатор** — отдельная программа: mypy строит граф модулей, выводит типы локальных переменных и проверяет совместимость; pyright (основа Pylance) делает то же быстрее и строже по умолчанию.

## Подвохи

### Вариантность

```python
from collections.abc import Sequence


class Animal: ...
class Dog(Animal): ...


def feed_all(animals: list[Animal]) -> None:
    animals.append(Animal())          # legal for list[Animal]


def count(animals: Sequence[Animal]) -> int:
    return len(animals)


dogs: list[Dog] = [Dog()]
count(dogs)                           # Sequence is covariant: fine
feed_all(dogs)                        # list is invariant: rejected
```

```console
$ mypy app.py
app.py:18: error: Argument 1 to "feed_all" has incompatible type "list[Dog]"; expected "list[Animal]"  [arg-type]
app.py:18: note: "list" is invariant -- see https://mypy.readthedocs.io/en/stable/common_issues.html#variance
app.py:18: note: Consider using "Sequence" instead, which is covariant
Found 1 error in 1 file (checked 1 source file)
```

`list` **инвариантен**: `list[Dog]` не является `list[Animal]`, иначе функция могла бы положить туда `Animal`. Неизменяемые `Sequence`, `Mapping` (по значению), `Iterable` — **ковариантны**. `Callable` контравариантен по аргументам.

### Optional не делает аргумент необязательным

```python
def process(items: list[int] | None = None) -> int:
    items.append(1)
    return len(items)
```

```console
$ mypy app.py
app.py:2: error: Item "None" of "list[int] | None" has no attribute "append"  [union-attr]
app.py:3: error: Argument 1 to "len" has incompatible type "list[int] | None"; expected "Sized"  [arg-type]
Found 2 errors in 1 file (checked 1 source file)
```

`items: list[int] | None = None` — тип допускает `None`; использовать значение можно только после проверки.

### ParamSpec и декораторы

```python
import functools
from collections.abc import Callable


def logged[**P, R](fn: Callable[P, R]) -> Callable[P, R]:
    @functools.wraps(fn)
    def wrapper(*args: P.args, **kwargs: P.kwargs) -> R:
        print("calling", fn.__name__)
        return fn(*args, **kwargs)
    return wrapper


@logged
def scale(x: float, factor: float = 2.0) -> float:
    return x * factor


reveal_type(scale)
scale(1.0, factor="3")
```

```console
$ mypy app.py
app.py:18: note: Revealed type is "def (x: float, factor: float =) -> float"
app.py:19: error: Argument "factor" to "scale" has incompatible type "str"; expected "float"  [arg-type]
Found 1 error in 1 file (checked 1 source file)
```

`**P` (ParamSpec) переносит сигнатуру оборачиваемой функции в декоратор — mypy продолжает проверять аргументы `scale`.

### NewType

```python
from typing import NewType

UserId = NewType("UserId", int)
OrderId = NewType("OrderId", int)


def get_user(uid: UserId) -> str:
    return f"user {uid}"


uid = UserId(7)
get_user(uid)
get_user(OrderId(7))
get_user(7)
print(type(uid))
```

```console
$ mypy app.py
app.py:13: error: Argument 1 to "get_user" has incompatible type "OrderId"; expected "UserId"  [arg-type]
app.py:14: error: Argument 1 to "get_user" has incompatible type "int"; expected "UserId"  [arg-type]
Found 2 errors in 1 file (checked 1 source file)
```

Во время выполнения `UserId(7)` — просто `int`, а проверяющий различает `UserId` и `OrderId`.

### TYPE_CHECKING

```python
from __future__ import annotations

from typing import TYPE_CHECKING

if TYPE_CHECKING:                    # imported only by the type checker
    from decimal import Decimal


def total(prices: list[Decimal]) -> Decimal:
    return sum(prices[1:], prices[0])


import decimal
print(total([decimal.Decimal("1.10"), decimal.Decimal("2.20")]), TYPE_CHECKING)
```

```text
3.30 False
```

`TYPE_CHECKING` равен `False` во время выполнения; импорт внутри нужен только анализатору. Вместе с `from __future__ import annotations` (или ленивыми аннотациями 3.14+) это убирает циклические импорты из-за типов ([04 · Модули и пакеты](../04-modules-and-packages/expert.ru.md)).

## Компромиссы и альтернативы

- **mypy или pyright**: mypy — эталон сообщества и плагины (pydantic, Django); pyright быстрее, строже по умолчанию и встроен в VS Code (Pylance). Новые анализаторы — ty (Astral) и pyrefly (Meta).
- **Статическая проверка или проверка во время выполнения**: аннотации ловят ошибки до запуска, но не защищают от внешних данных; для границ системы — pydantic, `typeguard`, `beartype`.
- **`Protocol` или ABC**: протокол не требует наследования и подходит для чужих классов; ABC даёт общую реализацию и проверку при создании объекта.
- **Строгость**: `--strict` на старом коде даёт тысячи ошибок — включайте постепенно, по модулям (`[[tool.mypy.overrides]]`).

## Вопросы с собеседований

<details><summary>1. Проверяет ли Python аннотации во время выполнения?</summary>

Нет. Аннотации — метаданные; `f("a")` при `x: int` выполнится. Проверяют их внешние инструменты: mypy, pyright, IDE. Во время выполнения их читают библиотеки (pydantic, FastAPI, dataclasses).

→ [basics](basics.ru.md#аннотации-не-проверяются-при-выполнении)

</details>

<details><summary>2. Чем `Any` отличается от `object`?</summary>

`Any` совместим со всем и отключает проверку; `object` — верхний тип, с которым без сужения почти ничего нельзя сделать. Для «что угодно, но безопасно» — `object`.

→ [basics](basics.ru.md#any-и-object)

</details>

<details><summary>3. Как типизировать «строка или None»?</summary>

`str | None` (или `Optional[str]`). Перед использованием тип сужают: `if x is not None`.

→ [basics](basics.ru.md#none-и-объединения)

</details>

<details><summary>4. Что такое `Protocol`?</summary>

Структурная типизация (статическая утиная): класс подходит, если у него есть нужные методы, наследование не требуется.

→ [advanced](advanced.ru.md#protocol)

</details>

<details><summary>5. Почему `list[Dog]` нельзя передать в `list[Animal]`?</summary>

`list` инвариантен: функция могла бы добавить в него `Animal`. Для чтения принимайте `Sequence[Animal]` — он ковариантен.

→ [expert](expert.ru.md#вариантность)

</details>

<details><summary>6. Что делает `cast`?</summary>

Только сообщает проверяющему тип; во время выполнения ничего не проверяет и не преобразует.

→ [advanced](advanced.ru.md#cast)

</details>

<details><summary>7. Чем `TypeVar` с границей отличается от ограничений?</summary>

`T: Sized` — любой подтип `Sized`, сохраняется точный тип; `T: (int, float)` — ровно один из перечисленных типов.

→ [advanced](advanced.ru.md#границы-и-ограничения)

</details>

<details><summary>8. Зачем `ParamSpec`?</summary>

Чтобы декоратор сохранял сигнатуру оборачиваемой функции: проверка аргументов продолжает работать.

→ [expert](expert.ru.md#paramspec-и-декораторы)

</details>

<details><summary>9. Что такое `NewType`?</summary>

Отдельный для проверяющего тип поверх существующего (`UserId` поверх `int`) без затрат во время выполнения: в рантайме это просто `int`.

→ [expert](expert.ru.md#newtype)

</details>

<details><summary>10. Как аннотации вычисляются в Python 3.14+?</summary>

Лениво (PEP 649/749): выражения аннотаций вычисляются при первом обращении к `__annotations__`, поэтому ссылки вперёд работают без кавычек; `annotationlib` даёт форматы VALUE/FORWARDREF/STRING.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>11. Зачем `TYPE_CHECKING`?</summary>

Импорт только для проверяющего тип — чтобы избежать циклических импортов и затрат на импорт во время выполнения.

→ [expert](expert.ru.md#type_checking)

</details>

<details><summary>12. Зачем `assert_never`?</summary>

Проверка исчерпывающего разбора: если в `match`/`if` пропущен вариант `Literal` или `Enum`, проверяющий тип сообщит об ошибке.

→ [advanced](advanced.ru.md#сужение-типов)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [TypeScript](../../../typescript/overview.ru.md)
- [C#: обобщения и коллекции](../../../csharp/modules/06-collections-and-generics/overview.ru.md) — обобщения во время выполнения не стираются
- [17 · Модель данных и внутренности](../17-data-model-internals/overview.ru.md)

## Источники

- [PEP 649: Deferred Evaluation Of Annotations Using Descriptors](https://peps.python.org/pep-0649/)
- [annotationlib](https://docs.python.org/3/library/annotationlib.html)
- [typing.get_type_hints](https://docs.python.org/3/library/typing.html#typing.get_type_hints)
- [Typing spec: Variance](https://typing.python.org/en/latest/spec/generics.html#variance)
- [typing.ParamSpec](https://docs.python.org/3/library/typing.html#typing.ParamSpec)
- [typing.NewType](https://docs.python.org/3/library/typing.html#newtype)
- [mypy: Command line reference (--strict)](https://mypy.readthedocs.io/en/stable/command_line.html)
