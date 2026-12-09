"""Solution: exercise 2, change a copy and keep the original.

Module: python/02-types-and-data-structures (exercises)
Tests: uv run pytest -k copy_list
"""


def with_appended(items: list[int], value: int) -> list[int]:
    return [*items, value]              # builds a new list, the argument is untouched


if __name__ == "__main__":
    original = [1, 2, 3]
    print(with_appended(original, 4), original)
