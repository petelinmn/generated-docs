"""Example: the same core exposed over HTTP with FastAPI (needs fastapi; run: uv run fastapi dev examples/ex01_app.py).

Module: python/19-web-fastapi (basics)
Tests: uv run pytest -k app
"""

import runpy
from pathlib import Path

from fastapi import Depends, FastAPI, Header, HTTPException

core = runpy.run_path(str(Path(__file__).resolve().parents[1] / "solutions" / "sol01_notes_core.py"))
store = core["NoteStore"]()
API_KEY = "dev-key"                     # demo value only; real keys come from the environment

app = FastAPI()


def require_key(x_api_key: str | None = Header(default=None)) -> None:
    if not core["key_is_valid"](x_api_key, API_KEY):
        raise HTTPException(status_code=401, detail="invalid api key")


@app.post("/notes", status_code=201, dependencies=[Depends(require_key)])
def create_note(text: str) -> dict:
    return store.create(text)


@app.get("/notes/{note_id}")
def read_note(note_id: int) -> dict:
    try:
        return store.get(note_id)
    except core["NotFound"]:
        raise HTTPException(status_code=404, detail="note not found")


@app.get("/notes")
def list_notes(offset: int = 0, limit: int = 10) -> dict:
    return store.page(offset, limit)
