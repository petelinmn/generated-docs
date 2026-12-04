---
title: "Декораторы и замыкания: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 10-decorators-and-closures
part: 2
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Декораторы и замыкания: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Справочник

| Форма | Эквивалент |
|---|---|
| `@d` `def f` | `f = d(f)` |
| `@d(arg)` `def f` | `f = d(arg)(f)` |
| `@a` `@b` `def f` | `f = a(b(f))` |
| `@d` `class C` | `C = d(C)` |
| `@expr` (3.9+, PEP 614) | любое выражение: `@handlers["x"]`, `@obj.method` |

| `functools.wraps` / `update_wrapper` копирует | |
|---|---|
| `WRAPPER_ASSIGNMENTS` | `__module__`, `__name__`, `__qualname__`, `__doc__`, `__annotations__`, `__type_params__` |
| `WRAPPER_UPDATES` | `__dict__` (обновляется) |
| дополнительно | `__wrapped__` — ссылка на оборачиваемую функцию |

| Атрибут функции | Содержимое |
|---|---|
| `__closure__` | кортеж ячеек или `None` |
| `__code__.co_freevars` | имена захваченных переменных |
| `__code__.co_cellvars` | локальные переменные, захваченные вложенными функциями |
| `__globals__` | словарь глобальных имён модуля |

## Внутреннее устройство

- **Ячейки (cells).** Переменная, которую использует вложенная функция, хранится не в кадре, а в объекте-ячейке. Внешняя функция и замыкание ссылаются на одну ячейку, поэтому изменения видны обеим:

```python
def outer():
    a, b = 1, 2

    def inner():
        return a                # only a is captured

    return inner


f = outer()
print(f.__code__.co_freevars, outer.__code__.co_cellvars)
print([c.cell_contents for c in f.__closure__])
```

```text
('a',) ('a',)
[1]
```

- **Анализ областей видимости — на этапе компиляции.** Компилятор решает, локальное ли имя, по наличию присваивания в теле функции. Поэтому `count += 1` без `nonlocal` даёт `UnboundLocalError`, даже если присваивание ниже чтения.
- **`global`** переприсваивает имя модуля:

```python
counter = 0


def bump():
    global counter              # rebind the module-level name
    counter += 1


bump(); bump()
print(counter)
```

```text
2
```

- **Декоратор выполняется при определении**, то есть при импорте модуля:

```python
def announce(func):
    print(f"decorating {func.__name__}")      # runs at definition time
    return func


@announce
def a():
    pass


@announce
def b():
    pass


print("module body finished")
a()
```

```text
decorating a
decorating b
module body finished
```

## Подвохи

### Позднее связывание

```python
handlers = []
for name in ("a", "b", "c"):
    def handler():
        return name             # looks name up when called
    handlers.append(handler)
print([h() for h in handlers])

handlers = []
for name in ("a", "b", "c"):
    def handler(name=name):     # default value captured now
        return name
    handlers.append(handler)
print([h() for h in handlers])
```

```text
['c', 'c', 'c']
['a', 'b', 'c']
```

Замыкание захватывает переменную, а не значение. Аргумент по умолчанию вычисляется один раз при `def` — это фиксирует текущее значение.

### Класс-декоратор на методе

```python
import functools


class CountCalls:
    def __init__(self, func):
        functools.update_wrapper(self, func)
        self.func = func

    def __call__(self, *args, **kwargs):
        return self.func(*args, **kwargs)


class Greeter:
    @CountCalls
    def hello(self):
        return "hello"


try:
    Greeter().hello()
except TypeError as e:
    print("TypeError:", e)
```

```text
TypeError: Greeter.hello() missing 1 required positional argument: 'self'
```

Функции — дескрипторы: при обращении `obj.method` их `__get__` возвращает связанный метод с `self`. У экземпляра класса-декоратора `__get__` нет, поэтому `self` не передаётся. Решение — реализовать `__get__`:

```python
import functools
import types


class CountCalls:
    def __init__(self, func):
        functools.update_wrapper(self, func)
        self.func = func
        self.calls = 0

    def __call__(self, *args, **kwargs):
        self.calls += 1
        return self.func(*args, **kwargs)

    def __get__(self, obj, objtype=None):    # become a bound method on attribute access
        return self if obj is None else types.MethodType(self, obj)


class Greeter:
    @CountCalls
    def hello(self):
        return "hello"


g = Greeter()
print(g.hello(), g.hello(), Greeter.hello.calls)
```

```text
hello hello 2
```

### __wrapped__ и inspect

```python
import functools
import inspect


def deco(func):
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        return func(*args, **kwargs)
    return wrapper


@deco
@deco
def area(w: float, h: float = 1.0) -> float:
    return w * h


print(inspect.signature(area))              # follows __wrapped__
print(inspect.unwrap(area) is area.__wrapped__.__wrapped__)
print(area.__wrapped__.__wrapped__(2, 3))   # call the original, bypassing decorators
```

```text
(w: float, h: float = 1.0) -> float
True
6
```

`inspect.signature` следует по `__wrapped__` и показывает исходную сигнатуру. Через `__wrapped__` в тестах можно вызвать функцию без декораторов.

