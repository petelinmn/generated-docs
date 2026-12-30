---
title: "02 · Parameters and request bodies: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 02-parameters-and-bodies
part: 1
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Parameters and request bodies: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## A model for query parameters

When there are many filters, they are combined into a model declared as `Query()`. The `extra="forbid"` setting rejects unknown parameters, so a typo does not pass silently.

```python
from typing import Annotated, Literal

from fastapi import FastAPI, Query
from fastapi.testclient import TestClient
from pydantic import BaseModel, ConfigDict, Field

app = FastAPI()


class Filters(BaseModel):
    model_config = ConfigDict(extra="forbid")

    q: str | None = None
    limit: int = Field(20, ge=1, le=100)
    sort: Literal["name", "price"] = "name"


@app.get("/products")
def products(filters: Annotated[Filters, Query()]):
    return filters


client = TestClient(app)
print(client.get("/products?limit=5&sort=price").json())
for url in ["/products?sort=date", "/products?limt=5"]:
    error = client.get(url).json()["detail"][0]
    print(error["loc"], error["msg"])
```

```text
{'q': None, 'limit': 5, 'sort': 'price'}
['query', 'sort'] Input should be 'name' or 'price'
['query', 'limt'] Extra inputs are not permitted
```

`Header()` and `Cookie()` models are declared the same way.

## Gotcha: type conversion

By default Pydantic works in lax mode: strings become numbers and booleans, extra fields are dropped.

```python
from typing import Annotated

from fastapi import FastAPI, Header
from fastapi.testclient import TestClient
from pydantic import BaseModel, ConfigDict

app = FastAPI()


class Loose(BaseModel):
    qty: int
    active: bool


class Strict(Loose):
    model_config = ConfigDict(strict=True)


@app.post("/loose")
def loose(body: Loose):
    return body


@app.post("/strict")
def strict(body: Strict):
    return body


@app.get("/headers")
def headers(x_request_id: Annotated[str, Header()]):
    return x_request_id


client = TestClient(app)
data = {"qty": "5", "active": "yes"}
print(client.post("/loose", json=data).json())
print(client.post("/strict", json=data).status_code)
print(client.post("/loose", json={"qty": 1, "active": True, "price": 0}).json())
print(client.get("/headers", headers={"X-Request-ID": "r-1"}).json())
print(client.get("/headers", headers={"x_request_id": "r-1"}).status_code)
```

```text
{'qty': 5, 'active': True}
422
{'qty': 1, 'active': True}
r-1
422
```

- `"yes"` became `True`, `"5"` became `5`; in strict mode that is an error.
- The `price` field silently vanished.
- The header is declared as `x_request_id` and is `X-Request-ID` on the wire. A header with underscores is not recognised (turned off with `Header(convert_underscores=False)`).

## Gotcha: required values and lists

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/search")
def search(q: str | None):  # no default: required, although None is allowed by the type
    return q


@app.get("/list")
def items(tags: list[str] | None = None):  # without Query() a list is read from the body
    return tags


client = TestClient(app)
print(client.get("/search").status_code)
print(client.get("/list?tags=a&tags=b").json())
spec = app.openapi()["paths"]["/list"]["get"]
print("parameters" in spec, "requestBody" in spec)
```

```text
422
None
False True
```

- The type `str | None` without a default is still required.
- `list[str]` without `Query()` is read from the body, not the query string: on `GET` the values are lost without an error.

## Reference: parameter objects

| Object | Source | Special |
|---|---|---|
| `Path` | path | always required |
| `Query` | query string | `alias`, `deprecated` |
| `Header` | headers | `convert_underscores` |
| `Cookie` | cookie | |
| `Body` | JSON | `embed` |
| `Form` | form | |
| `File` | form file | `UploadFile` or `bytes` |

Common constraints: `gt`, `ge`, `lt`, `le`, `multiple_of`, `min_length`, `max_length`, `pattern`; for documentation `title`, `description`, `examples`.

## How the body is read

A JSON body is read into memory whole and only then validated. So the size limit goes in front of the application: on a proxy or in middleware that reads the stream. `multipart` files are parsed as a stream and stored in temporary files. The raw stream is available through `request.stream()`.

## Interview questions

<details>
<summary>How does FastAPI tell a query parameter from the body?</summary>


By type: simple types are the query string, Pydantic models the body; the path is determined by the name in the template.


</details>

<details>
<summary>What is `Annotated` for?</summary>


So that the type stays a real type and validation metadata does not replace the default value. The function can be called directly.


</details>

<details>
<summary>Is `str | None` required?</summary>


Yes, if there is no default.


</details>

<details>
<summary>What is 422 and what is inside?</summary>


A list of errors: `type`, `loc`, `msg`, `input`.


</details>

<details>
<summary>How is `UploadFile` better than `bytes`?</summary>


It does not keep a large file in memory and gives a name, a type and a file object.


</details>

<details>
<summary>Can JSON and a file be accepted together?</summary>


Only as `multipart`: JSON is passed as a string form field and parsed.


</details>

<details>
<summary>How to reject extra fields?</summary>


`model_config = ConfigDict(extra="forbid")`.


</details>

<details>
<summary>Why a hyphen in the header and an underscore in the code?</summary>


A hyphen is not allowed in a Python name; FastAPI converts automatically.


</details>

<details>
<summary>How to pass a list in the query string?</summary>


Repeat the name and declare `list[str]` with `Query()`.


</details>

<details>
<summary>Which check does Pydantic not replace?</summary>


Checks against the database (uniqueness, permissions) and the body size limit.


</details>

## Code review checklist

- Strings and lists have length limits, `limit` has an upper bound.
- No secrets in the query string.
- The name and type of an uploaded file are not used unchecked.
- Input models do not accept service fields (`id`, `is_admin`).
- The body size is limited.

## Related materials

- [01 · The first API](../01-first-api/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [Query Parameter Models](https://fastapi.tiangolo.com/tutorial/query-param-models/)
- [Parameters reference](https://fastapi.tiangolo.com/reference/parameters/)
- [Pydantic: strict mode](https://docs.pydantic.dev/latest/concepts/strict_mode/)
