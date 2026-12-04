---
title: "Упражнения: Аутентификация в FastAPI"
lang: ru
track: python
kind: recipe
doc: exercises
slug: fastapi-auth
part: 2
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-04
---

# Упражнения: Аутентификация в FastAPI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Хэш и проверка

**Задача:** захэшируйте пароль, проверьте верный и неверный, убедитесь, что два хэша одного пароля различаются.

**Ожидаемый результат:** `True False True`.

<details><summary>Подсказка</summary>

`PasswordHash.recommended()`.

</details>

<details><summary>Решение</summary>

```python
from pwdlib import PasswordHash

ph = PasswordHash.recommended()
h1, h2 = ph.hash("pw"), ph.hash("pw")
print(ph.verify("pw", h1), ph.verify("no", h1), h1 != h2)
```

```text
True False True
```

</details>

## 2. 🟡 Токен с аудиторией

**Задача:** выпустите токен с `iss`, `aud` и `exp`; покажите, что декодирование без `audience` падает, а с верной — проходит, и что для другой аудитории токен отвергается.

**Ожидаемый результат:** `InvalidAudienceError`, `ann`, `InvalidAudienceError`.

<details><summary>Подсказка</summary>

`jwt.decode(..., audience="...", issuer="...")`.

</details>

<details><summary>Решение</summary>

```python
import datetime as dt

import jwt

KEY = "k" * 32
token = jwt.encode({"sub": "ann", "iss": "auth", "aud": "orders",
                    "exp": dt.datetime.now(dt.UTC) + dt.timedelta(minutes=5)}, KEY, algorithm="HS256")


def try_decode(**kwargs):
    try:
        return jwt.decode(token, KEY, algorithms=["HS256"], **kwargs)["sub"]
    except jwt.InvalidTokenError as e:
        return type(e).__name__


print(try_decode())
print(try_decode(audience="orders", issuer="auth"))
print(try_decode(audience="billing", issuer="auth"))
```

```text
InvalidAudienceError
ann
InvalidAudienceError
```

</details>

## 3. 🔴 Роль `editor`

**Задача:** добавьте пользователю `bob` роль `editor` и эндпоинт `PUT /articles`, доступный только ему; проверьте: `ann` (admin) получает 403, `bob` — 200, без токена — 401.

**Ожидаемый результат:** `403 200 401`.

<details><summary>Подсказка</summary>

зависимость-фабрика `require_role("editor")`; добавьте `bob` в `USERS`.

</details>

<details><summary>Решение</summary>

`auth_app.py`:

```python
import datetime as dt
from typing import Annotated

import jwt
from fastapi import Depends, FastAPI, HTTPException
from fastapi.security import OAuth2PasswordBearer, OAuth2PasswordRequestForm
from pwdlib import PasswordHash

SECRET_KEY = "change-me-and-load-from-the-environment-0123456789"   # at least 32 bytes for HS256
ALGORITHM = "HS256"
ACCESS_MINUTES = 5

password_hash = PasswordHash.recommended()          # argon2id
USERS = {"ann": {"hash": password_hash.hash("s3cret"), "roles": ["admin"]}}

app = FastAPI()
oauth2_scheme = OAuth2PasswordBearer(tokenUrl="token")
UNAUTHORIZED = {"WWW-Authenticate": "Bearer"}


def create_access_token(username: str, minutes: int = ACCESS_MINUTES) -> str:
    claims = {"sub": username, "exp": dt.datetime.now(dt.UTC) + dt.timedelta(minutes=minutes)}
    return jwt.encode(claims, SECRET_KEY, algorithm=ALGORITHM)


@app.post("/token")
def login(form: Annotated[OAuth2PasswordRequestForm, Depends()]) -> dict:
    user = USERS.get(form.username)
    if user is None or not password_hash.verify(form.password, user["hash"]):
        raise HTTPException(401, "incorrect username or password", headers=UNAUTHORIZED)
    return {"access_token": create_access_token(form.username), "token_type": "bearer"}


def current_user(token: Annotated[str, Depends(oauth2_scheme)]) -> str:
    try:
        payload = jwt.decode(token, SECRET_KEY, algorithms=[ALGORITHM])   # always pin the algorithms
    except jwt.ExpiredSignatureError:
        raise HTTPException(401, "token expired", headers=UNAUTHORIZED)
    except jwt.InvalidTokenError:
        raise HTTPException(401, "invalid token", headers=UNAUTHORIZED)
    return payload["sub"]


@app.get("/me")
def me(user: Annotated[str, Depends(current_user)]) -> dict:
    return {"user": user}
```

`articles_app.py`:

```python
from typing import Annotated

from fastapi import Depends, HTTPException

from auth_app import USERS, app, create_access_token, current_user, password_hash

USERS["bob"] = {"hash": password_hash.hash("b0b"), "roles": ["editor"]}


def require_role(role: str):
    def checker(user: Annotated[str, Depends(current_user)]) -> str:
        if role not in USERS[user]["roles"]:
            raise HTTPException(403, f"role '{role}' required")
        return user
    return checker


@app.put("/articles")
def update(user: Annotated[str, Depends(require_role("editor"))]) -> dict:
    return {"edited_by": user}
```

```python
from fastapi.testclient import TestClient

from articles_app import app, create_access_token

client = TestClient(app)


def status(user: str | None) -> int:
    headers = {"Authorization": f"Bearer {create_access_token(user)}"} if user else {}
    return client.put("/articles", headers=headers).status_code


print(status("ann"), status("bob"), status(None))
```

```text
403 200 401
```

</details>
