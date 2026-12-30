---
title: "02 · Parameters and request bodies: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 02-parameters-and-bodies
part: 1
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Parameters and request bodies: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-first-api/basics.en.md); [Pydantic](../../../python/libraries/pydantic/overview.en.md) helps but is not required · **Time:** ~1.5 h

## What this module is about

In [module 01](../01-first-api/basics.en.md) a product was created from a name in the query string. A real product has a price and tags, and the client also sends headers and photos. By the end of the module the reader can:

- accept a JSON body with field validation;
- tell apart path, query string, body and headers;
- read a 422 error report.

## Model: an order form

An HTTP request is an envelope: it has an address (**path**), remarks after `?` (**query string**), service marks (**headers**) and contents inside (**body**). FastAPI unpacks the envelope into the function arguments.

```mermaid
flowchart LR
  R["request"] --> P["path: /categories/3/items"] --> A["category_id"]
  R --> Q["query: notify=yes"] --> B["notify"]
  R --> J["JSON body"] --> C["item: Item"]
  R --> H["User-Agent header"] --> D["user_agent"]
```

A **model** is a class inheriting from `pydantic.BaseModel`: typed fields describe what the body must look like.

## Four sources in one function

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

The first response:

- `category_id` was taken from the path and became a number;
- the body was parsed into an `Item` object; the string `"500"` was converted to `500`, `tags` got its default;
- `notify=yes` became `True`;
- the argument name `user_agent` matches the `User-Agent` header: underscores become hyphens, case does not matter.

The second request has three errors, and FastAPI reported all of them at once. `loc` points to the place: first the source (`path`, `body`), then the field name.

## How the source is decided

| Declaration | Source |
|---|---|
| the name is in the path | path |
| a simple type (`int`, `str`, `bool`) | query string |
| a Pydantic model | JSON body |
| `Header()`, `Cookie()` | header, cookie |
| `Form()`, `File()` | form body |

A default value makes a parameter optional. `str | None = None` means "may be omitted".

## When to use

The **body** is for what is created or changed: an object, a list of objects. The **query string** is for what affects a selection and may be bookmarked: search, filters, page number.

**Avoid:** passwords and tokens in the query string — addresses end up in server logs and browser history.

| Way to pass | Plus | Minus |
|---|---|---|
| query string | visible, cacheable | limited length, no nesting |
| JSON body | nested structures | not visible in the address |
| form | understood by HTML forms, files | flat structure |

## Try it yourself

<details>
<summary>What changes if the field is `price: int = 0`?</summary>


The field becomes optional: a body without a price passes with price 0. That is a dangerous default for a price.


</details>

<details>
<summary>What does the server answer to a body that is not JSON?</summary>


422 with a JSON parsing error in `detail`; the function is not called.


</details>

## Beginner mistakes

- ❌ Accepting a `dict` instead of a model → ✅ a model gives validation and documentation.
- ❌ A secret in the query string → ✅ a header.
- ❌ Expecting a body on `GET` → ✅ `GET` parameters go in the query string.
- ❌ Thinking `str | None` is optional → ✅ `= None` is needed too.

## Summary

- The source is decided by the argument's name and type.
- The body is described by a Pydantic model.
- A default makes a parameter optional.
- Validation errors come as a list with place and reason.

**Next:** input is checked, but everything the function returns goes out. [Module 03](../03-pydantic-models/overview.en.md) controls the response.

## Related materials

- [01 · The first API](../01-first-api/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Request Body](https://fastapi.tiangolo.com/tutorial/body/)
- [Query Parameters](https://fastapi.tiangolo.com/tutorial/query-params/)
- [Header Parameters](https://fastapi.tiangolo.com/tutorial/header-params/)
