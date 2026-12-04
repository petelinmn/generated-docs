---
title: "Authentication in FastAPI: scale and edges"
lang: en
track: python
kind: recipe
doc: expert
slug: fastapi-auth
part: 2
tags: [authentication,authorization,jwt,oauth2,fastapi,password-hashing,refresh-token]
versions: "Python 3.15, FastAPI 0.165, PyJWT 2.15.1, pwdlib 0.4.2"
status: draft
updated: 2026-12-04
---

# Authentication in FastAPI: scale and edges

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md) and [production](advanced.en.md). The examples were run on Python 3.15.2, PyJWT 2.15.1 (`pyjwt[crypto]`).

## Scale: several services

When many services check tokens, a shared HS256 secret is inconvenient: every service would be able to issue tokens. Then asymmetric keys are used.

## Asymmetric keys and JWKS

```python
import jwt
from cryptography.hazmat.primitives.asymmetric import rsa

private_key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
public_key = private_key.public_key()

token = jwt.encode({"sub": "ann"}, private_key, algorithm="RS256", headers={"kid": "key-2026-01"})
print(jwt.get_unverified_header(token))
print(jwt.decode(token, public_key, algorithms=["RS256"]))          # services verify with the public key only
jwk = jwt.algorithms.RSAAlgorithm.to_jwk(public_key, as_dict=True)
print(sorted(jwk))                                                   # what a JWKS endpoint publishes
```

```text
{'alg': 'RS256', 'kid': 'key-2026-01', 'typ': 'JWT'}
{'sub': 'ann'}
['e', 'key_ops', 'kty', 'n']
```

The issuer (the login service) signs with the private key, other services verify with the **public** one without being able to issue tokens. The public keys are published at the JWKS address (`/.well-known/jwks.json`) in JWK format; the `kid` in the header says which key to check with — this is key rotation: a new key is added, the old one is removed after the tokens issued with it expire. PyJWT can fetch a JWKS (`PyJWKClient`).

## Gotchas

```python
import jwt

forged = jwt.encode({"sub": "admin"}, None, algorithm="none")        # an unsigned token
print(forged.endswith("."), "| signature part is empty")
try:
    jwt.decode(forged, "k" * 32, algorithms=["HS256"])
except jwt.InvalidTokenError as e:
    print("rejected:", type(e).__name__, "-", e)
```

```text
True | signature part is empty
rejected: InvalidAlgorithmError - The specified alg value is not allowed
```

- **Algorithm substitution.** If you trust `alg` from the token header, an attacker substitutes `none` (no signature) or `HS256`, signing the token with the *public* key as the secret. Protection: an explicit `algorithms` list, one key — one algorithm.
- **A weak key.** PyJWT warns (`InsecureKeyLengthWarning`) for an HMAC key shorter than recommended (32 bytes for HS256); the key must be random, not a word.
- **The payload is not secret.** A token is readable without the key; personal data goes to the database, the token holds only an identifier.
- **Clocks.** Clock skew gives false "token not yet valid/expired": allow a small `leeway`.
- **401 vs 403 vs 404.** For other people's resources 404 is sometimes returned so as not to reveal their existence.
- **Timing.** Compare secrets with `secrets.compare_digest`, not `==`.
- **CORS is not protection.** It restricts the browser, not access to the API.
- **Trusting a token's `kid`.** Do not load keys from an arbitrary URL taken from the token.

## Token revocation

A stateless JWT is valid until `exp` and cannot be revoked by itself. Practices: a short access token (minutes) + a revocable refresh token; a blacklist of `jti` in a fast store (Redis) with a TTL up to `exp`; a token version on the user (a password change increments the version and invalidates old tokens); a key change in extreme cases. Each approach brings state back — a trade-off of "stateless" against "manageable".

## Token storage

- **`localStorage`/`sessionStorage`**: available to any script on the page (XSS).
- **A cookie `HttpOnly; Secure; SameSite=…`**: not available to JavaScript but sent automatically by the browser, so CSRF protection is needed (`SameSite`, a CSRF token).
- **Mobile and server clients**: the OS secure store / secrets.

