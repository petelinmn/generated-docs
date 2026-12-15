---
title: "Implementation in Python: basics"
lang: en
track: identity
kind: module
doc: basics
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
versions: "Python 3.14, PyJWT 2.15, FastAPI 0.168, Authlib 1.9"
status: draft
updated: 2026-12-15
---

# Implementation in Python: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tokens and JWT](../04-tokens-and-jwt/basics.en.md), [OAuth 2.0](../06-oauth2/basics.en.md) · **Time:** ~1.5 h

## Token verification in a FastAPI dependency

Verified by running (Python 3.14, PyJWT 2.15, FastAPI 0.168, `TestClient`):

```python
def current_claims(cred: HTTPAuthorizationCredentials | None = Depends(bearer)) -> dict:
    if cred is None:
        raise HTTPException(401, "missing token", headers={"WWW-Authenticate": "Bearer"})
    try:
        return jwt.decode(
            cred.credentials, KEY,
            algorithms=["HS256"],                      # allow-list, never taken from the token
            audience=AUD, issuer=ISS,
            leeway=30, options={"require": ["exp", "iss", "aud", "sub"]},
        )
    except jwt.PyJWTError as e:
        raise HTTPException(401, type(e).__name__, headers={"WWW-Authenticate": "Bearer"})

def require_scope(scope: str):
    def dep(claims: dict = Depends(current_claims)) -> dict:
        if scope not in claims.get("scope", "").split():
            raise HTTPException(403, "insufficient scope")
        return claims
    return dep

@app.get("/public")
def public(): return {"ok": True}

@app.get("/me")
def me(claims: dict = Depends(current_claims)): return {"sub": claims["sub"]}

@app.post("/orders")
def create(claims: dict = Depends(require_scope("orders:write"))): return {"created_by": claims["sub"]}
```

- `algorithms=["HS256"]` — an allow-list;
- `audience` and `issuer` switch on the `aud` and `iss` checks;
- `leeway=30` — a 30-second tolerance;
- `options={"require": [...]}` — claims without which the token is rejected;
- library errors (`jwt.PyJWTError`) become 401.

Issuing test tokens:

```python
def token(sub="ada", scope="", aud=AUD, exp=900, alg="HS256", key=KEY, **extra):
    now = int(time.time())
    return jwt.encode({"iss": ISS, "sub": sub, "aud": aud, "iat": now, "exp": now + exp, "scope": scope, **extra}, key, algorithm=alg)
```

The result of the requests:

```text
public                     200 {'ok': True}
/me no token               401 missing token
/me valid                  200 {'sub': 'ada'}
/me wrong audience         401 InvalidAudienceError
/me expired                401 ExpiredSignatureError
/me within leeway          200 {'sub': 'ada'}
/me bad signature          401 InvalidSignatureError
/orders no scope           403 insufficient scope
/orders scope ok           200 {'created_by': 'ada'}
/me alg=none               401 InvalidAlgorithmError
```

You can see: the signature, audience, lifetime and algorithm are verified; an `alg=none` token is rejected; the 30-second tolerance accepts a token expired by 10 seconds but not one expired by 120.

## Provider keys

With an asymmetric signature the key is taken from the provider's JWKS by `kid`:

```python
jwks = PyJWKClient("https://id.example/realms/learn/protocol/openid-connect/certs")   # keys are cached
signing_key = jwks.get_signing_key_from_jwt(token)                                      # chosen by the token's kid
claims = jwt.decode(token, signing_key.key, algorithms=["RS256"], audience=AUD, issuer=ISS)
```

> ⚠️ Verify: the `PyJWKClient` snippet was not run (a key server is needed; there is no Docker in this environment). The rest of the code above was verified by running. The Authlib client registration was verified only up to creating the object: the sign-in through a provider itself was not performed.

## The OpenID Connect client on Authlib

For signing users in through a provider Authlib is used: it reads the provider's metadata, creates `state`, `nonce` and PKCE and parses the ID token ([OpenID Connect](../07-openid-connect/basics.en.md)).

```python
from authlib.oauth2.rfc7636 import create_s256_code_challenge
print(create_s256_code_challenge("dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk"))

from authlib.integrations.starlette_client import OAuth
oauth = OAuth()
oauth.register("kc", client_id="web", client_secret="...",       # the secret comes from configuration
               server_metadata_url="https://id.example/.well-known/openid-configuration",
               client_kwargs={"scope": "openid profile", "code_challenge_method": "S256"})
```

```text
E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
StarletteOAuth2App
```

The PKCE function matched the RFC 7636 test vector.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).
- [Tokens and JWT](../04-tokens-and-jwt/basics.en.md).

## Sources

- [PyJWT: Usage examples](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [FastAPI: Security](https://fastapi.tiangolo.com/tutorial/security/)
- [Authlib: OAuth clients](https://docs.authlib.org/en/latest/client/index.html)
- [RFC 7636: PKCE](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
