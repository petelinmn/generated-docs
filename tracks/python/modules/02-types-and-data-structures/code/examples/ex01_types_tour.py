"""Example: built-in types and mutability.

Module: python/02-types-and-data-structures (basics)
Tests: uv run pytest -k types
"""


def describe(value: object) -> str:
    mutable = isinstance(value, (list, dict, set, bytearray))
    return f"{type(value).__name__} ({'mutable' if mutable else 'immutable'})"


if __name__ == "__main__":
    for value in (1, 2.5, "text", (1, 2), [1, 2], {"a": 1}, {1, 2}, None, b"x"):
        print(f"{value!r:12} -> {describe(value)}")
