---
title: "Декораторы и замыкания: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 10-decorators-and-closures
part: 2
tags: [decorators,closures,scopes,higher-order-functions,functools]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Декораторы и замыкания: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Управление потоком и функции](../03-control-flow-and-functions/basics.ru.md), [08 · Comprehensions и функциональный стиль](../08-comprehensions-and-functional/basics.ru.md#функции-как-значения) · **Время:** ~2,5 ч

## О чём этот модуль

В магазине есть десяток функций, которым нужно одно и то же: записывать вызов в лог, повторять запрос при сетевом сбое, проверять права, запоминать результат тяжёлого расчёта. Копировать эти строки в каждую функцию — значит размножить ошибки и спрятать суть за служебным кодом. Декоратор выносит такое поведение в одно место и «надевает» его на функцию одной строкой `@имя`. Чтобы понять, как он работает, нужны замыкания — функции, запоминающие окружение, в котором созданы.

К концу модуля читатель умеет:

- объяснить, как имя ищется по правилу LEGB, и использовать `nonlocal`;
- писать замыкания и понимать, что именно они запоминают;
- писать декораторы, в том числе с параметрами, и сохранять метаданные через `functools.wraps`;
- применять встроенные `@property`, `@staticmethod`, `@lru_cache` и выбирать между декоратором и обычным вызовом.

## Как устроен декоратор

Аналогия: функция — подарок, декоратор — упаковочная бумага. Внутри тот же подарок, но снаружи появляется нужный вид: красивая обёртка, ярлык с надписью, защита от царапин. Получатель обращается с коробкой так же, как с подарком, но перед вручением выполняются дополнительные действия.

```mermaid
sequenceDiagram
    participant К as вызывающий код
    participant W as wrapper (декоратор)
    participant F as исходная функция
    К->>W: fetch_price("mouse")
    W->>W: действие до (лог, проверка)
    W->>F: func(*args, **kwargs)
    F-->>W: результат
    W->>W: действие после (кэш, замер)
    W-->>К: результат
```

Определения:

- **Замыкание (closure)** — функция вместе со значениями переменных объемлющей функции, которые она использует.
- **Декоратор** — функция, которая принимает функцию и возвращает новую (обычно обёртку над ней).
- **Обёртка (wrapper)** — внутренняя функция, подменяющая исходную; вызывает её и выполняет дополнительные действия.


## Области видимости LEGB

```python
x = "global"


def outer():
    x = "enclosing"

    def inner():
        x = "local"
        print("inner:", x)

    inner()
    print("outer:", x)


outer()
print("module:", x, "| builtin:", len)
```

```text
inner: local
outer: enclosing
module: global | builtin: <built-in function len>
```

Имя ищется по порядку: **L**ocal (текущая функция) → **E**nclosing (объемлющие функции) → **G**lobal (модуль) → **B**uilt-in (`len`, `print`). Присваивание внутри функции создаёт локальное имя и не меняет внешнее.

## Замыкания

```python
def make_counter():
    count = 0

    def increment() -> int:
        nonlocal count          # rebind the enclosing variable
        count += 1
        return count

    return increment


a = make_counter()
b = make_counter()
print(a(), a(), a(), b())       # each closure has its own count
print(a.__closure__[0].cell_contents)
```

```text
1 2 3 1
3
```

`increment` пережила вызов `make_counter` и помнит свою `count`. У каждого вызова `make_counter` — своя ячейка. `nonlocal` нужен, потому что `count += 1` — переприсваивание. Без него Python считает `count` локальной:

```python
def make_counter():
    count = 0

    def increment():
        count += 1              # assignment makes count local to increment
        return count

    return increment


make_counter()()
```

```text
Traceback (most recent call last):
  File "snippet.py", line 11, in <module>
    make_counter()()
    ~~~~~~~~~~~~~~^^
  File "snippet.py", line 5, in increment
    count += 1              # assignment makes count local to increment
    ^^^^^
UnboundLocalError: cannot access local variable 'count' where it is not associated with a value
```

Для изменения объекта (а не имени) `nonlocal` не нужен:

```python
def make_appender():
    items = []                  # shared by all calls of the same closure

    def append(x):
        items.append(x)         # mutation does not need nonlocal
        return items

    return append


add = make_appender()
add(1)
print(add(2))
```

```text
[1, 2]
```

## Простой декоратор

```python
import time


def timed(func):
    def wrapper(*args, **kwargs):
        start = time.perf_counter()
        result = func(*args, **kwargs)
        elapsed = time.perf_counter() - start
        print(f"{func.__name__} took {'<1s' if elapsed < 1 else 'long'}")
        return result
    return wrapper


@timed                          # the same as: slow_sum = timed(slow_sum)
def slow_sum(n: int) -> int:
    return sum(range(n))


print(slow_sum(1000))
```

```text
slow_sum took <1s
499500
```

Декоратор — функция `func → wrapper`. `@timed` над `def` — то же, что `slow_sum = timed(slow_sum)`. Обёртка принимает `*args, **kwargs`, чтобы подходить к любой сигнатуре, и возвращает результат исходной функции.

## functools.wraps

```python
import functools


def plain(func):
    def wrapper(*args, **kwargs):
        return func(*args, **kwargs)
    return wrapper


def proper(func):
    @functools.wraps(func)      # copies __name__, __doc__, __wrapped__ ...
    def wrapper(*args, **kwargs):
        return func(*args, **kwargs)
    return wrapper


@plain
def a():
    """Docs of a."""


@proper
def b():
    """Docs of b."""


print(a.__name__, a.__doc__)
print(b.__name__, b.__doc__, b.__wrapped__.__name__)
```

```text
wrapper None
b Docs of b. b
```

Без `wraps` функция «теряет» имя и документацию — в логах, traceback и `help()` видна `wrapper`. Всегда используйте `@functools.wraps(func)`.

Типичный декоратор целиком:

```python
import functools


def log_calls(func):
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        parts = [repr(a) for a in args] + [f"{k}={v!r}" for k, v in kwargs.items()]
        print(f"-> {func.__name__}({', '.join(parts)})")
        result = func(*args, **kwargs)
        print(f"<- {func.__name__} = {result!r}")
        return result
    return wrapper


@log_calls
def greet(name: str, punctuation: str = "!") -> str:
    return f"Hello, {name}{punctuation}"


greet("Ann", punctuation="?")
```

```text
-> greet('Ann', punctuation='?')
<- greet = 'Hello, Ann?'
```

## Встроенные декораторы

```python
from dataclasses import dataclass
from functools import cache


@dataclass(frozen=True)
class Point:
    x: float
    y: float

    @property
    def norm(self) -> float:
        return (self.x ** 2 + self.y ** 2) ** 0.5

    @classmethod
    def origin(cls) -> "Point":
        return cls(0, 0)

    @staticmethod
    def parse(text: str) -> "Point":
        x, y = map(float, text.split(","))
        return Point(x, y)


@cache
def fib(n: int) -> int:
    return n if n < 2 else fib(n - 1) + fib(n - 2)


print(Point.parse("3,4").norm, Point.origin(), fib(50))
```

```text
5.0 Point(x=0, y=0) 12586269025
```

| Декоратор | Что делает |
|---|---|
| `@property` | метод как атрибут ([05 · ООП](../05-oop/basics.ru.md)) |
| `@classmethod`, `@staticmethod` | метод класса, статический метод |
| `@dataclass` | генерирует `__init__`, `__repr__`, `__eq__` |
| `@functools.cache`, `@lru_cache` | мемоизация ([08](../08-comprehensions-and-functional/advanced.ru.md#cache-и-lru_cache)) |
| `@functools.wraps` | метаданные обёртки |
| `@contextlib.contextmanager` | контекстный менеджер из генератора |
| `@abc.abstractmethod`, `@typing.override` | абстрактный метод, переопределение |

## Сценарий: повтор запроса, кэш и права

Три типичные задачи магазина решаются тремя декораторами.

**Повтор при сетевом сбое.** Обращение к сервису цен иногда падает с `ConnectionError`; нужно повторить попытку, но ограниченное число раз. Число попыток — параметр, поэтому декоратор получает ещё один уровень: функцию, которая принимает параметры и возвращает собственно декоратор.

```python
import functools

calls = {"n": 0}


def retry(times):
    def decorator(func):
        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            last = None
            for attempt in range(1, times + 1):
                try:
                    return func(*args, **kwargs)
                except ConnectionError as e:
                    last = e
                    print(f"attempt {attempt} failed: {e}")
            raise last
        return wrapper
    return decorator


@retry(times=3)
def fetch_price(sku):
    calls["n"] += 1
    if calls["n"] < 3:
        raise ConnectionError("timeout")
    return {"mouse": 12.5}[sku]


print(fetch_price("mouse"), calls["n"])


@retry(times=2)
def always_fails():
    raise ConnectionError("down")


try:
    always_fails()
except ConnectionError as e:
    print("gave up:", e)
```

```text
attempt 1 failed: timeout
attempt 2 failed: timeout
12.5 3
attempt 1 failed: down
attempt 2 failed: down
gave up: down
```

### Разбор

- `@retry(times=3)` сначала вызывает `retry(3)`, получает `decorator` и уже его применяет к функции: `fetch_price = retry(3)(fetch_price)`. Три вложенные функции: параметры → функция → вызов.
- Первые две попытки `fetch_price` упали (`calls["n"]` был меньше 3), третья вернула `12.5`. Вызывающему коду повторы не видны.
- Для `always_fails` обе попытки неудачны; после последней исключение поднимается снова, и вызывающий код его обрабатывает. Нельзя молча «проглатывать» итоговую ошибку.
- Параметр `times` доступен обёртке через замыкание — это и есть запомненное окружение.

**Кэш результата.** Тяжёлый расчёт с одними и теми же аргументами достаточно выполнить один раз:

```python
def cached(func):
    store = {}

    @functools.wraps(func)
    def wrapper(*args):
        if args not in store:
            store[args] = func(*args)
        return store[args]

    wrapper.cache = store
    return wrapper


@cached
def slow_tax(price):
    print("computing", price)
    return round(price * 0.2, 2)


print(slow_tax(100), slow_tax(100), slow_tax(50))
print(slow_tax.cache)


@functools.lru_cache(maxsize=None)
def fib(n):
    return n if n < 2 else fib(n - 1) + fib(n - 2)


print(fib(50), fib.cache_info().hits > 0)
```

```text
computing 100
computing 50
20.0 20.0 10.0
{(100,): 20.0, (50,): 10.0}
12586269025 True
```

Строки `computing` напечатаны до итоговой строки, потому что `print` сначала вычисляет все три аргумента, и лишь затем выводит. Для `100` расчёт выполнился один раз, второй вызов взял значение из `store`. Словарь `store` живёт в замыкании — по одному на каждую декорируемую функцию. Готовое решение стандартной библиотеки — `functools.lru_cache`: без него рекурсивный `fib(50)` потребовал бы миллиарды вызовов. Кэшировать можно только чистые функции (результат зависит лишь от аргументов), а аргументы должны быть хешируемыми.

**Проверка прав.** Обёртка вызывает исходную функцию только если условие выполнено:

```python
def admin_only(func):
    @functools.wraps(func)
    def wrapper(user, *args, **kwargs):
        if user != "admin":
            raise PermissionError(f"{user} may not call {func.__name__}")
        return func(user, *args, **kwargs)
    return wrapper


@admin_only
def delete_order(user, oid):
    return f"order {oid} deleted"


print(delete_order("admin", 7))
try:
    delete_order("ann", 7)
except PermissionError as e:
    print("PermissionError:", e)


@retry(3)
@admin_only
def stacked(user):
    return "ok"


print(stacked.__name__, stacked("admin"))
```

```text
order 7 deleted
PermissionError: ann may not call delete_order
stacked ok
```

Декораторы можно накладывать друг на друга: `@retry(3)` над `@admin_only` — это `retry(3)(admin_only(stacked))`. Применяются они снизу вверх, а выполняются «снаружи внутрь»: сначала код `retry`, затем `admin_only`, затем сама функция. Благодаря `functools.wraps` имя сохранилось: `stacked`, а не `wrapper`.

## Декораторы методов, порядок применения и частая ошибка

Декоратор работает и с методами класса: `self` приходит в обёртку первым элементом `*args` и передаётся дальше без изменений.

```python
import functools
import inspect


def log_calls(func):
    @functools.wraps(func)
    def wrapper(*args, **kwargs):
        print(f"call {func.__name__}")
        return func(*args, **kwargs)
    return wrapper


class Cart:
    def __init__(self):
        self.items = []

    @log_calls
    def add(self, name, qty=1):
        self.items.append((name, qty))
        return len(self.items)


c = Cart()
print(c.add("pen", qty=2))
print(inspect.signature(Cart.add))
print(Cart.add.__wrapped__.__name__)
print(Cart.add.__wrapped__(c, "cable"))
```

```text
call add
1
(self, name, qty=1)
add
2
```

`functools.wraps` не только копирует имя, но и записывает исходную функцию в `__wrapped__`: поэтому `inspect.signature` показывает настоящую сигнатуру `(self, name, qty=1)`, а не `(*args, **kwargs)`, а обращение к `__wrapped__` позволяет вызвать функцию в обход обёртки — например, в тесте (последняя строка не печатает `call add`).

### Порядок применения

```python
def a(f):
    print("apply a")

    def w(*x):
        print("run a")
        return f(*x)
    return w


def b(f):
    print("apply b")

    def w(*x):
        print("run b")
        return f(*x)
    return w


@a
@b
def target():
    print("run target")


target()
```

```text
apply b
apply a
run a
run b
run target
```

Декораторы применяются снизу вверх (`b`, затем `a`), но выполняются сверху вниз: самая внешняя обёртка (`a`) срабатывает первой. Поэтому порядок важен: если кэш стоит выше проверки прав, а ключ кэша не включает пользователя, закэшированный результат администратора отдаётся другим пользователям без проверки; проверку прав ставят выше кэша.

### Забытые скобки

Самая частая ошибка с параметризованными декораторами — написать `@retry` вместо `@retry(times=3)`:

```python
@retry
def fetch(sku):
    return sku


print(type(fetch).__name__, fetch.__name__)
print(fetch("mouse"))
```

```text
function decorator
<function retry.<locals>.decorator.<locals>.wrapper at 0x...>
```

Функции `retry` передана сама `fetch` как параметр `times`, и вернулась функция `decorator`. Теперь имя `fetch` указывает на `decorator`, а вызов `fetch("mouse")` не вызывает исходный код, а молча возвращает ещё одну обёртку. Ошибки при этом нет, и проблема проявляется далеко от места ошибки — на вид «функция вернула странный объект». Признак: имя декорированной функции оказалось `decorator`, а результат — функция. Защита — проверка типов ([модуль 09](../09-type-hints/basics.ru.md)) и тесты, которые вызывают декорированную функцию.

## Когда что использовать

| Задача | Выбор | Почему |
|---|---|---|
| одно и то же поведение вокруг многих функций | декоратор | логика в одном месте |
| поведение зависит от параметра (число повторов) | декоратор с параметрами | три уровня вложенности |
| запомнить значение между вызовами | замыкание | состояние инкапсулировано |
| состояние сложное, с несколькими методами | класс | замыкание станет громоздким |
| результат зависит только от аргументов | `@functools.lru_cache` | готовое решение |
| одноразовая обёртка для одного вызова | обычная функция | декоратор избыточен |
| логика действительно разная в каждом месте | обычный код | декоратор скрывает различия |

Сравнение с другими языками: декораторы Python — аналог атрибутов-аспектов и фильтров в C# (например, `[Authorize]`) и декораторов TypeScript. Отличие: в Python это обычные функции, которые можно писать, вызывать и комбинировать без специального синтаксиса фреймворка.

## Попробуйте сами

1. Что произойдёт, если в `retry` убрать `@functools.wraps(func)`? Как это проявится в `fetch_price.__name__`?
2. Почему `@cached` не годится для функции, принимающей список?
3. Измените `retry` так, чтобы между попытками выдерживалась пауза `delay` секунд. Какой уровень вложенности получит параметр?
4. В каком порядке выполнятся `retry` и `admin_only` при вызове `stacked("ann")` и сколько попыток будет сделано?

<details>
<summary>Ответы</summary>

1. `fetch_price.__name__` станет `wrapper`, `__doc__` — `None`: в логах и трассировке функция «потеряет» имя.
2. Ключом словаря `store` служит кортеж аргументов, а список нельзя хешировать: будет `TypeError: unhashable type: 'list'`.
3. Параметры принимает внешняя функция: `def retry(times, delay)`, в `wrapper` добавляется `time.sleep(delay)` между попытками. Уровней остаётся три.
4. Сначала `retry`, затем `admin_only`; `admin_only` поднимет `PermissionError`, а `retry` ловит только `ConnectionError`, поэтому ошибка выйдет сразу, с единственной попыткой.

</details>

## Частые ошибки

- Забыть `return result` в обёртке — функция начинает возвращать `None`.
- Забыть `functools.wraps`.
- `@decorator()` и `@decorator` перепутаны: с параметрами нужны скобки.
- Ожидать, что код декоратора выполняется при каждом вызове: он выполняется при определении, а при вызове — только обёртка.

## Итоги

- Имя ищется по LEGB; `nonlocal` позволяет внутренней функции переприсваивать переменную объемлющей.
- Замыкание запоминает переменные окружения, а не их значения на момент создания.
- Декоратор — функция `func → wrapper`; `@имя` равносильно `func = имя(func)`; параметры добавляют ещё один уровень вложенности.
- `@functools.wraps(func)` сохраняет имя и документацию; для кэша есть готовый `@functools.lru_cache`.
- Декоратор выбирают, когда одно и то же поведение нужно вокруг многих функций; иначе проще обычный код.

**Дальше:** функции и данные теперь можно выстраивать в сложные программы, но данные пока живут только в памяти. [Следующий модуль](../11-files-and-io/basics.ru.md) объясняет, как читать и записывать файлы, работать с путями, кодировками и форматами JSON, CSV и TOML.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): параметры, классы, async, типизация
- [JavaScript: замыкания](../../../javascript/modules/10-closures-and-functional/basics.ru.md)

## Источники

- [Python Tutorial: Scopes and Namespaces](https://docs.python.org/3/tutorial/classes.html#python-scopes-and-namespaces)
- [The nonlocal statement](https://docs.python.org/3/reference/simple_stmts.html#the-nonlocal-statement)
- [Glossary: decorator](https://docs.python.org/3/glossary.html#term-decorator)
- [Function definitions (decorators)](https://docs.python.org/3/reference/compound_stmts.html#function-definitions)
- [functools.wraps](https://docs.python.org/3/library/functools.html#functools.wraps)
