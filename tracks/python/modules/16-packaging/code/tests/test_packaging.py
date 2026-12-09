"""Tests: PEP 503 names, version selection, bumping and PEP 723 parsing.

Module: python/16-packaging (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_normalize_name() -> None:
    normalize = load("solutions", "sol01_versions.py")["normalize_name"]
    assert normalize("Foo_Bar.baz") == "foo-bar-baz"
    assert normalize("a--b") == "a-b"


def test_pick_version_compares_numbers_not_strings() -> None:
    pick = load("solutions", "sol01_versions.py")["pick_version"]
    assert pick(["1.2.0", "1.10.0", "2.0.0"], 1) == "1.10.0"
    assert pick(["2.0.0"], 1) is None


def test_bump() -> None:
    bump = load("solutions", "sol01_versions.py")["bump"]
    assert bump("1.2.3", "patch") == "1.2.4"
    assert bump("1.2.3", "minor") == "1.3.0"
    assert bump("1.2.3", "major") == "2.0.0"


def test_pep723_block_is_parsed() -> None:
    read = load("examples", "ex01_pep723.py")["read_script_metadata"]
    sample = '# /// script\n# requires-python = ">=3.12"\n# dependencies = ["httpx"]\n# ///\nprint(1)\n'
    assert read(sample) == {"requires-python": ">=3.12", "dependencies": ["httpx"]}
    assert read("print(1)\n") is None
