---
title: "Exercises: aPI and service authentication"
lang: en
track: identity
kind: module
doc: exercises
slug: 10-service-authentication
part: 2
tags: [api-keys, mtls, service-accounts, token-exchange, workload-identity, client-credentials, certificate-bound-tokens, x5t-s256]
status: draft
updated: 2026-12-15
---

# Exercises: aPI and service authentication

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Storing a key

What does the database store: `sk_...` or the hash? Why is SHA-256 enough?

<details><summary>Hint</summary>

Key entropy.

</details>

<details><summary>Solution</summary>

The hash (verified). The key is random and long, brute force is infeasible, so a fast hash is suitable.

</details>

## 2. Token binding

Describe what the resource server checks for a token with `cnf.x5t#S256`.

<details><summary>Hint</summary>

The thumbprint of the presented certificate.

</details>

<details><summary>Solution</summary>

The server computes SHA-256 of the DER of the presented client certificate, encodes it in Base64url and compares with `cnf.x5t#S256`; a mismatch is a refusal.

</details>

## 3. A chain of services

Service A got a user's token and calls B. What is better: pass the token or exchange? Why?

<details><summary>Hint</summary>

Whom is the token meant for?

</details>

<details><summary>Solution</summary>

Exchange: a new token for B with `aud=B` and a narrower scope; the original token does not leave A.

</details>

## 4. Secrets in an image

A long-lived API key was found in a container image. What to do first and what next?

<details><summary>Hint</summary>

Revoke first, then the cause.

</details>

<details><summary>Solution</summary>

First revoke and replace the key (the image is considered compromised); then remove the secret from the build, pass it through a secrets store or workload identity, add secret scanning to CI.

</details>
