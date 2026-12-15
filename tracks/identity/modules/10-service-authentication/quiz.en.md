---
title: "Quiz: aPI and service authentication"
lang: en
track: identity
kind: module
doc: quiz
slug: 10-service-authentication
part: 2
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
status: draft
updated: 2026-12-15
---

# Quiz: aPI and service authentication

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How to store API keys on the server?

- A) in clear text
- B) only the hash
- C) in the log
- D) in a cookie

<details><summary>Answer</summary>

**B.** The stored value is not the key.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How many times is an API key shown?

- A) every time
- B) on request
- C) by email
- D) once at creation

<details><summary>Answer</summary>

**D.** After that it is unavailable.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What binds a token to a certificate?

- A) `cnf` with `x5t#S256`
- B) `aud`
- C) `jti`
- D) `nbf`

<details><summary>Answer</summary>

**A.** The SHA-256 thumbprint of the certificate.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is the grant_type of token exchange?

- A) `client_credentials`
- B) `authorization_code`
- C) `urn:ietf:params:oauth:grant-type:token-exchange`
- D) `refresh_token`

<details><summary>Answer</summary>

**C.** RFC 8693.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What does workload identity replace?

- A) users' passwords
- B) long-lived secrets
- C) TLS
- D) access tokens

<details><summary>Answer</summary>

**B.** The platform issues a short-lived token.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does a stolen token with `cnf` give without the certificate's private key?

- A) full access
- B) access for an hour
- C) read-only access
- D) nothing

<details><summary>Answer</summary>

**D.** Verified: `stolen token with another cert: False`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is SHA-256 enough for random API keys?

- A) it encrypts
- B) it is slow
- C) high entropy makes brute force infeasible
- D) it cannot be broken

<details><summary>Answer</summary>

**C.** Slow hashes are for passwords.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What makes token exchange safer than passing a token on?

- A) the new token is meant for the next recipient and is narrower
- B) it is encrypted
- C) it does not expire
- D) it is unsigned

<details><summary>Answer</summary>

**A.** Passing the original token widens trust.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why is "one shared key" bad?

- A) too short
- B) it cannot be revoked for one service and there is no audit
- C) too long
- D) it does not work over TLS

<details><summary>Answer</summary>

**B.** A separate identity is needed.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What is the default lifetime of a Kubernetes projected token?

- A) 10 minutes
- B) a day
- C) one hour
- D) unlimited

<details><summary>Answer</summary>

**C.** The minimum is 600 seconds.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Which claim names the recipient of a projected token?

- A) `sub`
- B) `iat`
- C) `jti`
- D) `aud` (the volume's `audience` field)

<details><summary>Answer</summary>

**D.** The recipient checks its own identifier.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Should token exchange widen rights?

- A) no, only narrow and by policy
- B) yes, always
- C) yes, for admins
- D) only for refresh

<details><summary>Answer</summary>

**A.** Otherwise exchange is a way to escalate.
→ [Expert](expert.en.md)

</details>
