---
title: "Authentication in FastAPI"
lang: en
track: python
kind: recipe
doc: overview
slug: fastapi-auth
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-11
---

# Authentication in FastAPI

🌐 [Русский](overview.ru.md) · **English**

> Recipe: how to add login by username and password and JWT-protected endpoints to FastAPI — with a password hash, roles, lifetime and refresh tokens.

## In short

The client sends a username and password to `/token`, the server checks the password hash (argon2), issues a signed JWT, and protected endpoints use a dependency to verify the signature and lifetime of the token from the `Authorization: Bearer …` header. [FastAPI](../../modules/19-web-fastapi/overview.en.md) provides ready-made `OAuth2PasswordBearer` and a login form, and an authorize button appears in the `/docs` documentation.

## Key ideas

- A password is stored only as a hash (argon2id), never in clear text.
- A JWT is signed but not encrypted: no secrets in it.
- Token checking is a FastAPI dependency: `Depends(current_user)`.
- `algorithms=[...]` is set explicitly; `exp`, `iss`, `aud` are checked.
- 401 — not authenticated, 403 — no permission.
- The access token is short, the refresh one is single-use, with a store.
- The secret key comes from the environment ([configuration](../config-management/overview.en.md)).

## Minimal example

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

## When to use and when not

| Situation | Choice |
|---|---|
| Your own API with password login | this recipe |
| Login through Google/GitHub/a corporate IdP | OAuth2/OIDC (Authlib), verify the provider's tokens |
| A browser app on a single domain | session cookies |
| Service to service | mTLS or client tokens (client credentials) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | password login, an `argon2` hash, issuing a JWT, a protected endpoint, response codes |
| [2. Advanced theory](advanced.en.md) | roles, lifetime and claim validation (`iss`, `aud`, `exp`), refresh tokens, brute-force protection, tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [19 · Web with FastAPI](../../modules/19-web-fastapi/overview.en.md) · [Pydantic](../../libraries/pydantic/overview.en.md)
- [Recipe: configuration management](../config-management/overview.en.md)
- [Recipe: background tasks](../background-tasks/overview.en.md)
- Analogues: [C#: JWT authentication](../../../csharp/recipes/jwt-auth/overview.en.md)
- Application security: [Access control](../../../application-security/modules/05-access-control/overview.en.md)
