---
title: "Exercises: 03 · Models and responses"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 03-pydantic-models
part: 1
tags: [fastapi, response-model, status-codes, pydantic, error-handling]
versions: "FastAPI 0.170; Pydantic 2; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 03 · Models and responses

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Without the secret

**Task:** models `CardIn` (number, owner) and `CardOut` (owner and the last four digits).

<details>
<summary>Hint</summary>


Compute `last4` in the handler.


</details>

<details>
<summary>Solution</summary>


```python
class CardIn(BaseModel):
    number: str
    owner: str


class CardOut(BaseModel):
    owner: str
    last4: str


@app.post("/cards", status_code=201)
def add_card(card: CardIn) -> CardOut:
    return CardOut(owner=card.owner, last4=card.number[-4:])
```


</details>

## 2. Create or replace

**Task:** `PUT /products/{sku}`: 201 if the product did not exist, 200 on replacement.

<details>
<summary>Hint</summary>


A `response: Response` parameter.


</details>

<details>
<summary>Solution</summary>


```python
from fastapi import FastAPI, HTTPException, Response
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Product(BaseModel):
    name: str


DB: dict[str, Product] = {}


@app.put("/products/{sku}", response_model=Product)
def put_product(sku: str, product: Product, response: Response):
    if sku not in DB:
        response.status_code = 201
    DB[sku] = product
    return product


client = TestClient(app)
for name in ["Sencha", "Sencha Premium"]:
    result = client.put("/products/TE-1", json={"name": name})
    print(result.status_code, result.json())
```

```text
201 {'name': 'Sencha'}
200 {'name': 'Sencha Premium'}
```


</details>

## 3. A validated partial update

**Task:** in the `PATCH` example make `{"name": null}` give 422.

<details>
<summary>Hint</summary>


`Product.model_validate` on the merged data and catching `ValidationError`.


</details>

<details>
<summary>Solution</summary>


```python
from fastapi import HTTPException
from pydantic import ValidationError

merged = DB[product_id].model_dump() | changes.model_dump(exclude_unset=True)
try:
    DB[product_id] = Product.model_validate(merged)
except ValidationError:
    raise HTTPException(422, "Invalid product after update")
```


</details>

## 4. Errors in the schema

**Task:** add to `GET /users/{user_id}` a description of the 404 status with an error model.

<details>
<summary>Hint</summary>


The `responses` parameter.


</details>

<details>
<summary>Solution</summary>


```python
class Error(BaseModel):
    detail: str


@app.get("/users/{user_id}", response_model=UserOut, responses={404: {"model": Error}})
def get_user(user_id: int):
    ...
```


</details>
