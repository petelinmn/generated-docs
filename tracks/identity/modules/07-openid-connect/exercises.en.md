---
title: "Exercises: openID Connect"
lang: en
track: identity
kind: module
doc: exercises
slug: 07-openid-connect
part: 2
tags: [openid-connect, oidc, id-token, nonce, userinfo, discovery, claims, at-hash, sso]
status: draft
updated: 2026-12-15
---

# Exercises: openID Connect

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. at_hash

Compute `at_hash` for the access token from the specification and compare with `77QmUPtjPfzWtF2AnpK9RQ`.

<details><summary>Hint</summary>

SHA-256, the left 16 bytes, Base64url.

</details>

<details><summary>Solution</summary>

See the example in the overview: `half_hash(...)` returns `77QmUPtjPfzWtF2AnpK9RQ`.

</details>

## 2. The checklist

List the ID token checks missing from the code: `claims = jwt.decode(token, verify=False); login(claims['email'])`.

<details><summary>Hint</summary>

The signature, issuer, audience, lifetime, `nonce`, the identifier.

</details>

<details><summary>Solution</summary>

There is no verification of the signature, `iss`, `aud`, `exp`, `nonce`; sign-in by email instead of (`iss`, `sub`). Anyone can forge a token and sign in under someone else's address.

</details>

## 3. Discovery

Which three values does the client take from the discovery document knowing only the `issuer`?

<details><summary>Hint</summary>

Endpoint addresses and keys.

</details>

<details><summary>Solution</summary>

`authorization_endpoint`, `token_endpoint`, `jwks_uri` (also `userinfo_endpoint`). The document's address is `<issuer>/.well-known/openid-configuration`.

</details>

## 4. Two defences

Explain which attack `state` closes and which `nonce` closes.

<details><summary>Hint</summary>

Request and response versus token and session.

</details>

<details><summary>Solution</summary>

`state` closes forging a request to `redirect_uri` (CSRF): the response is compared with the request. `nonce` closes replay of an intercepted ID token: the token is compared with the client's session.

</details>
