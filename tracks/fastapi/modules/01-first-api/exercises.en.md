---
title: "Exercises: 01 · The first API"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Exercises: 01 · The first API

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Service health

**Task:** add `GET /health` answering `{"status": "ok"}` and absent from the documentation.

<details>
<summary>Hint</summary>


The `include_in_schema` decorator parameter.


</details>

<details>
<summary>Solution</summary>


```python
@app.get("/health", include_in_schema=False)
def health():
    return {"status": "ok"}
```


</details>

## 2. Deleting a product

**Task:** `DELETE /products/{product_id}`: 204 on success, 404 for a missing one.

**Expected result:** the first call gives 204, the second 404.

<details>
<summary>Hint</summary>


`dict.pop` and `HTTPException`.


</details>

<details>
<summary>Solution</summary>


```python
from fastapi import FastAPI, HTTPException, Response
from fastapi.testclient import TestClient

app = FastAPI()
PRODUCTS = {1: "Sencha"}


@app.delete("/products/{product_id}", status_code=204)
def delete_product(product_id: int):
    if PRODUCTS.pop(product_id, None) is None:
        raise HTTPException(404, "Product not found")
    return Response(status_code=204)


client = TestClient(app)
print(client.delete("/products/1").status_code)
response = client.delete("/products/1")
print(response.status_code, response.json())
```

```text
204
404 {'detail': 'Product not found'}
```


</details>

## 3. Search

**Task:** `GET /products/search?q=…` returns products whose name contains the substring. The route must not conflict with `/products/{product_id}`.

<details>
<summary>Hint</summary>


Declaration order.


</details>

<details>
<summary>Solution</summary>


```python
# declare BEFORE /products/{product_id}
@app.get("/products/search")
def search(q: str):
    return [name for name in PRODUCTS.values() if q.lower() in name.lower()]
```


</details>

## 4. A cheap HEAD

**Task:** `HEAD /products` must return the `X-Total-Count` header without building the list.

<details>
<summary>Hint</summary>


A separate `app.head` handler and a `Response` object.


</details>

<details>
<summary>Solution</summary>


```python
from fastapi import Response


@app.head("/products")
def count_products():
    return Response(headers={"X-Total-Count": str(len(PRODUCTS))})
```


</details>
