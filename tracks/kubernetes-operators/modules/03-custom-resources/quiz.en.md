---
title: "Quiz: 03 · Custom resources"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 03-custom-resources
part: 1
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2026-12-30
---

# Quiz: 03 · Custom resources

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a CRD do?

- A) runs a controller
- B) adds a new type to the API
- C) creates pods
- D) stores secrets

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Where are schema checks performed?

<details>
<summary>Answer</summary>


On the API server, before storing. → [Basics](basics.en.md)


</details>

## 3. 🟢 A field is not set and the schema has a `default`:

<details>
<summary>Answer</summary>


The server fills in the value. → [Basics](basics.en.md)


</details>

## 4. 🟢 Changing `status` by an ordinary patch with the subresource enabled:

- A) applies
- B) is ignored
- C) deletes the object
- D) increases `generation`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 How to forbid changing a field?

<details>
<summary>Answer</summary>


CEL: `self == oldSelf`. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 How many versions of a CRD can be storage?

<details>
<summary>Answer</summary>


Exactly one. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `strategy: None` change?

<details>
<summary>Answer</summary>


Only `apiVersion`. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 An unknown field with `--validate=ignore`:

<details>
<summary>Answer</summary>


Is pruned silently. → [Expert](expert.en.md)


</details>

## 9. 🔴 Deleting a CRD:

<details>
<summary>Answer</summary>


Deletes all objects of the type. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why `maxItems` next to a CEL rule over a list?

<details>
<summary>Answer</summary>


To limit the cost estimate of the rule. → [Expert](expert.en.md)


</details>
