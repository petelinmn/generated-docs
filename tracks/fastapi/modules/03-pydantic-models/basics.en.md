---
title: "03 · Models and responses: basics"
lang: en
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

# 03 · Models and responses: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-parameters-and-bodies/basics.en.md) · **Time:** ~1.5 h

## What this module is about

"Tea Stall" registers customers. In the database a customer has a password hash, and it must not get into a response. By the end of the module the reader can:

- separate input and output models;
- choose a status code;
- report errors;
- return nothing extra.

## Model: two windows

A service has two windows: one accepts, the other hands out. Each has its own list of what is allowed. The **input model** (`UserIn`) contains the password, the **output model** (`UserOut`) does not. However many fields a record has inside, only those described in the output model get out.

```mermaid
flowchart LR
  A["JSON"] -->|"UserIn"| H["handler"] --> D[("storage: password_hash")]
  D --> H -->|"UserOut filter"| B["JSON without secrets"]
```

## Registration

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

Walkthrough:

- `response_model=UserOut` filtered out `password_hash` although the function returned it.
- `status_code=201` — a resource was created.
- A second registration: `HTTPException(409)`, a conflict with the current state.
- A missing user: 404.

`HTTPException` is **raised**: the handler stops and the client gets `{"detail": …}`.

## Status codes

| Code | When |
|---|---|
| 200 | success with a body |
| 201 | a resource was created |
| 204 | success without a body |
| 400 | a request that makes no sense |
| 401 | we do not know who you are |
| 403 | we know, but it is not allowed |
| 404 | no such resource |
| 409 | conflict, duplicate |
| 422 | values failed validation |
| 500 | server error |

## The response is validated too

Instead of `response_model` you can annotate the function result: `def get(...) -> UserOut`. If the function returns data that do not fit the model, it is a server error, not a client one.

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

The client gets 500 with no details, and the server log has a `ResponseValidationError` with the reason. Bad data do not spread to clients that way.

## When to use

**Fits:** output models in any API used by anyone other than its author.

**Does not fit:** streaming and file responses — a model is not applied there.

| Way to describe the response | When |
|---|---|
| `-> Model` | the function returns exactly this model or a subclass |
| `response_model=Model` | the function returns a dictionary or an ORM object |
| `Response` | HTML, a file, custom headers |

## Try it yourself

<details>
<summary>What is returned if `response_model` is removed from `get_user`?</summary>


The whole dictionary including `password_hash`.


</details>

<details>
<summary>What happens with `return HTTPException(404)` instead of `raise`?</summary>


The handler returns the exception object as an ordinary value; with `response_model=UserOut` that is a response validation error and 500.


</details>

## Beginner mistakes

- ❌ One model for input, storage and output → ✅ separate ones.
- ❌ 200 with `{"error": …}` → ✅ a 4xx code.
- ❌ `return` instead of `raise` → ✅ `raise HTTPException`.
- ❌ Internal error text in `detail` → ✅ a general message, details in the log.

## Summary

- The output model is an allow-list of fields.
- The status code is part of the contract.
- `HTTPException` interrupts the handler.
- A response that does not fit the model is 500.

**Next:** shared logic (user, database session) repeats across handlers. That is what dependencies are for — module 04 in the [roadmap](../../overview.en.md).

## Related materials

- [01 · The first API](../01-first-api/overview.en.md)
- [02 · Parameters and request bodies](../02-parameters-and-bodies/overview.en.md)
- [Pydantic](../../../python/libraries/pydantic/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Response Model](https://fastapi.tiangolo.com/tutorial/response-model/)
- [Response Status Code](https://fastapi.tiangolo.com/tutorial/response-status-code/)
- [Handling Errors](https://fastapi.tiangolo.com/tutorial/handling-errors/)
