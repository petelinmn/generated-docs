---
title: "Exercises: Web with FastAPI"
lang: en
track: python
kind: module
doc: exercises
slug: 19-web-fastapi
part: 3
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-04
---

# Exercises: Web with FastAPI

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 CRUD for notes

**Task:** an in-memory notes API: `POST /notes` (201, body `{"text": …}`, non-empty text), `GET /notes/{id}` (404 if missing), `DELETE /notes/{id}` (204). Check with `TestClient`.

**Expected result:** `201 {'text': 'buy milk', 'id': 1}`, `200`, `422`, `204`, `404`.

<details><summary>Hint</summary>

`Field(min_length=1)`, `HTTPException(404)`, `status_code=204` and `Response(status_code=204)`.

</details>

<details><summary>Solution</summary>

```python
from fastapi import FastAPI, HTTPException, Response, status
from fastapi.testclient import TestClient
from pydantic import BaseModel, Field


class NoteIn(BaseModel):
    text: str = Field(min_length=1)


class Note(NoteIn):
    id: int


app = FastAPI()
notes: dict[int, Note] = {}


@app.post("/notes", status_code=status.HTTP_201_CREATED)
def create(note: NoteIn) -> Note:
    new = Note(id=len(notes) + 1, text=note.text)
    notes[new.id] = new
    return new


@app.get("/notes/{note_id}")
def read(note_id: int) -> Note:
    if note_id not in notes:
        raise HTTPException(status_code=404, detail="Note not found")
    return notes[note_id]


@app.delete("/notes/{note_id}", status_code=status.HTTP_204_NO_CONTENT)
def delete(note_id: int) -> Response:
    if notes.pop(note_id, None) is None:
        raise HTTPException(status_code=404, detail="Note not found")
    return Response(status_code=204)


c = TestClient(app)
r = c.post("/notes", json={"text": "buy milk"})
print(r.status_code, r.json())
print(c.get("/notes/1").status_code, c.post("/notes", json={"text": ""}).status_code)
print(c.delete("/notes/1").status_code, c.get("/notes/1").status_code)
```

```text
201 {'text': 'buy milk', 'id': 1}
200 422
204 404
```

</details>

## 2. 🟡 API key authentication

**Task:** a `require_key` dependency reads the `X-API-Key` header and compares it with the key from the `get_settings` dependency; attach it to the whole `/admin` router via `dependencies=[...]`. Replace the settings in the test.

**Expected result:** `401`, `200 {'stats': 42}`.

<details><summary>Hint</summary>

`APIRouter(prefix="/admin", dependencies=[Depends(require_key)])`; `secrets.compare_digest` for the comparison.

</details>

<details><summary>Solution</summary>

```python
import secrets
from typing import Annotated

from fastapi import APIRouter, Depends, FastAPI, Header, HTTPException
from fastapi.testclient import TestClient


def get_settings() -> dict[str, str]:
    raise RuntimeError("read from the environment in production")


def require_key(
    settings: Annotated[dict[str, str], Depends(get_settings)],
    x_api_key: Annotated[str, Header()] = "",
) -> None:
    if not secrets.compare_digest(x_api_key, settings["api_key"]):   # constant-time comparison
        raise HTTPException(status_code=401, detail="Invalid API key")


admin = APIRouter(prefix="/admin", dependencies=[Depends(require_key)])


@admin.get("/stats")
def stats() -> dict[str, int]:
    return {"stats": 42}


app = FastAPI()
app.include_router(admin)
app.dependency_overrides[get_settings] = lambda: {"api_key": "test-key"}

c = TestClient(app)
print(c.get("/admin/stats").status_code)
r = c.get("/admin/stats", headers={"X-API-Key": "test-key"})
print(r.status_code, r.json())
```

```text
401
200 {'stats': 42}
```

</details>

## 3. 🟡 Pagination with metadata

**Task:** `GET /products?page=&size=` returns a `Page` model with the fields `items`, `total`, `page`, `pages`; `size` from 1 to 50, `page` ≥ 1. The data is a list of 23 names.

**Expected result:** `{'items': ['p11', 'p12', 'p13', 'p14', 'p15'], 'total': 23, 'page': 3, 'pages': 5}` and `422`.

