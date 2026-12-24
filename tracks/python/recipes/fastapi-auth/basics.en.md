---
title: "Authentication in FastAPI: the minimal solution"
lang: en
track: python
kind: recipe
doc: basics
slug: fastapi-auth
part: 2
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-24
---

# Authentication in FastAPI: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 19 · Web with FastAPI](../../modules/19-web-fastapi/basics.en.md), [the pydantic library](../../libraries/pydantic/overview.en.md), [the configuration recipe](../config-management/overview.en.md) · **Time:** ~40 min.

## What this recipe is about

An open API is available to anyone. As soon as it has personal data and administrative actions, the service must know who calls it (authentication) and what that person is allowed to do (authorisation). The recipe assembles minimal protection for FastAPI: passwords are stored as hashes, login issues a signed JWT token, protected routes check the token, and access to administrative routes is limited by a role.

By the end of the recipe the reader can:

- store passwords safely and verify them;
- issue and verify a JWT token with a limited lifetime;
- protect routes with a FastAPI dependency;
- tell the `401` (not authenticated) and `403` (no rights) responses apart and add role checks.

## How token authentication works

An analogy: a pass at a checkpoint. The guard at the entrance checks the passport and password once and issues a pass with a signature and an expiry date. Further inside the building everyone shows the pass, not the passport: the porter checks the signature and the date without calling the personnel department. The signature cannot be forged, and when the date has passed the pass is invalid.

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Service
    C->>S: POST /token (login, password)
    S->>S: check the password hash
    S-->>C: JWT (signature + expiry)
    C->>S: GET /me, Authorization: Bearer JWT
    S->>S: check signature and expiry
    S-->>C: 200 data
    C->>S: GET /admin/reports (customer token)
    S-->>C: 403 no admin role
```

New terms:

- **Authentication** — establishing identity: "who are you?".
- **Authorisation** — checking rights: "what are you allowed to do?".
- **Password hash** — an irreversible "fingerprint" of a password; the password itself is not stored, and at login the fingerprints are compared.
- **JWT (JSON Web Token)** — a token of a header, content and signature; the server checks the signature with a key and does not touch the database.
- **Bearer token** — a token passed in the header `Authorization: Bearer <token>`; whoever presents it is the owner.
- **Role** — a named set of rights ("admin", "customer").

The examples were run on Python 3.15.2, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2 (argon2-cffi 25.1), python-multipart 0.0.34.

```console
uv add fastapi pyjwt "pwdlib[argon2]" python-multipart
```

## The task

The API must know who calls it and close some endpoints. The client logs in with a username and password, gets a **JWT** (JSON Web Token) and sends it in the header `Authorization: Bearer <token>`. The server checks the signature and lifetime without touching the database.

## Password hash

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

`PasswordHash.recommended()` is argon2id: a deliberately slow algorithm with a random salt (the same password gives different hashes). Checking — `verify(password, hash)`. The hash is stored in the database; the clear password — never.

## What a JWT is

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

A JWT is three parts (a header, a payload, a signature) separated by dots. The payload is only encoded: **anyone can read it**, so passwords and personal data are not put in a token. The signature protects from forgery: a changed payload fails the check.

## The minimal solution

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

- `OAuth2PasswordBearer(tokenUrl="token")` takes the token from the header; without it FastAPI itself answers 401.
- `/token` accepts a form (`username`, `password`), checks the hash and issues a token with an `exp` lifetime.
- `current_user` is a dependency: it checks the signature and lifetime (`algorithms=[...]` is set explicitly) and returns the user.
- On a wrong password and a bad token — 401 and the header `WWW-Authenticate: Bearer`.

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

The `/docs` documentation gets an Authorize button — the security scheme lands in OpenAPI:

```python
from auth_app import app

print(app.openapi()["components"]["securitySchemes"])
```

```text
{'OAuth2PasswordBearer': {'type': 'oauth2', 'flows': {'password': {'scopes': {}, 'tokenUrl': 'token'}}}}
```

## Beginner mistakes

- Storing a password in clear text or with a fast hash (MD5, SHA-256).
- Putting secrets and personal data into the token.
- Not setting `algorithms=[...]` in `jwt.decode`.
- The secret key in code and the repository.
- Tokens without a lifetime.
- Distinguishing "no such user" and "wrong password" in the error text: it helps username enumeration.

## A scenario: an administrative report only for the admin role

A second user with the role `customer` and a route `/admin/reports` available only to the `admin` role are added to the application from "The minimal solution" section. The role check is built as a dependency factory `require_role`: it returns a dependency that first takes the user from the token (`current_user`) and then compares roles. The file `shop_api.py` extends `auth_app.py`:

```python
from typing import Annotated

from fastapi import Depends, HTTPException

from auth_app import USERS, app, current_user, password_hash

USERS["bob"] = {"hash": password_hash.hash("pa55"), "roles": ["customer"]}


def require_role(role: str):
    """A dependency factory: the endpoint is open only to users with the given role."""
    def checker(username: Annotated[str, Depends(current_user)]) -> str:
        if role not in USERS[username]["roles"]:
            raise HTTPException(403, f"role '{role}' required")   # 403: known user, not allowed
        return username
    return checker


@app.get("/admin/reports")
def reports(user: Annotated[str, Depends(require_role("admin"))]) -> dict:
    return {"report": "revenue", "requested_by": user}
```

A check through `TestClient` (`run.py`):

```python
import warnings; warnings.simplefilter("ignore")
from fastapi.testclient import TestClient
from shop_api import app

client = TestClient(app)


