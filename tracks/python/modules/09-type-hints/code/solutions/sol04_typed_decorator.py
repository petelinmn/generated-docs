"""Solution: exercise 4, a decorator that keeps the wrapped signature typed.

Module: python/09-type-hints (exercises)
Tests: uv run pytest -k typed_decorator
"""

import functools
from collections.abc import Callable
from typing import ParamSpec, TypeVar

P = ParamSpec("P")
R = TypeVar("R")


def counted(func: Callable[P, R]) -> Callable[P, R]:
    calls = 0

    @functools.wraps(func)
    def wrapper(*args: P.args, **kwargs: P.kwargs) -> R:
        nonlocal calls
        calls += 1
        wrapper.calls = calls            # type: ignore[attr-defined]
        return func(*args, **kwargs)

    return wrapper


@counted
def add(a: int, b: int) -> int:
    return a + b


if __name__ == "__main__":
    add(1, 2); add(3, 4)
    print(add.calls)                     # type: ignore[attr-defined]