### Декораторы и pickle

Обёртка без `functools.wraps` получает `__qualname__` вида `deco.<locals>.wrapper`, и `pickle` (а значит, и `multiprocessing`) не может найти её по имени. С `wraps` имя совпадает с исходным, и модульная функция сериализуется.

## Компромиссы и альтернативы

- **Декоратор или явный вызов**: декоратор убирает повтор, но скрывает поведение; если вызов меняет смысл функции, лучше вызывать явно.
- **Замыкание или класс**: замыкание короче; класс с `__call__` — когда нужны методы (`reset`, `stats`) и наглядное состояние.
- **Декоратор класса или метакласс / `__init_subclass__`**: декоратор применяется к одному классу; `__init_subclass__` — ко всем наследникам; метакласс — самый мощный и самый сложный вариант.
- **Свой декоратор или библиотека**: для повторов, тайм-аутов, кэша с TTL — tenacity, `cachetools`.

## Вопросы с собеседований

<details><summary>1. Что такое замыкание?</summary>

Функция, которая запоминает переменные области, где была создана, и использует их после выхода из неё. Хранятся они в ячейках (`__closure__`).

→ [basics](basics.ru.md#замыкания)

</details>

<details><summary>2. Как работает правило LEGB?</summary>

Имя ищется в Local → Enclosing → Global → Built-in областях. Присваивание в функции делает имя локальным, если нет `global`/`nonlocal`.

→ [basics](basics.ru.md#области-видимости-legb)

</details>

<details><summary>3. Когда нужен `nonlocal`?</summary>

Чтобы **переприсвоить** переменную объемлющей функции. Для изменения изменяемого объекта (`items.append`) он не нужен.

→ [basics](basics.ru.md#замыкания)

</details>

<details><summary>4. Что делает декоратор `@d` над функцией?</summary>

Это синтаксический сахар для `f = d(f)`: декоратор получает функцию и возвращает замену. Выполняется один раз — при определении функции.

→ [basics](basics.ru.md#простой-декоратор)

</details>

<details><summary>5. Зачем `functools.wraps`?</summary>

Копирует `__name__`, `__doc__`, `__qualname__`, `__module__`, аннотации и добавляет `__wrapped__`. Без него ломаются отладка, документация, `inspect.signature` и pytest-фикстуры.

→ [basics](basics.ru.md#functoolswraps)

</details>

<details><summary>6. Как написать декоратор с параметрами?</summary>

Фабрика из трёх уровней: `repeat(times)` возвращает декоратор, тот возвращает обёртку.

→ [advanced](advanced.ru.md#декораторы-с-параметрами)

</details>

<details><summary>7. В каком порядке применяются декораторы в стеке?</summary>

Снизу вверх: ближайший к функции — первым. Вызов проходит обёртки сверху вниз.

→ [advanced](advanced.ru.md#стек-декораторов)

</details>

<details><summary>8. Почему класс-декоратор ломается на методах?</summary>

Экземпляр класса — не дескриптор, поэтому `self` не связывается и не передаётся. Нужен `__get__`, возвращающий `MethodType`.

→ [expert](expert.ru.md#класс-декоратор-на-методе)

</details>

<details><summary>9. Почему все функции, созданные в цикле, возвращают последнее значение?</summary>

Позднее связывание: замыкание читает переменную при вызове. Фиксируют значение аргументом по умолчанию или фабрикой.

→ [expert](expert.ru.md#позднее-связывание)

</details>

<details><summary>10. Как написать декоратор, работающий и для async-функций?</summary>

Проверить `inspect.iscoroutinefunction(func)` и вернуть `async def` обёртку с `await func(...)`.

→ [advanced](advanced.ru.md#декораторы-для-async-функций)

</details>

<details><summary>11. Как сохранить типы при декорировании?</summary>

`ParamSpec` и `TypeVar`: `def deco[**P, R](f: Callable[P, R]) -> Callable[P, R]`.

→ [advanced](advanced.ru.md#типизация-декораторов)

</details>

<details><summary>12. Как вызвать исходную функцию в обход декоратора?</summary>

Через `__wrapped__` (его добавляет `functools.wraps`) или `inspect.unwrap`.

→ [expert](expert.ru.md#__wrapped__-и-inspect)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [17 · Модель данных и внутренности](../17-data-model-internals/overview.ru.md) — дескрипторы
- [JavaScript: замыкания и функциональный стиль](../../../javascript/modules/10-closures-and-functional/overview.ru.md)

## Источники

- [Execution model: Naming and binding](https://docs.python.org/3/reference/executionmodel.html#naming-and-binding)
- [PEP 614: Relaxing Grammar Restrictions On Decorators](https://peps.python.org/pep-0614/)
- [Descriptor HowTo Guide: Functions and methods](https://docs.python.org/3/howto/descriptor.html#functions-and-methods)
- [inspect.unwrap](https://docs.python.org/3/library/inspect.html#inspect.unwrap)
- [Programming FAQ: UnboundLocalError](https://docs.python.org/3/faq/programming.html#why-am-i-getting-an-unboundlocalerror-when-the-variable-has-a-value)
