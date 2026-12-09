"""Tests: conversion output and exit codes through typer's CliRunner.

Module: python/libraries/typer (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

import pytest

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))

pytest.importorskip("typer")


def test_celsius_to_fahrenheit() -> None:
    from typer.testing import CliRunner
    app = load("examples", "ex01_convert.py")["app"]
    result = CliRunner().invoke(app, ["100", "--to", "f"])
    assert result.exit_code == 0 and result.stdout.strip() == "212.0"


def test_unknown_unit_fails() -> None:
    from typer.testing import CliRunner
    app = load("examples", "ex01_convert.py")["app"]
    assert CliRunner().invoke(app, ["1", "--to", "k"]).exit_code == 2
