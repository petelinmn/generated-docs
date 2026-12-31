---
title: "Exercises: 12 · Delivery and upgrades"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Exercises: 12 · Delivery and upgrades

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. An upgrade plan

**Task:** in `v2` the `image` field became a structure. Draw up a plan of two releases.

<details>
<summary>Hint</summary>


Users should not have to change manifests on the release day.


</details>

<details>
<summary>Solution</summary>


Release 1: the CRD serves `v1` and `v2`, stores `v1`, the conversion webhook works; `v1` is marked deprecated. Test a rollback. Release 2: `v2` becomes the stored version, the operator rewrites the objects and corrects `storedVersions`. Remove `v1` in a third one, when the audit log shows that nobody requests it.


</details>

## 2. A clean removal

**Task:** write a sequence of commands that removes the operator and all its traces.

<details>
<summary>Solution</summary>


```bash
kubectl delete teashops --all --all-namespaces   # the operator still runs and removes its finalizers
helm uninstall teashop -n teashop
kubectl delete crd teashops.shop.example.com
kubectl delete namespace teashop
```

Before the last command look at what else is in the namespace.


</details>

## 3. A field with a limit

**Task:** `replicas` above 5 must be forbidden, while up to 10 used to be allowed. How to do that without breaking shops with 8 replicas?

<details>
<summary>Hint</summary>


A CEL rule can see the previous value.


</details>

<details>
<summary>Solution</summary>


Add a rule on `spec` that fires only on an increase: `self.replicas <= 5 || (oldSelf.hasValue() && self.replicas <= oldSelf.value().replicas)` with `optionalOldSelf: true`. New shops are limited to five, old ones may lower the number. A full ban takes a new version and moving the objects.


</details>
