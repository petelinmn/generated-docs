---
title: "08 · Authentication and authorization: expert"
lang: en
track: fastapi
kind: module
doc: expert
slug: 08-security
part: 2
tags: [fastapi, authentication, authorization, jwt, oauth2, password-hashing]
versions: "FastAPI 0.170, PyJWT 2.15, pwdlib 0.4; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 08 · Authentication and authorization: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Where to keep a token in a browser

| Place | Does XSS steal it | CSRF |
|---|---|---|
| `localStorage` | yes | no |
| a cookie `HttpOnly; Secure; SameSite=Lax` | no, but a script can send requests | protection is needed |
| the memory of the page | only while it is open | no |

For your own site a session in a cookie is simpler and more reliable. Checking `Origin` or a CSRF token is added to changing requests.

## An external provider

Writing your own login is not obligatory. A provider (Keycloak, Entra ID, Auth0) signs a token with a private key, and the service checks it with a public one from JWKS:

| Check | Without it |
|---|---|
| the signature, `RS256`/`ES256` | a forgery |
| `iss` | a token of a foreign provider |
| `aud` | a token issued to another service |
| `exp`, `nbf` | an expired token |

`jwt.PyJWKClient(url)` loads and caches the keys. The login flow for a browser and a phone is authorization code with PKCE; the password flow from the tutorial is excluded by OAuth 2.1 and suits only your own simple login.

> ⚠️ Verify: work with a real provider was not run in the module.

## A `fastapi.security` reference

| Class | Where it takes from |
|---|---|
| `OAuth2PasswordBearer` | the header `Authorization: Bearer` |
| `HTTPBearer`, `HTTPBasic` | the same, and a name with a password |
| `APIKeyHeader`, `APIKeyCookie`, `APIKeyQuery` | your own header, a cookie, a parameter |
| `OpenIdConnect` | only a description in OpenAPI |

These classes **extract** data and describe it in the documentation; your code checks it. `auto_error=False` returns `None` instead of an error.

## Gotchas

- `algorithms` from the header of the token itself is a classic vulnerability: the server gives the list.
- A short HS256 key is guessed without contacting the server: at least 32 random bytes are needed.
- Argon2 in an `async def` stops the event loop for tens of milliseconds: a login is declared with `def`.
- `HTTPBasic` is compared through `secrets.compare_digest` over bytes.
- An API key in an address gets into proxy logs.
- A role inside a JWT is valid until its end even if it was taken away.
- `dependencies=[Depends(...)]` on a router does not act on addresses added past it.

## Interview questions

<details>
<summary>How does `401` differ from `403`?</summary>


The former means the identity is not established, the latter that rights are insufficient.


</details>

<details>
<summary>Is a JWT encrypted?</summary>


No, only signed; JWE exists for encryption.


</details>

<details>
<summary>How to revoke a JWT?</summary>


A short lifetime, a list of revoked `jti`s or a user version in the database.


</details>

<details>
<summary>Why Argon2 and not SHA-256?</summary>


SHA-256 is fast: billions are tried per second.


</details>

<details>
<summary>What is the `alg: none` attack?</summary>


A token without a signature accepted by a server that trusts the header.


</details>

<details>
<summary>HS256 or RS256?</summary>


One service, HS256; many verify, RS256: a public key is enough for them.


</details>

<details>
<summary>What is BOLA?</summary>


Access to someone else's object by a number; cured by selecting by the owner.


</details>

<details>
<summary>Why a refresh token?</summary>


So that an access token lives for minutes, a login for weeks, and it can be revoked.


</details>

<details>
<summary>When is CSRF protection needed?</summary>


When a browser attaches a cookie by itself.


</details>

<details>
<summary>How to limit guessing?</summary>


Counters by name and address, a delay, a second factor.


</details>

## Code review checklist

- Every address is either protected or explicitly public.
- Objects are selected by the owner.
- The algorithms, `iss` and `aud` are given by the server.
- Secrets are neither in code nor in logs.
- A login error does not reveal what exactly is wrong.

## Related materials

- [Dependency injection](../04-dependencies/overview.en.md)
- [Authentication and permissions in Django](../../../django/modules/06-auth-and-permissions/overview.en.md)
- [API security](../../../application-security/modules/11-api-security/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)

## Sources

- [FastAPI: security reference](https://fastapi.tiangolo.com/reference/security/)
- [RFC 8725: JWT best current practices](https://www.rfc-editor.org/rfc/rfc8725)
