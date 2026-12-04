---
title: "Модель данных и внутренности: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 17-data-model-internals
part: 3
tags: [data-model,descriptors,slots,metaclasses,garbage-collection,reference-counting,weakref]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Модель данных и внутренности: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2 (CPython, обычная сборка).

## Справочник

| Протокол | Методы |
|---|---|
| Доступ к атрибутам | `__getattribute__`, `__getattr__`, `__setattr__`, `__delattr__`, `__dir__` |
| Дескриптор | `__get__`, `__set__`, `__delete__`, `__set_name__` |
| Создание объекта | `__new__`, `__init__`, `__del__` |
| Создание класса | `__prepare__`, `__new__`/`__init__` метакласса, `__init_subclass__`, `__set_name__`, `__class_getitem__` |
| Проверки типов | `__instancecheck__`, `__subclasscheck__` (у метакласса), `__subclasshook__` (ABC) |
| Модуль | `__getattr__` и `__dir__` на уровне модуля (PEP 562) |

| Встроенный дескриптор | Вид |
|---|---|
| функция | не-данных (`__get__` → связанный метод) |
| `property` | данных (`__set__` есть всегда, без сеттера — `AttributeError`) |
| `classmethod`, `staticmethod` | не-данных |
| слот `__slots__` (`member_descriptor`) | данных |
| `functools.cached_property` | не-данных: кладёт значение в `__dict__` экземпляра |

## Внутреннее устройство

### Порядок поиска атрибута

`object.__getattribute__(obj, name)`:

1. Найти `name` в MRO типа. Если это **дескриптор данных** — вернуть `desc.__get__(obj, type)`.
2. Иначе, если `name` есть в `obj.__dict__` — вернуть значение.
3. Иначе, если в типе нашёлся **дескриптор не-данных** — вызвать его `__get__`; просто атрибут класса — вернуть его.
4. Иначе — `AttributeError`, и тогда вызывается `__getattr__`, если он определён.

```python
class DataDesc:
    def __get__(self, obj, objtype=None):
        return "data descriptor"

    def __set__(self, obj, value):
        raise AttributeError("read-only")


class NonDataDesc:
    def __get__(self, obj, objtype=None):
        return "non-data descriptor"


class C:
    a = DataDesc()
    b = NonDataDesc()
    c = "class attribute"


obj = C()
obj.__dict__.update(a="instance", b="instance", c="instance")
print(obj.a)    # a data descriptor beats the instance dict
print(obj.b)    # the instance dict beats a non-data descriptor
print(obj.c)    # the instance dict beats a plain class attribute
```

```text
data descriptor
instance
instance
```

### Функции и методы

```python
class Greeter:
    def hello(self) -> str:
        return "hi"


g = Greeter()
func = Greeter.__dict__["hello"]
bound = func.__get__(g, Greeter)            # what g.hello does under the hood
print(type(func).__name__, type(bound).__name__, bound.__self__ is g, bound())
print(g.hello == bound, g.hello is g.hello)  # a new bound method on every access
```

```text
function method True hi
True False
```

Методы — это функции в словаре класса, а `obj.method` создаёт связанный метод через `__get__` при каждом обращении. Поэтому `g.hello is g.hello` — `False`, а сохранение `m = obj.method` перед циклом слегка ускоряет вызовы.

### Метаклассы

```python
class Registry(type):
    plugins: dict[str, type] = {}

    def __new__(mcls, name, bases, namespace, **kwargs):
        cls = super().__new__(mcls, name, bases, namespace)
        if bases:                                  # skip the base class itself
            mcls.plugins[namespace.get("key", name.lower())] = cls
        return cls

    def __call__(cls, *args, **kwargs):            # runs on Plugin(...) instantiation
        print("creating", cls.__name__)
        return super().__call__(*args, **kwargs)


class Plugin(metaclass=Registry):
    pass


class CsvExport(Plugin):
    key = "csv"


class JsonExport(Plugin):
    pass


print(Registry.plugins)
print(type(CsvExport).__name__, isinstance(Registry.plugins["csv"](), Plugin))
```

