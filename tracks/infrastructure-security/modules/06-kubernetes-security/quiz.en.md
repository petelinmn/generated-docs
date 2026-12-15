---
title: "Quiz: kubernetes security"
lang: en
track: infrastructure-security
kind: module
doc: quiz
slug: 06-kubernetes-security
part: 2
tags: [kubernetes-security, rbac, pod-security-standards, network-policy, admission-control, service-account, kubeconform, security-context]
status: draft
updated: 2026-12-15
---

# Quiz: kubernetes security

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a RoleBinding link?

- A) a Pod and an image
- B) a subject and a role
- C) a network and a port
- D) a node and a disk

<details><summary>Answer</summary>

**B.** The subject gets the role's rights.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which Pod Security profile is the strictest?

- A) privileged
- B) baseline
- C) default
- D) restricted

<details><summary>Answer</summary>

**D.** The target is restricted.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Why `runAsNonRoot: true`?

- A) the process will not start as root
- B) enables root
- C) enables the network
- D) disables seccomp

<details><summary>Answer</summary>

**A.** Minimum rights.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does a default-deny policy do?

- A) opens everything
- B) encrypts
- C) closes traffic by default
- D) deletes the Pod

<details><summary>Answer</summary>

**C.** Then explicit allows.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 What did kubeconform check?

- A) security
- B) conformance to the schema
- C) RBAC rights
- D) network

<details><summary>Answer</summary>

**B.** 7 of 7 valid, including the dangerous Pod.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What is the Pod Security Admission rollout order?

- A) enforce at once
- B) privileged at once
- C) warn/audit, then enforce
- D) audit only

<details><summary>Answer</summary>

**C.** Fix violations before denying.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Which RBAC right is especially dangerous?

- A) reading `secrets` and wildcard
- B) reading `configmaps`
- C) `get` for namespaces
- D) `list` for events

<details><summary>Answer</summary>

**A.** The model finds both.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What are Kyverno/Gatekeeper for?

- A) network
- B) storage
- C) logs
- D) admission policies as code

<details><summary>Answer</summary>

**D.** The same rules in CI.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 Where must a ServiceAccount token be absent?

- A) in all
- B) in a Pod that does not need the API
- C) in the API server
- D) in etcd

<details><summary>Answer</summary>

**B.** `automountServiceAccountToken: false`.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What happens to a NetworkPolicy under a CNI without support?

- A) an error
- B) applies partially
- C) accepted but has no effect
- D) is deleted

<details><summary>Answer</summary>

**C.** A supporting plugin is needed.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 What stands between authorization and the write to etcd?

- A) the network
- B) the log
- C) the scheduler
- D) admission controllers

<details><summary>Answer</summary>

**D.** Mutating, then validating.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What does `allowPrivilegeEscalation: false` enable at kernel level?

- A) `no_new_privs`
- B) seccomp
- C) namespaces
- D) cgroups

<details><summary>Answer</summary>

**A.** The link to container security.
→ [Expert](expert.en.md)

</details>
