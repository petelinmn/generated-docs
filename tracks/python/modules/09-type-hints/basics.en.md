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
updated: 2026-12-24
---

# Type hints: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · OOP](../05-oop/overview.en.md), [08 · Comprehensions and the functional style](../08-comprehensions-and-functional/basics.en.md) · **Time:** ~2.5 h

## What this module is about

The shop code of the previous modules works while the caller passes correct values. The function `total(prices)` expects numbers, but nothing prevents passing a string; `find_user` may return `None`, and the calling code forgets to check, so the error shows only for a customer. Type annotations describe what code accepts and returns, and a static checker finds violations before running.

By the end of the module the reader can:

- annotate variables, parameters and return values with built-in types and classes;
- explain why annotations are not checked at run time and run a check through mypy;
- work with `None`, unions (`str | None`), narrowing, `Any` and `object`;
- describe structures with `TypedDict`, `Literal`, `Callable` and type aliases.

## How annotations work

An analogy: annotations are labels on warehouse boxes ("fragile", "this side up"). The loader (the interpreter) ignores the labels and just carries the boxes. The inspector (mypy) walks through before shipping and checks the labels against the contents and route: an error is found before the parcel reaches the customer.

```mermaid
flowchart LR
    C["code with annotations"] --> P["python: runs, ignores annotations"]
    C --> M["mypy / pyright: checks before running"]
    M --> E["list of mismatches"]
```

Definitions:

- **Type hint** — a notation after a colon or `->` describing the expected type.
- **Type checker** — a program that checks type consistency without running code: mypy, pyright.
- **Narrowing** — the checker refining a type after a check (`is not None`, `isinstance`).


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

## A scenario: types for order statuses and records

An order passes statuses `new → paid → shipped`. If a status is stored as a string, a typo `"payd"` goes unnoticed. The `Literal` type lists the allowed values, `TypedDict` describes the shape of a dictionary, `Callable` the signature of a function passed in.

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

Now typical errors — in a separate file `bad.py`:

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

### Walkthrough

- The status `"done"` is not in the `Literal`: the typo is found without running.
- For `TypedDict` the checker found two problems at once: the key `customer` is missing and the key `custmer` is extra — the classic typo in a field name that a dictionary without annotations would let through.
- A lambda with two parameters does not fit `Callable[[float], float]` — the function's signature is checked, not only the value's type.
- `[1, "a"]` violates `list[int]`.
- At run time `TypedDict` is an ordinary dictionary and `Literal` an ordinary string: only the checker does the checks.

## How to read the checker's output

A mypy message always has the same shape: `file:line: level: description  [code]`. The level is `error` (a mismatch) or `note` (an explanation). The code in brackets helps find the explanation in the documentation and suppress an error precisely. At the end comes a summary: the number of errors and checked files.

To learn which type the checker inferred at a specific place, `reveal_type` serves: only the checker knows this function, it is not needed at run time (it does not exist at run time, so such lines are removed before running).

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

### Walkthrough

- After the check `text is None` and `return` the parameter's type in the rest of the function is `str`: the checker narrowed `str | None`.
- For `items = [1, 2, 3]` no annotation is needed: the type `list[int]` is inferred from the value. An annotation is written where inference is impossible or too wide (an empty list `[]`, a `None` value at the start).
- `prices.get("pen")` returns `float | None` — the key may be absent. With a default value `get("pen", 0.0)` the result is just `float`. Such subtleties catch forgotten `None` checks.
- A function without annotations (`untyped`) returns `Any`: the checker does not try to guess. So unannotated code "infects" the code that calls it, and errors in it are not found.
- `Success: no issues found` does not mean there are no errors in the logic — only that the types are consistent.

## What annotations give and what they do not

The benefit shows in three places. First, the editor suggests methods and parameters and highlights typos as you type. Second, refactoring becomes safer: when a field is renamed or a signature changed, the checker shows all places that had to be fixed. Third, annotations serve as documentation that does not go stale without warning: if the description stops matching the code, the check fails.

What they do not give: value checking (`age: int` allows `-5`), protection from incorrect data from outside (JSON from the network arrives as anything — validation libraries such as Pydantic are needed to check it) and program speed-up: the interpreter does not use annotations. So annotations complement tests ([module 12](../12-testing-pytest/overview.en.md)) rather than replace them: tests check behaviour on examples, the checker checks type consistency along all code paths.

