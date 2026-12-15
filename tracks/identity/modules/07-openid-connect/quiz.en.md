---
title: "Quiz: openID Connect"
lang: en
track: identity
kind: module
doc: quiz
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
status: draft
updated: 2026-12-15
---

# Quiz: openID Connect

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does OIDC add to OAuth 2.0?

- A) a new kind of encryption
- B) an ID token and the scope `openid`
- C) a second password
- D) server-side sessions

<details><summary>Answer</summary>

**B.** The token endpoint response contains `id_token`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What identifies a user?

- A) email
- B) name
- C) phone
- D) the pair (`iss`, `sub`)

<details><summary>Answer</summary>

**D.** The rest changes.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Whom is the ID token intended for?

- A) for the client (the application)
- B) for the API
- C) for the browser
- D) for the database

<details><summary>Answer</summary>

**A.** `aud` = `client_id`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where is the discovery document?

- A) `/jwks`
- B) `/token`
- C) `/.well-known/openid-configuration`
- D) `/userinfo`

<details><summary>Answer</summary>

**C.** It contains `jwks_uri` and the endpoint addresses.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What does `nonce` do?

- A) encrypts the token
- B) binds the token to a sign-in attempt
- C) extends the token
- D) replaces `state`

<details><summary>Answer</summary>

**B.** Verified: `replayed nonce rejected: nonce`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 How does `state` differ from `nonce`?

- A) no difference
- B) `state` is for JWT, `nonce` for cookies
- C) `state` ties the response to the request, `nonce` ties the token to the session
- D) `nonce` is secret

<details><summary>Answer</summary>

**C.** These are different attacks: CSRF and replay.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How do you check that the access token was issued along with the ID token?

- A) compare `at_hash`
- B) compare `iat`
- C) compare `aud`
- D) compare the size

<details><summary>Answer</summary>

**A.** The left half of SHA-256 in Base64url.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What to do with the ID token after verification?

- A) send to the API as a bearer
- B) keep in `localStorage`
- C) pass in a URL
- D) create the application's own session

<details><summary>Answer</summary>

**D.** The ID token is proof of sign-in for the client.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `max_age` give?

- A) the token lifetime
- B) a limit on authentication age (`auth_time`)
- C) the browser session lifetime
- D) the token size

<details><summary>Answer</summary>

**B.** Verified on a model.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What to check with several `aud` values?

- A) nothing
- B) the lifetime
- C) the presence of `azp` with your own `client_id`
- D) `nonce`

<details><summary>Answer</summary>

**C.** Verified: `multi aud no azp rejected: azp`.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Does the JWT handler in .NET check `nonce`?

- A) yes, always
- B) yes, if `ValidAudience` is set
- C) yes, with `ValidateLifetime`
- D) no, the application or the OIDC handler does

<details><summary>Answer</summary>

**D.** Verified: the library validates the signature, `iss`, `aud`, the lifetime.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why is reading claims (`JsonWebToken`) not safe as verification?

- A) it validates nothing
- B) it is slow
- C) it changes the token
- D) it removes `nonce`

<details><summary>Answer</summary>

**A.** `ValidateTokenAsync` is needed.
→ [Expert](expert.en.md)

</details>
