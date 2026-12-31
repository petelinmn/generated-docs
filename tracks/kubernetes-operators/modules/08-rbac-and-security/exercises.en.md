---
title: "Exercises: 08 · RBAC and security"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · RBAC and security

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A new child object

**Task:** the operator now creates a `Service` for a shop and watches it with `Owns`. Which marker to add?

<details>
<summary>Hint</summary>


`Service` is in the core API group.


</details>

<details>
<summary>Solution</summary>


```go
// +kubebuilder:rbac:groups="",resources=services,verbs=get;list;watch;create;update;patch
```

The cache needs `get;list;watch`, the `CreateOrUpdate` function needs `create;update`.


</details>

## 2. One secret

**Task:** the operator reads a database password from the `Secret` `shop-db` in the `teashop-system` namespace. Describe the minimal permissions and the way of reading.

<details>
<summary>Hint</summary>


The cache would need `list` and `watch`.


</details>

<details>
<summary>Solution</summary>


```go
// +kubebuilder:rbac:groups="",namespace=teashop-system,resources=secrets,resourceNames=shop-db,verbs=get
```

Read through `mgr.GetAPIReader()`: it goes to the server directly, and `get` is enough.


</details>

## 3. Reviewing a role

**Task:** find what is excessive in the role.

```yaml
rules:
  - apiGroups: ["*"]
    resources: ["*"]
    verbs: ["get", "list", "watch"]
  - apiGroups: [""]
    resources: ["pods"]
    verbs: ["create"]
```

<details>
<summary>Solution</summary>


The first rule reads everything, including `Secret` objects of all namespaces. The second lets one run a Pod under any account; together this is close to administrator rights. Replace the first with a list of the needed resources, and create Pods through a Deployment in one namespace, choosing the account in the code.


</details>
