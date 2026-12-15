---
title: "Quiz: cloud security"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 07-cloud-security
part: 2
tags: [cloud-security, iam, least-privilege, shared-responsibility, cspm, encryption-at-rest, audit-logging, public-exposure]
status: draft
updated: 2026-12-15
---

# Quiz: cloud security

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What are you responsible for in the cloud?

- A) the hypervisor
- B) data centers
- C) permissions, configuration and data
- D) nothing

<details><summary>Answer</summary>

**C.** Shared responsibility.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is stronger in IAM?

- A) an explicit deny
- B) an allow
- C) write order
- D) rule age

<details><summary>Answer</summary>

**A.** Verified by the model.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `deny (implicit)` mean?

- A) an explicit deny
- B) an error
- C) a log
- D) no allow — access is closed

<details><summary>Answer</summary>

**D.** Closed by default.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is dangerous in a `*` on `*` policy?

- A) nothing
- B) it gives full access
- C) too strict
- D) does not work

<details><summary>Answer</summary>

**B.** The audit finds both `*`.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What must people have when signing in to the cloud?

- A) a shared password
- B) only a password
- C) SSO and MFA
- D) a key in chat

<details><summary>Answer</summary>

**C.** Short-lived sessions.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 Where to keep the audit log?

- A) in the same account unprotected
- B) in a separate account, immutable
- C) on the server disk
- D) nowhere

<details><summary>Answer</summary>

**B.** So that an attacker cannot erase it.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What replaces a service's static key?

- A) a managed identity or federation
- B) a shared password
- C) a configuration file
- D) a key in Git

<details><summary>Answer</summary>

**A.** No long-lived secret.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why separate environments by accounts?

- A) for beauty
- B) for speed
- C) for reports
- D) to limit damage from compromise

<details><summary>Answer</summary>

**D.** Permission boundaries.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does CSPM do?

- A) encrypts disks
- B) hands out keys
- C) compares configuration with baselines
- D) builds networks

<details><summary>Answer</summary>

**C.** Finds open storage.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 Who manages KMS keys relative to data?

- A) the same person
- B) different roles
- C) nobody
- D) the provider without control

<details><summary>Answer</summary>

**B.** Separation of duties.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 How do real providers compute the final access?

- A) by the first rule
- B) by the last rule
- C) randomly
- D) by the intersection of several policy layers

<details><summary>Answer</summary>

**D.** Boundaries, organization, sessions.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Why does `reports/*` cover `reports/secret/k`?

- A) `*` also matches `/`
- B) by name only
- C) because of case
- D) a model bug

<details><summary>Answer</summary>

**A.** A separate deny is needed.
→ [Expert](expert.en.md)

</details>
