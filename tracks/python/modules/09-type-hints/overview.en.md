---
title: "Type hints"
lang: en
track: python
kind: module
doc: overview
slug: 09-type-hints
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [type-hints,static-typing,mypy,generics,protocols,typing]
versions: "Python 3.12+ (examples: 3.15), mypy 2.4"
status: draft
updated: 2026-12-09
---

# Type hints

🌐 [Русский](overview.ru.md) · **English**

> Type hints in Python: how to describe the types of variables, functions and classes, check them statically with mypy/pyright and use generics, protocols and type narrowing.

## In short

Annotations are optional marks `x: int`, `def f(a: str) -> bool`. The interpreter does **not check** them: they are metadata. Checking is done by a static analyzer (mypy, pyright) before running, and an IDE uses them for hints. Annotations are also read by libraries: dataclasses, pydantic, FastAPI.

## Key ideas

- `list[int]`, `dict[str, int]`, `tuple[int, ...]` are built-in generic types (3.9+).
- `X | None` — the value may be missing; the type is narrowed before use.
- `Any` turns checking off, `object` is the safe "anything".
- Generics: `def first[T](xs: list[T]) -> T` (3.12+ syntax).
- `Protocol` is structural typing without inheritance.
- `TypedDict`, `Literal`, `Final`, `Callable`, `overload`, `Self`, `TypeIs`.

## Minimal example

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

## When to use and when not

| Situation | Recommendation |
|---|---|
| A library, a public API, a team project | annotate everything, `mypy --strict` in CI |
| A 50-line script | annotations can be skipped or limited to signatures |
| Data from JSON/HTTP | models (dataclass, TypedDict, pydantic), not `dict[str, Any]` |
| Complex dynamic code | `Protocol`, `overload` or a targeted `Any` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | annotating variables and functions, built-in generic types, Optional and |, checking with mypy |
| [2. Advanced theory](advanced.en.md) | TypeVar and the 3.12 generics syntax, Protocol, TypedDict, Literal, Callable, overload, cast, TypeGuard |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Before: [08 · Comprehensions and functional style](../08-comprehensions-and-functional/overview.en.md)
- Next: [10 · Decorators and closures](../10-decorators-and-closures/overview.en.md)
- Library: pydantic — type validation at runtime
- Analogues: [TypeScript](../../../typescript/overview.en.md), [C#: collections and generics](../../../csharp/modules/06-collections-and-generics/overview.en.md)
- [TypeScript: basic types](../../../typescript/modules/02-basic-types/overview.en.md)
