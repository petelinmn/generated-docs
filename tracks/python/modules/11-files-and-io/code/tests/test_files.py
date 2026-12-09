"""Tests: file statistics, CSV conversion, duplicates and atomic writes.

Module: python/11-files-and-io (level 6)
Run: uv run pytest
"""

import json
import tempfile
import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_file_stats() -> None:
    ns = load("solutions", "sol01_files.py")
    with tempfile.TemporaryDirectory() as folder:
        path = Path(folder) / "a.txt"
        path.write_text("one two\nthree\n", encoding="utf-8")
        assert ns["file_stats"](path) == {"lines": 2, "words": 3, "chars": 14}


def test_csv_to_json() -> None:
    ns = load("solutions", "sol01_files.py")
    with tempfile.TemporaryDirectory() as folder:
        src, dst = Path(folder) / "a.csv", Path(folder) / "a.json"
        src.write_text("name,age\nAnn,3\nBob,4\n", encoding="utf-8")
        assert ns["csv_to_json"](src, dst) == 2
        assert json.loads(dst.read_text(encoding="utf-8"))[1] == {"name": "Bob", "age": "4"}


def test_find_duplicates() -> None:
    ns = load("solutions", "sol01_files.py")
    with tempfile.TemporaryDirectory() as folder:
        root = Path(folder)
        (root / "a.txt").write_text("same")
        (root / "b.txt").write_text("same")
        (root / "c.txt").write_text("other")
        assert ns["find_duplicates"](root) == [["a.txt", "b.txt"]]


def test_atomic_write_replaces_content_and_leaves_no_temp_files() -> None:
    atomic_write = load("examples", "ex01_atomic_write.py")["atomic_write"]
    with tempfile.TemporaryDirectory() as folder:
        target = Path(folder) / "state.json"
        atomic_write(target, "one")
        atomic_write(target, "two")
        assert target.read_text() == "two"
        assert [p.name for p in Path(folder).iterdir()] == ["state.json"]
