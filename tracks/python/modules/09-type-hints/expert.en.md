---
title: "Type hints: expert"
lang: en
track: python
kind: module
doc: expert
slug: 09-type-hints
part: 2
tags: [type-hints,static-typing,mypy,generics,protocols,typing]
versions: "Python 3.12+ (examples: 3.15), mypy 2.4"
status: draft
updated: 2026-12-04
---

# Type hints: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Python 3.15.2, mypy 2.4.1.

## Reference

| Construct | Version | Purpose |
|---|---|---|
| `list[int]`, `dict[K, V]` | 3.9 | built-in generics |
| `X \| Y` | 3.10 | a union |
| `ParamSpec`, `Concatenate`, `TypeAlias`, `TypeGuard` | 3.10 | decorator signatures, aliases, narrowing |
| `Self`, `LiteralString`, `Never`, `assert_never`, `reveal_type`, `TypeVarTuple`, `Required`/`NotRequired` | 3.11 | — |
| `def f[T]()`, `class C[T]`, `type X = …`, `@override` | 3.12 | PEP 695, PEP 698 |
| `TypeIs`, `ReadOnly`, type parameter defaults | 3.13 | PEP 742, 705, 696 |
| lazy annotations, `annotationlib` | 3.14 | PEP 649/749 |

| Type | Means |
|---|---|
| `Any` | checking turned off |
| `object` | any object, no operations before narrowing |
| `Never` / `NoReturn` | the function does not return control |
| `Literal["a", 1]` | specific values |
| `Final` | cannot be reassigned |
| `ClassVar[int]` | a class attribute, not an instance one |
| `Annotated[T, meta]` | a type with metadata for libraries |
| `Callable[[A, B], R]`, `Callable[..., R]` | a function |
| `type[C]` | the class `C` itself or a subclass |
| `NewType("UserId", int)` | a distinct type with no runtime cost |

## Internals

- **Lazy annotations (PEP 649/749, Python 3.14).** Annotations are no longer evaluated when a function or class is defined: the compiler creates an `__annotate__` function that evaluates them on the first access to `__annotations__`. That is why a forward reference works without quotes and without `from __future__ import annotations`:

```python
class Node:
    def link(self, other: Node) -> Node:      # Node is not defined yet at this point
        return other


import annotationlib
print(annotationlib.get_annotations(Node.link, format=annotationlib.Format.STRING))
print(Node.link.__annotations__)
```

```text
{'other': 'Node', 'return': 'Node'}
{'other': <class '__main__.Node'>, 'return': <class '__main__.Node'>}
```

- **Reading annotations at runtime** — `typing.get_type_hints` (resolves strings) and `get_origin`/`get_args` (taking generics apart). This is how dataclasses, pydantic, FastAPI work:

```python
from typing import Annotated, get_type_hints, get_origin, get_args


class Config:
    port: Annotated[int, "1..65535"]
    hosts: list[str]
    debug: "bool"                        # a string (forward) annotation


hints = get_type_hints(Config, include_extras=True)
print(hints)
print(get_origin(hints["hosts"]), get_args(hints["hosts"]))
print(get_args(hints["port"]))
```

```text
{'port': typing.Annotated[int, '1..65535'], 'hosts': list[str], 'debug': <class 'bool'>}
<class 'list'> (<class 'str'>,)
(<class 'int'>, '1..65535')
```

- **Generics are erased**: `list[int]` at runtime is a `list` with metadata (`types.GenericAlias`); `isinstance` does not work with it:

```python
try:
    isinstance([1], list[int])
except TypeError as e:
    print("TypeError:", e)
print(isinstance([1], list))
```

```text
TypeError: isinstance() argument 2 cannot be a parameterized generic
True
```

- **A static analyzer** is a separate program: mypy builds a module graph, infers the types of local variables and checks compatibility; pyright (the core of Pylance) does the same faster and stricter by default.

## Gotchas

### Variance

```python
from collections.abc import Sequence


class Animal: ...
class Dog(Animal): ...


def feed_all(animals: list[Animal]) -> None:
    animals.append(Animal())          # legal for list[Animal]


def count(animals: Sequence[Animal]) -> int:
    return len(animals)


dogs: list[Dog] = [Dog()]
count(dogs)                           # Sequence is covariant: fine
feed_all(dogs)                        # list is invariant: rejected
```