## How to introduce annotations gradually

There is no need to annotate the whole project at once. A practical sequence:

1. Annotate the boundaries: public module functions, functions called from several files. The checker often infers small internal functions itself.
2. Start with new files, then connect old ones: by default mypy skips the bodies of unannotated functions, so the check does not "explode" on old code.
3. Run the checker in CI together with tests: a type error blocks a merge like a failing test.
4. Do not suppress errors in bulk. A pinpoint `# type: ignore[code]` with a comment is acceptable, a blanket `Any` is not.

## When to use what

| Task | Tool | Why |
|---|---|---|
| a value may be absent | `X \| None` | the checker forces a check |
| a value from a fixed set | `Literal[...]` or `Enum` | typos are found without running |
| a dictionary with known keys | `TypedDict` | keys and value types are checked |
| a record with behaviour | a class or `@dataclass` | attributes are checked, methods exist |
| accept a function | `Callable[[args], result]` | the signature is checked |
| the type is unknown in advance | `object` | usable only after narrowing |
| switch checking off completely at a spot | `Any` | a last resort |

Comparison with other languages: in C# types are checked by the compiler, and a program without correct types does not build; in Python they are optional and checked by a separate program, so "clean" and "dirty" areas coexist. The closest analogue is [TypeScript](../../../typescript/overview.en.md) on top of JavaScript.

## Try it yourself

1. Add the value `"cancelled"` to `Status`. What will mypy say about the dictionary `nxt` in `advance`?
2. What changes if the field `total` in `OrderDict` is marked optional through `NotRequired[float]`?
3. Why does `def f(x: float)` accept `f(3)`, but `def g(x: int)` does not accept `g(3.5)`?
4. How to write a function that accepts only "a function without arguments returning a string"?

<details>
<summary>Answers</summary>

1. Nothing: mypy does not require a `dict[Status, Status]` to contain all keys of the `Literal`. The error shows at run time — `KeyError: 'cancelled'` on `nxt[order.status]`. For completeness checking `match` with `assert_never` is used.
2. The key may be omitted: `{"id": 1, "customer": "ann"}` passes the check. Without `NotRequired`, a missing `total` is an error.
3. In Python's type system `int` is acceptable for `float` (the numeric "tower"), but not the other way: a fractional value cannot be safely passed where an integer is expected.
4. `Callable[[], str]`: an empty parameter list and the result type.

</details>

## Common mistakes

- Expecting annotations to check anything at runtime.
- `def f(x: list = [])` — a mutable default remains a bug regardless of annotations.
- `Any` everywhere — checking is effectively off.
- Not checking `None` in the result of `dict.get`, `re.match`, `find_*`.
- Writing `List`, `Dict` from `typing` in new code — use `list`, `dict`.

## Summary

- Annotations describe types, but the interpreter does not check them; mypy or pyright does it before running.
- `X | None` and narrowing through `is not None` and `isinstance` protect against touching `None`.
- `Literal`, `TypedDict`, `Callable` and type aliases describe allowed values, dictionary shapes and signatures.
- `object` is safer than `Any`: a value can be used only after narrowing.
- Annotations are introduced gradually — from module boundaries — and checked in CI.

**Next:** functions that take and return functions are so far described only by the `Callable` type. The [next module](../10-decorators-and-closures/basics.en.md) shows how to wrap functions with decorators, adding behaviour without changing their code.

## Related materials

- [Advanced theory](advanced.en.md): generics, protocols, type narrowing
- [TypeScript](../../../typescript/overview.en.md) — a similar idea of static typing on top of a dynamic language

## Sources

- [typing — Support for type hints](https://docs.python.org/3/library/typing.html)
- [mypy: Type hints cheat sheet](https://mypy.readthedocs.io/en/stable/cheat_sheet_py3.html)
- [PEP 484: Type Hints](https://peps.python.org/pep-0484/)
- [PEP 604: Union types as X | Y](https://peps.python.org/pep-0604/)
- [PEP 695: Type Parameter Syntax](https://peps.python.org/pep-0695/)