The choice depends on the threat model; for a browser app on your own domain a session cookie is often simpler and safer.

## Alternatives

- **Server-side sessions** (a cookie + a store): simple revocation, but state on the server.
- **OAuth2/OIDC providers** (Keycloak, Auth0, Entra ID, Google): login, MFA, keys and revocation on the provider's side; the application checks tokens (Authlib).
- **Opaque tokens + introspection**: a random string, the server asks a store; revocation is instant.
- **PASETO**: tokens with stricter rules for choosing algorithms.
- **fastapi-users, Authlib**: ready solutions for registration, email confirmation and password reset.

## Interview questions

<details><summary>1. How does authentication differ from authorization?</summary>

Authentication — who you are (checking a password/token, response 401); authorization — what you may do (roles, permissions, response 403).

→ [basics](basics.en.md#the-task)

</details>

<details><summary>2. Why are passwords stored with argon2 rather than SHA-256?</summary>

A plain fast hash is brute-forced at billions of attempts per second; argon2/bcrypt/scrypt are deliberately slow and memory-hungry, with a salt per password.

→ [basics](basics.en.md#password-hash)

</details>

<details><summary>3. What is inside a JWT and who can read it?</summary>

Three parts: a header, a payload (claims), a signature. The payload is only base64url-encoded — anyone can read it; the signature protects from forgery, not from reading. Do not put secrets in a token.

→ [basics](basics.en.md#what-a-jwt-is)

</details>

<details><summary>4. Which claims should be checked when decoding?</summary>

The signature and algorithm (the `algorithms` list), the `exp` lifetime, and also the issuer `iss` and audience `aud`; required fields — `options={"require": [...]}`.

→ [advanced](advanced.en.md#claims-and-lifetime)

</details>

<details><summary>5. When 401 and when 403?</summary>

401 — it could not be determined who you are (no/bad token), `WWW-Authenticate` is added; 403 — you are known but lack permission.

→ [advanced](advanced.en.md#roles)

</details>

<details><summary>6. Why refresh tokens and how to protect them?</summary>

The access token is short (minutes), the refresh one is long: the user does not enter the password again. Refresh tokens are kept in a store, made single-use (rotation), with a `typ` and the ability to revoke.

→ [advanced](advanced.en.md#refresh-tokens)

</details>

<details><summary>7. What is an algorithm-substitution attack?</summary>

If the server trusts `alg` from the header, an attacker substitutes `none` or `HS256` with the public key as the secret. Always set `algorithms=[...]` explicitly.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>8. How do you revoke a JWT before it expires?</summary>

By itself it is stateless and valid until `exp`. Options: a short lifetime + refresh, a list of revoked `jti` (in Redis), a token version on the user, a key change.

→ [expert](expert.en.md#token-revocation)

</details>

<details><summary>9. Why is RS256 better than HS256 across several services?</summary>

Only the issuer holds the private key that signs; other services verify with the public one (JWKS) without being able to issue tokens. With HS256 everyone has the shared secret.

→ [expert](expert.en.md#asymmetric-keys-and-jwks)

</details>

<details><summary>10. Where do you store the token in a browser?</summary>

`localStorage` is available to any XSS script; an `HttpOnly; Secure; SameSite` cookie is not available to JavaScript but needs CSRF protection. There is no universal answer — choose by threat model.

→ [expert](expert.en.md#token-storage)

</details>


## Related materials

- [Production](advanced.en.md)
- [Recipe: background tasks](../background-tasks/overview.en.md)
- [C#: JWT authentication](../../../csharp/recipes/jwt-auth/overview.en.md)

## Sources

- [PyJWT: Usage — asymmetric keys, JWKS, PyJWKClient](https://pyjwt.readthedocs.io/en/stable/usage.html)
- [RFC 7517: JSON Web Key (JWK)](https://www.rfc-editor.org/rfc/rfc7517)
- [RFC 8725: JSON Web Token Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725)
- [OWASP: JSON Web Token Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/JSON_Web_Token_for_Java_Cheat_Sheet.html)
- [OWASP: Session Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [Authlib: OAuth 2 / OIDC](https://docs.authlib.org/en/latest/)
