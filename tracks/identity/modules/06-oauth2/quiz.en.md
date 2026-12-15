---
title: "Quiz: oAuth 2.0"
lang: en
track: identity
kind: module
doc: quiz
slug: 06-oauth2
part: 2
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
status: draft
updated: 2026-12-15
---

# Quiz: oAuth 2.0

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does OAuth 2.0 delegate?

- A) access to resources
- B) the user's identity
- C) the password
- D) the session

<details><summary>Answer</summary>

**A.** For identity — OpenID Connect.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which flow is the main one for applications with a user?

- A) implicit
- B) the resource owner password
- C) the authorization code with PKCE
- D) client credentials

<details><summary>Answer</summary>

**C.** The others are for other cases or not used.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the client compute for PKCE?

- A) an HMAC of the secret
- B) `BASE64URL(SHA256(verifier))`
- C) an MD5 of the code
- D) an RSA signature

<details><summary>Answer</summary>

**B.** The RFC 7636 test vector matched.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which flow is for service-to-service calls with no user?

- A) authorization code
- B) implicit
- C) device
- D) client credentials

<details><summary>Answer</summary>

**D.** The token is issued to the application itself.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 How is `redirect_uri` compared?

- A) by prefix
- B) by exact string match
- C) by domain
- D) by pattern

<details><summary>Answer</summary>

**B.** In the model prefixes and look-alikes were refused.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What happens on a second exchange of the same code?

- A) a second token is issued
- B) nothing
- C) `invalid_grant`
- D) the code is extended

<details><summary>Answer</summary>

**C.** The code is one-time.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `state` protect against?

- A) CSRF on `redirect_uri`
- B) token interception on the network
- C) password guessing
- D) XSS

<details><summary>Answer</summary>

**A.** The client compares the returned value.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why can't a client secret be embedded in an SPA?

- A) it is too long
- B) it gets encrypted
- C) the browser deletes it
- D) anyone will extract it

<details><summary>Answer</summary>

**D.** A public client relies on PKCE.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does the resource server check besides the signature?

- A) the user's language
- B) `aud`, `exp` and `scope`
- C) the token size
- D) the client IP

<details><summary>Answer</summary>

**B.** Plus ownership of the object.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does RFC 9700 say about implicit?

- A) recommended
- B) mandatory
- C) do not use
- D) only for SPAs

<details><summary>Answer</summary>

**C.** A token in the address bar is a risk.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 How does a thief with an intercepted `code` but without `code_verifier` get a token?

- A) by guessing `state`
- B) by repeating the request
- C) by changing `redirect_uri`
- D) no way: `invalid_grant: PKCE mismatch`

<details><summary>Answer</summary>

**D.** Verified on a model.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Does an access token prove that the user signed in to the application?

- A) no, the OIDC ID token is for that
- B) yes
- C) yes, if it is a JWT
- D) yes, if there is a `scope`

<details><summary>Answer</summary>

**A.** OAuth does not define user sign-in.
→ [Expert](expert.en.md)

</details>
