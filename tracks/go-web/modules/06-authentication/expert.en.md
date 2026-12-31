---
title: "06 · Authentication and security: expert"
lang: en
track: go-web
kind: module
doc: expert
slug: 06-authentication
part: 2
tags: [golang, authentication, sessions, jwt, cors, csrf, tls]
versions: "Go 1.27; golang-jwt 5.4; x/crypto 0.62"
status: draft
updated: 2026-12-31
---

# 06 · Authentication and security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## JWT attacks

| Attack | Protection |
|---|---|
| `alg: none` | `WithValidMethods` |
| swapping RS256 for HS256 with the public key as the secret | a fixed algorithm, key type checks |
| guessing a weak HMAC secret | a random key of at least 32 bytes |
| replaying a stolen token | a short lifetime, TLS |
| a token for another service | checking `aud` and `iss` |

## Keys and revocation

Several keys are told apart by the `kid` header; a provider publishes public keys as a JWKS set. Revocation is done with a short access token and a revocable refresh token.

## Gotchas

- `jwt.Parse` without checking the error and `Valid` is a common hole: claims may be filled even on an error.
- `==` for secrets takes varying time; use `subtle.ConstantTimeCompare` or compare hashes.
- A missing user answers faster than a wrong password: timing reveals names. Compare with a dummy hash.
- No limit on login attempts exists anywhere by default.
- A `context` key of type `string` may collide with someone else's; declare your own type.

## Interview questions

<details>
<summary>Authentication and authorisation?</summary>


Who it is and what they may do.


</details>

<details>
<summary>Why not SHA-256 for passwords?</summary>


Too fast.


</details>

<details>
<summary>Is a JWT encrypted?</summary>


Usually only signed.


</details>

<details>
<summary>How to revoke a JWT?</summary>


Not directly; a short lifetime or a revocation list.


</details>

<details>
<summary>What is CSRF?</summary>


A request from another page with the user's cookie.


</details>

<details>
<summary>Does CORS protect from CSRF?</summary>


No.


</details>

<details>
<summary>Why `HttpOnly`?</summary>


A script cannot read the cookie.


</details>

<details>
<summary>What is session fixation?</summary>


Forcing a known identifier on a victim; issue a new one after login.


</details>

<details>
<summary>Why check `aud`?</summary>


So that a token for another service does not fit.


</details>

<details>
<summary>How to compare secrets?</summary>


In constant time.


</details>

## Code review checklist

- Passwords are hashed with a slow function.
- Cookies have `HttpOnly`, `Secure`, `SameSite`.
- The JWT algorithm and claims are verified.
- Changing requests are protected from CSRF.
- Object ownership is checked.

## Related materials

- [Validation and errors](../05-validation-and-errors/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Application security](../../../application-security/overview.en.md)

## Sources

- [RFC 8725: JWT Best Current Practices](https://www.rfc-editor.org/rfc/rfc8725.html)
- [crypto/subtle](https://pkg.go.dev/crypto/subtle)
- [OWASP: Session Management](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
