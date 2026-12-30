---
title: "03 · Модели и ответы"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 03-pydantic-models
part: 1
levels: [1, 2, 3, 4]
tags: [fastapi, response-model, status-codes, pydantic, error-handling]
versions: "FastAPI 0.170; Pydantic 2; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 03 · Модели и ответы

🌐 **Русский** · [English](overview.en.md)

> Входная модель описывает, что можно прислать, выходная — что можно увидеть. Разные модели не дают служебным полям утечь наружу.

## Коротко

Модуль про ответы: `response_model`, коды состояния, `HTTPException`, частичное обновление и проверка того, что сервис отдаёт.

## Ключевые идеи

- Для входа и выхода нужны разные модели.
- `response_model` (или аннотация результата) фильтрует и проверяет ответ.
- Код ответа выражает итог: 201, 204, 404, 409.
- `HTTPException` прерывает обработчик с нужным кодом.
- `exclude_unset` отличает «не прислали» от «прислали `null`».

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| обычный JSON-ответ | аннотация результата или `response_model` |
| файл, HTML, перенаправление | класс ответа |
| полный контроль над телом | вернуть `Response`, модель при этом не применяется |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | входная и выходная модели, `response_model`, статусы, `HTTPException` |
| [2. Продвинутая теория](advanced.ru.md) | частичное обновление, исключение полей, классы ответов, `responses` |
| [3. Экспертная теория](expert.ru.md) | конвейер сериализации, справочник, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 03-pydantic-models level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 03-pydantic-models level 6` |

## Связанные материалы

- [01 · Первое API](../01-first-api/overview.ru.md)
- [02 · Параметры и тело запроса](../02-parameters-and-bodies/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
