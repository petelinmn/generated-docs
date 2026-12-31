---
title: "Quiz: 12 · Delivery and upgrades"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Quiz: 12 · Delivery and upgrades

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What to upgrade first?

- A) the operator
- B) the CRD
- C) users' objects
- D) the order does not matter

<details>
<summary>Answer</summary>


**B.** The new CRD accepts old objects, while a new operator with the old schema loses new fields. → [Basic theory](basics.en.md)


</details>

## 2. 🟢 Why does the server refuse to remove `v1` from the CRD?

<details>
<summary>Answer</summary>


It is in `status.storedVersions`: etcd may hold objects of this version. → [Basic theory](basics.en.md)


</details>

## 3. 🟢 What happens to the shops if the CRD is deleted?

<details>
<summary>Answer</summary>


They are deleted with it. → [Basic theory](basics.en.md)


</details>

## 4. 🟢 A chart keeps its CRD in the `crds/` folder. Does `helm upgrade` update it?

<details>
<summary>Answer</summary>


No: Helm installs this folder only once. → [Basic theory](basics.en.md)


</details>

## 5. 🟢 Why `CGO_ENABLED=0` in the build?

<details>
<summary>Answer</summary>


The program does not depend on system libraries and works in an image that has none. → [Basic theory](basics.en.md)


</details>

## 6. 🟡 A required field was added to the schema. A label can be set on an old object, but `spec` cannot be changed. Why?

<details>
<summary>Answer</summary>


The server forgives violations in unchanged parts; a changed `spec` is validated in full. → [Advanced theory](advanced.en.md)


</details>

## 7. 🟡 All applications restarted after an operator upgrade. What happened?

<details>
<summary>Answer</summary>


The new version fills the Pod template differently, and every Deployment started a rollout. → [Advanced theory](advanced.en.md)


</details>

## 8. 🟡 Why is an image digest better than a tag?

<details>
<summary>Answer</summary>


A tag can be rewritten, a digest points at immutable content. → [Advanced theory](advanced.en.md)


</details>

## 9. 🔴 CRD versions have different fields and `conversion.strategy` is `None`. What happens on reading in the other version?

<details>
<summary>Answer</summary>


Only `apiVersion` changes, and fields unknown to the schema are dropped. → [Expert theory](expert.en.md)


</details>

## 10. 🔴 After `v1` is removed `kubectl get menus` answers `404` although the object exists. Why?

<details>
<summary>Answer</summary>


`kubectl` uses a saved list of types with the old version; the full name with the version helps. → [Expert theory](expert.en.md)


</details>
