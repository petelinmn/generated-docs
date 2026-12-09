"""Tests: client behaviour against a mock transport (no network).

Module: python/libraries/httpx (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

import pytest

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))

httpx = pytest.importorskip("httpx")


def test_user_is_parsed() -> None:
    ApiClient = load("examples", "ex01_client.py")["ApiClient"]
    client = ApiClient("http://test", httpx.MockTransport(lambda r: httpx.Response(200, json={"id": 7})))
    assert client.user(7) == {"id": 7}


def test_http_error_raises() -> None:
    ApiClient = load("examples", "ex01_client.py")["ApiClient"]
    client = ApiClient("http://test", httpx.MockTransport(lambda r: httpx.Response(404)))
    with pytest.raises(httpx.HTTPStatusError):
        client.user(1)
