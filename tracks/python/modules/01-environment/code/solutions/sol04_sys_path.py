"""Solution: exercise 4, print the first three sys.path entries.

Module: python/01-environment (exercises)
Tests: uv run pytest -k sys_path
"""

import sys


def head(path: list[str], count: int = 3) -> list[tuple[int, str]]:
    return list(enumerate(path[:count]))


if __name__ == "__main__":
    for index, entry in head(sys.path):
        print(index, entry)
