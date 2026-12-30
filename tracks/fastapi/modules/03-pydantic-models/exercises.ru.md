---
title: "Упражнения: 03 · Модели и ответы"
lang: ru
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

# Упражнения: 03 · Модели и ответы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Без секрета

**Задача:** модели `CardIn` (номер, владелец) и `CardOut` (владелец и последние четыре цифры).

<details>
<summary>Подсказка</summary>


Вычислите `last4` в обработчике.


</details>

<details>
<summary>Решение</summary>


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

## 2. Создать или заменить

**Задача:** `PUT /products/{sku}`: 201, если товара не было, 200 при замене.

<details>
<summary>Подсказка</summary>


Параметр `response: Response`.


</details>

<details>
<summary>Решение</summary>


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

## 3. Частичное обновление с проверкой

**Задача:** в примере `PATCH` сделайте так, чтобы `{"name": null}` давал 422.

<details>
<summary>Подсказка</summary>


`Product.model_validate` на объединённых данных и перехват `ValidationError`.


</details>

<details>
<summary>Решение</summary>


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

## 4. Описать ошибки в схеме

**Задача:** добавьте для `GET /users/{user_id}` описание кода 404 с моделью ошибки.

<details>
<summary>Подсказка</summary>


Параметр `responses`.


</details>

<details>
<summary>Решение</summary>


```python
class Error(BaseModel):
    detail: str


@app.get("/users/{user_id}", response_model=UserOut, responses={404: {"model": Error}})
def get_user(user_id: int):
    ...
```


</details>
