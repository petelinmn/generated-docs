---
title: "Упражнения: деплой без простоя"
lang: ru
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

# Упражнения: деплой без простоя

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Посмотреть стратегию

**Задача:** выведите `maxSurge` и `maxUnavailable` Deployment `web`.

**Ожидаемый результат:** `1 0`.

<details><summary>Подсказка</summary>

`jsonpath`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rzd get deployment web -o jsonpath='{.spec.strategy.rollingUpdate.maxSurge} {.spec.strategy.rollingUpdate.maxUnavailable}'; echo
1 0
```

</details>

## 2. 🟡 Бюджет прерываний

**Задача:** посмотрите, сколько прерываний сейчас разрешено.

**Ожидаемый результат:** число из `status.disruptionsAllowed`.

<details><summary>Подсказка</summary>

объект `pdb`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rzd get pdb web -o jsonpath='{.status.disruptionsAllowed}'; echo
1
```

</details>

## 3. 🔴 Недопустимая стратегия

**Задача:** попробуйте задать `maxSurge: 0` и `maxUnavailable: 0`.

**Ожидаемый результат:** ошибка валидации API.

<details><summary>Подсказка</summary>

`kubectl patch`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rzd patch deployment web --type=merge -p '{"spec":{"strategy":{"rollingUpdate":{"maxSurge":0,"maxUnavailable":0}}}}'
The Deployment "web" is invalid: spec.strategy.rollingUpdate.maxUnavailable: Invalid value: 0: may not be 0 when `maxSurge` is 0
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
$ kubectl delete namespace learn-rzd --wait=true
namespace "learn-rzd" deleted
```

</details>
