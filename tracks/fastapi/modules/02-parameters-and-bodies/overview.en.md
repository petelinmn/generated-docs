---
title: "02 · Parameters and request bodies"
lang: en
track: fastapi
kind: module
doc: overview
slug: 02-parameters-and-bodies
part: 1
levels: [1, 2, 3, 4]
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Parameters and request bodies

🌐 [Русский](overview.ru.md) · **English**

> FastAPI decides where to take a value from by the signature: a name from the path is a path parameter, a Pydantic model is the body, the rest is the query string; headers, cookies, forms and files are declared explicitly.

## In short

The module covers every source of input data and the rules for validating them, including file uploads.

## Key ideas

- A simple type outside the path is a query parameter, a model is a JSON body.
- `Annotated[..., Query(...)]` adds constraints and a name.
- A parameter without a default is required.
- Forms and files use a different `Content-Type`, not JSON.
- All validation errors are collected into one 422 response.

## Minimal example

```python
from fastapi import FastAPI, Header
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Item(BaseModel):
    name: str
    price: int
    tags: list[str] = []


@app.post("/categories/{category_id}/items")
def create_item(
    category_id: int,                       # path
    item: Item,                             # JSON body
    notify: bool = False,                   # query string
    user_agent: str | None = Header(None),  # header
):
    return {"category": category_id, "item": item, "notify": notify, "agent": user_agent}


client = TestClient(app)
response = client.post("/categories/3/items?notify=yes", json={"name": "Sencha", "price": "500"},
                       headers={"User-Agent": "probe/1.0"})
print(response.status_code, response.json())
response = client.post("/categories/x/items", json={"price": "cheap"})
for error in response.json()["detail"]:
    print(error["loc"], error["msg"])
```

```text
200 {'category': 3, 'item': {'name': 'Sencha', 'price': 500, 'tags': []}, 'notify': True, 'agent': 'probe/1.0'}
['path', 'category_id'] Input should be a valid integer, unable to parse string as an integer
['body', 'name'] Field required
['body', 'price'] Input should be a valid integer, unable to parse string as an integer
```

## When to use it and when not

| Data | Where |
|---|---|
| resource identifier | path |
| filters, sorting, pages | query string |
| an object being created or changed | JSON body |
| technical metadata, a token | headers |
| a file | `multipart/form-data` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | path, query string, body, headers |
| [2. Advanced](advanced.en.md) | `Query` and `Path` with rules, lists, forms, files, cookies |
| [3. Expert](expert.en.md) | source detection rules, parameter models, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 02-parameters-and-bodies level 5` |
| 6. Tests | not created yet — `/learn fastapi 02-parameters-and-bodies level 6` |

## Related materials

- [01 · The first API](../01-first-api/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