```console
$ mypy app.py
app.py:18: error: Argument 1 to "feed_all" has incompatible type "list[Dog]"; expected "list[Animal]"  [arg-type]
app.py:18: note: "list" is invariant -- see https://mypy.readthedocs.io/en/stable/common_issues.html#variance
app.py:18: note: Consider using "Sequence" instead, which is covariant
Found 1 error in 1 file (checked 1 source file)
```

`list` is **invariant**: `list[Dog]` is not a `list[Animal]`, otherwise the function could put an `Animal` into it. The immutable `Sequence`, `Mapping` (by value), `Iterable` are **covariant**. `Callable` is contravariant in its arguments.

### Optional does not make an argument optional

```python
def process(items: list[int] | None = None) -> int:
    items.append(1)
    return len(items)
```

```console
$ mypy app.py
app.py:2: error: Item "None" of "list[int] | None" has no attribute "append"  [union-attr]
app.py:3: error: Argument 1 to "len" has incompatible type "list[int] | None"; expected "Sized"  [arg-type]
Found 2 errors in 1 file (checked 1 source file)
```

`items: list[int] | None = None` — the type allows `None`; the value can be used only after a check.

### ParamSpec and decorators

```python
import functools
from collections.abc import Callable


def logged[**P, R](fn: Callable[P, R]) -> Callable[P, R]:
    @functools.wraps(fn)
    def wrapper(*args: P.args, **kwargs: P.kwargs) -> R:
        print("calling", fn.__name__)
        return fn(*args, **kwargs)
    return wrapper


@logged
def scale(x: float, factor: float = 2.0) -> float:
    return x * factor


reveal_type(scale)
scale(1.0, factor="3")
```

```console
$ mypy app.py
app.py:18: note: Revealed type is "def (x: float, factor: float =) -> float"
app.py:19: error: Argument "factor" to "scale" has incompatible type "str"; expected "float"  [arg-type]
Found 1 error in 1 file (checked 1 source file)
```

`**P` (ParamSpec) carries the signature of the wrapped function into the decorator — mypy keeps checking the arguments of `scale`.

### NewType

```python
from typing import NewType

UserId = NewType("UserId", int)
OrderId = NewType("OrderId", int)


def get_user(uid: UserId) -> str:
    return f"user {uid}"


uid = UserId(7)
get_user(uid)
get_user(OrderId(7))
get_user(7)
print(type(uid))
```

```console
$ mypy app.py
app.py:13: error: Argument 1 to "get_user" has incompatible type "OrderId"; expected "UserId"  [arg-type]
app.py:14: error: Argument 1 to "get_user" has incompatible type "int"; expected "UserId"  [arg-type]
Found 2 errors in 1 file (checked 1 source file)
```

At runtime `UserId(7)` is just an `int`, while the checker tells `UserId` and `OrderId` apart.

### TYPE_CHECKING

```python
from __future__ import annotations

from typing import TYPE_CHECKING

if TYPE_CHECKING:                    # imported only by the type checker
    from decimal import Decimal


def total(prices: list[Decimal]) -> Decimal:
    return sum(prices[1:], prices[0])


import decimal
print(total([decimal.Decimal("1.10"), decimal.Decimal("2.20")]), TYPE_CHECKING)
```

```text
3.30 False
```

`TYPE_CHECKING` is `False` at runtime; the import inside is needed only by the analyzer. Together with `from __future__ import annotations` (or the lazy annotations of 3.14+) this removes circular imports caused by types ([04 · Modules and packages](../04-modules-and-packages/expert.en.md)).

## Trade-offs and alternatives

- **mypy or pyright**: mypy is the community reference and has plugins (pydantic, Django); pyright is faster, stricter by default and built into VS Code (Pylance). Newer analyzers are ty (Astral) and pyrefly (Meta).
- **Static checking or runtime checking**: annotations catch errors before running, but do not protect from outside data; for system boundaries — pydantic, `typeguard`, `beartype`.
- **`Protocol` or ABC**: a protocol does not require inheritance and fits third-party classes; an ABC gives a shared implementation and a check at object creation.
- **Strictness**: `--strict` on old code yields thousands of errors — turn it on gradually, module by module (`[[tool.mypy.overrides]]`).

