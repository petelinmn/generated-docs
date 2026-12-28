---
title: "Quiz: Microservices security"
lang: en
track: microservices
kind: module
doc: quiz
slug: 10-security
part: 2
tags: [security, authentication, authorization, jwt, zero-trust, mtls, secrets]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Quiz: Microservices security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does authentication do?

- A) Decides what is allowed
- B) Establishes who is calling
- C) Encrypts data
- D) Speeds up requests

<details><summary>Answer</summary>

**B.** What is allowed is authorisation.

→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens if the content of a signed token is modified?

- A) Nothing
- B) Signature verification detects the mismatch
- C) The token becomes faster
- D) The token decrypts

<details><summary>Answer</summary>

**B.** The signature was computed over the original content.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why must a service check permissions itself?

- A) The gateway is slow
- B) The gateway does not know the data owner and can be bypassed
- C) The broker requires it
- D) There is no reason

<details><summary>Answer</summary>

**B.**

→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is characteristic of zero trust?

- [ ] A) Every call is authenticated
- [ ] B) The internal network is trusted
- [ ] C) Permissions are minimal and explicit
- [ ] D) Services authenticate each other

<details><summary>Answer</summary>

**A, C, D.**

→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does OpenID Connect add to OAuth 2.0?

- A) Encryption
- B) Authentication: an ID token with data about the user
- C) Balancing
- D) A secret vault

<details><summary>Answer</summary>

**B.** OAuth 2.0 is access delegation.

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why check aud in a token?

- A) For speed
- B) So a token for one service is not used against another
- C) For encryption
- D) It is not needed

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does mTLS give?

- A) Only compression
- B) Encryption and mutual authentication of services
- C) Balancing
- D) A cache

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the best way to give secrets to a service?

- A) Store them in the repository
- B) Through a secret vault with rotation
- C) In the image
- D) In the logs

<details><summary>Answer</summary>

**B.**

→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why must the signing algorithm not be taken from the token header?

- A) It is large
- B) An attacker can substitute none or another algorithm
- C) It is slow
- D) The broker does not support it

<details><summary>Answer</summary>

**B.** The algorithm is fixed in configuration.

→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to deal with the impossibility of instant JWT revocation?

<details><summary>Answer</summary>

Make tokens short-lived (with a refresh token), keep a revocation list, or use opaque tokens with introspection, trading some of the independence from the issuing server.

→ [Expert](expert.en.md)

</details>
