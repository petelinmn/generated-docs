---
title: "Quiz: implementation in Python"
lang: en
track: identity
kind: module
doc: quiz
slug: 12-implementation-in-python
part: 3
tags: [python, pyjwt, authlib, fastapi, dependency-injection, token-validation, jwks, oidc-client]
status: draft
updated: 2026-12-15
---

# Quiz: implementation in Python

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the `algorithms` parameter in `jwt.decode` set?

- A) an allow-list of permitted algorithms
- B) the lifetime
- C) the recipient
- D) the key

<details><summary>Answer</summary>

**A.** The algorithm is not taken from the token.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What error does a token for another recipient give?

- A) `ExpiredSignatureError`
- B) `InvalidSignatureError`
- C) `InvalidAudienceError`
- D) `InvalidAlgorithmError`

<details><summary>Answer</summary>

**C.** Verified by running.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 How to protect an endpoint in FastAPI?

- A) no need
- B) `Depends` on the token verification dependency
- C) a separate port
- D) CORS

<details><summary>Answer</summary>

**B.** An endpoint without the dependency is open.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What to return for a missing scope?

- A) 200
- B) 401
- C) 404
- D) 403

<details><summary>Answer</summary>

**D.** The token is valid, rights are missing.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What happens to an `alg=none` token?

- A) accepted
- B) accepted with `leeway`
- C) rejected with `InvalidAlgorithmError`
- D) leads to a 500

<details><summary>Answer</summary>

**C.** The algorithm is not in the allow-list.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What is `options={"require": [...]}` for?

- A) for encryption
- B) so that a missing claim makes the token invalid
- C) for the cache
- D) for CORS

<details><summary>Answer</summary>

**B.** For example `exp`, `iss`, `aud`, `sub`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `verify_signature=False` do?

- A) speeds up verification
- B) verifies the signature twice
- C) enables `none`
- D) reads claims without verifying the signature

<details><summary>Answer</summary>

**D.** Not for access decisions.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where to attach protection so it is not forgotten?

- A) at the router level
- B) only in `main`
- C) in the browser
- D) in `.env`

<details><summary>Answer</summary>

**A.** Plus a test walking the routes.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `leeway=30` give?

- A) a 30-minute token lifetime
- B) 30 attempts
- C) a 30-second time tolerance
- D) 30 keys

<details><summary>Answer</summary>

**C.** Verified: one expired by 10 s is accepted.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How to get the verification key for a provider's token?

- A) from the token
- B) `PyJWKClient`: JWKS, `kid`, a cache
- C) from a cookie
- D) from `localStorage`

<details><summary>Answer</summary>

**B.** Keys are not taken from the token.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Why should the error type not be returned to the client in production?

- A) it is too long
- B) HTTP forbids it
- C) it breaks JSON
- D) it helps guessing; the reason goes to the log

<details><summary>Answer</summary>

**D.** The client gets a generic 401.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What is a synchronous `PyJWKClient` dangerous for in an async application?

- A) it blocks the event loop on a network request
- B) it encrypts tokens
- C) it disables `aud`
- D) it requires Docker

<details><summary>Answer</summary>

**A.** Cache and refresh off the hot path.
→ [Expert](expert.en.md)

</details>
