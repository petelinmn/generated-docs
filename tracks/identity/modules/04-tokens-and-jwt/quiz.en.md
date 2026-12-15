---
title: "Quiz: tokens and JWT"
lang: en
track: identity
kind: module
doc: quiz
slug: 04-tokens-and-jwt
part: 1
tags: [jwt, jws, access-token, refresh-token, token-validation, alg-none, jwks, revocation, clock-skew]
status: draft
updated: 2026-12-15
---

# Quiz: tokens and JWT

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Is the payload of a JWT (JWS) encrypted?

- A) yes, with the issuer's key
- B) yes, Base64url
- C) no, it is encoding; anyone reads the payload
- D) only the `sub` claim

<details><summary>Answer</summary>

**C.** The signature protects integrity, it does not hide data.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which claim says whom the token is intended for?

- A) `aud`
- B) `iss`
- C) `jti`
- D) `iat`

<details><summary>Answer</summary>

**A.** `iss` is the issuer, `jti` the identifier, `iat` the issue time.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where must the verifier take the signature algorithm from?

- A) from the token header
- B) from `kid`
- C) from the payload
- D) from configuration (an allow-list)

<details><summary>Answer</summary>

**D.** Otherwise `alg=none` and algorithm substitution are possible.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What happens when the payload is changed without the key?

- A) the token stays valid
- B) the signature will not match, the token is rejected
- C) `exp` changes
- D) the token gets encrypted

<details><summary>Answer</summary>

**B.** Verified: `tampered rejected: bad signature`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is the usual lifetime of an access token?

- A) years
- B) months
- C) minutes
- D) unlimited

<details><summary>Answer</summary>

**C.** A compromise is limited by the lifetime.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Why is `RS256` chosen over `HS256` with several verifiers?

- A) it is shorter
- B) verifiers have only the public key and cannot issue tokens
- C) it is faster
- D) it encrypts the payload

<details><summary>Answer</summary>

**B.** `HS256` means a shared secret at everyone.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How does algorithm substitution work?

- A) by guessing the secret
- B) by changing `exp`
- C) by intercepting a refresh token
- D) a token with `alg=HS256` signed with the public key as the secret

<details><summary>Answer</summary>

**D.** A naive verifier accepts it (`forged, naive : root`).
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does refresh-token rotation do when an invalidated token is presented again?

- A) revokes the whole family of tokens
- B) issues one more token
- C) nothing
- D) extends the access token

<details><summary>Answer</summary>

**A.** Verified on a model: `reuse detected, family revoked`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why is the `aud` check needed?

- A) to compress the token
- B) to check the lifetime
- C) so that a token for service A does not work on service B
- D) to choose the key

<details><summary>Answer</summary>

**C.** Verified: `SecurityTokenInvalidAudienceException`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How do you revoke an issued access token before `exp`?

- A) delete it on the client
- B) only with server state: a `jti` list or introspection
- C) change the signature
- D) change `iat`

<details><summary>Answer</summary>

**B.** A self-contained token is verified locally.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What is the default `ClockSkew` in .NET and why is it dangerous?

- A) 0; not dangerous
- B) 1 minute; not dangerous
- C) 30 seconds; it blocks tokens
- D) 5 minutes; an expired token is accepted for another 5 minutes

<details><summary>Answer</summary>

**D.** Verified: `default ClockSkew: 00:05:00`.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why must key URLs not be taken from the token's `jku`?

- A) the attacker sets the header; they will point to their own key
- B) `jku` is obsolete
- C) it is encrypted
- D) it is slow

<details><summary>Answer</summary>

**A.** Keys come from configuration or a trusted JWKS.
→ [Expert](expert.en.md)

</details>
