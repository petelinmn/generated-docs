---
title: "Type hints: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 09-type-hints
part: 2
tags: [type-hints,static-typing,mypy,generics,protocols,typing]
versions: "Python 3.12+ (examples: 3.15), mypy 2.4"
status: draft
updated: 2026-12-04
---

# Type hints: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Python 3.15.2, mypy 2.4.1. `reveal_type(x)` is a special function: mypy prints the inferred type.

## Generic functions

```python
def first[T](items: list[T]) -> T:       # 3.12+ syntax for a type parameter
    return items[0]


def pair[K, V](key: K, value: V) -> tuple[K, V]:
    return (key, value)


n = first([1, 2, 3])
s = first(["a", "b"])
reveal_type(n)
reveal_type(s)
reveal_type(pair("id", 7))
n.upper()
```

```console
$ mypy app.py
app.py:11: note: Revealed type is "int"
app.py:12: note: Revealed type is "str"
app.py:13: note: Revealed type is "tuple[str, int]"
app.py:14: error: "int" has no attribute "upper"  [attr-defined]
Found 1 error in 1 file (checked 1 source file)
```

`def first[T](...)` declares a type parameter (PEP 695, Python 3.12+). The type `T` is inferred from the arguments: for `[1, 2, 3]` it is `int`. In older code the same is written with `T = TypeVar("T")`.

## Bounds and constraints

```python
from collections.abc import Sized


def longest[T: Sized](a: T, b: T) -> T:      # upper bound: T must have __len__
    return a if len(a) >= len(b) else b


def clamp[N: (int, float)](x: N, lo: N, hi: N) -> N:   # constraints: exactly int or float
    return max(lo, min(x, hi))


reveal_type(longest("ab", "abc"))
reveal_type(longest([1], [2, 3]))
reveal_type(clamp(5, 0, 3))
longest(1, 2)
```

```console
$ mypy app.py
app.py:12: note: Revealed type is "str"
app.py:13: note: Revealed type is "list[int]"
app.py:14: note: Revealed type is "int"
app.py:15: error: Value of type variable "T" of "longest" cannot be "int"  [type-var]
Found 1 error in 1 file (checked 1 source file)
```

- `T: Sized` is a **bound**: any type with `__len__`, and the result keeps the exact type (`str`, `list[int]`).
- `N: (int, float)` are **constraints**: exactly one of the listed types.

## Generic classes

```python
class Stack[T]:
    def __init__(self) -> None:
        self._items: list[T] = []

    def push(self, item: T) -> None:
        self._items.append(item)

    def pop(self) -> T:
        return self._items.pop()


s = Stack[int]()
s.push(1)
s.push("two")
reveal_type(s.pop())
```

```console
$ mypy app.py
app.py:14: error: Argument 1 to "push" of "Stack" has incompatible type "str"; expected "int"  [arg-type]
app.py:15: note: Revealed type is "int"
Found 1 error in 1 file (checked 1 source file)
```

## Protocol

```python
from typing import Protocol


class SupportsClose(Protocol):
    def close(self) -> None: ...


class File:
    def close(self) -> None:
        print("file closed")


class Socket:
    def close(self) -> None:
        print("socket closed")


class Cat:
    def meow(self) -> None: ...


def shutdown(resources: list[SupportsClose]) -> None:
    for r in resources:
        r.close()


shutdown([File(), Socket()])     # no inheritance needed: structural typing
shutdown([Cat()])
```

```console
$ mypy app.py
app.py:28: error: List item 0 has incompatible type "Cat"; expected "SupportsClose"  [list-item]
Found 1 error in 1 file (checked 1 source file)
```

A `Protocol` describes the required methods. Any class with such methods fits without inheritance — "duck typing" checked statically. Ready-made protocols live in `collections.abc` (`Iterable`, `Sized`, `Callable`…). For `isinstance` checks a protocol is marked `@runtime_checkable`.

## TypedDict

```python
from typing import NotRequired, TypedDict


class Movie(TypedDict):
    title: str
    year: int
    rating: NotRequired[float]


m: Movie = {"title": "Dune", "year": 2021}
bad: Movie = {"title": "Dune", "year": "2021"}
m["director"] = "Villeneuve"
print(m["year"] + 1)
```

```console
$ mypy app.py
app.py:11: error: Incompatible types (expression has type "str", TypedDict item "year" has type "int")  [typeddict-item]
app.py:12: error: TypedDict "Movie" has no key "director"  [typeddict-unknown-key]
Found 2 errors in 1 file (checked 1 source file)
```

`TypedDict` describes a dict with fixed keys — handy for JSON. `NotRequired` marks an optional key. At runtime it is an ordinary `dict`.

## Literal and Final

```python
from typing import Final, Literal

type Mode = Literal["r", "w", "a"]


def open_log(path: str, mode: Mode = "r") -> None: ...


MAX_RETRIES: Final = 3

open_log("app.log", "w")
open_log("app.log", "rw")
MAX_RETRIES = 4
```

```console
$ mypy app.py
app.py:12: error: Argument 2 to "open_log" has incompatible type "Literal['rw']"; expected "Literal['r', 'w', 'a']"  [arg-type]
app.py:13: error: Cannot assign to final name "MAX_RETRIES"  [misc]
Found 2 errors in 1 file (checked 1 source file)
```

`Literal` limits a value to specific constants; `Final` forbids reassignment.

## Callable

