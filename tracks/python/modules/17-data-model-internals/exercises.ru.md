---
title: "Упражнения: Модель данных и внутренности"
lang: ru
track: python
kind: module
doc: exercises
slug: 17-data-model-internals
part: 3
tags: [data-model,descriptors,slots,metaclasses,garbage-collection,reference-counting,weakref]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Упражнения: Модель данных и внутренности

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Прокси с делегированием

**Задача:** класс `LoggingProxy(target)` пересылает чтение любых атрибутов объекту `target` и печатает имя атрибута; неизвестные атрибуты дают `AttributeError`.

**Ожидаемый результат:** `get upper`, `HELLO`, `get missing`, `AttributeError`.

<details><summary>Подсказка</summary>

`__getattr__` + `getattr(self._target, name)`; сам `_target` хранится в `__dict__`, поэтому `__getattr__` для него не вызывается.

</details>

<details><summary>Решение</summary>

```python
class LoggingProxy:
    def __init__(self, target) -> None:
        self._target = target

    def __getattr__(self, name: str):
        print("get", name)
        return getattr(self._target, name)


p = LoggingProxy("hello")
print(p.upper())
try:
    p.missing
except AttributeError:
    print("AttributeError")
```

```text
get upper
HELLO
get missing
AttributeError
```

</details>

## 2. 🟡 Дескриптор с типом

**Задача:** дескриптор `Typed(type_)` проверяет тип при присваивании и сообщает имя поля в ошибке; используйте `__set_name__`.

**Ожидаемый результат:** `Ann 30` и `age must be int, got str`.

<details><summary>Подсказка</summary>

Храните значение в `obj.__dict__[self.name]` — дескриптор данных всё равно важнее словаря.

</details>

<details><summary>Решение</summary>

```python
class Typed:
    def __init__(self, type_: type) -> None:
        self.type_ = type_

    def __set_name__(self, owner, name: str) -> None:
        self.name = name

    def __get__(self, obj, objtype=None):
        return self if obj is None else obj.__dict__[self.name]

    def __set__(self, obj, value) -> None:
        if not isinstance(value, self.type_):
            raise TypeError(f"{self.name} must be {self.type_.__name__}, got {type(value).__name__}")
        obj.__dict__[self.name] = value


class Person:
    name = Typed(str)
    age = Typed(int)

    def __init__(self, name: str, age: int) -> None:
        self.name, self.age = name, age


p = Person("Ann", 30)
print(p.name, p.age)
try:
    p.age = "thirty"
except TypeError as e:
    print(e)
```

```text
Ann 30
age must be int, got str
```

</details>

## 3. 🟡 Кэш со слабыми ссылками

**Задача:** функция `load(name)` возвращает один и тот же объект `Texture` для одного имени, пока он кому-то нужен; после удаления всех ссылок следующий вызов создаёт объект заново (счётчик загрузок).

**Ожидаемый результат:** `True 1`, затем `2`.

<details><summary>Подсказка</summary>

`weakref.WeakValueDictionary`.

</details>

<details><summary>Решение</summary>

```python
import weakref


class Texture:
    loads = 0

    def __init__(self, name: str) -> None:
        self.name = name
        Texture.loads += 1


_cache: weakref.WeakValueDictionary[str, Texture] = weakref.WeakValueDictionary()


def load(name: str) -> Texture:
    tex = _cache.get(name)
    if tex is None:
        tex = _cache[name] = Texture(name)
    return tex


a = load("grass")
b = load("grass")
print(a is b, Texture.loads)
del a, b
load("grass")
print(Texture.loads)
```

```text
True 1
2
```

</details>

## 4. 🔴 Реестр с проверкой

**Задача:** базовый класс `Command` через `__init_subclass__` регистрирует подклассы по аргументу `name=` и требует, чтобы подкласс определял метод `run`; иначе — `TypeError` при объявлении класса.

**Ожидаемый результат:** `['hello']`, `hi`, `Broken must define run()`.

<details><summary>Подсказка</summary>

Проверьте `'run' in cls.__dict__` внутри `__init_subclass__`.

</details>

<details><summary>Решение</summary>

```python
class Command:
    registry: dict[str, type["Command"]] = {}

    def __init_subclass__(cls, /, name: str, **kwargs) -> None:
        super().__init_subclass__(**kwargs)
        if "run" not in cls.__dict__:
            raise TypeError(f"{cls.__name__} must define run()")
        Command.registry[name] = cls


class Hello(Command, name="hello"):
    def run(self) -> str:
        return "hi"


print(list(Command.registry), Command.registry["hello"]().run())
try:
    class Broken(Command, name="broken"):
        pass
except TypeError as e:
    print(e)
```

```text
['hello'] hi
Broken must define run()
```

</details>
