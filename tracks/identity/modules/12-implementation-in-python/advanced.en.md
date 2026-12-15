---
title: "Implementation in Python: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
versions: "Python 3.14, PyJWT 2.15, FastAPI 0.168, Authlib 1.9"
status: draft
updated: 2026-12-15
---

# Implementation in Python: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The structure of protection

So as not to forget protection, attach the dependency at the router level, not on individual functions:

```python
from fastapi import APIRouter
orders = APIRouter(prefix="/orders", dependencies=[Depends(current_claims)])
```

Open routes go to a separate router. Add a test that walks all the application's routes and checks that without a token the protected ones answer 401.

## Checking ownership

A scope and a role are "may it at all". Ownership of an object is checked in the data query (`WHERE id = :id AND owner = :sub`), and `sub` comes from the verified claims ([authorization models](../05-authorization-models/advanced.en.md)).

## Async and blocking

`PyJWKClient` makes synchronous network requests: in an async application cache the key set and refresh it off the hot path (at startup and on a schedule), or move the call to a thread pool.

## Error messages

The error type in the response in the example is for learning. In production the client gets a generic 401 and the reason (`ExpiredSignatureError` and others) goes to the log: this does not help guessing.

## Testing

Test tokens are issued with a test key and the scenarios are checked: no token, expired, another `aud`, a wrong signature, `alg=none`, a missing scope, the `leeway` boundary. As in the example above.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Identity providers](../08-identity-providers/advanced.en.md).

## Sources

- [PyJWT: Usage examples](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [FastAPI: Security](https://fastapi.tiangolo.com/tutorial/security/)
- [Authlib: OAuth clients](https://docs.authlib.org/en/latest/client/index.html)
- [RFC 7636: PKCE](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
