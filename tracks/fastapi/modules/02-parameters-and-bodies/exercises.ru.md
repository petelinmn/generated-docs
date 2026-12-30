---
title: "Упражнения: 02 · Параметры и тело запроса"
lang: ru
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

# Упражнения: 02 · Параметры и тело запроса

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Заказы пользователя

**Задача:** `GET /users/{user_id}/orders` с фильтром `status` (`new` или `paid`) и `limit` от 1 до 50.

**Ожидаемый результат:** неверные значения дают 422.

<details>
<summary>Подсказка</summary>


`Literal`, `Path(ge=1)`, `Query(ge=1, le=50)`.


</details>

<details>
<summary>Решение</summary>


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

## 2. Модель заказа

**Задача:** тело с `email` и списком позиций (`product_id`, `quantity` больше 0); пустой список запрещён.

<details>
<summary>Подсказка</summary>


Вложенная модель и `Field(min_length=1)`.


</details>

<details>
<summary>Решение</summary>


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

## 3. Загрузка с лимитом

**Задача:** принимать файл не больше 1 МБ, иначе 413.

<details>
<summary>Подсказка</summary>


Читайте из `photo.file` на один байт больше лимита.


</details>

<details>
<summary>Решение</summary>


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

Проверка защищает обработчик; общий лимит тела всё равно ставят на прокси.


</details>

## 4. Строгие фильтры

**Задача:** перенесите фильтры из упражнения 1 в модель, отклоняющую незнакомые параметры.

<details>
<summary>Подсказка</summary>


`ConfigDict(extra="forbid")` и `Annotated[Filters, Query()]`.


</details>

<details>
<summary>Решение</summary>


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
