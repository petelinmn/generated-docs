---
title: "Exercises: Data model and internals"
lang: en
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

# Exercises: Data model and internals

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 A delegating proxy

**Task:** a class `LoggingProxy(target)` forwards reading of any attributes to `target` and prints the attribute name; unknown attributes raise `AttributeError`.

**Expected result:** `get upper`, `HELLO`, `get missing`, `AttributeError`.

<details><summary>Hint</summary>

`__getattr__` + `getattr(self._target, name)`; `_target` itself lives in `__dict__`, so `__getattr__` is not called for it.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 A typed descriptor

**Task:** a `Typed(type_)` descriptor checks the type on assignment and reports the field name in the error; use `__set_name__`.

**Expected result:** `Ann 30` and `age must be int, got str`.

<details><summary>Hint</summary>

Store the value in `obj.__dict__[self.name]` — the data descriptor still takes priority over the dict.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 A weak-reference cache

**Task:** a function `load(name)` returns the same `Texture` object for one name while someone needs it; after all references are gone, the next call creates the object again (a load counter).

**Expected result:** `True 1`, then `2`.

<details><summary>Hint</summary>

`weakref.WeakValueDictionary`.

</details>

<details><summary>Solution</summary>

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

## 4. 🔴 A validated registry

**Task:** a base class `Command` uses `__init_subclass__` to register subclasses by the `name=` argument and requires each subclass to define a `run` method; otherwise — `TypeError` when the class is declared.

**Expected result:** `['hello']`, `hi`, `Broken must define run()`.

<details><summary>Hint</summary>

Check `'run' in cls.__dict__` inside `__init_subclass__`.

</details>

<details><summary>Solution</summary>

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
