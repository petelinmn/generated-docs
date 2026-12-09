"""Example: load a plugin by dotted name with importlib.

Module: python/04-modules-and-packages (advanced)
Tests: uv run pytest -k plugins
"""

import importlib


def load_attr(path: str):
    """Load 'package.module:attribute' and return the attribute."""
    module_name, _, attr = path.partition(":")
    if not attr:
        raise ValueError(f"expected 'module:attribute', got {path!r}")
    module = importlib.import_module(module_name)
    return getattr(module, attr)


if __name__ == "__main__":
    print(load_attr("json:dumps")({"a": 1}))
