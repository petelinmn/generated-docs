---
title: "Quiz: authentication and authorization"
lang: en
track: identity
kind: module
doc: quiz
slug: 01-authn-vs-authz
part: 1
tags: [authentication, authorization, identity, factors, session, token, http-401-403]
status: draft
updated: 2026-12-15
---

# Quiz: authentication and authorization

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which code should an anonymous caller get on a protected `/me`?

- A) `403`
- B) `404`
- C) `401`
- D) `200`

<details><summary>Answer</summary>

**C.** `401`: the identity is not established; the server adds `WWW-Authenticate`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which code should an ordinary user get on `/admin`?

- A) `403`
- B) `401`
- C) `500`
- D) `301`

<details><summary>Answer</summary>

**A.** `403`: the identity is known, rights are missing.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which of these is a "possession" factor?

- A) a password
- B) a fingerprint
- C) a secret question
- D) a hardware key

<details><summary>Answer</summary>

**D.** A password and a question are knowledge, a fingerprint is inherence.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Are a password and a secret question MFA?

- A) yes
- B) no, both are "knowledge"
- C) yes, if on different sites
- D) only in a mobile app

<details><summary>Answer</summary>

**B.** MFA requires different factors.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Where is the sign-in state kept with a server-side session?

- A) in the token itself
- B) entirely in a cookie
- C) on the server, the client holds an identifier
- D) in DNS

<details><summary>Answer</summary>

**C.** The identifier is a reference to a record on the server.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What is `IsAuthenticated` of an anonymous principal in ASP.NET Core?

- A) `false`
- B) `true`
- C) `null`
- D) an exception

<details><summary>Answer</summary>

**A.** The principal exists but is not authenticated: `authenticated=False`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does a handler return when the request has none of its credentials?

- A) `Fail`
- B) `Success`
- C) an exception
- D) `NoResult`

<details><summary>Answer</summary>

**D.** `NoResult`: other schemes may try.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Which AAL first requires two different factors?

- A) AAL1
- B) AAL2
- C) none
- D) only AAL0

<details><summary>Answer</summary>

**B.** AAL1 allows one factor; AAL2 and AAL3 require two.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Why answer `404` instead of `403`?

- A) it is faster
- B) the RFC requires it
- C) so as not to reveal that the resource exists
- D) so the browser caches it

<details><summary>Answer</summary>

**C.** This is a policy decision for secret resources.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Why is a hidden button in the UI not protection?

- A) the client can call the endpoint directly
- B) browsers show it
- C) it slows the page
- D) it cannot be hidden

<details><summary>Answer</summary>

**A.** Rights are checked on the server on every access.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 In which response is the `WWW-Authenticate` header required?

- A) `403`
- B) `401`
- C) `404`
- D) `200`

<details><summary>Answer</summary>

**B.** RFC 9110: a `401` response must contain it.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 How does revoking a token differ from revoking a server-side session?

- A) no difference
- B) a token is revoked faster
- C) a session cannot be revoked
- D) a token stays valid until it expires unless there is a revocation list

<details><summary>Answer</summary>

**D.** A session is deleted on the server, a token keeps its state inside.
→ [Expert](expert.en.md)

</details>
