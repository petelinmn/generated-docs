"""Solution: exercise 4, plugin registry loaded by name.

Module: python/04-modules-and-packages (exercises)
Tests: uv run pytest -k plugin_registry
"""

import importlib


def load_plugins(names: list[str]) -> dict[str, object]:
    """Import each 'module:attr' spec; unknown ones are reported, not fatal."""
    loaded: dict[str, object] = {}
    errors: dict[str, str] = {}
    for spec in names:
        module_name, _, attr = spec.partition(":")
        try:
            loaded[spec] = getattr(importlib.import_module(module_name), attr)
        except (ImportError, AttributeError) as exc:
            errors[spec] = type(exc).__name__
    loaded["__errors__"] = errors
    return loaded


if __name__ == "__main__":
    print(load_plugins(["math:sqrt", "nope:x", "math:missing"]))
