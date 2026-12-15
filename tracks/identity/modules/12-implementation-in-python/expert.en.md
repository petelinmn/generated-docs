---
title: "Implementation in Python: expert"
lang: en
track: identity
kind: module
doc: expert
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
versions: "Python 3.14, PyJWT 2.15, FastAPI 0.168, Authlib 1.9"
status: draft
updated: 2026-12-15
---

# Implementation in Python: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Verification in PyJWT.** `jwt.decode(token, key, algorithms=[...], audience=..., issuer=...)` checks the signature and the lifetime; `algorithms` is mandatory — it is an allow-list; `audience`/`issuer` switch on the `aud`/`iss` checks; `leeway` is the tolerance; `options={"require": [...]}` makes claims mandatory. The errors are subclasses of `jwt.PyJWTError` (`ExpiredSignatureError`, `InvalidAudienceError`, `InvalidSignatureError`, `InvalidAlgorithmError`). Verified by running: `alg=none` → `InvalidAlgorithmError`.

**FastAPI dependencies.** Token verification is moved into a dependency (`Depends`) that is attached to endpoints; a second-level dependency (`require_scope`) is built on top of the first. So the check happens once per request and is not forgotten: an endpoint without the dependency is open (verified: `/public`).

**Response codes.** No or an invalid token → 401 with the header `WWW-Authenticate: Bearer`; a valid token without rights → 403.

**Provider keys.** With an asymmetric signature the key is taken from the JWKS by the token's `kid` (`PyJWKClient` caches the set) and the algorithms are limited (`RS256`).

**The OIDC client.** Authlib reads the provider's metadata, creates `state`/`nonce` and PKCE (`code_challenge_method: S256`), parses the ID token; the PKCE function gives the RFC 7636 test vector. Session storage is separate (a cookie).

> ⚠️ Verify: the `PyJWKClient` snippet was not run (a key server is needed; there is no Docker in this environment). The rest of the code above was verified by running. The Authlib client registration was verified only up to creating the object: the sign-in through a provider itself was not performed.

## Reference

| Task | Tool |
|---|---|
| verifying a JWT | `jwt.decode(..., algorithms, audience, issuer)` |
| provider keys | `PyJWKClient` |
| protecting endpoints | `Depends(current_claims)` |
| a scope | `Depends(require_scope("..."))` |
| the OIDC client | Authlib `OAuth.register(...)` |
| time tolerance | `leeway=` |

## Gotchas

### Gotcha 1. Decoding without verification

`verify_signature=False` or `jwt.decode(token, options={"verify_signature": False})` reads claims of a forgery; use only for debugging, not for decisions.

### Gotcha 2. `algorithms` not set

The parameter is mandatory in modern PyJWT versions; set an allow-list explicitly.

### Gotcha 3. The `aud` check not enabled

Without `audience=` a token for another service passes; verified: `wrong audience 401`.

### Gotcha 4. A forgotten dependency

An endpoint without `Depends` is public; use a shared router with the dependency or a check in tests.

### Gotcha 5. Leaking details in an error

The example returns the error type for learning; in production do not reveal the reason to the client, write it to the log.

### Gotcha 6. Downloading the JWKS on every request

A cache is needed (`PyJWKClient` caches) and rate-limited refresh on an unknown `kid`.

## Code review checklist

- [ ] `algorithms` is an allow-list; `audience` and `issuer` are set; mandatory claims are listed.
- [ ] Verification is in a dependency/a shared router; no endpoints with forgotten protection.
- [ ] 401 with `WWW-Authenticate`, 403 for insufficient rights.
- [ ] Keys from a JWKS with a cache; symmetric keys ≥ 256 bits from configuration.
- [ ] No `verify_signature=False` in decision code.
- [ ] Secrets from the environment, not from the repository.
- [ ] Tests for 401/403 and forgery (`none`, another `aud`).

## Interview questions

**1. What must be passed to `jwt.decode`?**

<details><summary>Answer</summary>

The key and `algorithms`; for safety — `audience` and `issuer`.

</details>

**2. (Trick) (Trick) What does `verify_signature=False` do?**

<details><summary>Answer</summary>

Returns claims without verifying the signature, i.e. of any forgery; must not be used for decisions.

</details>

**3. How to organize verification in FastAPI?**

<details><summary>Answer</summary>

A `Depends` dependency attached to endpoints or a router; scope dependencies on top of it.

</details>

**4. 401 or 403?**

<details><summary>Answer</summary>

401 — no/invalid token; 403 — no rights.

</details>

**5. What is `WWW-Authenticate` for?**

<details><summary>Answer</summary>

Tells the client the authentication scheme (Bearer) in a 401 response.

</details>

**6. (Trick) (Trick) What happens to an `alg=none` token?**

<details><summary>Answer</summary>

Rejected: `InvalidAlgorithmError`, since the algorithm is not in the allow-list.

</details>

**7. How to get the key to verify a provider's token?**

<details><summary>Answer</summary>

`PyJWKClient`: a set of keys from the JWKS, chosen by `kid`, cached.

</details>

**8. What is Authlib for?**

<details><summary>Answer</summary>

An OAuth/OIDC client: provider metadata, `state`/`nonce`, PKCE, parsing the ID token.

</details>

**9. (Trick) (Trick) What does `leeway` give?**

<details><summary>Answer</summary>

A time tolerance for `exp`/`nbf`; a token slightly past its lifetime is still accepted (verified: `within leeway 200`).

</details>

**10. How not to forget to protect an endpoint?**

<details><summary>Answer</summary>

A shared router with the dependency and tests that list routes without protection.

</details>

## Cheat sheet

```text
jwt.decode(token, key, algorithms=[...], audience=, issuer=, leeway=)
Depends(current_claims) → Depends(require_scope(...))
401 + WWW-Authenticate: no/invalid token; 403: no rights
PyJWKClient: JWKS + kid + cache
```

## Related materials

- [Advanced](advanced.en.md), [Tokens and JWT](../04-tokens-and-jwt/expert.en.md), [OAuth 2.0](../06-oauth2/expert.en.md)

## Sources

- [PyJWT: Usage examples](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [FastAPI: Security](https://fastapi.tiangolo.com/tutorial/security/)
- [Authlib: OAuth clients](https://docs.authlib.org/en/latest/client/index.html)
- [RFC 7636: PKCE](https://www.rfc-editor.org/rfc/rfc7636)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
