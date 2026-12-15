---
title: "Exercises: oAuth 2.0"
lang: en
track: identity
kind: module
doc: exercises
slug: 06-oauth2
part: 2
tags: [oauth2, authorization-code, pkce, client-credentials, scopes, redirect-uri, state, refresh-token, rfc-9700]
status: draft
updated: 2026-12-15
---

# Exercises: oAuth 2.0

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. PKCE vector

Compute `code_challenge` for the verifier from RFC 7636 and compare it with the expected value.

<details><summary>Hint</summary>

SHA-256, then Base64url without `=`.

</details>

<details><summary>Solution</summary>

See the example in the overview and basics: the result is `E9Melhoa2OwvFrEMTJguCHaoeK1t8URWbuGJSstw-cM`.

</details>

## 2. Choosing a flow

Choose a flow: (a) an SPA with user sign-in, (b) a daemon service calling an internal API, (c) a TV application.

<details><summary>Hint</summary>

Is there a user and a browser?

</details>

<details><summary>Solution</summary>

(a) the authorization code + PKCE; (b) client credentials; (c) the device authorization grant (RFC 8628).

</details>

## 3. A `redirect_uri` validator

What is wrong with the check `uri.startswith(registered)`? Give an attack example and the fix.

<details><summary>Hint</summary>

Think of `https://app.example/cb/evil` and a look-alike domain.

</details>

<details><summary>Solution</summary>

A prefix lets through `https://app.example/cb/evil` and `https://app.example/cbx`; the code goes to the attacker's address. The fix: `uri in registered_set` (an exact match), as in the model.

</details>

## 4. Code reuse

Why must the server delete the code on the first exchange attempt, even a failed one?

<details><summary>Hint</summary>

Think of brute-forcing the verifier.

</details>

<details><summary>Solution</summary>

Otherwise a thief could brute-force `code_verifier` on one code. In the model `codes.pop` deletes the record at once: the next attempt is `invalid_grant`.

</details>
