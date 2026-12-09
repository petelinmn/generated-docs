"""Tests: types, aliasing and copies.

Module: python/02-types-and-data-structures (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_types_describe_marks_mutability() -> None:
    describe = load("examples", "ex01_types_tour.py")["describe"]
    assert describe([1]) == "list (mutable)"
    assert describe((1,)) == "tuple (immutable)"
    assert describe("x") == "str (immutable)"


def test_aliasing_changes_both_names_but_copy_does_not() -> None:
    module = load("examples", "ex02_aliasing.py")
    first, second = module["alias_changes_both"]()
    assert first is not None and first == second == [1, 2, 3, 4]
    first, second = module["copy_stays_independent"]()
    assert first == [1, 2, 3] and second == [1, 2, 3, 4]


def test_copy_list_leaves_argument_untouched() -> None:
    with_appended = load("solutions", "sol02_copy_list.py")["with_appended"]
    original = [1, 2]
    assert with_appended(original, 3) == [1, 2, 3]
    assert original == [1, 2]


def test_multi_keys_maps_aliases_to_canonical_name() -> None:
    build_index = load("solutions", "sol03_multi_keys.py")["build_index"]
    index = build_index({"python": ["py"], "js": []})
    assert index == {"python": "python", "py": "python", "js": "js"}


def test_shallow_vs_deep_copy() -> None:
    module = load("solutions", "sol04_shallow_vs_deep.py")
    assert module["shallow_shares_inner"]() is True
    assert module["deep_is_independent"]() is True
