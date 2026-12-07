---
title: "Упражнения: быстрый цикл разработки"
lang: ru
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

# Упражнения: быстрый цикл разработки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Какой образ работает

**Задача:** выведите образ контейнера Deployment.

**Ожидаемый результат:** `learn/dev-web:dev-<hash>`.

<details><summary>Подсказка</summary>

`jsonpath`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rdev get deployment web -o jsonpath='{.spec.template.spec.containers[0].image}'; echo
learn/dev-web:dev-<hash>
```

</details>

## 2. 🟡 Несуществующий образ

**Задача:** задайте тег, которого нет, и найдите причину.

**Ожидаемый результат:** `ErrImagePull` или `ImagePullBackOff`.

<details><summary>Подсказка</summary>

`kubectl get pods`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Уборка

**Задача:** удалите пространство имён примера.

**Ожидаемый результат:** пространство имён удалено.

<details><summary>Подсказка</summary>

`kubectl delete ns`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl delete namespace learn-rdev --wait=true
namespace "learn-rdev" deleted
```

</details>
