---
title: "03 · Модели и ответы: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 03-pydantic-models
part: 1
tags: [fastapi, response-model, status-codes, pydantic, error-handling]
versions: "FastAPI 0.170; Pydantic 2; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Модели и ответы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-parameters-and-bodies/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

«Лавка чая» регистрирует покупателей. В базе у покупателя есть хеш пароля, и он не должен попасть в ответ. К концу модуля читатель умеет:

- разделять входную и выходную модели;
- выбирать код ответа;
- сообщать об ошибках;
- не отдавать лишнего.

## Модель: два окна

У сервиса два окна: в одно принимают, из другого выдают. На каждом свой перечень разрешённого. **Входная модель** (`UserIn`) содержит пароль, **выходная** (`UserOut`) — нет. Сколько бы полей ни было у записи внутри, наружу пройдут только описанные в выходной.

```mermaid
flowchart LR
  A["JSON"] -->|"UserIn"| H["handler"] --> D[("storage: password_hash")]
  D --> H -->|"UserOut filter"| B["JSON without secrets"]
```

## Регистрация

```python
from fastapi import FastAPI, HTTPException
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class UserIn(BaseModel):
    email: str
    password: str


class UserOut(BaseModel):
    id: int
    email: str


USERS: dict[int, dict] = {}


@app.post("/users", response_model=UserOut, status_code=201)
def register(user: UserIn):
    if any(u["email"] == user.email for u in USERS.values()):
        raise HTTPException(409, "Email already registered")
    record = {"id": len(USERS) + 1, "email": user.email, "password_hash": "x" * 8}
    USERS[record["id"]] = record
    return record  # contains password_hash


@app.get("/users/{user_id}", response_model=UserOut)
def get_user(user_id: int):
    if user_id not in USERS:
        raise HTTPException(404, "User not found")
    return USERS[user_id]


client = TestClient(app)
body = {"email": "ann@example.com", "password": "secret"}
for response in [client.post("/users", json=body), client.post("/users", json=body),
                 client.get("/users/1"), client.get("/users/9")]:
    print(response.status_code, response.json())
```

```text
201 {'id': 1, 'email': 'ann@example.com'}
409 {'detail': 'Email already registered'}
200 {'id': 1, 'email': 'ann@example.com'}
404 {'detail': 'User not found'}
```

Разбор:

- `response_model=UserOut` отфильтровал `password_hash`, хотя функция его вернула.
- `status_code=201` — ресурс создан.
- Повторная регистрация: `HTTPException(409)` — конфликт с текущим состоянием.
- Несуществующий пользователь: 404.

`HTTPException` именно **выбрасывают** (`raise`): выполнение обработчика прекращается, а клиент получает `{"detail": …}`.

## Коды ответов

| Код | Когда |
|---|---|
| 200 | успех с телом |
| 201 | создан ресурс |
| 204 | успех без тела |
| 400 | неверный запрос по смыслу |
| 401 | не известно, кто вы |
| 403 | известно, но нельзя |
| 404 | нет ресурса |
| 409 | конфликт, дубликат |
| 422 | значения не прошли проверку |
| 500 | ошибка сервера |

## Ответ тоже проверяется

Вместо `response_model` можно указать тип результата функции: `def get(...) -> UserOut`. Если функция вернула данные, не подходящие под модель, это ошибка сервера, а не клиента.

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel

app = FastAPI()


class Product(BaseModel):
    id: int
    price: int


@app.get("/broken")
def broken() -> Product:
    return {"id": 1, "price": "unknown"}


client = TestClient(app, raise_server_exceptions=False)
response = client.get("/broken")
print(response.status_code, response.text)
```

```text
500 Internal Server Error
```

Клиент получает 500 без подробностей, а в журнале сервера — `ResponseValidationError` с причиной. Так неверные данные не расходятся по клиентам.

## Когда использовать

**Подходит:** выходные модели — в любом API, которым пользуется кто-то кроме автора.

**Не подходит:** потоковые и файловые ответы — там модель не применяется.

| Способ описать ответ | Когда |
|---|---|
| `-> Model` | функция возвращает ровно эту модель или подкласс |
| `response_model=Model` | функция возвращает словарь или объект ORM |
| `Response` | HTML, файл, свои заголовки |

## Попробуйте сами

<details>
<summary>Что вернётся, если убрать `response_model` у `get_user`?</summary>


Весь словарь вместе с `password_hash`.


</details>

<details>
<summary>Что будет, если написать `return HTTPException(404)` вместо `raise`?</summary>


Обработчик вернёт объект исключения как обычное значение; с `response_model=UserOut` это ошибка проверки ответа и 500.


</details>

## Ошибки новичка

- ❌ Одна модель для входа, хранения и выхода → ✅ отдельные.
- ❌ 200 с `{"error": …}` → ✅ код 4xx.
- ❌ `return` вместо `raise` → ✅ `raise HTTPException`.
- ❌ Текст внутренней ошибки в `detail` → ✅ общее сообщение, детали в журнал.

## Итоги

- Выходная модель — белый список полей.
- Код ответа — часть контракта.
- `HTTPException` прерывает обработчик.
- Несоответствие ответа модели — 500.

**Дальше:** общая логика (пользователь, сессия базы) повторяется в обработчиках. Это задача зависимостей — модуль 04 в [дорожной карте](../../overview.ru.md).

## Связанные материалы

- [01 · Первое API](../01-first-api/overview.ru.md)
- [02 · Параметры и тело запроса](../02-parameters-and-bodies/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [Response Model](https://fastapi.tiangolo.com/tutorial/response-model/)
- [Response Status Code](https://fastapi.tiangolo.com/tutorial/response-status-code/)
- [Handling Errors](https://fastapi.tiangolo.com/tutorial/handling-errors/)
