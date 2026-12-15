---
title: "OAuth 2.0"
lang: en
track: identity
kind: module
doc: overview
slug: 06-oauth2
part: 2
levels: [1, 2, 3, 4]
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
versions: "RFC 6749, RFC 6750, RFC 7636, RFC 9700, .NET 11, Python 3.14"
status: draft
updated: 2026-12-15
---

# OAuth 2.0

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

OAuth 2.0 (RFC 6749) is a protocol of **delegated access**: an application gets a token with limited rights from an authorization server and calls an API on behalf of the user without knowing their password. The main flow for user-facing applications is the authorization code with PKCE; for service-to-service calls — client credentials. OAuth answers "what is the application allowed to do", not "who is the user" (that is OpenID Connect).

## Key ideas

- Four roles: the resource owner (the user), the client (the application), the authorization server (issues tokens), the resource server (the API).
- The main flow is the authorization code: the browser goes to the authorization server, comes back with a one-time code, the client exchanges the code for a token.
- PKCE (RFC 7636) binds the code exchange to whoever started the flow: a stolen code without the `code_verifier` is useless.
- Client credentials — a token for the application itself (no user): service-to-service calls.
- A scope (`scope`) limits the token's rights; a token for an API is checked by `aud` and `scope`.
- `redirect_uri` is compared with the registered one by exact string; `state` protects against request forgery.
- Implicit and the resource owner password (ROPC) are not used: RFC 9700.

## Minimal example

```python
import base64, hashlib
v = "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk"
print(base64.urlsafe_b64encode(hashlib.sha256(v.encode()).digest()).rstrip(b"=").decode())
```

```text
E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM
```

## When to use and when not to

- ✅ A third-party application calls an API on behalf of a user.
- ✅ One service calls another on its own behalf (client credentials).
- ✅ Single sign-on through a provider: on top of OAuth — [OpenID Connect](../07-openid-connect/overview.en.md) (module 07).
- ❌ Using an OAuth access token as proof of the user's identity.
- ❌ Handing the user's password to the client (ROPC).

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | roles, flows, the authorization code with PKCE |
| [2. Advanced](advanced.en.md) | client credentials, scope, refreshing tokens |
| [3. Expert](expert.en.md) | checking `redirect_uri` and `state`, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [Authorization models](../05-authorization-models/overview.en.md)
- - Tokens: [Tokens and JWT](../04-tokens-and-jwt/overview.en.md)
- - Next module: [OpenID Connect](../07-openid-connect/overview.en.md)
- - Attacks: [Application security · API](../../../application-security/modules/11-api-security/overview.en.md)
- - Hashes: [Cryptography · hashes](../../../cryptography/modules/02-hashes-and-mac/overview.en.md)
- - [Track glossary](../../glossary.en.md)