```text
{'csv': <class '__main__.CsvExport'>, 'jsonexport': <class '__main__.JsonExport'>}
creating CsvExport
Registry True
```

Метакласс — тип класса. `__new__`/`__init__` метакласса работают при создании класса, `__call__` — при создании экземпляра. Порядок создания класса:

```python
class Meta(type):
    @classmethod
    def __prepare__(mcls, name, bases, **kwargs):
        print("1. __prepare__ -> namespace")
        return {}

    def __new__(mcls, name, bases, ns, **kwargs):
        print("3. Meta.__new__, body keys:", [k for k in ns if not k.startswith("__")])
        return super().__new__(mcls, name, bases, ns)

    def __init__(cls, name, bases, ns, **kwargs):
        print("4. Meta.__init__")
        super().__init__(name, bases, ns)


class Base:
    def __init_subclass__(cls, **kwargs):
        print("   __init_subclass__ (inside type.__new__)")


class Model(Base, metaclass=Meta):
    print("2. class body runs")
    field = 1
```

```text
1. __prepare__ -> namespace
2. class body runs
3. Meta.__new__, body keys: ['field']
   __init_subclass__ (inside type.__new__)
4. Meta.__init__
```

Почти всё, ради чего раньше писали метаклассы, теперь делается проще:

```python
class Plugin:
    plugins: dict[str, type] = {}

    def __init_subclass__(cls, /, key: str | None = None, **kwargs) -> None:
        super().__init_subclass__(**kwargs)
        Plugin.plugins[key or cls.__name__.lower()] = cls


class CsvExport(Plugin, key="csv"):
    pass


class JsonExport(Plugin):
    pass


print(Plugin.plugins)
```

```text
{'csv': <class '__main__.CsvExport'>, 'jsonexport': <class '__main__.JsonExport'>}
```

| Задача | Простое средство |
|---|---|
| Регистрация подклассов, проверка определения | `__init_subclass__` |
| Имя атрибута для дескриптора | `__set_name__` |
| Изменение класса после создания | декоратор класса (`@dataclass`) |
| Обобщённые классы | `__class_getitem__`, синтаксис `class C[T]` |

Метаклассы остаются для ORM-подобных DSL, `abc.ABCMeta`, `enum.EnumType` и изменения поведения `isinstance`. Классы с разными метаклассами нельзя смешивать в наследовании без общего подкласса-метакласса.

### Бессмертные объекты и интернирование

```python
import sys

print(sys.getrefcount(None) > 1_000_000, sys._is_immortal(None), sys._is_immortal(object()))
```

```text
True True False
```

С Python 3.12 (PEP 683) `None`, `True`, `False`, малые целые, пустой кортеж и другие объекты **бессмертны**: их счётчик ссылок не меняется. `sys._is_immortal` — внутренняя функция для диагностики.

```python
import sys

a = "hello_world"
b = "".join(["hello", "_", "world"])          # built at run time
print(a == b, a is b, a is sys.intern(b))
```

```text
True False True
```

Строки-идентификаторы и литералы в коде интернируются компилятором, строки, построенные во время выполнения, — нет. `sys.intern` делает это явно (экономия памяти и быстрые сравнения словарных ключей). Поэтому `is` для строк и чисел — ошибка: результат зависит от реализации.

### Байт-код

```python
import dis


def increment(counter: dict, key: str) -> None:
    counter[key] += 1


dis.dis(increment)
```

```text
  4           RESUME                   0

  5           LOAD_FAST_BORROW_LOAD_FAST_BORROW 1 (counter, key)
              COPY                     2
              COPY                     2
              BINARY_OP               26 ([])
              LOAD_SMALL_INT           1
              BINARY_OP               13 (+=)
              SWAP                     3
              SWAP                     2
              STORE_SUBSCR
              LOAD_COMMON_CONSTANT     7 (None)
              RETURN_VALUE
```

