"""Tests: handler levels and secret masking.

Module: python/recipes/logging-setup (level 6)
Run: uv run pytest
"""

import io
import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_console_gets_warnings_file_gets_everything() -> None:
    build = load("examples", "ex01_logging_setup.py")["build_logger"]
    console, file = io.StringIO(), io.StringIO()
    logger = build("t1", console, file)
    logger.info("hello")
    logger.error("boom")
    assert console.getvalue() == "ERROR boom\n"
    assert file.getvalue() == "INFO hello\nERROR boom\n"


def test_secrets_are_masked_in_every_handler() -> None:
    build = load("examples", "ex01_logging_setup.py")["build_logger"]
    console, file = io.StringIO(), io.StringIO()
    build("t2", console, file).warning("login password=hunter2 token=abc")
    for text in (console.getvalue(), file.getvalue()):
        assert "hunter2" not in text and "abc" not in text
        assert "password=***" in text and "token=***" in text