```python
from collections.abc import Callable


def retry(fn: Callable[[str], int], arg: str, times: int = 3) -> int:
    for _ in range(times - 1):
        try:
            return fn(arg)
        except ValueError:
            pass
    return fn(arg)


retry(int, "42")
retry(len, "abc")
retry(str.upper, "abc")
```

```console
$ mypy app.py
app.py:15: error: Argument 1 to "retry" has incompatible type "Callable[[str], str]"; expected "Callable[[str], int]"  [arg-type]
Found 1 error in 1 file (checked 1 source file)
```

`Callable[[arguments], result]` is a function type. `str.upper` returns `str` while `int` is expected, hence the error. For complex signatures (keyword arguments) a `Protocol` with `__call__` is used.

## overload

```python
from typing import overload


@overload
def parse(raw: str) -> int: ...
@overload
def parse(raw: bytes) -> str: ...
def parse(raw: str | bytes) -> int | str:
    return int(raw) if isinstance(raw, str) else raw.decode()


reveal_type(parse("42"))
reveal_type(parse(b"hi"))
```

```console
$ mypy app.py
app.py:12: note: Revealed type is "int"
app.py:13: note: Revealed type is "str"
Success: no issues found in 1 source file
```

`@overload` describes several signatures of one function; the implementation is the last one, without `@overload`.

## Type narrowing

```python
from typing import TypeIs, assert_never, Literal


def is_str_list(val: object) -> TypeIs[list[str]]:
    return isinstance(val, list) and all(isinstance(x, str) for x in val)


def describe(status: Literal["ok", "fail", "skip"]) -> str:
    match status:
        case "ok":
            return "passed"
        case "fail":
            return "failed"
        case _:
            assert_never(status)     # "skip" is not handled


items: object = ["a", "b"]
if is_str_list(items):
    reveal_type(items)
```

```console
$ mypy app.py
app.py:15: error: Argument 1 to "assert_never" has incompatible type "Literal['skip']"; expected "Never"  [arg-type]
app.py:20: note: Revealed type is "list[str]"
Found 1 error in 1 file (checked 1 source file)
```

- `TypeIs[T]` (3.13+) is a user-defined check function that narrows the type in `if` (and in `else`). The older variant is `TypeGuard[T]`, which narrows only in the positive branch.
- `assert_never` is an exhaustiveness check: mypy reported that the `"skip"` variant is not handled.

## cast

```python
import json
from typing import cast


def load_port(text: str) -> int:
    data = json.loads(text)          # returns Any
    port = cast(int, data["port"])   # trust me: no runtime check
    return port


print(load_port('{"port": "8080"}') + 1)   # mypy is happy, the runtime is not
```

```console
$ mypy app.py
Success: no issues found in 1 source file
```

```python
import json
from typing import cast


def load_port(text: str) -> int:
    data = json.loads(text)
    return cast(int, data["port"])


print(load_port('{"port": "8080"}') + 1)
```

```text
Traceback (most recent call last):
  File "snippet.py", line 10, in <module>
    print(load_port('{"port": "8080"}') + 1)
          ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^~~
TypeError: can only concatenate str (not "int") to str
```

`cast` checks nothing at runtime — mypy trusted it, the program failed. Check outside data explicitly or with models (pydantic).

## Self

```python
from typing import Self


class Builder:
    def __init__(self) -> None:
        self.parts: list[str] = []

    def add(self, part: str) -> Self:
        self.parts.append(part)
        return self


class HtmlBuilder(Builder):
    def tag(self, name: str) -> Self:
        return self.add(f"<{name}>")


reveal_type(HtmlBuilder().add("x").tag("p"))
```

```console
$ mypy app.py
app.py:18: note: Revealed type is "app.HtmlBuilder"
Success: no issues found in 1 source file
```

`Self` (3.11+) is "the type of the current class": a call chain on a subclass keeps the subclass.

## Strict mode

```python
def add(a, b):
    return a + b


def twice(x: int):
    return add(x, x)
```

```console
$ mypy --strict app.py
app.py:1: error: Function is missing a type annotation  [no-untyped-def]
app.py:5: error: Function is missing a return type annotation  [no-untyped-def]
app.py:6: error: Call to untyped function "add" in typed context  [no-untyped-call]
Found 3 errors in 1 file (checked 1 source file)
```

By default mypy does not check functions without annotations. `--strict` requires annotations everywhere and turns on extra checks. Settings go in `pyproject.toml`:

```toml
[tool.mypy]
strict = true
python_version = "3.12"
```

## Best practices

- Annotate the signatures of public functions and methods; mypy infers local variables itself.
- Accept abstract types (`Sequence`, `Mapping`, `Iterable`), return concrete ones (`list`, `dict`).
- `Protocol` instead of base classes "for the sake of types".
- `cast` and `# type: ignore[code]` — targeted and with a comment.
- mypy or pyright in CI, `--strict` for new projects.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [10 · Decorators and closures](../10-decorators-and-closures/overview.en.md) — typing decorators
- [pydantic](../../libraries/pydantic/overview.en.md)

## Sources

- [typing: Generics](https://docs.python.org/3/library/typing.html#generics)
- [typing.Protocol](https://docs.python.org/3/library/typing.html#typing.Protocol)
- [typing.TypedDict](https://docs.python.org/3/library/typing.html#typing.TypedDict)
- [typing.TypeIs](https://docs.python.org/3/library/typing.html#typing.TypeIs)
- [mypy: The mypy configuration file](https://mypy.readthedocs.io/en/stable/config_file.html)
- [Typing specification](https://typing.python.org/en/latest/spec/)
