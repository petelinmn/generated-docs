"""Example: two names for one list, and how copies differ.

Module: python/02-types-and-data-structures (advanced)
Tests: uv run pytest -k aliasing
"""


def alias_changes_both() -> tuple[list[int], list[int]]:
    first = [1, 2, 3]
    second = first                      # the same object, not a copy
    second.append(4)
    return first, second


def copy_stays_independent() -> tuple[list[int], list[int]]:
    first = [1, 2, 3]
    second = first.copy()               # a new list with the same items
    second.append(4)
    return first, second


if __name__ == "__main__":
    print(alias_changes_both())
    print(copy_stays_independent())
