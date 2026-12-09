"""Tests: password hashing, token signature, audience, expiry and roles.

Module: python/recipes/fastapi-auth (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))

SECRET = b"test-secret"


def test_password_roundtrip_and_salting() -> None:
    ns = load("examples", "ex01_auth_core.py")
    stored = ns["hash_password"]("secret")
    assert ns["verify_password"]("secret", stored) is True
    assert ns["verify_password"]("other", stored) is False
    assert ns["hash_password"]("secret") != stored      # a fresh salt each time


def test_token_accepts_valid_claims_and_role() -> None:
    ns = load("examples", "ex01_auth_core.py")
    token = ns["issue_token"]({"sub": "ann", "aud": "api", "exp": 100, "roles": ["editor"]}, SECRET)
    assert ns["verify_token"](token, SECRET, "api", now=50, required_role="editor")["sub"] == "ann"


def test_token_rejections() -> None:
    ns = load("examples", "ex01_auth_core.py")
    token = ns["issue_token"]({"sub": "ann", "aud": "api", "exp": 100, "roles": ["viewer"]}, SECRET)
    cases = [
        dict(secret=b"other", audience="api", now=50),
        dict(secret=SECRET, audience="admin", now=50),
        dict(secret=SECRET, audience="api", now=100),
        dict(secret=SECRET, audience="api", now=50, required_role="editor"),
    ]
    for case in cases:
        try:
            ns["verify_token"](token, case.pop("secret"), **case)
        except PermissionError:
            continue
        raise AssertionError("PermissionError expected")
