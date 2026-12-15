---
title: "Exercises: cloud security"
lang: en
track: infrastructure-security
kind: module
doc: exercises
slug: 07-cloud-security
part: 2
tags: [cloud-security, iam, least-privilege, shared-responsibility, cspm, encryption-at-rest, audit-logging, public-exposure]
status: draft
updated: 2026-12-15
---

# Exercises: cloud security

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Policy

Write a policy: read only `bucket/app/config/*`. Check three requests with the model.

<details><summary>Hint</summary>

`storage:Get*`.

</details>

<details><summary>Solution</summary>

Allow `storage:Get*` on `bucket/app/config/*`: reading `config/a` — allow; writing — implicit deny; reading `bucket/app/data/x` — implicit deny.

</details>

## 2. Audit

Which findings will the audit give for `actions: ["*"]`, `resources: ["bucket/app/*"]`?

<details><summary>Hint</summary>

`all actions`.

</details>

<details><summary>Solution</summary>

`['all actions']`: the resource is limited, but all actions are allowed.

</details>

## 3. Storage

Add a deletion lock check (`object_lock`) to `check_bucket`.

<details><summary>Hint</summary>

A new field.

</details>

<details><summary>Solution</summary>

`if not b.get('object_lock'): f.append('no object lock')`.

</details>

## 4. Incident

List the steps for a leak of an access key with wide rights.

<details><summary>Hint</summary>

Revoke, log, replace.

</details>

<details><summary>Solution</summary>

Revoke the key; study the action log for the key; remove resources and rights created by the attacker; issue a new identity without a static key; narrow the rights.

</details>
