---
title: "Tokens and JWT: advanced"
lang: en
track: identity
kind: module
doc: advanced
slug: 04-tokens-and-jwt
part: 1
tags: [jwt, jws, access-token, refresh-token, token-validation, alg-none, jwks, revocation, clock-skew]
versions: ".NET 11, Microsoft.IdentityModel.JsonWebTokens 8.x, Python 3.14, RFC 7519, RFC 7515, RFC 8725, RFC 9068"
status: draft
updated: 2026-12-15
---

# Tokens and JWT: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## An asymmetric signature and the issuer's keys

`HS256` needs one shared secret at everyone who verifies; then any verifier can also **issue** tokens. For several services `RS256` or `ES256` is used: the private key stays with the issuer, the public one is handed to verifiers. RFC 7518 requires a key of at least 256 bits for `HS256` (the size of the hash output).

The issuer publishes the public keys as a **JWKS** (a set of JWKs, RFC 7517) at an address from the discovery document; in the token header `kid` says which key to verify with. This lets keys be changed without downtime: the old and the new one lie in the set at the same time.

Verified: an `RS256` signature with a 2048-bit key takes 256 bytes — the token is noticeably longer than with `HS256` (32 bytes).

## Algorithm substitution

If the verifier picks the algorithm from the token header while having only one key, the attacker issues a token with `alg=HS256` and signs it with an HMAC whose "secret" is the issuer's **public** key. Verified on a model:

```text
legit, naive  : ada
forged, naive : root
forged, strict: rejected: alg HS256 not allowed
legit, strict : ada
RS256 signature length: 256 bytes
```

The defence has two parts: the algorithm is fixed by configuration (an allow-list), and a key is bound to its own algorithm family. The same principle closes `alg=none`: verified above (`alg=none     rejected: alg 'none' not allowed`).

## Verifying claims

Verifying the signature is not enough. Mandatory checks per RFC 8725 and practice: the issuer (`iss`) is the one we trust; the recipient (`aud`) is exactly this service; the lifetime (`exp`, `nbf`); the token type where kinds of tokens get confused (`typ`, `at+jwt` for JWT access tokens, RFC 9068). Checking `aud` stops a token issued for service A from working on service B (verified in .NET: `SecurityTokenInvalidAudienceException`).

## Refresh tokens: rotation and reuse detection

Rotation: each refresh hands out a new refresh token and invalidates the previous one. If an "invalidated" token is presented again, it was probably stolen; the safe reaction is to revoke the whole family of tokens of this sign-in. Verified on a model:

```python
def refresh(self, t):
    rec = self.tokens.get(t)
    if rec is None or rec["family"] in self.dead_families:
        raise PermissionError("unknown or revoked")
    if rec["used"]:                                  # a used token came back: theft is likely
        self.dead_families.add(rec["family"])        # kill the whole family
        raise PermissionError("reuse detected, family revoked")
    rec["used"] = True
    return self.issue(rec["user"], rec["family"])
```

```text
rotated: True
replay: reuse detected, family revoked
legit after replay: unknown or revoked
```

A side effect: the legitimate client also loses access and must sign in again — the price of detecting theft.

## Revocation

A self-contained token is verified without contacting the server, so it is valid until `exp`. Ways to deal with it:

| Way | Cost |
|---|---|
| a short lifetime (minutes) | frequent refreshing |
| a list of revoked `jti` until their `exp` | a check on every request, a state store |
| introspection on the server | a server call on every request |
| revoking the refresh token | the access token lives to the end of its lifetime |

If instant revocation is mandatory and there is a single system, a server-side session is simpler ([sessions](../03-sessions-and-cookies/advanced.en.md)).

## Where to keep it on the client

In a browser tokens are not kept in `localStorage` and `sessionStorage`: any script of the page (XSS) will read them. For a web client a cookie with `HttpOnly` is more reliable ([sessions and cookies](../03-sessions-and-cookies/advanced.en.md)); for mobile and server clients — the platform's protected storage.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).
- [Application security · API security](../../../application-security/modules/11-api-security/basics.en.md).

## Sources

- [RFC 7518: JSON Web Algorithms (JWA), section 3.2](https://www.rfc-editor.org/rfc/rfc7518)
- [RFC 7517: JSON Web Key (JWK)](https://www.rfc-editor.org/rfc/rfc7517)
- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
- [RFC 9068: JWT Profile for OAuth 2.0 Access Tokens](https://www.rfc-editor.org/rfc/rfc9068)
