"""Tests: secret masking and bound context.

Module: python/libraries/structlog (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

import pytest

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))

pytest.importorskip("structlog")


def test_secrets_are_masked() -> None:
    make_logger = load("examples", "ex01_logs.py")["make_logger"]
    sink: list = []
    make_logger(sink).info("login", user="ann", password="x")
    assert sink[0]["password"] == "***" and sink[0]["user"] == "ann"


def test_bound_context_is_included() -> None:
    import structlog
    make_logger = load("examples", "ex01_logs.py")["make_logger"]
    sink: list = []
    make_logger(sink).bind(request_id="r1").info("done")
    assert sink[0]["request_id"] == "r1"
