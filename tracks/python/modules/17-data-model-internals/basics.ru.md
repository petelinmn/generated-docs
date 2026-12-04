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
updated: 2026-12-04
---

# Модель данных и внутренности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [05 · ООП](../05-oop/basics.ru.md). Примеры запускались на Python 3.15.2 (CPython).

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

## Частые ошибки

- Ожидать копию после `b = a` для изменяемых объектов.
- `is` вместо `==` для чисел и строк.
- Освобождение ресурсов в `__del__`.
- `__getattr__`, который возвращает `None` вместо `AttributeError`.
- Обращение к `self.attr` внутри `__getattr__`, когда `attr` может отсутствовать, — бесконечная рекурсия.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): дескрипторы, `__slots__`, слабые ссылки
- [05 · ООП](../05-oop/advanced.ru.md#dunder-методы)

## Источники

- [Data model: Objects, values and types](https://docs.python.org/3/reference/datamodel.html#objects-values-and-types)
- [Data model: Customizing attribute access](https://docs.python.org/3/reference/datamodel.html#customizing-attribute-access)
- [sys.getrefcount](https://docs.python.org/3/library/sys.html#sys.getrefcount)
- [Built-in functions: getattr](https://docs.python.org/3/library/functions.html#getattr)
- [Built-in functions: type](https://docs.python.org/3/library/functions.html#type)
