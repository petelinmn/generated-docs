---
title: "03 · Models and responses: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 03-pydantic-models
part: 1
tags: [fastapi, response-model, status-codes, pydantic, error-handling]
versions: "FastAPI 0.170; Pydantic 2; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Models and responses: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Partial updates

`PATCH` changes only the fields that were sent. `model_dump(exclude_unset=True)` tells "the field was not sent" from "`null` was sent".

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Product(BaseModel):
    name: str
    price: int
    note: str | None = None


class ProductPatch(BaseModel):
    name: str | None = None
    price: int | None = None
    note: str | None = None


DB = {1: Product(name="Sencha", price=500, note="spring harvest")}


@app.patch("/products/{product_id}")
def patch_product(product_id: int, changes: ProductPatch) -> Product:
    sent = changes.model_dump(exclude_unset=True)
    print("fields sent:", sent)
    DB[product_id] = DB[product_id].model_copy(update=sent)
    return DB[product_id]


@app.get("/products/{product_id}", response_model_exclude_none=True)
def get_product(product_id: int) -> Product:
    return DB[product_id]


client = TestClient(app)
print(client.patch("/products/1", json={"price": 550}).json())
print(client.patch("/products/1", json={"note": None}).json())
print(client.get("/products/1").json())
```

```text
fields sent: {'price': 550}
{'name': 'Sencha', 'price': 550, 'note': 'spring harvest'}
fields sent: {'note': None}
{'name': 'Sencha', 'price': 550, 'note': None}
{'name': 'Sencha', 'price': 550}
```

- The first request changed the price only.
- The second explicitly cleared `note`.
- `response_model_exclude_none=True` removes `null` fields from the response.
- `model_copy(update=…)` does not validate values: `{"name": null}` would write `None` into a required field. Add a validator for such fields or check the result with `Product.model_validate`.

## Response classes and custom headers

```python
from fastapi import FastAPI
from fastapi.responses import HTMLResponse, JSONResponse, PlainTextResponse, RedirectResponse
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Error(BaseModel):
    detail: str


@app.get("/text", response_class=PlainTextResponse)
def text():
    return "plain"


@app.get("/page", response_class=HTMLResponse)
def page():
    return "<h1>Tea</h1>"


@app.get("/old")
def old():
    return RedirectResponse("/text", status_code=301)


@app.get("/item/{item_id}", responses={404: {"model": Error}})
def item(item_id: int):
    if item_id != 1:
        return JSONResponse({"detail": "no item"}, status_code=404, headers={"X-Reason": "missing"})
    return {"id": 1}


client = TestClient(app)
for url in ["/text", "/page"]:
    response = client.get(url)
    print(response.headers["content-type"], response.text)
response = client.get("/old", follow_redirects=False)
print(response.status_code, response.headers["location"])
response = client.get("/item/2")
print(response.status_code, response.headers["x-reason"], response.json())
print(sorted(app.openapi()["paths"]["/item/{item_id}"]["get"]["responses"]))
```

```text
text/plain; charset=utf-8 plain
text/html; charset=utf-8 <h1>Tea</h1>
301 /text
404 missing {'detail': 'no item'}
['200', '404', '422']
```

- `response_class` sets the content type and the documentation.
- A response object can be returned directly when another status and headers are needed.
- `responses` describes extra statuses in the schema: by default only success and 422 are there.

## One error format

`HTTPException(detail=…)` accepts a dictionary or a list too. For one error shape across the application, exception handlers are registered — module 05 in the [roadmap](../../overview.en.md).

## Typical mistakes

- A `PUT` that silently changes only some fields: `PUT` replaces the whole resource.
- A `204` with a body.
- Different error shapes in different handlers.

## Related materials

- [01 · The first API](../01-first-api/overview.en.md)
- [02 · Parameters and request bodies](../02-parameters-and-bodies/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Body - Updates](https://fastapi.tiangolo.com/tutorial/body-updates/)
- [Custom Response](https://fastapi.tiangolo.com/advanced/custom-response/)
- [Additional Responses in OpenAPI](https://fastapi.tiangolo.com/advanced/additional-responses/)
