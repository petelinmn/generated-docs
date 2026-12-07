---
title: "Упражнения: canary и blue-green"
lang: ru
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

# Упражнения: canary и blue-green

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Состав Service

**Задача:** посчитайте поды каждой версии за Service.

**Ожидаемый результат:** две строки с числом подов.

<details><summary>Подсказка</summary>

`kubectl get pods -l app=web -L track`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rcan get pods -l app=web -o jsonpath='{range .items[*]}{.metadata.labels.track}{"\n"}{end}' | sort | uniq -c
      4 canary
      4 stable
```

</details>

## 2. 🟡 Переключить на v2

**Задача:** переключите Service на canary и убедитесь, что все ответы `v2`.

**Ожидаемый результат:** только `v2`.

<details><summary>Подсказка</summary>

патч селектора и снятие `sessionAffinity`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Неизменяемый селектор

**Задача:** попробуйте поменять селектор Deployment `web-canary`.

**Ожидаемый результат:** ошибка `field is immutable`.

<details><summary>Подсказка</summary>

`kubectl patch deployment`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rcan patch deployment web-canary -p '{"spec":{"selector":{"matchLabels":{"track":"other"}},"template":{"metadata":{"labels":{"track":"other"}}}}}' 2>&1 | grep -o 'field is immutable'
field is immutable
```

</details>

## 4. 🔴 Уборка

**Задача:** удалите пространство имён примера.

**Ожидаемый результат:** пространство имён удалено.

<details><summary>Подсказка</summary>

`kubectl delete ns`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl delete namespace learn-rcan --wait=true
namespace "learn-rcan" deleted
```

</details>
