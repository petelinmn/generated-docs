---
title: "Exercises: identity lifecycle"
lang: en
track: identity
kind: module
doc: exercises
slug: 15-identity-lifecycle
part: 3
tags: [identity-lifecycle, joiner-mover-leaver, provisioning, access-review, privileged-access, just-in-time, audit-log, least-privilege, scim]
status: draft
updated: 2026-12-15
---

# Exercises: identity lifecycle

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. A transfer without revocation

What does `review(users)` show if `ada` was transferred from `dev` to `finance` without revocation?

<details><summary>Hint</summary>

The extra rights relative to the new role.

</details>

<details><summary>Solution</summary>

`[('ada', ['ci', 'git'])]` — development rights not due to finance.

</details>

## 2. A complete leaver

Make a list of steps for disabling an employee besides disabling in the directory.

<details><summary>Hint</summary>

Sessions, tokens, keys, cloud, partners.

</details>

<details><summary>Solution</summary>

End sessions, revoke refresh tokens and API keys, disable cloud and partner access, hand over ownership of resources and service accounts, review the log.

</details>

## 3. JIT

How to change `elevate` to also require approval from a second person?

<details><summary>Hint</summary>

A new parameter.

</details>

<details><summary>Solution</summary>

Add an `approver` parameter, reject an empty one or one equal to `user`, store it in the grant and the log.

</details>

## 4. The log

What is needed besides a hash chain so that an attacker with admin rights cannot rewrite history?

<details><summary>Hint</summary>

Where the log is stored and who writes.

</details>

<details><summary>Solution</summary>

Send entries to a separate append-only store with restricted access and periodically anchor the chain hash outside the system.

</details>
