---
title: "02 · Parameters and request bodies: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 02-parameters-and-bodies
part: 1
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Parameters and request bodies: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## Constraints and aliases

Rules are set by `Query`, `Path` and other objects inside `Annotated`: the type remains a Python type, the settings sit next to it.

```python
from typing import Annotated

from fastapi import FastAPI, Path, Query
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/products/{product_id}")
def products(
    product_id: Annotated[int, Path(ge=1)],
    q: Annotated[str | None, Query(min_length=2, max_length=20)] = None,
    tag: Annotated[list[str], Query()] = [],
    size: Annotated[int, Query(alias="page-size", le=100)] = 20,
):
    return {"id": product_id, "q": q, "tag": tag, "size": size}


client = TestClient(app)
print(client.get("/products/1?tag=green&tag=japan&page-size=50").json())
for url in ["/products/0", "/products/1?q=a", "/products/1?page-size=500"]:
    error = client.get(url).json()["detail"][0]
    print(url, "->", error["loc"], error["msg"])
print(client.get("/products/1?size=50").json()["size"])
```

```text
{'id': 1, 'q': None, 'tag': ['green', 'japan'], 'size': 50}
/products/0 -> ['path', 'product_id'] Input should be greater than or equal to 1
/products/1?q=a -> ['query', 'q'] String should have at least 2 characters
/products/1?page-size=500 -> ['query', 'page-size'] Input should be less than or equal to 100
20
```

- `ge`, `le`, `gt`, `lt` are numeric bounds; `min_length`, `max_length`, `pattern` are for strings.
- A list from the query string is declared with `Query()`, values are repeated: `?tag=a&tag=b`.
- `alias` sets the name on the wire. The argument name (`size`) is no longer accepted: the last request returned the default.

## Forms, files and cookies

HTML forms and file uploads use `application/x-www-form-urlencoded` and `multipart/form-data`. Parsing them needs the `python-multipart` package.

```python
from typing import Annotated

from fastapi import Cookie, FastAPI, File, Form, UploadFile
from fastapi.testclient import TestClient

app = FastAPI()


@app.post("/login")
def login(username: Annotated[str, Form()], password: Annotated[str, Form()]):
    return {"user": username, "length": len(password)}


@app.post("/products/{product_id}/photo")
def upload(product_id: int, title: Annotated[str, Form()], photo: Annotated[UploadFile, File()]):
    content = photo.file.read()
    return {"file": photo.filename, "type": photo.content_type, "size": len(content), "title": title}


@app.get("/me")
def me(session: Annotated[str | None, Cookie()] = None):
    return {"session": session}


client = TestClient(app)
print(client.post("/login", data={"username": "ann", "password": "secret"}).json())
print(client.post("/login", json={"username": "ann", "password": "secret"}).status_code)
print(client.post("/products/1/photo", data={"title": "Pack"},
                  files={"photo": ("sencha.png", b"\x89PNG-data", "image/png")}).json())
client.cookies.set("session", "abc123")
print(client.get("/me").json())
```

```text
{'user': 'ann', 'length': 6}
422
{'file': 'sencha.png', 'type': 'image/png', 'size': 9, 'title': 'Pack'}
{'session': 'abc123'}
```

- JSON sent to a form handler gives 422: it is a different body format.
- `UploadFile` keeps a small file in memory and a large one in a temporary file; `bytes` reads everything into memory.
- The file name and `content_type` come from the client and cannot be trusted.
- One handler cannot accept a JSON body and a form at the same time.

## Several bodies and embed

```python
from typing import Annotated

from fastapi import Body, FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Item(BaseModel):
    name: str


class Buyer(BaseModel):
    email: str


@app.post("/one")
def one(item: Item):
    return item


@app.post("/embedded")
def embedded(item: Annotated[Item, Body(embed=True)]):
    return item


@app.post("/two")
def two(item: Item, buyer: Buyer, quantity: Annotated[int, Body()]):
    return [item.name, buyer.email, quantity]


client = TestClient(app)
print(client.post("/one", json={"name": "Sencha"}).status_code)
print(client.post("/embedded", json={"name": "Sencha"}).status_code)
print(client.post("/embedded", json={"item": {"name": "Sencha"}}).status_code)
print(client.post("/two", json={"item": {"name": "Sencha"}, "buyer": {"email": "a@b.c"}, "quantity": 2}).json())
```

```text
200
422
200
['Sencha', 'a@b.c', 2]
```

A single model is read from the JSON root. Once there are two objects in the body, or `embed=True` is set, each one lies under its own name.

## Typical mistakes

- No size limit on uploads — set a limit on the proxy and check while reading.
- A `limit` without an upper bound: a client asks for a million rows.
- Building a file path from `photo.filename` is a path traversal hole; generate the name yourself.

## Related materials

- [01 · The first API](../01-first-api/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Query Parameters and String Validations](https://fastapi.tiangolo.com/tutorial/query-params-str-validations/)
- [Request Files](https://fastapi.tiangolo.com/tutorial/request-files/)
- [Body - Multiple Parameters](https://fastapi.tiangolo.com/tutorial/body-multiple-params/)
