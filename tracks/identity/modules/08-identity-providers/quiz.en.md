---
title: "Quiz: identity providers"
lang: en
track: identity
kind: module
doc: quiz
slug: 08-identity-providers
part: 2
tags: [identity-provider, idp, keycloak, entra-id, auth0, realm, tenant, discovery, issuer, mix-up]
status: draft
updated: 2026-12-15
---

# Quiz: identity providers

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What must an application know about the provider at the minimum?

- A) users' passwords
- B) the issuer address (`issuer`)
- C) the database key
- D) the server IP address

<details><summary>Answer</summary>

**B.** The rest comes from the discovery document.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a realm in Keycloak?

- A) a scope: users, credentials, roles and groups isolated from others
- B) a token type
- C) a protocol
- D) a database server

<details><summary>Answer</summary>

**A.** An analogue of a tenant.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `organizations` instead of `{tenant}` mean in Entra ID?

- A) only personal accounts
- B) any accounts
- C) only work or school accounts
- D) one tenant

<details><summary>Answer</summary>

**C.** `consumers` is personal only; `common` is both.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where is the Auth0 discovery document?

- A) `/jwks`
- B) `/token`
- C) `/userinfo`
- D) `https://{yourDomain}/.well-known/openid-configuration`

<details><summary>Answer</summary>

**D.** The same `/.well-known/openid-configuration` template.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is `start-dev` mode for?

- A) for production
- B) for development and learning
- C) for backups
- D) for a cluster

<details><summary>Answer</summary>

**B.** The `admin` password from the guide is for learning.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What to do if the document's `issuer` does not match the one requested?

- A) accept it
- B) repeat the request
- C) reject the document
- D) ignore the keys

<details><summary>Answer</summary>

**C.** Verified: `issuer mismatch`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to avoid lock-in to a provider?

- A) rely on standard claims and keep role mapping in one layer
- B) use all of the provider's features
- C) store passwords yourself
- D) write your own protocol

<details><summary>Answer</summary>

**A.** Then the provider is changed by configuration.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is `common` in Entra ID dangerous with no check?

- A) nothing
- B) slows sign-in
- C) disables MFA
- D) users of any tenant can enter the application

<details><summary>Answer</summary>

**D.** The tenant and `iss` must be verified.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 How to refresh keys from `jwks_uri`?

- A) on every request
- B) cache, refresh on an unknown `kid` with a rate limit
- C) never
- D) once a year by hand

<details><summary>Answer</summary>

**B.** Otherwise it is open to load from JWKS requests.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 How does a cloud provider differ from Keycloak in operations?

- A) no difference
- B) it does not support OIDC
- C) the provider takes the operations on
- D) it needs your own servers

<details><summary>Answer</summary>

**C.** You upgrade and scale Keycloak yourself.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What is mix-up?

- A) an encryption error
- B) losing a token
- C) a clock failure
- D) substituting one provider's response with another's

<details><summary>Answer</summary>

**D.** The defence: separate settings per provider and the `issuer` comparison.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why can a role in a token be stale?

- A) a token holds the values at the time of issue
- B) roles are encrypted
- C) the provider does not support roles
- D) the role changes on every request

<details><summary>Answer</summary>

**A.** A change takes effect after the token is refreshed.
→ [Expert](expert.en.md)

</details>
