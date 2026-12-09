"""Tests: defaults, overrides, validation and profiles.

Module: python/recipes/config-management (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_defaults_come_from_profile() -> None:
    load_settings = load("examples", "ex01_settings.py")["load_settings"]
    s = load_settings({})
    assert (s.port, s.debug, s.log_level) == (8000, True, "DEBUG")
    p = load_settings({"APP_PROFILE": "prod"})
    assert (p.debug, p.log_level) == (False, "WARNING")


def test_explicit_variables_override_profile() -> None:
    load_settings = load("examples", "ex01_settings.py")["load_settings"]
    s = load_settings({"APP_PROFILE": "prod", "APP_DEBUG": "true", "APP_PORT": "9000", "APP_LOG_LEVEL": "info"})
    assert (s.port, s.debug, s.log_level) == (9000, True, "INFO")


def test_invalid_values_are_rejected() -> None:
    load_settings = load("examples", "ex01_settings.py")["load_settings"]
    for env in ({"APP_PORT": "abc"}, {"APP_PORT": "70000"}, {"APP_LOG_LEVEL": "loud"}):
        try:
            load_settings(env)
        except ValueError:
            continue
        raise AssertionError(f"ValueError expected for {env}")
