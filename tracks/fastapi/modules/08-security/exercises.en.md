---
title: "Exercises: 08 · Authentication and authorization"
lang: en
track: fastapi
kind: module
doc: exercises
slug: 08-security
part: 2
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · Authentication and authorization

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Only for sellers

**Task:** make a dependency `require_role("seller")`.

<details>
<summary>Hint</summary>


A function returning a dependency function.


</details>

<details>
<summary>Solution</summary>


```python
def require_role(role: str):
    def check(user: User) -> str:
        if USERS[user]["role"] != role:
            raise HTTPException(403, "not allowed")
        return user

    return check


@app.post("/teas", dependencies=[Depends(require_role("seller"))])
def create(): ...
```

The role is taken from the storage and not from the token: a role taken away stops working at once.


</details>

## 2. A key for a server

**Task:** a partner calls the API with a key in the header `X-Api-Key`. Only a hash is stored in the database.

<details>
<summary>Solution</summary>


```python
api_key = APIKeyHeader(name="X-Api-Key")


def partner(key: Annotated[str, Depends(api_key)]) -> str:
    name = PARTNERS.get(hashlib.sha256(key.encode()).hexdigest())
    if name is None:
        raise HTTPException(401, "unknown key")
    return name
```

A key is created with `secrets.token_urlsafe(32)` and shown once.


</details>

## 3. Logging out everywhere

**Task:** the button "log out on all devices" must cancel the issued JWTs too.

<details>
<summary>Solution</summary>


`token_version` is kept in the user's table and put into the token as `ver`. They are compared at the check, the button increases the number and removes the refresh tokens. The price is reading the user at every request; it can be cached for a few seconds.


</details>
