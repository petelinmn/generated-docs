---
title: "Quiz: 10 · Webhooks and API versions"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 10-webhooks
part: 3
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · Webhooks and API versions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The rule is "at most 10 replicas". What to choose?

- A) a validating webhook
- B) the `Maximum=10` marker in the schema
- C) a check in `Reconcile`
- D) a conversion webhook

<details>
<summary>Answer</summary>


**B.** The field alone is enough for the schema, and the refusal comes before saving and without a separate server. → [Basic theory](basics.en.md)


</details>

## 2. 🟢 Why can't a limit on the number of shops be expressed in the schema?

<details>
<summary>Answer</summary>


Other objects are needed, while the schema sees only one. → [Basic theory](basics.en.md)


</details>

## 3. 🟢 Which webhook runs first, and why does it matter?

<details>
<summary>Answer</summary>


The mutating one: the validating webhook sees the completed object. → [Basic theory](basics.en.md)


</details>

## 4. 🟢 The operator is stopped and the webhook has `failurePolicy: Fail`. What about new shops?

<details>
<summary>Answer</summary>


They cannot be created: requests are rejected. → [Basic theory](basics.en.md)


</details>

## 5. 🟢 Why a conversion if the CRD has both versions?

<details>
<summary>Answer</summary>


An object is stored in one version; serving it in another with different fields takes a translation. → [Basic theory](basics.en.md)


</details>

## 6. 🟡 Why is it dangerous that `localhost:5000/tea-shop` got a `latest` tag after the round trip `v1 → v2 → v1`?

<details>
<summary>Answer</summary>


Any read and write in `v2` changes the object for `v1` users although they edited nothing. → [Advanced theory](advanced.en.md)


</details>

## 7. 🟡 Why must a mutating webhook be idempotent?

<details>
<summary>Answer</summary>


The server may call it again after other webhooks. → [Advanced theory](advanced.en.md)


</details>

## 8. 🟡 How does the loop arise in which the webhook's Pod is not created?

<details>
<summary>Answer</summary>


A webhook with `Fail` checks Pods, including its own, and there is nobody to answer. Exclude your own namespace. → [Advanced theory](advanced.en.md)


</details>

## 9. 🔴 An object cannot be deleted: `ValidateUpdate` rejects the request. Why?

<details>
<summary>Answer</summary>


Removing a finalizer is an update, and the old value fails the new rule. Skip the check for an object being deleted. → [Expert theory](expert.en.md)


</details>

## 10. 🔴 What breaks when the conversion webhook is unavailable?

<details>
<summary>Answer</summary>


Both writes and reads of objects in other versions, as well as garbage collection and namespace deletion. → [Expert theory](expert.en.md)


</details>
