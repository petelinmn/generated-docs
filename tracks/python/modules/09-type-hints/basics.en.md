---
title: "Type hints: basics"
lang: en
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

# Type hints: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [05 · OOP](../05-oop/basics.en.md). The examples were run on Python 3.15.2, type checking — mypy 2.4.1 (`uv add --dev mypy`, run `uv run mypy app.py`).

## Annotation syntax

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

| Annotation | Means |
|---|---|
| `x: int` | an integer (and `int` is also accepted for `float`) |
| `list[str]`, `set[int]` | a list of strings, a set of integers |
| `dict[str, int]` | a dict string → integer |
| `tuple[int, str]` | a tuple of exactly two elements |
| `tuple[int, ...]` | a tuple of any length |
| `-> None` | the function returns nothing |

## Annotations are not checked at runtime

In the example above `greet("ann", "2")` failed not because of the annotation, but because `list * str` is undefined. Annotations are hints; a static analyzer checks them:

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

mypy found three errors without running the code. The error code in square brackets (`[arg-type]`) can be used for targeted suppression: `# type: ignore[arg-type]`.

Annotations are stored in the function object:

```python
def area(w: float, h: float = 1.0) -> float:
    return w * h


print(area.__annotations__)
```

```text
{'w': <class 'float'>, 'h': <class 'float'>, 'return': <class 'float'>}
```

## None and unions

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

At runtime the same code fails:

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

`str | None` means "a string or `None`" (the old spelling is `Optional[str]`). After the `is not None` check the analyzer **narrows** the type to `str`. `isinstance` works the same way:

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

## Any and object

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

`Any` is compatible with any type in both directions — there is no error even if the method does not exist. `object` accepts anything, but the value can be used only after narrowing. Prefer `object` and concrete types.

## Classes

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

A class is a type too. Instance attributes are annotated in `__init__` or at class level (as in a dataclass).

## Type aliases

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

The `type` statement (Python 3.12+) creates an alias; it is evaluated lazily, so it allows recursion (`Json`). In older code — `UserId: TypeAlias = int` or just `UserId = int`.

## Common mistakes

- Expecting annotations to check anything at runtime.
- `def f(x: list = [])` — a mutable default remains a bug regardless of annotations.
- `Any` everywhere — checking is effectively off.
- Not checking `None` in the result of `dict.get`, `re.match`, `find_*`.
- Writing `List`, `Dict` from `typing` in new code — use `list`, `dict`.

## Related materials

- [Advanced theory](advanced.en.md): generics, protocols, type narrowing
- [TypeScript](../../../typescript/overview.en.md) — a similar idea of static typing on top of a dynamic language

## Sources

- [typing — Support for type hints](https://docs.python.org/3/library/typing.html)
- [mypy: Type hints cheat sheet](https://mypy.readthedocs.io/en/stable/cheat_sheet_py3.html)
- [PEP 484: Type Hints](https://peps.python.org/pep-0484/)
- [PEP 604: Union types as X | Y](https://peps.python.org/pep-0604/)
- [PEP 695: Type Parameter Syntax](https://peps.python.org/pep-0695/)
