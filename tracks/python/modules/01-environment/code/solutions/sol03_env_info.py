"""Solution: exercise 3, detect a virtual environment.

Module: python/01-environment (exercises)
Tests: uv run pytest -k env
"""

import sys


def is_virtual(prefix: str, base_prefix: str) -> bool:
    return prefix != base_prefix


if __name__ == "__main__":
    print(sys.executable)
    print("virtual:", is_virtual(sys.prefix, sys.base_prefix))
    print("prefix:", sys.prefix)
    print("base:", sys.base_prefix)