def login(user: str, password: str) -> dict:
    token = client.post("/token", data={"username": user, "password": password}).json()["access_token"]
    return {"Authorization": f"Bearer {token}"}


print("anonymous:", client.get("/admin/reports").status_code)
print("customer :", client.get("/admin/reports", headers=login("bob", "pa55")).status_code,
      client.get("/admin/reports", headers=login("bob", "pa55")).json())
print("admin    :", client.get("/admin/reports", headers=login("ann", "s3cret")).json())
```

```text
anonymous: 401
customer : 403 {'detail': "role 'admin' required"}
admin    : {'report': 'revenue', 'requested_by': 'ann'}
```

### Walkthrough

- The anonymous caller got `401`: there is no token, and the `current_user` dependency refused before the role check began.
- The customer `bob` logged in successfully, his token is valid, but the `admin` role is missing: a `403` response with an explanation. The difference of codes is essential: `401` means "I do not know who you are" (the client must log in), `403` means "I know, but it is not allowed" (logging in again will not help).
- The administrator `ann` got the report; the user name came from the token, not from request parameters, and cannot be forged without the key.
- `require_role("admin")` is a factory: a check written once applies to any route with any role, and the `checker` dependency is nested into `current_user`, so authentication always precedes authorisation.
- Roles are stored on the server (`USERS[...]["roles"]`), not in the token: a change of rights takes effect at once, without reissuing the token. Roles can be put into a token, but then they act until it expires.

## What stays beyond the minimal solution

The minimal solution has traps that are important to know. A check showed: if a user was deleted from the database while their token is still valid, `require_role` fails with `KeyError` and the client gets `500` instead of `401`. In a real service the `current_user` dependency must load the user from storage and answer `401` if there is none. Another frequent question is algorithm forgery: a token with the algorithm `none` (without a signature) is rejected with `401 invalid token` because `algorithms=[ALGORITHM]` is set explicitly on decoding. This parameter must not be omitted: otherwise the library would trust the algorithm from the token itself.

The message about a failed login is identical for a non-existent user and a wrong password: `incorrect username or password` (checked for both cases). Different texts would help enumerate user names. For the same reason login must be protected against password guessing by limiting the number of attempts: the recipe does not do this, and for a real service it is a mandatory part.

A token is a key to a door: whoever steals it gets in. So a token's lifetime is made short (minutes), tokens are passed only over HTTPS, the secret signing key is kept in the environment ([the configuration recipe](../config-management/overview.en.md)), not in code. For long sessions a pair "short access token + long refresh token" and the ability to revoke are used — this is the "Production" level of the recipe. For login through external providers (Google, a corporate directory) the OAuth 2.0 and OpenID Connect protocols are used ([identity track](../../../identity/overview.en.md)) rather than your own password check.

## When to use what

| Situation | Solution | Why |
|---|---|---|
| your own API, one service, simple roles | JWT + passwords (this recipe) | no external dependencies |
| login through Google, a corporate directory | OAuth 2.0 / OpenID Connect ([identity](../../../identity/overview.en.md)) | the provider stores passwords |
| many services, single sign-on | a separate identity server (Keycloak) | one control point |
| a browser session with a cookie | server-side sessions | instant revocation, simpler for the web |
| service-to-service calls | service tokens, mTLS | no user with a password |
| instant blocking is needed | sessions or a token revocation list | a JWT is valid until it expires |

Comparison: in ASP.NET Core the same role is played by `[Authorize(Roles = "admin")]` and JWT Bearer ([track](../../../aspnet-core/overview.en.md)); FastAPI uses dependencies instead of attributes.

## Try it yourself

1. Remove the user `bob` from `USERS` but use their still-valid token for `/admin/reports`. What code does the server return?
2. Send a token with the algorithm `none`. What happens and why?
3. Compare the response texts for a login with a non-existent user and with a wrong password.
4. Which code is more correct to return to a customer on `/admin/reports`: `401` or `403`?

<details>
<summary>Answers</summary>

1. `500`: `USERS[username]` throws `KeyError`, and the error is not handled. The right way is to load the user in `current_user` and answer `401` when absent.
2. `401 invalid token`: `jwt.decode` is given an explicit list of allowed algorithms, and a token with `none` is rejected as invalid.
3. The texts are identical (`incorrect username or password`, code `401`): one cannot tell whether the user exists.
4. `403`: the user is known and authenticated but has no rights. `401` would mean they need to log in.

</details>

## Summary

- Passwords are stored as argon2id hashes; login checks the hash, and a token is issued after the check.
- A JWT is signed but not encrypted: the content is readable by everyone and contains no secrets; the `exp` lifetime is mandatory.
- Route protection is a FastAPI dependency; when decoding, the `algorithms` list is always set.
- `401` is not authenticated, `403` is no rights; roles are checked by a dependency factory after authentication.
- A real service is supplemented with loading the user from the database, limiting login attempts, HTTPS, a short token lifetime and revocation.

**Next:** the [production level](advanced.en.md) covers refresh tokens, revocation and storing secrets.

## Related materials

- [Production](advanced.en.md)
- [Recipe: configuration management](../config-management/overview.en.md)

## Sources

- [FastAPI: Security — First Steps](https://fastapi.tiangolo.com/tutorial/security/first-steps/)
- [FastAPI: OAuth2 with Password (and hashing), Bearer with JWT tokens](https://fastapi.tiangolo.com/tutorial/security/oauth2-jwt/)
- [PyJWT: Usage Examples](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [RFC 7519: JSON Web Token](https://www.rfc-editor.org/rfc/rfc7519)
- [OWASP: Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
