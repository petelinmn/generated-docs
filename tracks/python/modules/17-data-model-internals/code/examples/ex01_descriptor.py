"""Example: a typed descriptor and attribute delegation.

Module: python/17-data-model-internals (advanced)
Tests: uv run pytest -k descriptor
"""

class Typed:
    """Data descriptor: validates the type on every assignment."""

    def __init__(self, expected: type) -> None:
        self.expected = expected

    def __set_name__(self, owner, name: str) -> None:
        self.name = "_" + name

    def __get__(self, instance, owner=None):
        if instance is None:
            return self
        return getattr(instance, self.name)

    def __set__(self, instance, value) -> None:
        if not isinstance(value, self.expected):
            raise TypeError(f"{self.name[1:]} must be {self.expected.__name__}")
        setattr(instance, self.name, value)


class Person:
    name = Typed(str)
    age = Typed(int)

    def __init__(self, name: str, age: int) -> None:
        self.name = name
        self.age = age


class LoggingProxy:
    """Delegates every attribute to the wrapped object and records the access."""

    def __init__(self, target) -> None:
        object.__setattr__(self, "_target", target)
        object.__setattr__(self, "log", [])

    def __getattr__(self, item: str):
        self.log.append(item)
        return getattr(self._target, item)


if __name__ == "__main__":
    p = Person("Ann", 30)
    print(p.name, p.age)
