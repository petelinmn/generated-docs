---
title: "Quiz: authorization models"
lang: en
track: identity
kind: module
doc: quiz
slug: 05-authorization-models
part: 1
tags: [authorization, acl, rbac, abac, rebac, policy, least-privilege, deny-by-default, idor]
status: draft
updated: 2026-12-15
---

# Quiz: authorization models

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which model sets rights as a list on each resource?

- A) RBAC
- B) ACL
- C) ABAC
- D) ReBAC

<details><summary>Answer</summary>

**B.** ACL is "subject → actions" on a resource.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is assigned to a user in RBAC?

- A) permissions one by one
- B) attributes
- C) relationships
- D) roles

<details><summary>Answer</summary>

**D.** Permissions are assigned to roles.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does "no matching rule" decide?

- A) a refusal (default deny)
- B) an allow
- C) a server error
- D) a repeated sign-in

<details><summary>Answer</summary>

**A.** Verified: `Deny  (default)`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where are rights checked?

- A) in the UI
- B) in the browser
- C) on the server, at the resource
- D) only at sign-in

<details><summary>Answer</summary>

**C.** A hidden button does not protect an endpoint.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What is ReBAC based on?

- A) roles
- B) relationships in a graph
- C) IP addresses
- D) passwords

<details><summary>Answer</summary>

**B.** Access is derived from links.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does the deny-overrides algorithm do?

- A) takes the first rule
- B) takes the last rule
- C) a deny beats any allows
- D) counts votes

<details><summary>Answer</summary>

**C.** Verified: `deny-legal-hold`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is access to other people's objects of the same level called?

- A) horizontal (IDOR)
- B) vertical
- C) transitive
- D) administrative

<details><summary>Answer</summary>

**A.** Ownership of the object is checked.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is a "role explosion"?

- A) a role server crash
- B) deleting all roles
- C) duplicate users
- D) growth in the number of roles for every combination of conditions

<details><summary>Answer</summary>

**D.** Cured with attributes.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Where is it most reliable to filter data?

- A) in the browser
- B) in the store query by the subject
- C) in logs
- D) in CSS

<details><summary>Answer</summary>

**B.** Other people's objects are not returned at all.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does a PEP do?

- A) writes the policy
- B) stores roles
- C) enforces the decision in the service
- D) issues tokens

<details><summary>Answer</summary>

**C.** The PDP makes the decision.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What does a cycle in a role hierarchy without a guard threaten?

- A) nothing
- B) deleting roles
- C) a refusal of access
- D) infinite recursion when computing rights

<details><summary>Answer</summary>

**D.** In the model the guard is the `seen` set.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why is a "first match" algorithm unreliable?

- A) the result depends on rule order
- B) it is slow
- C) it encrypts the rules
- D) it does not support denies

<details><summary>Answer</summary>

**A.** Adding a rule changes the outcome.
→ [Expert](expert.en.md)

</details>
