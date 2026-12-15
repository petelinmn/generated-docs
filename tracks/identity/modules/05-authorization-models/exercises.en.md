---
title: "Exercises: authorization models"
lang: en
track: identity
kind: module
doc: exercises
slug: 05-authorization-models
part: 1
tags: [authorization, acl, rbac, abac, rebac, policy, least-privilege, deny-by-default, idor]
status: draft
updated: 2026-12-15
---

# Exercises: authorization models

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Choosing a model

Name the model for each task: (a) "a manager sees documents of their department", (b) "a user shares a folder with a team", (c) "an accountant may approve payments".

<details><summary>Hint</summary>

Attribute, relationship, role.

</details>

<details><summary>Solution</summary>

(a) ABAC (department is an attribute), (b) ReBAC (sharing through relationships), (c) RBAC (rights from the job).

</details>

## 2. Role hierarchy

Add a role `auditor` that inherits `viewer` with the permission `log:read`. Does `ada` (admin) have `log:read`?

<details><summary>Hint</summary>

Inheritance goes up the chain.

</details>

<details><summary>Solution</summary>

No: `admin` inherits `editor → viewer`, but not `auditor`. To grant the permission, assign `ada` the role `auditor` or include it in the hierarchy.

</details>

## 3. A deny wins

What does `Decide` return for an editor from their own department writing to a `legal-hold` document?

<details><summary>Hint</summary>

There are both an allow and a deny rule.

</details>

<details><summary>Solution</summary>

`Deny  (deny-legal-hold)`: the deny beats the allow (verified by running).

</details>

## 4. Code review

The endpoint `GET /orders/{id}` checks only the `customer` role. What is wrong and how do you fix it?

<details><summary>Hint</summary>

Whose orders are these?

</details>

<details><summary>Solution</summary>

There is no ownership check: any customer reads other people's orders (IDOR). Filter the query by the current user (`WHERE id = @id AND customer_id = @me`) and respond 404/403 when no row is found.

</details>
