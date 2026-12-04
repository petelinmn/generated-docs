---
title: "Authentication in FastAPI: production"
lang: en
track: python
kind: recipe
doc: advanced
slug: fastapi-auth
part: 2
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-04
---

# Authentication in FastAPI: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md) (the `auth_app.py` module from there). The examples were run on Python 3.15.2, FastAPI 0.165, PyJWT 2.15.1.

## Roles

`roles_app.py`:

```python
from typing import Annotated

from fastapi import Depends, HTTPException

from auth_app import USERS, app, current_user


def require_role(role: str):
    def checker(user: Annotated[str, Depends(current_user)]) -> str:
        if role not in USERS[user]["roles"]:
            raise HTTPException(403, f"role '{role}' required")       # authenticated, but not allowed
        return user
    return checker


@app.get("/admin/stats")
def stats(user: Annotated[str, Depends(require_role("admin"))]) -> dict:
    return {"viewer": user, "visits": 42}


@app.get("/reports")
def reports(user: Annotated[str, Depends(require_role("auditor"))]) -> dict:
    return {"viewer": user}
```

```python
from fastapi.testclient import TestClient

from auth_app import create_access_token
from roles_app import app

client = TestClient(app)
headers = {"Authorization": f"Bearer {create_access_token('ann')}"}
print("admin route  :", client.get("/admin/stats", headers=headers).json())
print("auditor route:", client.get("/reports", headers=headers).status_code, "(authenticated, wrong role)")
print("no token     :", client.get("/reports").status_code)
```

```text
admin route  : {'viewer': 'ann', 'visits': 42}
auditor route: 403 (authenticated, wrong role)
no token     : 401
```

The factory dependency `require_role(...)` separates "who you are" from "what you may do": an authenticated user without the required role gets **403**, not 401. For fine-grained permissions OAuth2 scopes or a resource-ownership check are used.

## Claims and lifetime

```python
import jwt

key = "k" * 32
token = jwt.encode({"sub": "ann", "iss": "https://auth.example.org", "aud": "orders-api"}, key, algorithm="HS256")

try:
    jwt.decode(token, key, algorithms=["HS256"])                        # forgot the audience
except jwt.InvalidTokenError as e:
    print(type(e).__name__, "-", e)

try:
    jwt.decode(token, key, algorithms=["HS256"], audience="orders-api",
               issuer="https://auth.example.org", options={"require": ["exp"]})
except jwt.InvalidTokenError as e:
    print(type(e).__name__, "-", e)

try:
    jwt.decode(token, key, algorithms=["HS512"])
except jwt.InvalidTokenError as e:
    print(type(e).__name__, "-", e)
```

```text
InvalidAudienceError - Invalid audience
MissingRequiredClaimError - Token is missing the "exp" claim
InvalidAlgorithmError - The specified alg value is not allowed
```

- `exp` — the lifetime (PyJWT checks it itself); `iat`, `nbf` — the issue time and the start of validity.
- `iss` — the issuer, `aud` — which service the token is for: without `audience=` a token for another audience does not pass.
- `options={"require": ["exp"]}` demands required fields: a token without a lifetime is rejected.
- The algorithm is set as a list: a token with another `alg` is rejected.
- The access token's lifetime is minutes: a leak lives briefly.

## Refresh tokens

`tokens.py`:

```python
import datetime as dt
import secrets

import jwt

SECRET = "refresh-demo-key-0123456789-0123456789"
ACTIVE_REFRESH: dict[str, str] = {}          # jti -> username (a store: a database or Redis in real life)


def issue_pair(username: str) -> dict[str, str]:
    now = dt.datetime.now(dt.UTC)
    access = jwt.encode({"sub": username, "typ": "access", "exp": now + dt.timedelta(minutes=5)}, SECRET, algorithm="HS256")
    jti = secrets.token_urlsafe(8)
    ACTIVE_REFRESH[jti] = username
    refresh = jwt.encode({"sub": username, "typ": "refresh", "jti": jti, "exp": now + dt.timedelta(days=7)}, SECRET, algorithm="HS256")
    return {"access": access, "refresh": refresh}


def rotate(refresh_token: str) -> dict[str, str]:
    claims = jwt.decode(refresh_token, SECRET, algorithms=["HS256"])
    if claims["typ"] != "refresh":
        raise PermissionError("not a refresh token")
    username = ACTIVE_REFRESH.pop(claims["jti"], None)   # one-time use: a replayed token is rejected
    if username is None:
        raise PermissionError("refresh token already used or revoked")
    return issue_pair(username)
```

