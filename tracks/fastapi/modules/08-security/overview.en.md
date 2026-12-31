---
title: "08 · Authentication and authorization"
lang: en
track: fastapi
kind: module
doc: overview
slug: 08-security
part: 2
levels: [1, 2, 3, 4]
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Authentication and authorization

🌐 [Русский](overview.ru.md) · **English**

> A login checks a password and issues a signed token. A dependency checks the token at every request and returns the user, while the right to a particular object is checked by your code.

## In short

The module builds a login with password hashing and JWT, shows how forged tokens are rejected, divides rights into scopes and protects other people's orders.

## Key ideas

- Passwords are stored only as a slow hash with a salt.
- A JWT is signed but not encrypted: anyone can read it.
- Allowed algorithms are listed explicitly.
- `401` means it is unknown who you are; `403` means it is known but not allowed.
- A short access token plus a revocable refresh token.

## Minimal example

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

## When to use it and when not

| Situation | Choice |
|---|---|
| your own site in a browser | a session in an `HttpOnly` cookie |
| a mobile app, several services | JWT |
| a login through a company or a social network | an external provider (OpenID Connect) |
| a server calls a server | an API key or OAuth2 client credentials |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | passwords, login, JWT, the current user |
| [2. Advanced](advanced.en.md) | scopes, access to others' objects, refreshing and revoking tokens |
| [3. Expert](expert.en.md) | a cookie or a header, an external provider, checking a signature, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 08-security level 5` |
| 6. Tests | not created yet — `/learn fastapi 08-security level 6` |

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Authentication and permissions in Django](../../../django/modules/06-auth-and-permissions/overview.en.md)
- [API security](../../../application-security/modules/11-api-security/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
