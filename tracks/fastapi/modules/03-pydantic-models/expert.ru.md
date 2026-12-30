---
title: "03 · Модели и ответы: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 03-pydantic-models
part: 1
tags: [fastapi, response-model, status-codes, pydantic, error-handling]
versions: "FastAPI 0.170; Pydantic 2; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Модели и ответы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Конвейер ответа

```mermaid
flowchart LR
  R["return value"] --> C{"Response?"}
  C -->|yes| O["sent as is"]
  C -->|no| V["validate against response model"] --> S["serialize to JSON"] --> O
```

## Подвох: Response обходит модель

```python
from fastapi import FastAPI
from fastapi.responses import JSONResponse
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class UserOut(BaseModel):
    email: str


RECORD = {"email": "ann@example.com", "password_hash": "x1"}


@app.get("/filtered", response_model=UserOut)
def filtered():
    return RECORD


@app.get("/direct", response_model=UserOut)
def direct():
    return JSONResponse(RECORD)  # a Response object is returned as is


client = TestClient(app)
print(client.get("/filtered").json())
print(client.get("/direct").json())
```

```text
{'email': 'ann@example.com'}
{'email': 'ann@example.com', 'password_hash': 'x1'}
```

Секрет утёк во втором случае: объект ответа не проверяется и не фильтруется. То же с `RedirectResponse`, `StreamingResponse`, `FileResponse`.

## Подкласс и вычисляемые поля

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel, computed_field

app = FastAPI()


class UserOut(BaseModel):
    email: str

    @computed_field
    @property
    def domain(self) -> str:
        return self.email.split("@")[1]


class UserInDB(UserOut):
    password_hash: str


@app.get("/user")
def user() -> UserOut:
    return UserInDB(email="ann@example.com", password_hash="x1")


print(TestClient(app).get("/user").json())
```

```text
{'email': 'ann@example.com', 'domain': 'example.com'}
```

Поле подкласса отфильтровано: сериализуется объявленный тип. `computed_field` попадает в ответ и в схему.

## Объекты ORM и псевдонимы

```python
from dataclasses import dataclass

from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel, ConfigDict, Field

app = FastAPI()


@dataclass
class Row:  # stands for an ORM object
    id: int
    title: str
    secret: str


class ProductOut(BaseModel):
    model_config = ConfigDict(from_attributes=True)

    id: int
    name: str = Field(validation_alias="title", serialization_alias="productName")


@app.get("/product", response_model=ProductOut)
def product():
    return Row(1, "Sencha", "s3cr3t")


print(TestClient(app).get("/product").json())
```

```text
{'id': 1, 'productName': 'Sencha'}
```

- `from_attributes=True` читает атрибуты объекта, а не ключи словаря.
- `validation_alias` — откуда читать, `serialization_alias` — как назвать на выходе.
- Атрибут `secret` не перенесён.

Если атрибут объекта ORM — ленивая связь, сериализация выполнит запрос; в асинхронной сессии это ошибка (трек SQLAlchemy в [дорожной карте](../../../sqlalchemy/overview.ru.md)).

## Справочник: параметры ответа

| Параметр декоратора | Действие |
|---|---|
| `response_model` | модель ответа; `None` отключает вывод из аннотации |
| `response_model_include`, `response_model_exclude` | выборочные поля |
| `response_model_exclude_unset` | только явно заданные |
| `response_model_exclude_defaults`, `response_model_exclude_none` | убрать значения по умолчанию или `null` |
| `response_model_by_alias` | имена по псевдонимам, по умолчанию да |
| `status_code` | код успеха |
| `response_class` | класс ответа |
| `responses` | дополнительные коды в схеме |

`include` и `exclude` не меняют схему OpenAPI: надёжнее отдельная модель.

## Вопросы с собеседований

<details>
<summary>Зачем разные модели входа и выхода?</summary>


Чтобы клиент не мог задать служебные поля и не увидел секретные.


</details>

<details>
<summary>Что происходит, если ответ не соответствует модели?</summary>


`ResponseValidationError`, клиенту 500.


</details>

<details>
<summary>Аннотация результата или `response_model`?</summary>


Аннотация проще и проверяется статическим анализом; `response_model` нужен, когда возвращается другой тип.


</details>

<details>
<summary>Фильтрует ли модель возвращённый `JSONResponse`?</summary>


Нет.


</details>

<details>
<summary>Как отличить непереданное поле от `null`?</summary>


`model_dump(exclude_unset=True)` или `model_fields_set`.


</details>

<details>
<summary>`PUT` или `PATCH`?</summary>


`PUT` заменяет представление целиком и идемпотентен, `PATCH` меняет часть.


</details>

<details>
<summary>401 или 403?</summary>


401 — нет действительных учётных данных, 403 — они есть, но прав не хватает.


</details>

<details>
<summary>Как вернуть 201 только при создании?</summary>


Параметр `response: Response` и присвоение `response.status_code`.


</details>

<details>
<summary>Как добавить вычисляемое поле в ответ?</summary>


`computed_field`.


</details>

<details>
<summary>Что делает `from_attributes`?</summary>


Разрешает строить модель из атрибутов объекта.


</details>

## Чек-лист code review

- У обработчика есть выходная модель.
- Напрямую возвращаемый `Response` не содержит лишних данных.
- Коды ответов отражают исход.
- В `detail` нет внутренних подробностей.
- `PATCH` использует `exclude_unset`.

## Связанные материалы

- [01 · Первое API](../01-first-api/overview.ru.md)
- [02 · Параметры и тело запроса](../02-parameters-and-bodies/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [Return Type and response_model](https://fastapi.tiangolo.com/tutorial/response-model/)
- [Response - Change Status Code](https://fastapi.tiangolo.com/advanced/response-change-status-code/)
- [Pydantic: serialization](https://docs.pydantic.dev/latest/concepts/serialization/)
