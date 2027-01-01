---
title: "08 · Authentication and authorization: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 08-security
part: 2
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Authentication and authorization: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [dependencies](../04-dependencies/basics.en.md), [errors](../05-errors-and-middleware/basics.en.md) · **Time:** ~1 h

## What this module is about

So far anyone can change the catalogue of the "Tea Stall". By the end of the module the reader can:

- store passwords so that a leak of the database does not reveal them;
- issue and check a token;
- get the current user with one dependency.

## Model: a cloakroom with signed tags

At the entrance a passport is shown once, and a **tag** with a name, a time limit and a seal is received. After that only the tag is shown: a guard checks the seal and the limit without looking into a card index. Anyone can read a tag, nobody can forge the seal. This is how a **JWT** (JSON Web Token) works.

```mermaid
sequenceDiagram
  participant C as client
  participant A as FastAPI
  C->>A: POST /token (name, password)
  A->>A: verify the hash
  A-->>C: signed token, 15 minutes
  C->>A: GET /me, Authorization: Bearer token
  A->>A: check the signature and exp
  A-->>C: 200
```

**Authentication** answers who came; **authorization** what they may do.

## Setup

```bash
python -m pip install fastapi httpx pyjwt "pwdlib[argon2]" python-multipart
```

## Passwords and tokens

The file `auth.py`:

```python
from datetime import UTC, datetime, timedelta
from typing import Annotated

import jwt
from fastapi import Depends, HTTPException
from fastapi.security import OAuth2PasswordBearer
from pwdlib import PasswordHash

SECRET = "only-for-experiments-0123456789abcdef"  # in a project: an environment variable
ALGORITHM = "HS256"

passwords = PasswordHash.recommended()
USERS = {"anna": {"hash": passwords.hash("green-tea"), "role": "seller"}}
DUMMY = passwords.hash("nobody has this password")

oauth2 = OAuth2PasswordBearer(tokenUrl="token")


def check_password(name: str, password: str) -> bool:
    user = USERS.get(name)
    # verify something even for an unknown name, so that the time is the same
    return passwords.verify(password, user["hash"] if user else DUMMY) and user is not None


def make_token(name: str, lives: timedelta = timedelta(minutes=15)) -> str:
    return jwt.encode({"sub": name, "exp": datetime.now(UTC) + lives}, SECRET, algorithm=ALGORITHM)


def current_user(token: Annotated[str, Depends(oauth2)]) -> str:
    try:
        claims = jwt.decode(token, SECRET, algorithms=[ALGORITHM], options={"require": ["exp", "sub"]})
    except jwt.InvalidTokenError as error:
        raise HTTPException(401, type(error).__name__, {"WWW-Authenticate": "Bearer"})
    if claims["sub"] not in USERS:
        raise HTTPException(401, "UnknownUser", {"WWW-Authenticate": "Bearer"})
    return claims["sub"]


User = Annotated[str, Depends(current_user)]
```

- A **password hash** cannot be turned back. `pwdlib` uses Argon2: it is slow on purpose and demands memory, so guessing is expensive. The salt inside the hash makes equal passwords different.
- For an unknown name a hash is verified too. Otherwise the response time shows which names exist.
- `sub` is whom the token is about, `exp` until which moment it is valid.

## A login and a protected address

The file `main.py`:

```python
from typing import Annotated

from fastapi import Depends, FastAPI, HTTPException
from fastapi.security import OAuth2PasswordRequestForm

from auth import User, check_password, make_token

app = FastAPI()


@app.post("/token")
def login(form: Annotated[OAuth2PasswordRequestForm, Depends()]):
    if not check_password(form.username, form.password):
        raise HTTPException(401, "wrong name or password", {"WWW-Authenticate": "Bearer"})
    return {"access_token": make_token(form.username), "token_type": "bearer"}


@app.get("/me")
def me(user: User):
    return {"user": user}
```

The file `calls.py`:

```python
from datetime import timedelta

import jwt
from fastapi.testclient import TestClient

from auth import USERS, make_token
from main import app

client = TestClient(app)
print(USERS["anna"]["hash"][:40], "...")

print(client.get("/me").status_code, client.get("/me").json())
print(client.post("/token", data={"username": "anna", "password": "black-tea"}).status_code)
token = client.post("/token", data={"username": "anna", "password": "green-tea"}).json()["access_token"]


def ask(title, token):
    response = client.get("/me", headers={"Authorization": f"Bearer {token}"})
    print(f"{title}: {response.status_code} {response.json()}")


ask("our token", token)
ask("expired", make_token("anna", timedelta(seconds=-1)))
ask("another key", jwt.encode({"sub": "anna", "exp": 9999999999}, "x" * 32, algorithm="HS256"))
ask("no signature", jwt.encode({"sub": "anna", "exp": 9999999999}, None, algorithm="none"))
print("anyone can read it:", list(jwt.decode(token, options={"verify_signature": False})))
```

```bash
python calls.py
```

```text
$argon2id$v=19$m=65536,t=3,p=4$ztRA2q4w3 ...
401 {'detail': 'Not authenticated'}
401
our token: 200 {'user': 'anna'}
expired: 401 {'detail': 'ExpiredSignatureError'}
another key: 401 {'detail': 'InvalidSignatureError'}
no signature: 401 {'detail': 'InvalidAlgorithmError'}
anyone can read it: ['sub', 'exp']
```

Walkthrough:

- Without a token it is a `401`: the scheme `OAuth2PasswordBearer` itself returned it. It also adds the Authorize button to `/docs`.
- The expired token, the one signed with another key and the unsigned one are rejected. The last works thanks to the list `algorithms=[...]`.
- The content of a token is read **without a key**. There must be no passwords or personal data in it.

## When to use

| Criterion | JWT | A session in a cookie | An API key |
|---|---|---|---|
| a check without a database | yes | no | no |
| immediate revocation | hard | easy | easy |
| a CSRF threat | none in a header | yes | no |

## Try it yourself

<details>
<summary>Change one character in the middle of the token. What does `/me` return?</summary>


`401`: the signature does not match the content.


</details>

<details>
<summary>Remove `anna` from `USERS` after the login. Does the token work?</summary>


No: the code compares the name with the list. Without this check the token would be valid until its end.


</details>

## Beginner mistakes

- ❌ `sha256(password)` → ✅ Argon2 through a library.
- ❌ A key in the repository → ✅ an environment variable.
- ❌ Different answers "no such name" and "wrong password" → ✅ one shared answer.

## Summary

- A password is checked once, then a token works.
- A signature protects from forging but not from reading.
- The check lives in one dependency.

**Next:** how to check all this automatically: [module 09](../09-testing/overview.en.md).

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Authentication and permissions in Django](../../../django/modules/06-auth-and-permissions/overview.en.md)
- [API security](../../../application-security/modules/11-api-security/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)

## Sources

- [FastAPI: OAuth2 with JWT](https://fastapi.tiangolo.com/tutorial/security/oauth2-jwt/)
- [PyJWT: usage](https://pyjwt.readthedocs.io/en/stable/usage.html)
