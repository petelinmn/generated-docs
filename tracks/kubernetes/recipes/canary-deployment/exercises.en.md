---
title: "Exercises: canary and blue-green"
lang: en
track: kubernetes
kind: recipe
doc: exercises
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Exercises: canary and blue-green

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 The Service members

**Task:** count the pods of each version behind the Service.

**Expected result:** two lines with pod counts.

<details><summary>Hint</summary>

`kubectl get pods -l app=web -L track`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rcan get pods -l app=web -o jsonpath='{range .items[*]}{.metadata.labels.track}{"\n"}{end}' | sort | uniq -c
      4 canary
      4 stable
```

</details>

## 2. 🟡 Switch to v2

**Task:** switch the Service to the canary and make sure all answers are `v2`.

**Expected result:** only `v2`.

<details><summary>Hint</summary>

patch the selector and remove `sessionAffinity`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rcan patch service web -p '{"spec":{"sessionAffinity":"None"}}'
service/web patched
$ kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":"canary"}}}'
service/web patched
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v2
```

</details>

## 3. 🔴 An immutable selector

**Task:** try to change the selector of the Deployment `web-canary`.

**Expected result:** the error `field is immutable`.

<details><summary>Hint</summary>

`kubectl patch deployment`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rcan patch deployment web-canary -p '{"spec":{"selector":{"matchLabels":{"track":"other"}},"template":{"metadata":{"labels":{"track":"other"}}}}}' 2>&1 | grep -o 'field is immutable'
field is immutable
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
$ kubectl delete namespace learn-rcan --wait=true
namespace "learn-rcan" deleted
```

</details>