## Interview questions

<details><summary>1. Does Python check annotations at runtime?</summary>

No. Annotations are metadata; `f("a")` with `x: int` will run. They are checked by external tools: mypy, pyright, an IDE. At runtime they are read by libraries (pydantic, FastAPI, dataclasses).

→ [basics](basics.en.md#annotations-are-not-checked-at-runtime)

</details>

<details><summary>2. How does `Any` differ from `object`?</summary>

`Any` is compatible with everything and turns checking off; `object` is the top type you can do almost nothing with without narrowing. For "anything, but safely" — `object`.

→ [basics](basics.en.md#any-and-object)

</details>

<details><summary>3. How do you type "a string or None"?</summary>

`str | None` (or `Optional[str]`). The type is narrowed before use: `if x is not None`.

→ [basics](basics.en.md#none-and-unions)

</details>

<details><summary>4. What is a `Protocol`?</summary>

Structural typing (static duck typing): a class fits if it has the required methods, no inheritance needed.

→ [advanced](advanced.en.md#protocol)

</details>

<details><summary>5. Why can a `list[Dog]` not be passed as `list[Animal]`?</summary>

`list` is invariant: the function could add an `Animal` to it. For reading, accept `Sequence[Animal]` — it is covariant.

→ [expert](expert.en.md#variance)

</details>

<details><summary>6. What does `cast` do?</summary>

It only informs the type checker; at runtime it checks and converts nothing.

→ [advanced](advanced.en.md#cast)

</details>

<details><summary>7. How does a bounded `TypeVar` differ from constraints?</summary>

`T: Sized` is any subtype of `Sized`, the exact type is kept; `T: (int, float)` is exactly one of the listed types.

→ [advanced](advanced.en.md#bounds-and-constraints)

</details>

<details><summary>8. Why `ParamSpec`?</summary>

So that a decorator keeps the signature of the wrapped function: argument checking keeps working.

→ [expert](expert.en.md#paramspec-and-decorators)

</details>

<details><summary>9. What is a `NewType`?</summary>

A type that is distinct for the checker on top of an existing one (`UserId` on top of `int`) with no runtime cost: at runtime it is just an `int`.

→ [expert](expert.en.md#newtype)

</details>

<details><summary>10. How are annotations evaluated in Python 3.14+?</summary>

Lazily (PEP 649/749): annotation expressions are evaluated on the first access to `__annotations__`, so forward references work without quotes; `annotationlib` provides the VALUE/FORWARDREF/STRING formats.

→ [expert](expert.en.md#lazy-annotations)

</details>

<details><summary>11. Why `TYPE_CHECKING`?</summary>

An import only for the type checker — to avoid circular imports and the cost of importing at runtime.

→ [expert](expert.en.md#type_checking)

</details>

<details><summary>12. Why `assert_never`?</summary>

An exhaustiveness check: if a `match`/`if` misses a `Literal` or `Enum` variant, the type checker reports an error.

→ [advanced](advanced.en.md#type-narrowing)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [TypeScript](../../../typescript/overview.en.md)
- [C#: collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md) — generics are not erased at runtime
- [17 · Data model and internals](../17-data-model-internals/overview.en.md)

## Sources

- [PEP 649: Deferred Evaluation Of Annotations Using Descriptors](https://peps.python.org/pep-0649/)
- [annotationlib](https://docs.python.org/3/library/annotationlib.html)
- [typing.get_type_hints](https://docs.python.org/3/library/typing.html#typing.get_type_hints)
- [Typing spec: Variance](https://typing.python.org/en/latest/spec/generics.html#variance)
- [typing.ParamSpec](https://docs.python.org/3/library/typing.html#typing.ParamSpec)
- [typing.NewType](https://docs.python.org/3/library/typing.html#newtype)
- [mypy: Command line reference (--strict)](https://mypy.readthedocs.io/en/stable/command_line.html)
