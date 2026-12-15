---
title: "Quiz: implementation in .NET"
lang: en
track: identity
kind: module
doc: quiz
slug: 11-implementation-in-dotnet
part: 3
tags: [aspnet-core, jwt-bearer, authorization-policy, aspnet-core-identity, password-hasher, openid-connect-client, claims]
status: draft
updated: 2026-12-15
---

# Quiz: implementation in .NET

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which middleware order is right?

- A) `UseAuthorization`, then `UseAuthentication`
- B) `UseAuthentication`, then `UseAuthorization`
- C) any
- D) only `UseAuthorization`

<details><summary>Answer</summary>

**B.** First the user must be identified.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is returned for a valid token without the needed scope?

- A) 401
- B) 200
- C) 403
- D) 500

<details><summary>Answer</summary>

**C.** Verified: `/orders, no scope 403`.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is returned with no token to a protected endpoint?

- A) 401
- B) 403
- C) 200
- D) 404

<details><summary>Answer</summary>

**A.** Verified: `/me, no token 401`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `ValidAudience` check?

- A) the lifetime
- B) the signature
- C) the issuer
- D) that the token is meant for this API

<details><summary>Answer</summary>

**D.** Verified: `wrong audience 401`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What hashes passwords in ASP.NET Core Identity (V3)?

- A) MD5
- B) PBKDF2 (HMAC-SHA512)
- C) SHA-1
- D) base64

<details><summary>Answer</summary>

**B.** Verified: 100000 iterations.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does `MapInboundClaims = false` do?

- A) disables signature verification
- B) encrypts claims
- C) keeps claim names as in the token
- D) removes claims

<details><summary>Answer</summary>

**C.** Then `NameClaimType`/`RoleClaimType` are needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to close an API by default?

- A) a `FallbackPolicy` with `RequireAuthenticatedUser`
- B) `AllowAnonymous` everywhere
- C) remove `UseAuthorization`
- D) `ClockSkew = 0`

<details><summary>Answer</summary>

**A.** Open endpoints are marked explicitly.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Is a role policy enough to change a document?

- A) yes
- B) yes, if the role is admin
- C) yes, if HTTPS
- D) no, object ownership must be checked

<details><summary>Answer</summary>

**D.** Otherwise IDOR.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How does the OIDC handler sign in a user?

- A) by a password
- B) code + PKCE, ID token verification, a cookie session
- C) by an API key
- D) by IP

<details><summary>Answer</summary>

**B.** The client secret comes from configuration.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How are authenticated endpoints tested?

- A) by disabling authentication
- B) not tested
- C) `TestServer`/`WebApplicationFactory` with test tokens
- D) manually in a browser

<details><summary>Answer</summary>

**C.** They check 401/403.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Why might `RequireRole("admin")` not work with a valid token?

- A) the token expired
- B) the role is encrypted
- C) no HTTPS
- D) the claim was renamed or `RoleClaimType` is wrong

<details><summary>Answer</summary>

**D.** Check `MapInboundClaims` and the claim types.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does a V3 hash hold inside itself?

- A) the format marker, iterations, salt and key
- B) only the key
- C) the password
- D) IP

<details><summary>Answer</summary>

**A.** 13 + 16 + 32 = 61 bytes.
→ [Expert](expert.en.md)

</details>
