---
title: "03 · Модели и ответы: продвинутая теория"
lang: ru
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

# 03 · Модели и ответы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Частичное обновление

`PATCH` меняет только присланные поля. Отличить «поле не прислали» от «прислали `null`» позволяет `model_dump(exclude_unset=True)`.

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

- Первый запрос изменил только цену.
- Второй явно обнулил `note`.
- `response_model_exclude_none=True` убирает из ответа поля со значением `null`.
- `model_copy(update=…)` не проверяет значения: `{"name": null}` записал бы `None` в обязательное поле. Для таких полей добавляют валидатор или проверяют результат через `Product.model_validate`.

## Классы ответов и свои заголовки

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

- `response_class` задаёт тип содержимого и документацию.
- Объект ответа можно вернуть напрямую, когда нужен другой код и заголовки.
- `responses` описывает в схеме дополнительные коды: по умолчанию там только успех и 422.

## Единый формат ошибок

`HTTPException(detail=…)` принимает и словарь, и список. Для единого вида ошибок всего приложения регистрируют обработчики исключений — модуль 05 в [дорожной карте](../../overview.ru.md).

## Типичные ошибки

- `PUT`, который молча меняет только часть полей: `PUT` заменяет ресурс целиком.
- `204` с телом.
- Разные формы ошибки в разных обработчиках.

## Связанные материалы

- [01 · Первое API](../01-first-api/overview.ru.md)
- [02 · Параметры и тело запроса](../02-parameters-and-bodies/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [Body - Updates](https://fastapi.tiangolo.com/tutorial/body-updates/)
- [Custom Response](https://fastapi.tiangolo.com/advanced/custom-response/)
- [Additional Responses in OpenAPI](https://fastapi.tiangolo.com/advanced/additional-responses/)
