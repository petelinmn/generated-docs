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
updated: 2026-12-24
---

# Аннотации типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · ООП](../05-oop/overview.ru.md), [08 · Comprehensions и функциональный стиль](../08-comprehensions-and-functional/basics.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

Код магазина из прошлых модулей работает, пока вызывающий передаёт правильные значения. Функция `total(prices)` ожидает числа, но ничто не мешает передать строку; `find_user` может вернуть `None`, а вызывающий код забудет это проверить, и ошибка проявится только у покупателя. Аннотации типов описывают, что принимает и возвращает код, а статический анализатор находит нарушения ещё до запуска.

К концу модуля читатель умеет:

- аннотировать переменные, параметры и возвращаемые значения встроенными типами и классами;
- объяснить, почему аннотации не проверяются при выполнении, и запускать проверку через mypy;
- работать с `None`, объединениями (`str | None`), сужением типа, `Any` и `object`;
- описывать структуры через `TypedDict`, `Literal`, `Callable` и псевдонимы типов.

## Как устроены аннотации

Аналогия: аннотации — маркировка на коробках склада («хрупкое», «этой стороной вверх»). Грузчик (интерпретатор) маркировку игнорирует и просто переносит коробки. Инспектор (mypy) проходит перед отправкой и сверяет маркировку с содержимым и маршрутом: ошибка находится до того, как посылка доехала до клиента.

```mermaid
flowchart LR
    C["код с аннотациями"] --> P["python: выполняет, аннотации игнорирует"]
    C --> M["mypy / pyright: проверяет до запуска"]
    M --> E["список несоответствий"]
```

Определения:

- **Аннотация типа (type hint)** — запись после двоеточия или `->`, описывающая ожидаемый тип.
- **Статический анализатор (type checker)** — программа, проверяющая согласованность типов без запуска кода: mypy, pyright.
- **Сужение типа (narrowing)** — уточнение анализатором типа после проверки (`is not None`, `isinstance`).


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

## Сценарий: типы для статусов и записей заказа

Заказ проходит статусы `new → paid → shipped`. Если статус хранится строкой, опечатка `"payd"` пройдёт незамеченной. Тип `Literal` перечисляет допустимые значения, `TypedDict` описывает форму словаря, `Callable` — сигнатуру передаваемой функции.

```python
from collections.abc import Callable
from dataclasses import dataclass
from typing import Literal, TypedDict


class OrderDict(TypedDict):
    id: int
    customer: str
    total: float


Status = Literal["new", "paid", "shipped"]


@dataclass
class Order:
    id: int
    status: Status = "new"


def advance(order: Order) -> Order:
    nxt: dict[Status, Status] = {"new": "paid", "paid": "shipped", "shipped": "shipped"}
    return Order(order.id, nxt[order.status])


def apply_discount(price: float, rule: Callable[[float], float]) -> float:
    return rule(price)


def parse_row(row: OrderDict) -> str:
    return f"{row['id']}:{row['customer']}"


print(advance(Order(1)))
print(apply_discount(100.0, lambda p: p * 0.9))
print(parse_row({"id": 1, "customer": "ann", "total": 9.5}))
```

```text
Order(id=1, status='paid')
90.0
1:ann
```

```console
$ mypy app.py
Success: no issues found in 1 source file
```

Теперь типичные ошибки — в отдельном файле `bad.py`:

```python
from collections.abc import Callable
from typing import Literal, TypedDict


class OrderDict(TypedDict):
    id: int
    customer: str


Status = Literal["new", "paid", "shipped"]


def set_status(s: Status) -> None: ...


set_status("done")
row: OrderDict = {"id": 1, "custmer": "ann"}


def apply(price: float, rule: Callable[[float], float]) -> float:
    return rule(price)


apply(10.0, lambda p, q: p)
x: list[int] = [1, "a"]
```

```console
$ mypy bad.py
bad.py:16: error: Argument 1 to "set_status" has incompatible type "Literal['done']"; expected "Literal['new', 'paid', 'shipped']"  [arg-type]
bad.py:17: error: Missing key "customer" for TypedDict "OrderDict"  [typeddict-item]
bad.py:17: error: Extra key "custmer" for TypedDict "OrderDict"  [typeddict-unknown-key]
bad.py:24: error: Cannot infer type of lambda  [misc]
bad.py:24: error: Argument 2 to "apply" has incompatible type "Callable[[Any, Any], Any]"; expected "Callable[[float], float]"  [arg-type]
bad.py:25: error: List item 1 has incompatible type "str"; expected "int"  [list-item]
Found 6 errors in 1 file (checked 1 source file)
```

