---
title: "OpenID Connect"
lang: en
track: identity
kind: module
doc: overview
slug: 07-openid-connect
part: 2
levels: [1, 2, 3, 4]
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
versions: "OpenID Connect Core 1.0, .NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14"
status: draft
updated: 2026-12-15
---

# OpenID Connect

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

OpenID Connect (OIDC) is an identity layer on top of OAuth 2.0: the application learns **who** signed in. The result of sign-in is a signed ID token (a JWT) with claims about the user and about the sign-in itself; further data is on the `userinfo` endpoint. The provider describes itself with a discovery document `/.well-known/openid-configuration`. The application must verify the ID token: the signature, `iss`, `aud`, `exp` and `nonce`.

## Key ideas

- OIDC = OAuth 2.0 + an ID token: the request has the scope `openid`, the response has an `id_token`.
- The ID token is addressed to the **client** (`aud` = its `client_id`) and says who signed in and how; the access token is addressed to the API.
- The stable user identifier is the pair (`iss`, `sub`); email changes and is not an identifier.
- `nonce` binds the token to a specific sign-in attempt and protects against replay.
- The discovery document (`/.well-known/openid-configuration`) holds the endpoint addresses and `jwks_uri`.
- The scopes `profile`, `email`, `address`, `phone` request groups of standard claims.
- Reading claims ≠ verifying the token: validation is the application's duty.

## Minimal example

```python
import hashlib, base64
d = hashlib.sha256(b"jHkWEdUXMU1BwAsC4vtUsZwnNvTIxEl0z9K3vx5KF0Y").digest()
print(base64.urlsafe_b64encode(d[:16]).rstrip(b"=").decode())
```

```text
77QmUPtjPfzWtF2AnpK9RQ
```

## When to use and when not to

- ✅ Sign-in through an external provider (corporate, social).
- ✅ Single sign-on (SSO) between applications.
- ❌ Using an access token as proof of sign-in: the ID token is for that.
- ❌ Identifying a user by email instead of (`iss`, `sub`).

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the ID token, scopes and claims, `userinfo` |
| [2. Advanced](advanced.en.md) | the discovery document and JWKS |
| [3. Expert](expert.en.md) | verifying the ID token, `nonce`, `at_hash`, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [OAuth 2.0](../06-oauth2/overview.en.md)
- - Tokens: [Tokens and JWT](../04-tokens-and-jwt/overview.en.md)
- - Sessions: [Sessions and cookies](../03-sessions-and-cookies/overview.en.md)
- - In ASP.NET Core: [Authentication](../../../aspnet-core/modules/09-authentication/overview.en.md)
- - [Track glossary](../../glossary.en.md)
