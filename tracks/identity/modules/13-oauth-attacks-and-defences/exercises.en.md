---
title: "Exercises: oAuth attacks and defences"
lang: en
track: identity
kind: module
doc: exercises
slug: 13-oauth-attacks-and-defences
part: 3
tags: [oauth-attacks, redirect-uri, code-interception, pkce-downgrade, login-csrf, mix-up, token-leakage, rfc-9700, rfc-9207, sender-constrained-tokens]
status: draft
updated: 2026-12-15
---

# Exercises: oAuth attacks and defences

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Comparing addresses

What do `evil.startswith(registered)` and `evil == registered` return for `https://app.example/cb/../../evil`?

<details><summary>Hint</summary>

A prefix and equality.

</details>

<details><summary>Solution</summary>

`True False`: the prefix check lets the address through, the exact one does not.

</details>

## 2. An attack chain

Describe a chain of two flaws that gives code theft.

<details><summary>Hint</summary>

A redirect and the comparison.

</details>

<details><summary>Solution</summary>

An open redirect on a trusted domain + prefix comparison of `redirect_uri`: the code goes to the attacker's address.

</details>

## 3. Downgrade

What must the server do on a request without `code_challenge` if the policy requires PKCE?

<details><summary>Hint</summary>

A refusal.

</details>

<details><summary>Solution</summary>

Reject the request (`PKCE required`); otherwise the attacker removes the protection.

</details>

## 4. Settings review

Make a five-item list for checking a client's configuration in the provider console.

<details><summary>Hint</summary>

Addresses, PKCE, flows, lifetime, secret.

</details>

<details><summary>Solution</summary>

Exact `redirect_uri`; mandatory PKCE; implicit and the resource owner password disabled; a short token lifetime; no client secret in a public client.

</details>
