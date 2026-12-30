---
title: "03 · Models and responses"
lang: en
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

# 03 · Models and responses

🌐 [Русский](overview.ru.md) · **English**

> The input model describes what may be sent, the output model what may be seen. Separate models keep service fields from leaking out.

## In short

The module is about responses: `response_model`, status codes, `HTTPException`, partial updates and checking what the service returns.

## Key ideas

- Input and output need different models.
- `response_model` (or the return annotation) filters and validates the response.
- The status code expresses the outcome: 201, 204, 404, 409.
- `HTTPException` interrupts a handler with the required code.
- `exclude_unset` tells "not sent" from "sent as `null`".

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| an ordinary JSON response | return annotation or `response_model` |
| a file, HTML, a redirect | a response class |
| full control over the body | return a `Response`; the model is not applied then |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | input and output models, `response_model`, statuses, `HTTPException` |
| [2. Advanced](advanced.en.md) | partial updates, field exclusion, response classes, `responses` |
| [3. Expert](expert.en.md) | serialization pipeline, reference, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 03-pydantic-models level 5` |
| 6. Tests | not created yet — `/learn fastapi 03-pydantic-models level 6` |

## Related materials

- [01 · The first API](../01-first-api/overview.en.md)
- [02 · Parameters and request bodies](../02-parameters-and-bodies/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)
