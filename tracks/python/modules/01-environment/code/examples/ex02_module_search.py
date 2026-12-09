"""Example: diagnose where an import would be found.

Module: python/01-environment (advanced)
Tests: uv run pytest -k module
"""

import importlib.util
import sys


def search_path_head(count: int = 3) -> list[str]:
    return sys.path[:count]


def find_module(name: str) -> str | None:
    """Return the file a top-level module would be loaded from, or None if it is not importable."""
    spec = importlib.util.find_spec(name)
    if spec is None:
        return None
    return spec.origin


if __name__ == "__main__":
    for index, path in enumerate(search_path_head()):
        print(index, path)
    print("json ->", find_module("json"))
    print("no_such_module ->", find_module("no_such_module"))
