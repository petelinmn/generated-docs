---
title: "Exercises: 10 · Webhooks and API versions"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 10-webhooks
part: 3
tags: [kubernetes, operator, webhooks, admission-control, crd-versioning]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Exercises: 10 · Webhooks and API versions

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Choosing the means

**Task:** choose the means: a) `replicas` must not drop by more than half at once; b) all Deployments of the company have a `team` label; c) the image exists in the registry.

<details>
<summary>Solution</summary>


a) a CEL rule in the CRD with `oldSelf`; b) a `ValidatingAdmissionPolicy`: the type is not yours and the object alone is enough; c) an external request is possible only in a webhook, but it slows writes and makes them depend on the registry. Better check in `Reconcile` and report with a condition.


</details>

## 2. A lossless conversion

**Task:** change `v2` so that all three images from the [advanced theory](advanced.en.md) survive the round trip unchanged and the `sha256` digest does not end up in `tag`.

<details>
<summary>Hint</summary>


A separate optional field for the digest and an optional tag.


</details>

<details>
<summary>Solution</summary>


Add `Digest string` (`json:"digest,omitempty"`) and make `Tag` optional. In `V1ToV2`: if the string has `@`, the part after it is `Digest`, the rest is parsed as before, and an empty tag stays empty. In `V2ToV1` build `repository[:tag][@digest]`. Fix this with a round-trip test.


</details>

## 3. A checked deletion

**Task:** forbid deleting a shop with the annotation `shop.example.com/protected: "true"`.

<details>
<summary>Hint</summary>


The method already exists, but the server does not call it.


</details>

<details>
<summary>Solution</summary>


Set `verbs=create;delete` in the validating webhook's marker and return an error from `ValidateDelete` if `shop.Annotations["shop.example.com/protected"] == "true"`. Without code the same is done by a `ValidatingAdmissionPolicy` with the `DELETE` operation and an expression over `oldObject`: on deletion `object` is empty.


</details>
