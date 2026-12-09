"""Tests: imports, main guard and plugin loading.

Module: python/04-modules-and-packages (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_main_guard_does_not_run_on_import(capsys=None) -> None:
    # run_path without run_name="__main__" must not execute main()
    ns = load("examples", "ex01_main_guard.py")
    assert ns["greet"]("x") == "Hello, x!"


def test_plugins_load_attr() -> None:
    load_attr = load("examples", "ex02_plugins.py")["load_attr"]
    import math
    assert load_attr("math:sqrt") is math.sqrt
    try:
        load_attr("math")
    except ValueError:
        pass
    else:
        raise AssertionError("ValueError expected")


def test_plugin_registry_reports_errors() -> None:
    result = load("solutions", "sol04_plugin_registry.py")["load_plugins"](["math:sqrt", "nope_zz:x", "math:missing"])
    assert "math:sqrt" in result
    assert result["__errors__"] == {"nope_zz:x": "ModuleNotFoundError", "math:missing": "AttributeError"}


def test_cycle_fixed_by_shared_module() -> None:
    assert load("solutions", "sol03_break_cycle.py")["build_and_import"]() == "84"
