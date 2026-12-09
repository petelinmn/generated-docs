"""Example: the mutable default argument trap.

Module: python/03-control-flow-and-functions (advanced)
Tests: uv run pytest -k mutable_default
"""


def append_bad(value: int, target: list[int] = []) -> list[int]:
    target.append(value)                # the default list is created once and shared by all calls
    return target


def append_good(value: int, target: list[int] | None = None) -> list[int]:
    if target is None:
        target = []
    target.append(value)
    return target


if __name__ == "__main__":
    print(append_bad(1), append_bad(2))
    print(append_good(1), append_good(2))
