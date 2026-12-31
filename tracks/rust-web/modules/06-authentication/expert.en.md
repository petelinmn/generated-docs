---
title: "06 · Authentication and security: expert"
lang: en
track: rust-web
kind: module
doc: expert
slug: 06-authentication
part: 2
tags: [rust, axum, authentication, jwt, password-hashing, cors]
versions: "Rust 1.101, axum 0.8, argon2 0.6, jsonwebtoken 12"
status: draft
updated: 2026-12-31
---

# 06 · Authentication and security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Threats and remedies

| Threat | Remedy |
|---|---|
| CSRF: a foreign site sends a form with your cookie | `SameSite`, checking `Origin` of changing requests |
| guessing passwords | rate limiting by name and address |
| stealing a cookie through XSS | `HttpOnly`, CSP, escaping |
| session fixation | a new identifier after sign-in |
| interception | HTTPS, HSTS |
| timing: a faster answer for an unknown name | verify a dummy hash |

In the example of the basics the name is compared **after** verifying the hash, so the response time does not reveal its existence.

## TLS

Most often HTTPS ends at a reverse proxy or a load balancer, and the service listens on an internal address. Without a proxy, `axum-server` with rustls takes the certificate itself.

> ⚠️ Verify: the `axum-server` setup is not shown here and was not run.

Behind a proxy the real client address comes in `X-Forwarded-For`. The header may be trusted only if the request came from your proxy: otherwise anyone can forge it.

## Response headers

| Header | Purpose |
|---|---|
| `Strict-Transport-Security` | HTTPS only |
| `Content-Security-Policy` | where scripts are allowed from |
| `X-Content-Type-Options: nosniff` | do not guess the type |
| `Cache-Control: no-store` | do not cache personal answers |

## Gotchas

- Secrets (API keys, webhook signatures) must not be compared with `==`: the time depends on the matching part. Use `subtle::ConstantTimeEq` or hash both sides.
- Parallel sign-ins of 19 MiB each can exhaust memory: limit the number of simultaneous checks with a `Semaphore`.
- A token in `localStorage` is available to any script of the page.
- `Debug` of a struct with a password prints it into the log.
- The signing key is kept in secrets, not in the repository, and can be rotated: the `kid` header lets you hold two keys.

## Interview questions

<details>
<summary>How does authentication differ from authorization?</summary>


The former establishes identity, the latter rights.


</details>

<details>
<summary>Why Argon2 and not SHA-256 for passwords?</summary>


It is slow and needs memory, so guessing is expensive.


</details>

<details>
<summary>What is the salt for?</summary>


Equal passwords give different hashes, ready tables are useless.


</details>

<details>
<summary>How does 401 differ from 403?</summary>


It is unknown who you are, and it is known but not allowed.


</details>

<details>
<summary>How to revoke a JWT?</summary>


Before expiry only with a revocation list; that is why the lifetime is short.


</details>

<details>
<summary>Is a JWT encrypted?</summary>


No, only signed.


</details>

<details>
<summary>Does CORS protect the server?</summary>


No, it is a browser limit on reading the answer.


</details>

<details>
<summary>Why is the password check in `spawn_blocking`?</summary>


It occupies the processor and would stop other tasks.


</details>

<details>
<summary>What does `SameSite=Lax` do?</summary>


Does not send the cookie with cross-site requests except following a link.


</details>

<details>
<summary>How to check that an order belongs to the user?</summary>


With a condition in the database query.


</details>

## Code review checklist

- Passwords and tokens do not get into the log.
- The cookie has `HttpOnly`, `Secure`, `SameSite`.
- The JWT algorithm, `exp` and `aud` are checked.
- Access to the object is checked, not only the role.
- Sign-in is rate limited.

## Related materials

- [Extractors and responses](../02-extractors-and-responses/overview.en.md)
- [Middleware](../03-middleware/overview.en.md)
- [Authentication and security (Go)](../../../go-web/modules/06-authentication/overview.en.md)
- [The runtime and tasks (Rust async)](../../../rust-async/modules/02-runtime-and-tasks/overview.en.md)

## Sources

- [OWASP: session management](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [OWASP: CSRF prevention](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html)
- [Validation](https://docs.rs/jsonwebtoken/12/jsonwebtoken/struct.Validation.html)
