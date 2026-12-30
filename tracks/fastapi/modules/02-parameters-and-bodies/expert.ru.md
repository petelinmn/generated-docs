---
title: "02 · Параметры и тело запроса: экспертная теория"
lang: ru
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

# 02 · Параметры и тело запроса: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Модель параметров запроса

Когда фильтров много, их объединяют в модель и объявляют как `Query()`. Настройка `extra="forbid"` отклоняет незнакомые параметры, и опечатка не проходит молча.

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

Так же объявляются модели `Header()` и `Cookie()`.

## Подвох: преобразование типов

По умолчанию Pydantic работает в нестрогом режиме: строки превращаются в числа и булевы значения, лишние поля отбрасываются.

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

- `"yes"` стало `True`, `"5"` стало `5`; в строгом режиме это ошибка.
- Поле `price` молча пропало.
- Заголовок объявлен `x_request_id`, а на проводе это `X-Request-ID`. Заголовок с подчёркиванием не распознаётся (отключается `Header(convert_underscores=False)`).

## Подвох: обязательность и списки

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

- Тип `str | None` без значения по умолчанию всё равно обязателен.
- `list[str]` без `Query()` читается из тела, а не из строки запроса: на `GET` значения теряются без ошибки.

## Справочник: объекты параметров

| Объект | Источник | Особое |
|---|---|---|
| `Path` | путь | всегда обязателен |
| `Query` | строка запроса | `alias`, `deprecated` |
| `Header` | заголовки | `convert_underscores` |
| `Cookie` | cookie | |
| `Body` | JSON | `embed` |
| `Form` | форма | |
| `File` | файл формы | `UploadFile` или `bytes` |

Общие ограничения: `gt`, `ge`, `lt`, `le`, `multiple_of`, `min_length`, `max_length`, `pattern`; для документации — `title`, `description`, `examples`.

## Как читается тело

Тело JSON читается целиком в память и только потом проверяется. Поэтому ограничение размера ставят перед приложением: на прокси или в middleware, читающем поток. Файлы `multipart` разбираются потоково и складываются во временные файлы. Сырой поток доступен через `request.stream()`.

## Вопросы с собеседований

<details>
<summary>Как FastAPI отличает параметр запроса от тела?</summary>


По типу: простые типы — строка запроса, модели Pydantic — тело; путь определяется по имени в шаблоне.


</details>

<details>
<summary>Зачем `Annotated`?</summary>


Чтобы тип остался настоящим типом, а метаданные проверки не подменяли значение по умолчанию. Функцию можно вызывать напрямую.


</details>

<details>
<summary>`str | None` обязателен?</summary>


Да, если нет значения по умолчанию.


</details>

<details>
<summary>Что такое 422 и что внутри?</summary>


Список ошибок: `type`, `loc`, `msg`, `input`.


</details>

<details>
<summary>Чем `UploadFile` лучше `bytes`?</summary>


Не держит большой файл в памяти, даёт имя, тип и файловый объект.


</details>

<details>
<summary>Можно ли принять JSON и файл вместе?</summary>


Только как `multipart`: JSON передают строковым полем формы и разбирают.


</details>

<details>
<summary>Как отклонить лишние поля?</summary>


`model_config = ConfigDict(extra="forbid")`.


</details>

<details>
<summary>Почему в заголовке дефис, а в коде подчёркивание?</summary>


Дефис недопустим в имени Python; FastAPI преобразует автоматически.


</details>

<details>
<summary>Как передать список в строке запроса?</summary>


Повторить имя и объявить `list[str]` с `Query()`.


</details>

<details>
<summary>Какую проверку Pydantic не заменит?</summary>


Проверку по базе (уникальность, права) и ограничение размера тела.


</details>

## Чек-лист code review

- У строк и списков есть ограничения длины, у `limit` — верхняя граница.
- Секреты не в строке запроса.
- Имя и тип загруженного файла не используются без проверки.
- Модели входа не принимают служебные поля (`id`, `is_admin`).
- Размер тела ограничен.

## Связанные материалы

- [01 · Первое API](../01-first-api/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [Query Parameter Models](https://fastapi.tiangolo.com/tutorial/query-param-models/)
- [Parameters reference](https://fastapi.tiangolo.com/reference/parameters/)
- [Pydantic: strict mode](https://docs.pydantic.dev/latest/concepts/strict_mode/)
