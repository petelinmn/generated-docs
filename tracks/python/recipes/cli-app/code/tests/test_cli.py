"""Tests: the count command, error output and exit codes.

Module: python/recipes/cli-app (level 6)
Run: uv run pytest
"""

import io
import tempfile
import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_count_prints_statistics() -> None:
    main = load("examples", "ex01_cli.py")["main"]
    with tempfile.TemporaryDirectory() as folder:
        path = Path(folder) / "a.txt"
        path.write_text("one two\nthree\n", encoding="utf-8")
        out = io.StringIO()
        assert main(["count", str(path)], out=out) == 0
        assert out.getvalue().split() == ["2", "3", "14"]


def test_missing_file_goes_to_stderr_with_code_2() -> None:
    main = load("examples", "ex01_cli.py")["main"]
    out, err = io.StringIO(), io.StringIO()
    assert main(["count", "/no/such/file"], out=out, err=err) == 2
    assert out.getvalue() == "" and "error:" in err.getvalue()
