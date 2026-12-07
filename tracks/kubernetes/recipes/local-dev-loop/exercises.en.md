---
title: "Exercises: a fast development loop"
lang: en
track: kubernetes
kind: recipe
doc: exercises
slug: local-dev-loop
part: 2
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2026-12-07
---

# Exercises: a fast development loop

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 Which image is running

**Task:** print the container image of the Deployment.

**Expected result:** `learn/dev-web:dev-<hash>`.

<details><summary>Hint</summary>

`jsonpath`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rdev get deployment web -o jsonpath='{.spec.template.spec.containers[0].image}'; echo
learn/dev-web:dev-<hash>
```

</details>

## 2. 🟡 A missing image

**Task:** set a tag that does not exist and find the reason.

**Expected result:** `ErrImagePull` or `ImagePullBackOff`.

<details><summary>Hint</summary>

`kubectl get pods`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rdev set image deployment/web web=learn/dev-web:missing
deployment.apps/web image updated
$ sleep 20
$ kubectl -n learn-rdev get pods -o jsonpath='{range .items[*]}{.status.containerStatuses[0].state.waiting.reason}{"\n"}{end}' | grep -E 'ErrImagePull|ImagePullBackOff' | head -1 | sed 's/ImagePullBackOff\|ErrImagePull/ErrImagePull or ImagePullBackOff/'
ErrImagePull or ImagePullBackOff
$ kubectl -n learn-rdev rollout undo deployment/web
deployment.apps/web rolled back
Warning: resource deployments/web was previously managed with 'kubectl apply'. Rolling back will not update the kubectl.kubernetes.io/last-applied-configuration annotation, which may cause unexpected behavior on future 'kubectl apply' operations. Consider using 'kubectl apply' with your previous configuration file instead.
```

</details>

## 3. 🔴 Cleanup

**Task:** delete the example namespace.

**Expected result:** the namespace is deleted.

<details><summary>Hint</summary>

`kubectl delete ns`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl delete namespace learn-rdev --wait=true
namespace "learn-rdev" deleted
```

</details>