### Разбор

- Статус `"done"` не входит в `Literal`: опечатка найдена без запуска.
- Для `TypedDict` анализатор нашёл сразу две проблемы: не хватает ключа `customer` и лишний ключ `custmer` — классическая опечатка в имени поля, которую словарь без аннотаций пропустит.
- Лямбда с двумя параметрами не подходит под `Callable[[float], float]` — сигнатура функции проверяется, а не только тип значения.
- `[1, "a"]` нарушает `list[int]`.
- Во время выполнения `TypedDict` — обычный словарь, `Literal` — обычная строка: проверки делает только анализатор.

## Как читать вывод анализатора

Сообщение mypy устроено одинаково: `файл:строка: уровень: описание  [код]`. Уровень — `error` (несоответствие) или `note` (пояснение). Код в скобках помогает найти объяснение в документации и точечно подавить ошибку. В конце — итог: число ошибок и проверенных файлов.

Чтобы понять, какой тип анализатор вывел в конкретном месте, служит `reveal_type`: эту функцию знает только анализатор, она не нужна при запуске (во время выполнения её нет, поэтому перед запуском строки убирают).

```python
def first_word(text: str | None = None) -> str:
    if text is None:
        return ""
    reveal_type(text)
    return text.split()[0] if text else ""


items = [1, 2, 3]
reveal_type(items)
prices = {"pen": 1.5}
reveal_type(prices.get("pen"))
reveal_type(prices.get("pen", 0.0))


def untyped(a, b):
    return a + b


reveal_type(untyped(1, 2))
```

```console
$ mypy d.py
d.py:4: note: Revealed type is "str"
d.py:9: note: Revealed type is "list[int]"
d.py:11: note: Revealed type is "float | None"
d.py:12: note: Revealed type is "float"
d.py:19: note: Revealed type is "Any"
Success: no issues found in 1 source file
```

### Разбор

- После проверки `text is None` и `return` тип параметра в остальной части функции — `str`: анализатор сузил `str | None`.
- Для `items = [1, 2, 3]` аннотация не нужна: тип `list[int]` выведен из значения. Аннотацию пишут там, где вывод невозможен или слишком широк (пустой список `[]`, значение `None` в начале).
- `prices.get("pen")` возвращает `float | None` — ключа может не быть. С значением по умолчанию `get("pen", 0.0)` результат — просто `float`. Именно такие тонкости ловят забытые проверки на `None`.
- Функция без аннотаций (`untyped`) возвращает `Any`: анализатор не пытается угадывать. Поэтому неаннотированный код «заражает» вызывающий его код, и ошибки в нём не находятся.
- `Success: no issues found` не означает отсутствия ошибок в логике — только согласованность типов.

## Что аннотации дают и чего не дают

Польза проявляется в трёх местах. Во-первых, редактор подсказывает методы и параметры и подсвечивает опечатки при вводе. Во-вторых, рефакторинг становится безопаснее: при переименовании поля или изменении сигнатуры анализатор покажет все места, которые пришлось поправить. В-третьих, аннотации служат документацией, которая не устаревает без предупреждения: если описание перестало соответствовать коду, проверка падает.

Чего они не дают: проверки значений (`age: int` допускает `-5`), защиты от некорректных данных извне (JSON из сети придёт любым — для его проверки нужны библиотеки валидации, например Pydantic) и ускорения программы: интерпретатор аннотации не использует. Поэтому аннотации дополняют тесты ([модуль 12](../12-testing-pytest/overview.ru.md)), а не заменяют их: тесты проверяют поведение на примерах, анализатор — согласованность типов во всех путях кода.

## Как внедрять аннотации постепенно

Аннотировать сразу весь проект не нужно. Практичная последовательность:

