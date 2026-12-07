---
title: "Exercises: zero-downtime deployment"
lang: en
track: kubernetes
kind: recipe
doc: exercises
slug: zero-downtime-deploy
part: 2
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Exercises: zero-downtime deployment

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 Inspect the strategy

**Task:** print `maxSurge` and `maxUnavailable` of the Deployment `web`.

**Expected result:** `1 0`.

<details><summary>Hint</summary>

`jsonpath`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rzd get deployment web -o jsonpath='{.spec.strategy.rollingUpdate.maxSurge} {.spec.strategy.rollingUpdate.maxUnavailable}'; echo
1 0
```

</details>

## 2. 🟡 The disruption budget

**Task:** see how many disruptions are currently allowed.

**Expected result:** the number from `status.disruptionsAllowed`.

<details><summary>Hint</summary>

the `pdb` object.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rzd get pdb web -o jsonpath='{.status.disruptionsAllowed}'; echo
1
```

</details>

## 3. 🔴 An invalid strategy

**Task:** try to set `maxSurge: 0` and `maxUnavailable: 0`.

**Expected result:** an API validation error.

<details><summary>Hint</summary>

`kubectl patch`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rzd patch deployment web --type=merge -p '{"spec":{"strategy":{"rollingUpdate":{"maxSurge":0,"maxUnavailable":0}}}}'
The Deployment "web" is invalid: spec.strategy.rollingUpdate.maxUnavailable: Invalid value: 0: may not be 0 when `maxSurge` is 0
```

</details>

## 4. 🔴 Cleanup

**Task:** delete the example namespace.

**Expected result:** the namespace is deleted.

<details><summary>Hint</summary>

`kubectl delete ns`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl delete namespace learn-rzd --wait=true
namespace "learn-rzd" deleted
```

</details>
