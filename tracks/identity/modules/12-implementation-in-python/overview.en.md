---
title: "Implementation in Python"
lang: en
track: identity
kind: module
doc: overview
slug: 12-implementation-in-python
part: 3
levels: [1, 2, 3, 4]
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
versions: "Python 3.14, PyJWT 2.15, FastAPI 0.168, Authlib 1.9"
status: draft
updated: 2026-12-15
---

# Implementation in Python

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In Python token verification is done by a library (PyJWT), and in a web framework it is moved into a dependency attached to endpoints (in FastAPI — `Depends`). The OIDC client side (sign-in through a provider, PKCE, `state`, `nonce`) is taken from Authlib. The rules are the same as in any language: an allow-list of algorithms, verifying `iss`, `aud`, `exp`, keys from a JWKS, 401 and 403 by meaning.

## Key ideas

- `jwt.decode` with `algorithms`, `audience`, `issuer`, mandatory claims.
- Verification is in a dependency attached to all protected endpoints.
- A scope dependency is built on top of the authentication dependency.
- 401 with `WWW-Authenticate: Bearer` — no/invalid token; 403 — no rights.
- Provider keys — `PyJWKClient` (JWKS, `kid`, a cache).
- The OIDC client — Authlib: metadata, PKCE, `state`, `nonce`.
- `verify_signature=False` is not for decisions.

## Minimal example

```python
import jwt
try:
    jwt.decode(token, key, algorithms=["HS256"], audience="orders-api", issuer="https://id.example")
except jwt.PyJWTError as e:
    print(type(e).__name__)
```

```text
InvalidAudienceError
```

## When to use and when not to

- ✅ A FastAPI/Starlette API protected by provider tokens.
- ✅ A Python web application with sign-in through an OIDC provider.
- ❌ Implementing the signature and JWT parsing by hand.
- ❌ Accepting tokens without `audience` and `issuer`.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | JWT verification in PyJWT and FastAPI dependencies |
| [2. Advanced](advanced.en.md) | 401/403 codes, scopes, JWKS keys |
| [3. Expert](expert.en.md) | the OIDC client on Authlib, mistakes, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [Implementation in .NET](../11-implementation-in-dotnet/overview.en.md)
- - Theory: [Tokens and JWT](../04-tokens-and-jwt/overview.en.md), [OAuth 2.0](../06-oauth2/overview.en.md), [OpenID Connect](../07-openid-connect/overview.en.md)
- - Python: [Python](../../../python/overview.en.md)
- - [Track glossary](../../glossary.en.md)
