---
title: "Модель данных и внутренности: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 17-data-model-internals
part: 3
tags: [data-model,descriptors,slots,metaclasses,garbage-collection,reference-counting,weakref]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Модель данных и внутренности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · ООП](../05-oop/basics.ru.md), [03 · Управление потоком и функции](../03-control-flow-and-functions/basics.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

В [модуле 05](../05-oop/basics.ru.md) классы описывали данные и методы. Но у Python есть и «скрытый» слой: именно он определяет, почему `a + b` вызывает метод, почему объекты можно класть в множество и сравнивать, откуда берутся атрибуты и когда память освобождается. Этот слой называется моделью данных (data model): набор соглашений, по которым язык обращается к объектам через специальные методы с двойным подчёркиванием (`__add__`, `__eq__`, `__repr__`). Понимание модели данных превращает собственные классы в полноценных «граждан» языка.

К концу модуля читатель умеет:

- объяснить, что такое объект, ссылка и счётчик ссылок и когда объект освобождается;
- реализовать `__repr__`, `__eq__`, `__hash__`, `__lt__`, `__add__`, `__bool__` для своего класса;
- объяснить, где хранятся атрибуты (`__dict__`) и что меняет `__slots__`;
- пользоваться `__getattr__` и слабыми ссылками (`weakref`) осознанно.

## Как устроена модель данных

Аналогия: язык — вежливый портье. Когда гость просит «сложить a и b», портье не знает, что такое a и b, но знает правило: «спросить у a, умеет ли он складываться». Каждая операция превращается в вызов специального метода: `a + b` — это `a.__add__(b)`, `len(x)` — `x.__len__()`, `if x:` — `x.__bool__()`. Добавив нужный метод, класс получает поддержку этой операции.

```mermaid
flowchart LR
    E["a + b"] --> M["a.__add__(b)"]
    M -->|вернул значение| R["результат"]
    M -->|NotImplemented| M2["b.__radd__(a)"]
    M2 --> R2["результат или TypeError"]
```

Определения:

- **Специальный (dunder) метод** — метод с именем `__имя__`, который вызывает сам интерпретатор.
- **Счётчик ссылок** — число имён и контейнеров, указывающих на объект; при нуле CPython освобождает память.
- **Хешируемый объект** — объект с неизменным значением и методом `__hash__`; только такие можно класть в множество и использовать как ключ словаря.


## Объекты и ссылки

```python
x = [1, 2]
y = x                       # a second name for the same object
z = [1, 2]
print(x == z, x is z, x is y)
y.append(3)
print(x)
print(type(x), type(type(x)), isinstance(type, object), isinstance(len, object))
```

```text
True False True
[1, 2, 3]
<class 'list'> <class 'type'> True True
```

- Присваивание не копирует объект, а привязывает ещё одно имя к тому же объекту.
- `is` проверяет, что это один и тот же объект (`id(a) == id(b)`); `==` сравнивает значения через `__eq__`.
- Всё — объекты, включая функции, классы и модули. Тип любого класса — `type`.

## Подсчёт ссылок

```python
import sys

data = [0] * 10
print(sys.getrefcount(data))         # +1 for the argument of getrefcount itself
alias = data
print(sys.getrefcount(data))
del alias
print(sys.getrefcount(data))
```

```text
2
3
2
```

У каждого объекта CPython есть счётчик ссылок. Когда он падает до нуля, объект освобождается немедленно:

```python
class Resource:
    def __init__(self, name: str) -> None:
        self.name = name

    def __del__(self) -> None:
        print("freed", self.name)


r = Resource("a")
r = None                    # the last reference is gone: freed immediately
print("after rebinding")
```

```text
freed a
after rebinding
```

Немедленное освобождение — особенность CPython, а не гарантия языка. На `__del__` нельзя полагаться для закрытия файлов и соединений — для этого есть `with` ([06](../06-exceptions-and-context-managers/basics.ru.md)).

## __dict__

```python
class Point:
    kind = "2d"

    def __init__(self, x: int, y: int) -> None:
        self.x, self.y = x, y


p = Point(1, 2)
print(p.__dict__)
print("kind" in p.__dict__, "kind" in Point.__dict__, p.kind)
p.__dict__["z"] = 3
print(p.z, vars(p))
```

```text
{'x': 1, 'y': 2}
False True 2d
3 {'x': 1, 'y': 2, 'z': 3}
```

Атрибуты экземпляра хранятся в словаре `obj.__dict__`, атрибуты класса — в `Class.__dict__`. Поиск `p.kind` не находит его в экземпляре и идёт в класс.

## getattr и __getattr__

```python
class Config:
    def __init__(self, **values) -> None:
        self._values = values

    def __getattr__(self, name: str):          # called only when normal lookup fails
        try:
            return self._values[name]
        except KeyError:
            raise AttributeError(name) from None


c = Config(host="localhost", port=8000)
print(c.host, getattr(c, "port"), getattr(c, "debug", False), hasattr(c, "user"))
setattr(c, "timeout", 5)
print(c.timeout, c.__dict__.keys())
```

```text
localhost 8000 False False
5 dict_keys(['_values', 'timeout'])
```

| Функция | Что делает |
|---|---|
| `getattr(obj, name[, default])` | атрибут по имени-строке |
| `setattr(obj, name, value)` | присвоить |
| `hasattr(obj, name)` | есть ли (ловит `AttributeError`) |
| `delattr(obj, name)` | удалить |
| `vars(obj)` | `obj.__dict__` |
| `dir(obj)` | список доступных имён |

`__getattr__` вызывается, только если обычный поиск атрибута не дал результата. Он должен поднимать `AttributeError` для неизвестных имён — иначе сломаются `hasattr` и `getattr` со значением по умолчанию.

## type и object

```python
Dog = type("Dog", (), {"sound": "woof", "speak": lambda self: self.sound})
print(Dog().speak(), Dog.__name__, type(Dog))
print(type(object), type(type), object.__bases__, type.__bases__)
```

```text
woof Dog <class 'type'>
<class 'type'> <class 'type'> () (<class 'object'>,)
```

`type(name, bases, namespace)` создаёт класс — то же делает инструкция `class`. `object` — базовый класс всех классов, `type` — тип всех классов, включая самого себя.

## Сценарий: класс `Money` как полноценный тип

Деньги нельзя хранить как `float` (ошибки округления, [модуль 02](../02-types-and-data-structures/basics.ru.md)), а сумму и валюту удобно носить вместе. Класс `Money` хранит копейки целым числом и поддерживает сложение, сравнение, использование в множестве и красивый вывод:

```python
from functools import total_ordering


@total_ordering
class Money:
    __slots__ = ("cents", "currency")

    def __init__(self, cents: int, currency: str = "EUR") -> None:
        self.cents = cents
        self.currency = currency

    def __repr__(self) -> str:
        return f"Money({self.cents}, {self.currency!r})"

    def __str__(self) -> str:
        return f"{self.cents / 100:.2f} {self.currency}"

    def __eq__(self, other: object) -> bool:
        if not isinstance(other, Money):
            return NotImplemented
        return (self.cents, self.currency) == (other.cents, other.currency)

    def __lt__(self, other: "Money") -> bool:
        if self.currency != other.currency:
            raise ValueError("different currencies")
        return self.cents < other.cents

    def __hash__(self) -> int:
        return hash((self.cents, self.currency))

    def __add__(self, other: "Money") -> "Money":
        if self.currency != other.currency:
            raise ValueError("different currencies")
        return Money(self.cents + other.cents, self.currency)

    def __bool__(self) -> bool:
        return self.cents != 0


a, b = Money(1250), Money(300)
print(a + b, repr(a + b), a > b, a == Money(1250), a != b)
print(sorted([a, b, Money(5)]), len({a, Money(1250)}))
print(bool(Money(0)), bool(a), max(a, b))
print(a == 1250, a.__eq__(1250))
try:
    a + Money(1, "USD")
except ValueError as e:
    print("ValueError:", e)
try:
    a.extra = 1
except AttributeError as e:
    print("AttributeError:", e)
print(hasattr(a, "__dict__"))
```

```text
15.50 EUR Money(1550, 'EUR') True True True
[Money(5, 'EUR'), Money(300, 'EUR'), Money(1250, 'EUR')] 1
False True 12.50 EUR
False NotImplemented
ValueError: different currencies
AttributeError: 'Money' object has no attribute 'extra' and no __dict__ for setting new attributes
False
```

### Разбор

- `__repr__` для разработчика (`Money(1550, 'EUR')` — выражение, воссоздающее объект), `__str__` для пользователя (`15.50 EUR`). `print` использует `__str__`, а список и отладчик — `__repr__`.
- Сложение `a + b` вызывает `__add__` и возвращает новый объект: `Money` неизменяем, как число. Сложение денег в разных валютах бессмысленно, поэтому выбрасывается `ValueError`.
- `__eq__` возвращает `NotImplemented` для чужого типа: так Python даёт второму операнду шанс сравнить себя сам. Итог `a == 1250` — `False`, а не ошибка.
- Правило согласованности: если объекты равны, их хеши равны. Поэтому `__hash__` строится из тех же полей, что и `__eq__`; именно благодаря ему `{a, Money(1250)}` — множество из одного элемента. Если определить `__eq__` без `__hash__`, Python пометит класс нехешируемым.
- `@total_ordering` по `__eq__` и `__lt__` достраивает `>`, `<=`, `>=`: поэтому `a > b`, `sorted` и `max` работают при одном написанном операторе сравнения.
- `__bool__` определяет истинность: нулевая сумма ложна, как `0` ([модуль 03](../03-control-flow-and-functions/basics.ru.md)).
- `__slots__` запрещает произвольные атрибуты и убирает словарь `__dict__` у экземпляра: `a.extra = 1` — ошибка, а `hasattr(a, "__dict__")` — `False`.

## Что даёт `__slots__`

Обычный объект хранит атрибуты в словаре `__dict__`; для миллионов мелких объектов он расточителен. `__slots__` заменяет словарь компактным набором полей:

```python
import tracemalloc


class Plain:
    def __init__(self, c, cur):
        self.cents = c
        self.currency = cur


class Slot:
    __slots__ = ("cents", "currency")

    def __init__(self, c, cur):
        self.cents = c
        self.currency = cur


for cls in (Plain, Slot):
    tracemalloc.start()
    xs = [cls(i, "EUR") for i in range(100_000)]
    m = tracemalloc.get_traced_memory()[0]
    tracemalloc.stop()
    print(cls.__name__, round(m / 100_000), "bytes per object")
```

```text
Plain 128 bytes per object
Slot 88 bytes per object
```

Разница около 40 байт на объект (цифры зависят от версии и платформы); для ста тысяч объектов экономится несколько мегабайт. Цена: нельзя добавлять атрибуты на лету, а наследникам нужно объявлять свои `__slots__`. Применять стоит там, где объектов действительно много; для остальных случаев обычный класс удобнее.

## Слабые ссылки и освобождение объектов

CPython освобождает объект, когда на него не остаётся ссылок. Иногда нужно «наблюдать» за объектом, не удерживая его в памяти (кэш, реестр). Для этого служат слабые ссылки:

```python
import gc
import sys
import weakref


class A:
    pass


a = A()
r = weakref.ref(a)
print(r() is a)
del a
gc.collect()
print(r())
x = []
print(sys.getrefcount(x) >= 2)
```

```text
True
None
True
```

Слабая ссылка `r` не мешает освобождению: после `del a` объект удалён, и `r()` возвращает `None`. `sys.getrefcount` всегда на единицу больше ожидаемого, потому что сам вызов временно держит ссылку на аргумент.

## Правила хорошего тона для специальных методов

Специальные методы вызывает интерпретатор, поэтому у них есть негласные правила. Не придумывайте собственные имена вида `__что_то__`: такие имена зарезервированы за языком, и в будущих версиях они могут получить особый смысл. Вызывайте `len(x)`, `str(x)`, `hash(x)`, а не `x.__len__()` напрямую: функции делают дополнительные проверки (например, `len` требует неотрицательного целого) и работают, когда метод определён на уровне типа. Не меняйте состояние объекта в `__repr__` и `__eq__`: их вызывают неожиданно — отладчик, логи, множество. Наконец, операции не должны удивлять: если `+` у вашего класса что-то отправляет по сети, пользователи класса будут вынуждены читать его исходники. Специальные методы делают код проще, только когда ведут себя так же, как у встроенных типов.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| объект выводится в логах и отладчике | `__repr__` | однозначное описание |
| объект показывается пользователю | `__str__` | читаемый вид |
| объекты сравниваются по значению | `__eq__` + `__hash__` | равные значения, равные хеши |
| нужна сортировка | `__lt__` + `@total_ordering` | остальные сравнения достраиваются |
| операции над своим типом | `__add__` и другие | естественный синтаксис |
| миллионы мелких объектов | `__slots__` | экономия памяти |
| запись без логики | `@dataclass` (и `frozen=True`) | `__eq__`, `__hash__`, `__repr__` генерируются |
| кэш, не удерживающий объекты | `weakref` | объект освобождается сам |

Сравнение с другими языками: `__eq__` и `__hash__` соответствуют `Equals` и `GetHashCode` в C#, `__add__` — перегрузке операторов; правило «равные объекты — равные хеши» то же. В Python методы вызываются по соглашению об именах, без ключевого слова `override` ([C#](../../../csharp/overview.ru.md)).

## Попробуйте сами

1. Что произойдёт, если убрать `__hash__` из `Money`, оставив `__eq__`?
2. Как сделать `Money(100) * 3` равным `Money(300)`?
3. Что вернёт `a == 1250`, если в `__eq__` вместо `return NotImplemented` написать `return False`? Изменится ли что-то заметно?
4. Почему `@dataclass(frozen=True)` подходит для `Money` лучше ручной реализации, когда не нужен `__slots__`?

<details>
<summary>Ответы</summary>

1. Класс станет нехешируемым: `{a}` даст `TypeError: unhashable type: 'Money'`, а использовать объект как ключ словаря нельзя.
2. Добавить `__mul__(self, k)`, возвращающий `Money(self.cents * k, self.currency)`; для `3 * Money(100)` — ещё и `__rmul__ = __mul__`.
3. Для `a == 1250` результат тот же (`False`), но `NotImplemented` важнее при сравнении с чужим типом, у которого есть свой `__eq__`: Python даст ему шанс ответить; `return False` отнимает эту возможность.
4. `@dataclass(frozen=True)` генерирует `__eq__`, `__hash__`, `__repr__` и запрещает изменение полей; `slots=True` в декораторе даёт и `__slots__`, так что ручная реализация нужна только для нестандартной логики.

</details>

## Частые ошибки

- Ожидать копию после `b = a` для изменяемых объектов.
- `is` вместо `==` для чисел и строк.
- Освобождение ресурсов в `__del__`.
- `__getattr__`, который возвращает `None` вместо `AttributeError`.
- Обращение к `self.attr` внутри `__getattr__`, когда `attr` может отсутствовать, — бесконечная рекурсия.

## Итоги

- Операции языка вызывают специальные методы: `a + b` — `__add__`, `len(x)` — `__len__`, `if x:` — `__bool__`.
- `__repr__` описывает объект для разработчика, `__str__` — для пользователя; `__eq__` и `__hash__` определяются согласованно.
- `__eq__` для чужого типа возвращает `NotImplemented`, а `@total_ordering` достраивает сравнения.
- Атрибуты хранятся в `__dict__`; `__slots__` экономит память, но запрещает добавлять новые атрибуты.
- Объект освобождается, когда счётчик ссылок обнуляется; `weakref` наблюдает за ним, не удерживая.

**Дальше:** понимание устройства объектов позволяет искать узкие места. [Следующий модуль](../18-performance/basics.ru.md) объясняет, как измерять скорость и память программы и что оптимизировать.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): дескрипторы, `__slots__`, слабые ссылки
- [05 · ООП](../05-oop/advanced.ru.md#dunder-методы)

## Источники

- [Data model: Objects, values and types](https://docs.python.org/3/reference/datamodel.html#objects-values-and-types)
- [Data model: Customizing attribute access](https://docs.python.org/3/reference/datamodel.html#customizing-attribute-access)
- [sys.getrefcount](https://docs.python.org/3/library/sys.html#sys.getrefcount)
- [Built-in functions: getattr](https://docs.python.org/3/library/functions.html#getattr)
- [Built-in functions: type](https://docs.python.org/3/library/functions.html#type)
