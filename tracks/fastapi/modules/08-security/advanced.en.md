---
title: "08 · Authentication and authorization: advanced"
lang: en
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

# 08 · Authentication and authorization: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Scopes and others' objects

A **scope** is a list of what this token is allowed to do. A viewing application has no need for the right to delete.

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

Walkthrough:

- `Security(...)` passes the needed scopes to the dependency; they are visible in OpenAPI too.
- Deletion is forbidden to the token: `403`.
- Someone else's order is not Anna's concern: there is a scope but no **right to the object**. The answer is `404` and not `403` so as not to reveal which numbers exist. This is the most frequent API hole (BOLA): a scope does not close it, selecting by the owner in the database query is needed.

## Refreshing and revoking

A JWT cannot be revoked before its time, so it lives for minutes. The second one, a **refresh token**, is stored in the database and changes at every use:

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

- Only a hash is in the database: a leak of the table gives no ready tokens. The fast SHA-256 is appropriate here: the token is random, there is nothing to guess.
- Presenting the old one again means that two have a copy. The whole family is closed, and the owner has to log in again.

## Limiting attempts

A slow hash does not save from guessing simple passwords and loads the server itself. Limit the number of attempts by name and by address, keep the counter in [Redis](../../../redis/overview.en.md) and not in the memory of a process.

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Authentication and permissions in Django](../../../django/modules/06-auth-and-permissions/overview.en.md)
- [API security](../../../application-security/modules/11-api-security/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)

## Sources

- [FastAPI: OAuth2 scopes](https://fastapi.tiangolo.com/advanced/security/oauth2-scopes/)
- [OWASP API Security: BOLA](https://owasp.org/API-Security/editions/2023/en/0xa1-broken-object-level-authorization/)
