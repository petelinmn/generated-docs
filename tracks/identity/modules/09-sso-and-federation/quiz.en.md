---
title: "Quiz: sSO and federation"
lang: en
track: identity
kind: module
doc: quiz
slug: 09-sso-and-federation
part: 2
tags: [sso, saml, federation, scim, assertion, provisioning, idp-initiated, replay, signature-wrapping]
status: draft
updated: 2026-12-15
---

# Quiz: sSO and federation

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is SSO?

- A) a shared password
- B) one token forever
- C) one sign-in, many applications trusting the IdP's confirmation
- D) traffic encryption

<details><summary>Answer</summary>

**C.** Each application has its own session.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is the format of a SAML assertion?

- A) XML
- B) JSON
- C) binary
- D) YAML

<details><summary>Answer</summary>

**A.** OIDC uses a JWT.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What are the roles in SAML?

- A) client and server
- B) publisher and subscriber
- C) admin and user
- D) the principal, the IdP and the SP

<details><summary>Answer</summary>

**D.** The principal is the user.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is SCIM for?

- A) for sign-in
- B) for the account lifecycle
- C) for encryption
- D) for discovery

<details><summary>Answer</summary>

**B.** Sign-in is SAML/OIDC.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What are SCIM's paths?

- A) `/login`, `/logout`
- B) `/token`, `/jwks`
- C) `/Users`, `/Groups`
- D) `/saml`, `/sso`

<details><summary>Answer</summary>

**C.** The media type is `application/scim+json`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does the `Audience` check protect against?

- A) slow responses
- B) using an assertion meant for another SP
- C) XXE
- D) encryption

<details><summary>Answer</summary>

**B.** Verified: `wrong audience`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to defend against assertion replay?

- A) nothing
- B) increase the window
- C) remove the signature
- D) store the `ID` until the end of the window and reject repeats

<details><summary>Answer</summary>

**D.** Verified: `replayed assertion`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why is IdP-initiated sign-in riskier?

- A) there is no binding to the SP's request
- B) it is slower
- C) it uses no signature
- D) it needs SCIM

<details><summary>Answer</summary>

**A.** So SP-initiated is preferred.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 When is SAML chosen over OIDC?

- A) always
- B) never
- C) when the application speaks only SAML
- D) for mobile applications

<details><summary>Answer</summary>

**C.** New systems more often use OIDC.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does PATCH do in SCIM?

- A) replaces everything
- B) changes attributes with add/remove/replace
- C) deletes the server
- D) issues a token

<details><summary>Answer</summary>

**B.** PATCH is optional for a server.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What is XML signature wrapping?

- A) encrypting the signature
- B) compressing XML
- C) replacing keys
- D) the signature is valid while another, unsigned element is read

<details><summary>Answer</summary>

**D.** Take data only from the signed fragment.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why is disabling the user in the IdP not enough?

- A) the account and sessions in the application remain
- B) the IdP cannot disable
- C) tokens are encrypted
- D) SCIM forbids it

<details><summary>Answer</summary>

**A.** SCIM and ending sessions are needed.
→ [Expert](expert.en.md)

</details>