`d[k] += 1` — это несколько инструкций: загрузка, `BINARY_OP` с подпиской, сложение, `STORE_SUBSCR`. Между ними поток может переключиться — поэтому операция не атомарна ([15 · Потоки и процессы](../15-concurrency/expert.ru.md#атомарность-операций)). Набор инструкций меняется от версии к версии.

## Подвохи

### getsizeof — мелкий размер

```python
import sys

print(sys.getsizeof(0), sys.getsizeof(2**100), sys.getsizeof([]), sys.getsizeof([1, 2, 3]))
nested = [[0] * 1000]
print(sys.getsizeof(nested) < sys.getsizeof(nested[0]))   # getsizeof is shallow
```

```text
28 40 56 88
True
```

`sys.getsizeof` считает только сам объект. Размер структуры целиком — обход ссылок или `tracemalloc` ([18 · Производительность](../18-performance/overview.ru.md)).

### __slots__ и наследование

```python
class Base:
    pass


class Child(Base):
    __slots__ = ("x",)


c = Child()
c.y = 1                      # works: Base has no __slots__, so Child still has __dict__
print(hasattr(c, "__dict__"), c.__dict__)
```

```text
True {'y': 1}
```

Экономия от `__slots__` есть, только если `__slots__` объявлены во **всех** классах иерархии.

### Рекурсия в __getattr__

```python
class Cache:
    def __getattr__(self, name):
        return self.data[name]       # self.data is missing -> __getattr__("data") -> ...


try:
    Cache().anything
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

Если атрибута `data` нет (например, после `pickle` или в `__new__` без `__init__`), `self.data` внутри `__getattr__` снова вызывает `__getattr__`.

### Ещё

- `property` без сеттера — дескриптор данных: присвоить атрибут с тем же именем экземпляру нельзя даже через `obj.x = …`.
- `cached_property` не работает с `__slots__` без `__dict__`.
- `__del__` при циклах вызывается сборщиком в неопределённом порядке; при завершении интерпретатора глобальные имена модуля могут быть уже `None`.
- `id()` уникален только среди одновременно живущих объектов: после освобождения адрес переиспользуется.

## Компромиссы и альтернативы

- **Дескриптор, `property` или валидация в библиотеке**: для моделей данных удобнее Pydantic или attrs, чем свои дескрипторы.
- **Метакласс или `__init_subclass__`/декоратор**: метакласс — самый мощный и самый «заразный» (наследуется всеми подклассами, конфликтует с другими метаклассами).
- **`__slots__` или dataclass/NamedTuple**: `@dataclass(slots=True)` даёт экономию без ручного кода; кортежи и массивы NumPy — для очень больших объёмов.
- **Подсчёт ссылок или трассирующий GC**: CPython освобождает память детерминированно (удобно для ресурсов), но платит за обновление счётчиков; PyPy использует трассирующий сборщик, и `__del__` там вызывается позже.

## Вопросы с собеседований

<details><summary>1. Чем `is` отличается от `==`?</summary>

`is` сравнивает идентичность объектов (тот же объект в памяти), `==` вызывает `__eq__` и сравнивает значения. `is` используют для синглтонов: `None`, `True`, `False`, объектов-сигналов.

→ [basics](basics.ru.md#объекты-и-ссылки)

</details>

<details><summary>2. Как CPython освобождает память?</summary>

Подсчёт ссылок освобождает объект сразу, когда ссылок не осталось; циклический сборщик мусора (`gc`) находит недостижимые циклы. Сборщик поколенческий: молодые объекты проверяются чаще.

→ [advanced](advanced.ru.md#циклы-и-gc)

</details>

<details><summary>3. Когда вызывается `__getattr__`?</summary>

Только когда обычный поиск атрибута не нашёл его. `__getattribute__` вызывается при каждом доступе.

→ [basics](basics.ru.md#getattr-и-__getattr__)

</details>

<details><summary>4. Что такое дескриптор?</summary>

Объект с методами `__get__`, `__set__` или `__delete__`, лежащий атрибутом класса. Через дескрипторы работают `property`, методы, `classmethod`, `staticmethod`, `__slots__`.

→ [advanced](advanced.ru.md#дескрипторы)

</details>

<details><summary>5. Чем дескриптор данных отличается от дескриптора не-данных?</summary>

У дескриптора данных есть `__set__` или `__delete__`: он важнее словаря экземпляра. У дескриптора не-данных только `__get__`: словарь экземпляра его перекрывает.

→ [expert](expert.ru.md#порядок-поиска-атрибута)

</details>

<details><summary>6. Зачем `__slots__`?</summary>

Атрибуты хранятся в фиксированных слотах вместо `__dict__`: меньше памяти, чуть быстрее доступ, нельзя добавить новые атрибуты. Нужно для миллионов мелких объектов.

→ [advanced](advanced.ru.md#__slots__)

</details>

<details><summary>7. Что такое метакласс?</summary>

Класс класса: `type` по умолчанию. Метакласс управляет созданием класса (`__new__`, `__prepare__`) и созданием экземпляров (`__call__`). Чаще хватает `__init_subclass__` или декоратора класса.

→ [expert](expert.ru.md#метаклассы)

</details>

<details><summary>8. Как метод получает `self`?</summary>

Функция — дескриптор не-данных: `obj.method` вызывает `function.__get__(obj, type)` и получает связанный метод с `__self__ = obj`.

→ [expert](expert.ru.md#функции-и-методы)

</details>

<details><summary>9. Зачем слабые ссылки?</summary>

Они не удерживают объект: кэши (`WeakValueDictionary`), наблюдатели, обратные ссылки родитель ← потомок — без утечек памяти и без циклов.

→ [advanced](advanced.ru.md#слабые-ссылки)

</details>

<details><summary>10. Можно ли полагаться на `__del__`?</summary>

Нет: момент вызова не гарантирован (циклы, другие реализации Python, завершение интерпретатора). Ресурсы освобождают контекстными менеджерами.

→ [basics](basics.ru.md#подсчёт-ссылок)

</details>

<details><summary>11. Что такое бессмертные объекты?</summary>

Объекты (`None`, `True`, малые целые и другие), счётчик ссылок которых не меняется (PEP 683, Python 3.12+). Это убирает запись в общую память и нужно для free-threading и субинтерпретаторов.

→ [expert](expert.ru.md#бессмертные-объекты-и-интернирование)

</details>

<details><summary>12. Почему `sys.getsizeof` списка мал для большой вложенной структуры?</summary>

`getsizeof` считает только сам объект (массив указателей), не объекты, на которые он ссылается.

→ [expert](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · ООП: экспертная теория](../05-oop/expert.ru.md)
- [C#: рефлексия и генераторы кода](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)

## Источники

- [Data model: Invoking descriptors](https://docs.python.org/3/reference/datamodel.html#invoking-descriptors)
- [Data model: Metaclasses](https://docs.python.org/3/reference/datamodel.html#metaclasses)
- [Data model: Customizing class creation](https://docs.python.org/3/reference/datamodel.html#customizing-class-creation)
- [Descriptor Guide: Functions and methods](https://docs.python.org/3/howto/descriptor.html#functions-and-methods)
- [PEP 683: Immortal Objects](https://peps.python.org/pep-0683/)
- [sys.intern](https://docs.python.org/3/library/sys.html#sys.intern)
- [dis](https://docs.python.org/3/library/dis.html)
- [PEP 562: Module __getattr__ and __dir__](https://peps.python.org/pep-0562/)
