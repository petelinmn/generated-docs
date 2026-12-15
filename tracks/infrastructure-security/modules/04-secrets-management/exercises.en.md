---
title: "Exercises: secrets management"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 04-secrets-management
part: 1
tags: [secrets-management, vault, shamir-secret-sharing, envelope-encryption, dynamic-secrets, secret-rotation, secret-scanning, kms]
status: draft
updated: 2026-12-15
---

# Exercises: secrets management

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Shamir

Split a secret into 4 shares with threshold 2 and check recovery by any pair.

<details><summary>Hint</summary>

`split(secret, 2, 4)`.

</details>

<details><summary>Solution</summary>

`combine` of any two shares returns the secret; one share does not.

</details>

## 2. Envelope

Check that a context change breaks decryption.

<details><summary>Hint</summary>

`InvalidTag`.

</details>

<details><summary>Solution</summary>

`open_(env, b'record:43')` for the record `record:42` raises `InvalidTag`.

</details>

## 3. Scanner

Add a pattern for a `ghp_` token plus 36 characters and check on a sample.

<details><summary>Hint</summary>

A regular expression.

</details>

<details><summary>Solution</summary>

`r"ghp_[A-Za-z0-9]{36}"`; `re.findall` on a line with a token gives 1.

</details>

## 4. Incident

Draw up an action plan for committing an API key to a public repository.

<details><summary>Hint</summary>

Revoke, replace, log, history.

</details>

<details><summary>Solution</summary>

1) revoke the key; 2) issue a new one and update consumers; 3) check the old key's usage log; 4) remove from history (does not replace step 1); 5) add a scanner and review the cause.

</details>