```python
from tokens import ACTIVE_REFRESH, issue_pair, rotate

pair = issue_pair("ann")
new_pair = rotate(pair["refresh"])
print("rotated:", new_pair["refresh"] != pair["refresh"], "| active refresh tokens:", len(ACTIVE_REFRESH))
try:
    rotate(pair["refresh"])                        # the old token is replayed
except PermissionError as e:
    print("replay rejected:", e)
try:
    rotate(new_pair["access"])                     # an access token must not work as a refresh token
except PermissionError as e:
    print("wrong type rejected:", e)
```

```text
rotated: True | active refresh tokens: 1
replay rejected: refresh token already used or revoked
wrong type rejected: not a refresh token
```

The access token is short, the refresh one is long and **single-use**: on exchange the old one becomes invalid (rotation), and reuse means theft. The type (`typ`) tells the tokens apart: an access token cannot be presented as a refresh one. The `jti` store in a real service is a database or Redis, not a process dict.

## Brute-force protection

```python
from pwdlib import PasswordHash

password_hash = PasswordHash.recommended()
USERS = {"ann": password_hash.hash("s3cret")}
DUMMY = password_hash.hash("dummy-password")      # computed once at startup


def check(username: str, password: str) -> bool:
    stored = USERS.get(username, DUMMY)           # hash a dummy for unknown users: similar timing
    ok = password_hash.verify(password, stored)
    return ok and username in USERS


print(check("ann", "s3cret"), check("ann", "bad"), check("nobody", "dummy-password"))
```

```text
True False False
```

- For an unknown user compute the hash of a "dummy" so the response time does not reveal whether the login exists; the answer is the same ("wrong username or password").
- Limit login attempts by IP and username (rate limiting), a delay or lockout after a series of failures.
- Choose argon2 parameters for a check time of ~100–500 ms on your hardware.

## Tests

`test_auth.py`:

```python
import pytest
from fastapi.testclient import TestClient

from auth_app import create_access_token
from roles_app import app

client = TestClient(app)


def bearer(token: str) -> dict:
    return {"Authorization": f"Bearer {token}"}


def test_login_returns_a_token():
    response = client.post("/token", data={"username": "ann", "password": "s3cret"})
    assert response.status_code == 200
    assert client.get("/me", headers=bearer(response.json()["access_token"])).json() == {"user": "ann"}


@pytest.mark.parametrize("password", ["wrong", "S3CRET", "s3cre"])
def test_wrong_password_is_rejected(password):
    assert client.post("/token", data={"username": "ann", "password": password}).status_code == 401


def test_expired_token_is_rejected():
    assert client.get("/me", headers=bearer(create_access_token("ann", minutes=-1))).status_code == 401


def test_missing_role_gives_403_not_401():
    assert client.get("/reports", headers=bearer(create_access_token("ann"))).status_code == 403
```

```console
$ pytest -q
......                                                                   [100%]
6 passed
```

The tests cover login, wrong passwords (parametrization), an expired token and the difference between 401 and 403. Test tokens are created by the same function as in the service (`create_access_token`), including expired ones (`minutes=-1`).

## Best practices

- The key from the environment, not from code; key rotation (`kid`).
- A short access token, a single-use refresh token, HTTPS everywhere.
- Explicit `algorithms`, `iss`, `aud`, a required `exp`.
- One answer for a wrong username and password; limit attempts.
- Log login events (without passwords and tokens) — [logging](../logging-setup/overview.en.md).
- Do not invent a protocol: for login through external providers use OAuth2/OIDC.

## Related materials

- [Basics](basics.en.md) · [Scale and edges](expert.en.md)
- [Recipe: configuration management](../config-management/overview.en.md)
- [19 · Web with FastAPI](../../modules/19-web-fastapi/overview.en.md)

## Sources

- [FastAPI: OAuth2 scopes](https://fastapi.tiangolo.com/advanced/security/oauth2-scopes/)
- [PyJWT: Usage — registered claims, audience, issuer](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [RFC 6749: OAuth 2.0](https://www.rfc-editor.org/rfc/rfc6749)
- [RFC 9700: OAuth 2.0 Security Best Current Practice](https://www.rfc-editor.org/rfc/rfc9700)
- [OWASP: Authentication Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html)
- [OWASP: JSON Web Token Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/JSON_Web_Token_for_Java_Cheat_Sheet.html)
