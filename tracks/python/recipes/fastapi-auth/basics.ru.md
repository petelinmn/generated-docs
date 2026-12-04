---
title: "Аутентификация в FastAPI: минимальное решение"
lang: ru
track: python
kind: recipe
doc: basics
slug: fastapi-auth
part: 2
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-04
---

# Аутентификация в FastAPI: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2 (argon2-cffi 25.1), python-multipart 0.0.34. **Время:** ~40 мин.

```console
uv add fastapi pyjwt "pwdlib[argon2]" python-multipart
```

## Задача

API должно знать, кто его вызывает, и закрывать часть эндпоинтов. Клиент входит по логину и паролю, получает **JWT** (JSON Web Token) и присылает его в заголовке `Authorization: Bearer <токен>`. Сервер проверяет подпись и срок, не обращаясь в базу.

## Хэш пароля

```python
from pwdlib import PasswordHash

password_hash = PasswordHash.recommended()
hashed = password_hash.hash("s3cret")
print(hashed.split("$")[1], "| length:", len(hashed) > 50)
print(password_hash.verify("s3cret", hashed), password_hash.verify("wrong", hashed))
print(password_hash.hash("s3cret") != hashed)         # a random salt: the same password hashes differently
```

```text
argon2id | length: True
True False
True
```

`PasswordHash.recommended()` — argon2id: намеренно медленный алгоритм со случайной солью (один и тот же пароль даёт разные хэши). Проверка — `verify(пароль, хэш)`. Хэш хранят в базе; пароль в открытом виде — никогда.

## Что такое JWT

```python
import jwt

key = "k" * 32
token = jwt.encode({"sub": "ann"}, key, algorithm="HS256")
header, payload, signature = token.split(".")
print(len(token.split(".")), "parts")
print(jwt.get_unverified_header(token))
print(jwt.decode(token, options={"verify_signature": False}))       # readable by anyone!
tampered = ".".join([header, jwt.utils.base64url_encode(b'{"sub":"admin"}').decode(), signature])
try:
    jwt.decode(tampered, key, algorithms=["HS256"])
except jwt.InvalidSignatureError as e:
    print("tampered:", type(e).__name__, "-", e)
```

```text
3 parts
{'alg': 'HS256', 'typ': 'JWT'}
{'sub': 'ann'}
tampered: InvalidSignatureError - Signature verification failed
```

JWT — три части (заголовок, нагрузка, подпись) через точку. Нагрузка лишь закодирована: **её читает любой**, поэтому пароли и персональные данные в токен не кладут. Подпись защищает от подделки: изменённая нагрузка не проходит проверку.

## Минимальное решение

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

- `OAuth2PasswordBearer(tokenUrl="token")` достаёт токен из заголовка; без него FastAPI сам отвечает 401.
- `/token` принимает форму (`username`, `password`), сверяет хэш и выдаёт токен с сроком `exp`.
- `current_user` — зависимость: проверяет подпись и срок (`algorithms=[...]` задан явно) и возвращает пользователя.
- На неверный пароль и плохой токен — 401 и заголовок `WWW-Authenticate: Bearer`.

```python
from fastapi.testclient import TestClient

from auth_app import app

client = TestClient(app)

print("no token      :", client.get("/me").status_code, client.get("/me").headers["www-authenticate"])
print("wrong password:", client.post("/token", data={"username": "ann", "password": "nope"}).status_code)

response = client.post("/token", data={"username": "ann", "password": "s3cret"})
print("login         :", response.status_code, sorted(response.json()))
token = response.json()["access_token"]

print("with token    :", client.get("/me", headers={"Authorization": f"Bearer {token}"}).json())
print("garbage token :", client.get("/me", headers={"Authorization": "Bearer junk"}).json())
```

```text
no token      : 401 Bearer
wrong password: 401
login         : 200 ['access_token', 'token_type']
with token    : {'user': 'ann'}
garbage token : {'detail': 'invalid token'}
```

```python
from fastapi.testclient import TestClient

from auth_app import app, create_access_token

client = TestClient(app)
expired = create_access_token("ann", minutes=-1)           # already expired
print(client.get("/me", headers={"Authorization": f"Bearer {expired}"}).json())
```

```text
{'detail': 'token expired'}
```

Документация `/docs` получает кнопку Authorize — схема безопасности попадает в OpenAPI:

```python
from auth_app import app

print(app.openapi()["components"]["securitySchemes"])
```

```text
{'OAuth2PasswordBearer': {'type': 'oauth2', 'flows': {'password': {'scopes': {}, 'tokenUrl': 'token'}}}}
```

## Ошибки новичка

- Хранить пароль открытым текстом или быстрым хэшем (MD5, SHA-256).
- Класть в токен секреты и персональные данные.
- Не задавать `algorithms=[...]` при `jwt.decode`.
- Ключ-секрет в коде и репозитории.
- Токены без срока жизни.
- Различать «нет такого пользователя» и «неверный пароль» в тексте ошибки: это помогает перебору логинов.

## Связанные материалы

- [Production](advanced.ru.md)
- [Рецепт: управление конфигурацией](../config-management/overview.ru.md)

## Источники

- [FastAPI: Security — First Steps](https://fastapi.tiangolo.com/tutorial/security/first-steps/)
- [FastAPI: OAuth2 with Password (and hashing), Bearer with JWT tokens](https://fastapi.tiangolo.com/tutorial/security/oauth2-jwt/)
- [PyJWT: Usage Examples](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [RFC 7519: JSON Web Token](https://www.rfc-editor.org/rfc/rfc7519)
- [OWASP: Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
