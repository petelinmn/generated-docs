---
title: "08 · Аутентификация и авторизация: продвинутая теория"
lang: ru
track: fastapi
kind: module
doc: advanced
slug: 08-security
part: 2
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Аутентификация и авторизация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Scopes и чужие объекты

**Scope** — перечень того, что разрешено этому токену. Приложению для просмотра незачем право удалять.

```python
from typing import Annotated

import jwt
from fastapi import Depends, FastAPI, HTTPException, Security
from fastapi.security import OAuth2PasswordBearer, SecurityScopes
from fastapi.testclient import TestClient

SECRET = "only-for-experiments-0123456789abcdef"
oauth2 = OAuth2PasswordBearer(tokenUrl="token", scopes={"orders:read": "Read", "orders:write": "Change"})
ORDERS = {1: {"owner": "anna", "total": 900}, 2: {"owner": "boris", "total": 300}}


def current_user(needed: SecurityScopes, token: Annotated[str, Depends(oauth2)]) -> str:
    claims = jwt.decode(token, SECRET, algorithms=["HS256"])
    missing = set(needed.scopes) - set(claims["scope"].split())
    if missing:
        raise HTTPException(403, f"needs {sorted(missing)}")
    return claims["sub"]


app = FastAPI()


@app.get("/orders/{number}")
def read(number: int, user: Annotated[str, Security(current_user, scopes=["orders:read"])]):
    order = ORDERS.get(number)
    if order is None or order["owner"] != user:
        raise HTTPException(404, "no such order")
    return order


@app.delete("/orders/{number}")
def remove(number: int, user: Annotated[str, Security(current_user, scopes=["orders:write"])]):
    return {"removed": number}


client = TestClient(app)
token = jwt.encode({"sub": "anna", "scope": "orders:read"}, SECRET, algorithm="HS256")
headers = {"Authorization": f"Bearer {token}"}
for method, path in (("GET", "/orders/1"), ("GET", "/orders/2"), ("DELETE", "/orders/1")):
    response = client.request(method, path, headers=headers)
    print(method, path, response.status_code, response.json())
```

```bash
python scopes.py
```

```text
GET /orders/1 200 {'owner': 'anna', 'total': 900}
GET /orders/2 404 {'detail': 'no such order'}
DELETE /orders/1 403 {'detail': "needs ['orders:write']"}
```

Разбор:

- `Security(...)` передаёт зависимости нужные scopes; они видны и в OpenAPI.
- Удаление запрещено токену: `403`.
- Чужой заказ Анны не касается: scope есть, а **права на объект** нет. Ответ `404`, а не `403`, чтобы не раскрывать, какие номера существуют. Это самая частая дыра API (BOLA): scope её не закрывает, нужен отбор по владельцу в запросе к базе.

## Обновление и отзыв

JWT нельзя отозвать до срока, поэтому он живёт минуты. Второй, **токен обновления** (refresh token), хранится в базе и меняется при каждом использовании:

```python
import hashlib
import secrets

STORE = {}  # hash of a token -> user and family; in a project: a table


def digest(token):
    return hashlib.sha256(token.encode()).hexdigest()


def issue(user, family=None):
    token = secrets.token_urlsafe(32)
    STORE[digest(token)] = {"user": user, "family": family or secrets.token_hex(4), "used": False}
    return token


def rotate(token):
    record = STORE.get(digest(token))
    if record is None:
        return "unknown token"
    if record["used"]:  # somebody has a copy: close the whole family
        for key in [k for k, r in STORE.items() if r["family"] == record["family"]]:
            del STORE[key]
        return "reuse detected, log in again"
    record["used"] = True
    return issue(record["user"], record["family"])


first = issue("anna")
second = rotate(first)
print("new token:", len(second), "characters")
print("the thief brings the old one:", rotate(first))
print("the owner brings the new one:", rotate(second))
```

```text
new token: 43 characters
the thief brings the old one: reuse detected, log in again
the owner brings the new one: unknown token
```

- В базе лежит только хеш: утечка таблицы не даст готовых токенов. Быстрый SHA-256 здесь уместен: токен случайный, перебирать нечего.
- Повторное предъявление старого значит, что копия есть у двоих. Закрывается вся семья, и владельцу придётся войти заново.

## Ограничение попыток

Медленный хеш не спасает от перебора простых паролей и сам нагружает сервер. Ограничивайте число попыток по имени и по адресу, счётчик держите в [Redis](../../../redis/overview.ru.md), а не в памяти процесса.

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Аутентификация и права в Django](../../../django/modules/06-auth-and-permissions/overview.ru.md)
- [Безопасность API](../../../application-security/modules/11-api-security/overview.ru.md)
- [Identity и доступ](../../../identity/overview.ru.md)

## Источники

- [FastAPI: OAuth2 scopes](https://fastapi.tiangolo.com/advanced/security/oauth2-scopes/)
- [OWASP API Security: BOLA](https://owasp.org/API-Security/editions/2023/en/0xa1-broken-object-level-authorization/)