1. Аннотировать границы: публичные функции модуля, функции, которые вызываются из нескольких файлов. Внутренние мелкие функции анализатор часто выводит сам.
2. Начать с новых файлов, затем подключать старые: mypy по умолчанию пропускает тела функций без аннотаций, поэтому проверка не «взрывается» от старого кода.
3. Запускать анализатор в CI вместе с тестами: ошибка типов блокирует слияние, как упавший тест.
4. Не подавлять ошибки массово. Точечный `# type: ignore[код]` с комментарием допустим, общий `Any` — нет.

## Когда что использовать

| Задача | Инструмент | Почему |
|---|---|---|
| значение может отсутствовать | `X \| None` | анализатор заставит проверить |
| значение из фиксированного набора | `Literal[...]` или `Enum` | опечатки находятся без запуска |
| словарь с известными ключами | `TypedDict` | проверяются ключи и типы значений |
| запись с поведением | класс или `@dataclass` | атрибуты проверяются, есть методы |
| принять функцию | `Callable[[args], result]` | проверяется сигнатура |
| тип неизвестен заранее | `object` | использовать можно только после сужения |
| полностью отключить проверку места | `Any` | крайняя мера |

Сравнение с другими языками: в C# типы проверяет компилятор, и программа без правильных типов не соберётся; в Python они необязательны и проверяются отдельной программой, поэтому «чистые» и «грязные» участки сосуществуют. Ближайший аналог — [TypeScript](../../../typescript/overview.ru.md) поверх JavaScript.

## Попробуйте сами

1. Добавьте в `Status` значение `"cancelled"`. Что скажет mypy про словарь `nxt` в `advance`?
2. Что изменится, если в `OrderDict` пометить поле `total` как необязательное через `NotRequired[float]`?
3. Почему `def f(x: float)` принимает `f(3)`, но `def g(x: int)` не принимает `g(3.5)`?
4. Как записать функцию, принимающую только «функцию без аргументов, возвращающую строку»?

<details>
<summary>Ответы</summary>

1. Ничего: mypy не требует, чтобы в словаре `dict[Status, Status]` были все ключи `Literal`. Ошибка проявится при выполнении — `KeyError: 'cancelled'` на `nxt[order.status]`. Для проверки полноты используют `match` с `assert_never`.
2. Ключ можно не указывать: `{"id": 1, "customer": "ann"}` пройдёт проверку. Без `NotRequired` отсутствие `total` — ошибка.
3. В системе типов Python `int` считается допустимым для `float` (числовая «башня»), но не наоборот: дробное значение нельзя безопасно передать туда, где ожидается целое.
4. `Callable[[], str]`: пустой список параметров и тип результата.

</details>

## Частые ошибки

- Ожидать, что аннотации что-то проверят во время выполнения.
- `def f(x: list = [])` — изменяемое значение по умолчанию остаётся ошибкой независимо от аннотаций.
- `Any` повсюду — проверка фактически выключена.
- Не проверять `None` у результата `dict.get`, `re.match`, `find_*`.
- Писать `List`, `Dict` из `typing` в новом коде — используйте `list`, `dict`.

## Итоги

- Аннотации описывают типы, но интерпретатор их не проверяет; проверку делает mypy или pyright до запуска.
- `X | None` и сужение через `is not None` и `isinstance` защищают от обращения к `None`.
- `Literal`, `TypedDict`, `Callable` и псевдонимы типов описывают допустимые значения, формы словарей и сигнатуры.
- `object` безопаснее `Any`: использовать значение можно только после сужения.
- Аннотации внедряют постепенно — с границ модулей — и проверяют в CI.

**Дальше:** функции, принимающие и возвращающие функции, пока описываются только типом `Callable`. [Следующий модуль](../10-decorators-and-closures/basics.ru.md) показывает, как оборачивать функции декораторами, добавляя поведение без изменения их кода.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): обобщения, протоколы, сужение типов
- [TypeScript](../../../typescript/overview.ru.md) — похожая идея статической типизации поверх динамического языка

## Источники

- [typing — Support for type hints](https://docs.python.org/3/library/typing.html)
- [mypy: Type hints cheat sheet](https://mypy.readthedocs.io/en/stable/cheat_sheet_py3.html)
- [PEP 484: Type Hints](https://peps.python.org/pep-0484/)
- [PEP 604: Union types as X | Y](https://peps.python.org/pep-0604/)
- [PEP 695: Type Parameter Syntax](https://peps.python.org/pep-0695/)
