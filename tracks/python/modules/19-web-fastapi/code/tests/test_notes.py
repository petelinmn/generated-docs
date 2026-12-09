"""Tests: notes core (plain Python) and the FastAPI app (skipped without fastapi).

Module: python/19-web-fastapi (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_store_create_get_delete() -> None:
    ns = load("solutions", "sol01_notes_core.py")
    store = ns["NoteStore"]()
    note = store.create("hello")
    assert store.get(note["id"]) == {"id": 1, "text": "hello"}
    store.delete(1)
    try:
        store.get(1)
    except ns["NotFound"]:
        return
    raise AssertionError("NotFound expected")


def test_pagination_metadata() -> None:
    store = load("solutions", "sol01_notes_core.py")["NoteStore"]()
    for text in "abcde":
        store.create(text)
    first = store.page(0, 2)
    assert [n["text"] for n in first["items"]] == ["a", "b"]
    assert first["total"] == 5 and first["next_offset"] == 2
    assert store.page(4, 2)["next_offset"] is None


def test_api_key_comparison() -> None:
    valid = load("solutions", "sol01_notes_core.py")["key_is_valid"]
    assert valid("k", "k") is True
    assert valid("x", "k") is False
    assert valid(None, "k") is False


def test_http_api_requires_key_and_creates_note() -> None:
    try:
        from fastapi.testclient import TestClient
    except ImportError:
        return                          # fastapi is not installed: nothing to check here
    client = TestClient(load("examples", "ex01_app.py")["app"])
    assert client.post("/notes", params={"text": "x"}).status_code == 401
    created = client.post("/notes", params={"text": "x"}, headers={"x-api-key": "dev-key"})
    assert created.status_code == 201
    assert client.get("/notes/999").status_code == 404
