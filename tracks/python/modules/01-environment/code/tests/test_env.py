"""Tests: environment detection and module search helpers.

Module: python/01-environment (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]
example1 = runpy.run_path(str(CODE / "examples" / "ex01_env_report.py"))
example2 = runpy.run_path(str(CODE / "examples" / "ex02_module_search.py"))
sol3 = runpy.run_path(str(CODE / "solutions" / "sol03_env_info.py"))
sol4 = runpy.run_path(str(CODE / "solutions" / "sol04_sys_path.py"))


def test_env_is_virtual_when_prefixes_differ() -> None:
    assert sol3["is_virtual"]("/proj/.venv", "/usr") is True
    assert sol3["is_virtual"]("/usr", "/usr") is False


def test_env_report_has_expected_keys() -> None:
    report = example1["environment_report"]()
    assert set(report) == {"executable", "version", "virtual", "prefix", "base_prefix"}


def test_sys_path_head_numbers_entries() -> None:
    assert sol4["head"](["a", "b", "c", "d"]) == [(0, "a"), (1, "b"), (2, "c")]
    assert example2["search_path_head"](2) == example2["sys"].path[:2]


def test_module_find_standard_library_and_missing() -> None:
    assert example2["find_module"]("json") is not None
    assert example2["find_module"]("no_such_module_xyz") is None
