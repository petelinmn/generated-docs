---
title: "02 · Параметры и тело запроса: продвинутая теория"
lang: ru
track: fastapi
kind: module
doc: advanced
slug: 02-parameters-and-bodies
part: 1
tags: [fastapi, query-parameters, request-body, forms, file-upload]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 02 · Параметры и тело запроса: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## Ограничения и псевдонимы

Правила задают объектами `Query`, `Path` и другими внутри `Annotated`: тип остаётся типом Python, а настройка лежит рядом.

```python
from typing import Annotated

from fastapi import FastAPI, Path, Query
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/products/{product_id}")
def products(
    product_id: Annotated[int, Path(ge=1)],
    q: Annotated[str | None, Query(min_length=2, max_length=20)] = None,
    tag: Annotated[list[str], Query()] = [],
    size: Annotated[int, Query(alias="page-size", le=100)] = 20,
):
    return {"id": product_id, "q": q, "tag": tag, "size": size}


client = TestClient(app)
print(client.get("/products/1?tag=green&tag=japan&page-size=50").json())
for url in ["/products/0", "/products/1?q=a", "/products/1?page-size=500"]:
    error = client.get(url).json()["detail"][0]
    print(url, "->", error["loc"], error["msg"])
print(client.get("/products/1?size=50").json()["size"])
```

```text
{'id': 1, 'q': None, 'tag': ['green', 'japan'], 'size': 50}
/products/0 -> ['path', 'product_id'] Input should be greater than or equal to 1
/products/1?q=a -> ['query', 'q'] String should have at least 2 characters
/products/1?page-size=500 -> ['query', 'page-size'] Input should be less than or equal to 100
20
```

- `ge`, `le`, `gt`, `lt` — числовые границы; `min_length`, `max_length`, `pattern` — для строк.
- Список из строки запроса объявляют через `Query()`, значения повторяют: `?tag=a&tag=b`.
- `alias` задаёт имя на проводе. Имя аргумента (`size`) после этого не принимается: последний запрос вернул значение по умолчанию.

## Формы, файлы и cookie

HTML-формы и загрузка файлов используют `application/x-www-form-urlencoded` и `multipart/form-data`. Для их разбора нужен пакет `python-multipart`.

```python
from typing import Annotated

from fastapi import Cookie, FastAPI, File, Form, UploadFile
from fastapi.testclient import TestClient

app = FastAPI()


@app.post("/login")
def login(username: Annotated[str, Form()], password: Annotated[str, Form()]):
    return {"user": username, "length": len(password)}


@app.post("/products/{product_id}/photo")
def upload(product_id: int, title: Annotated[str, Form()], photo: Annotated[UploadFile, File()]):
    content = photo.file.read()
    return {"file": photo.filename, "type": photo.content_type, "size": len(content), "title": title}


@app.get("/me")
def me(session: Annotated[str | None, Cookie()] = None):
    return {"session": session}


client = TestClient(app)
print(client.post("/login", data={"username": "ann", "password": "secret"}).json())
print(client.post("/login", json={"username": "ann", "password": "secret"}).status_code)
print(client.post("/products/1/photo", data={"title": "Pack"},
                  files={"photo": ("sencha.png", b"\x89PNG-data", "image/png")}).json())
client.cookies.set("session", "abc123")
print(client.get("/me").json())
```

```text
{'user': 'ann', 'length': 6}
422
{'file': 'sencha.png', 'type': 'image/png', 'size': 9, 'title': 'Pack'}
{'session': 'abc123'}
```

- JSON на обработчик формы — 422: это другой формат тела.
- `UploadFile` держит небольшой файл в памяти, большой — во временном файле; `bytes` читает всё в память целиком.
- Имя файла и `content_type` присылает клиент, доверять им нельзя.
- В одном обработчике нельзя одновременно принимать JSON-тело и форму.

## Несколько тел и embed

```python
from typing import Annotated

from fastapi import Body, FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Item(BaseModel):
    name: str


class Buyer(BaseModel):
    email: str


@app.post("/one")
def one(item: Item):
    return item


@app.post("/embedded")
def embedded(item: Annotated[Item, Body(embed=True)]):
    return item


@app.post("/two")
def two(item: Item, buyer: Buyer, quantity: Annotated[int, Body()]):
    return [item.name, buyer.email, quantity]


client = TestClient(app)
print(client.post("/one", json={"name": "Sencha"}).status_code)
print(client.post("/embedded", json={"name": "Sencha"}).status_code)
print(client.post("/embedded", json={"item": {"name": "Sencha"}}).status_code)
print(client.post("/two", json={"item": {"name": "Sencha"}, "buyer": {"email": "a@b.c"}, "quantity": 2}).json())
```

```text
200
422
200
['Sencha', 'a@b.c', 2]
```

Одна модель читается из корня JSON. Как только объектов в теле два или задан `embed=True`, каждый лежит под своим именем.

## Типичные ошибки

- Нет ограничения на размер загружаемого файла — ставят лимит на прокси и проверяют при чтении.
- `limit` без верхней границы: клиент запросит миллион строк.
- Путь к файлу из `photo.filename` — дыра обхода каталогов; имя генерируют сами.

## Связанные материалы

- [01 · Первое API](../01-first-api/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Query Parameters and String Validations](https://fastapi.tiangolo.com/tutorial/query-params-str-validations/)
- [Request Files](https://fastapi.tiangolo.com/tutorial/request-files/)
- [Body - Multiple Parameters](https://fastapi.tiangolo.com/tutorial/body-multiple-params/)
