---
title: "Exercises: 02 · Parameters and request bodies"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 02-parameters-and-bodies
part: 1
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 02 · Parameters and request bodies

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A user's orders

**Task:** `GET /users/{user_id}/orders` with a `status` filter (`new` or `paid`) and `limit` from 1 to 50.

**Expected result:** invalid values give 422.

<details>
<summary>Hint</summary>


`Literal`, `Path(ge=1)`, `Query(ge=1, le=50)`.


</details>

<details>
<summary>Solution</summary>


```python
from typing import Annotated, Literal

from fastapi import FastAPI, Path, Query
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/users/{user_id}/orders")
def orders(
    user_id: Annotated[int, Path(ge=1)],
    status: Literal["new", "paid"] | None = None,
    limit: Annotated[int, Query(ge=1, le=50)] = 10,
):
    return {"user": user_id, "status": status, "limit": limit}


client = TestClient(app)
print(client.get("/users/7/orders?status=paid").json())
for url in ["/users/0/orders", "/users/7/orders?status=lost", "/users/7/orders?limit=100"]:
    print(client.get(url).status_code)
```

```text
{'user': 7, 'status': 'paid', 'limit': 10}
422
422
422
```


</details>

## 2. An order model

**Task:** a body with `email` and a list of lines (`product_id`, `quantity` above 0); an empty list is forbidden.

<details>
<summary>Hint</summary>


A nested model and `Field(min_length=1)`.


</details>

<details>
<summary>Solution</summary>


```python
from pydantic import BaseModel, Field


class Line(BaseModel):
    product_id: int
    quantity: int = Field(gt=0)


class OrderIn(BaseModel):
    email: str
    lines: list[Line] = Field(min_length=1)


@app.post("/orders", status_code=201)
def create_order(order: OrderIn):
    return order
```


</details>

## 3. An upload with a limit

**Task:** accept a file of at most 1 MB, otherwise 413.

<details>
<summary>Hint</summary>


Read one byte more than the limit from `photo.file`.


</details>

<details>
<summary>Solution</summary>


```python
from fastapi import HTTPException

LIMIT = 1024 * 1024


@app.post("/photo")
def upload(photo: UploadFile):
    data = photo.file.read(LIMIT + 1)
    if len(data) > LIMIT:
        raise HTTPException(413, "File too large")
    return {"size": len(data)}
```

The check protects the handler; an overall body limit is still set on the proxy.


</details>

## 4. Strict filters

**Task:** move the filters of exercise 1 into a model that rejects unknown parameters.

<details>
<summary>Hint</summary>


`ConfigDict(extra="forbid")` and `Annotated[Filters, Query()]`.


</details>

<details>
<summary>Solution</summary>


```python
class Filters(BaseModel):
    model_config = ConfigDict(extra="forbid")

    status: Literal["new", "paid"] | None = None
    limit: int = Field(10, ge=1, le=50)


@app.get("/users/{user_id}/orders")
def orders(user_id: int, filters: Annotated[Filters, Query()]):
    return filters
```


</details>
