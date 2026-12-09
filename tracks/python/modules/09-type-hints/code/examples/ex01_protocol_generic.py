"""Example: Protocol (structural typing) and a generic container.

Module: python/09-type-hints (advanced)
Tests: uv run pytest -k protocol
"""

from typing import Generic, Protocol, TypeVar

T = TypeVar("T")


class SupportsClose(Protocol):
    def close(self) -> None: ...


class Resource:
    def __init__(self) -> None:
        self.closed = False

    def close(self) -> None:
        self.closed = True


def close_all(items: list[SupportsClose]) -> None:
    for item in items:
        item.close()


class Stack(Generic[T]):
    """Generic container; Python 3.12 also allows the shorter `class Stack[T]:` form."""

    def __init__(self) -> None:
        self._items: list[T] = []

    def push(self, item: T) -> None:
        self._items.append(item)

    def pop(self) -> T:
        return self._items.pop()


if __name__ == "__main__":
    r = Resource()
    close_all([r])
    s: Stack[int] = Stack()
    s.push(1)
    print(r.closed, s.pop())