<details><summary>Hint</summary>

`Query(ge=1, le=50)`, `math.ceil(total / size)`.

</details>

<details><summary>Solution</summary>

```python
import math
from typing import Annotated

from fastapi import FastAPI, Query
from fastapi.testclient import TestClient
from pydantic import BaseModel

PRODUCTS = [f"p{i}" for i in range(1, 24)]


class Page(BaseModel):
    items: list[str]
    total: int
    page: int
    pages: int


app = FastAPI()


@app.get("/products")
def products(page: Annotated[int, Query(ge=1)] = 1, size: Annotated[int, Query(ge=1, le=50)] = 10) -> Page:
    start = (page - 1) * size
    return Page(items=PRODUCTS[start:start + size], total=len(PRODUCTS), page=page,
                pages=math.ceil(len(PRODUCTS) / size))


c = TestClient(app)
print(c.get("/products?page=3&size=5").json())
print(c.get("/products?size=100").status_code)
```

```text
{'items': ['p11', 'p12', 'p13', 'p14', 'p15'], 'total': 23, 'page': 3, 'pages': 5}
422
```

</details>

## 4. 🔴 A service with dependencies and tests

**Task:** an application with a `lifespan` that creates a "store" in `app.state`, a `get_repo(request)` dependency, routes `POST /users` (409 on a repeated email via your own `Conflict` exception handler) and `GET /users`. Write pytest tests that replace the store.

**Expected result:** `2 passed`.

<details><summary>Hint</summary>

The store is a class with `add` and `all`; in the test `dependency_overrides[get_repo] = lambda: FakeRepo()` with a single instance.

</details>

<details><summary>Solution</summary>

`service.py`:

```python
from contextlib import asynccontextmanager
from typing import Annotated

from fastapi import Depends, FastAPI, Request
from fastapi.responses import JSONResponse
from pydantic import BaseModel


class Conflict(Exception):
    pass


class Repo:
    def __init__(self) -> None:
        self.users: dict[str, str] = {}

    def add(self, email: str, name: str) -> None:
        if email in self.users:
            raise Conflict(email)
        self.users[email] = name

    def all(self) -> list[dict[str, str]]:
        return [{"email": e, "name": n} for e, n in self.users.items()]


@asynccontextmanager
async def lifespan(app: FastAPI):
    app.state.repo = Repo()
    yield


app = FastAPI(lifespan=lifespan)


def get_repo(request: Request) -> Repo:
    return request.app.state.repo


@app.exception_handler(Conflict)
async def conflict(request: Request, exc: Conflict) -> JSONResponse:
    return JSONResponse(status_code=409, content={"detail": f"{exc} already exists"})


class UserIn(BaseModel):
    email: str
    name: str


RepoDep = Annotated[Repo, Depends(get_repo)]


@app.post("/users", status_code=201)
def create(user: UserIn, repo: RepoDep) -> UserIn:
    repo.add(user.email, user.name)
    return user


@app.get("/users")
def list_users(repo: RepoDep) -> list[dict[str, str]]:
    return repo.all()
```

`test_service.py`:

```python
import pytest
from fastapi.testclient import TestClient

from service import Repo, app, get_repo


@pytest.fixture
def client():
    repo = Repo()
    app.dependency_overrides[get_repo] = lambda: repo
    with TestClient(app) as c:
        yield c
    app.dependency_overrides.clear()


def test_create_and_list(client):
    assert client.post("/users", json={"email": "a@x.io", "name": "Ann"}).status_code == 201
    assert client.get("/users").json() == [{"email": "a@x.io", "name": "Ann"}]


def test_duplicate_email(client):
    client.post("/users", json={"email": "a@x.io", "name": "Ann"})
    r = client.post("/users", json={"email": "a@x.io", "name": "Ann 2"})
    assert r.status_code == 409 and r.json() == {"detail": "a@x.io already exists"}
```

```python
import subprocess
import sys

result = subprocess.run([sys.executable, "-m", "pytest", "-q", "-p", "no:cacheprovider", "-p", "no:hypothesispytest"],
                        capture_output=True, text=True)
print(result.stdout.strip().splitlines()[-1].split(" in ")[0])
```

```text
2 passed
```

</details>
