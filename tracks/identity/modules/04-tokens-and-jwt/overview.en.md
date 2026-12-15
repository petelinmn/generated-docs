---
title: "Tokens and JWT"
lang: en
track: identity
kind: module
doc: overview
slug: 04-tokens-and-jwt
part: 1
levels: [1, 2, 3, 4]
tags: [jwt, jws, access-token, refresh-token, token-validation, alg-none, jwks, revocation, clock-skew]
versions: ".NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14, RFC 7519, RFC 7515, RFC 8725, RFC 9068"
status: draft
updated: 2026-12-15
---

# Tokens and JWT

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A token is a self-contained statement about a subject with a signature: a service verifies it itself, with no trip to a session store. The most common format is JWT (JSON Web Token, RFC 7519): three parts (header, payload, signature) in Base64url. The signature guards against forgery but does not hide the content, and an issued token cannot be revoked before it expires — so verification (algorithm, signature, `iss`, `aud`, `exp`) and a short lifetime are mandatory.

## Key ideas

- JWT = `header.payload.signature`, each part in Base64url; the payload is readable by anyone, the signature only confirms integrity.
- The signature is symmetric (HMAC, `HS256`: one secret at the issuer and the verifier) or asymmetric (`RS256`, `ES256`: the private key at the issuer, the public key for everyone).
- The verifier must check the algorithm (against an allow-list), the signature, the issuer (`iss`), the recipient (`aud`) and the lifetime (`exp`, `nbf`).
- The algorithm comes from configuration, not from the token header: otherwise `alg=none` and algorithm substitution are possible.
- An access token lives for minutes; a long session is maintained by a refresh token with rotation and reuse detection.
- A self-contained token cannot be revoked instantly: you need a short lifetime, a revocation list (`jti`) or a server-side check (introspection).
- Secrets and excess personal data do not go into a JWT: any holder of the token sees the payload.

## Minimal example

```python
import base64, json
payload = "eyJzdWIiOiJhZGEiLCJleHAiOjE5MDB9"
print(json.loads(base64.urlsafe_b64decode(payload + "=" * (-len(payload) % 4))))
```

```text
{'sub': 'ada', 'exp': 1900}
```

## When to use and when not to

- ✅ Service-to-service calls and APIs: a short-lived access token that is verified locally.
- ✅ Many issuers and verifiers: an asymmetric signature and published keys (JWKS).
- ❌ An ordinary website with one server: a server-side session is simpler and safer ([sessions and cookies](../03-sessions-and-cookies/overview.en.md)).
- ❌ Keeping secrets or data that must stay hidden in the token.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the JWT structure, the signature, verification |
| [2. Advanced](advanced.en.md) | access and refresh tokens, rotation |
| [3. Expert](expert.en.md) | gotchas (`alg=none`, algorithm substitution), JWKS, revocation, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [Sessions and cookies](../03-sessions-and-cookies/overview.en.md)
- - Basics: [Authentication and authorization](../01-authn-vs-authz/overview.en.md)
- - Signatures and HMAC: [Cryptography · digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md), [hashes and MAC](../../../cryptography/modules/02-hashes-and-mac/overview.en.md)
- - API security: [Application security · API](../../../application-security/modules/11-api-security/overview.en.md)
- - In ASP.NET Core: [Authentication](../../../aspnet-core/modules/09-authentication/overview.en.md)
- - [Track glossary](../../glossary.en.md)
