---
title: "Упражнения: веб-приложение с БД"
lang: ru
track: kubernetes
kind: recipe
doc: exercises
slug: deploy-web-app-with-db
part: 2
tags: [statefulset,secret,postgresql,readiness-probe,deployment,persistent-volume]
versions: "Kubernetes 1.37, PostgreSQL 17"
status: draft
updated: 2026-12-07
---

# Упражнения: веб-приложение с БД

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском: kind (Kubernetes 1.37.0).

## 1. 🟢 Проверить readiness

**Задача:** вызовите `/readyz` из пода приложения.

**Ожидаемый результат:** `{"db":"ok"}`.

<details><summary>Подсказка</summary>

`kubectl exec` и `urllib`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/readyz').read().decode().strip())"
{"db":"ok"}
```

</details>

## 2. 🟡 Посмотреть таблицу

**Задача:** посчитайте строки `visits` прямо в базе.

**Ожидаемый результат:** число, равное числу посещений.

<details><summary>Подсказка</summary>

`kubectl exec db-0 -- psql`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rdb exec db-0 -- psql -U app -d app -tAc 'SELECT count(*) FROM visits'
4
```

</details>

## 3. 🔴 Масштабирование приложения

**Задача:** увеличьте реплики `web` до 3 и дождитесь готовности.

**Ожидаемый результат:** 3/3 ready.

<details><summary>Подсказка</summary>

`kubectl scale`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n learn-rdb scale deployment/web --replicas=3
deployment.apps/web scaled
$ kubectl -n learn-rdb rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
$ kubectl -n learn-rdb get deployment web -o jsonpath='{.status.readyReplicas}'; echo
3
```

</details>

## 4. 🔴 Уборка

**Задача:** удалите пространство имён вместе с томом.

**Ожидаемый результат:** пространство имён удалено.

<details><summary>Подсказка</summary>

`kubectl delete ns`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl delete namespace learn-rdb --wait=true
namespace "learn-rdb" deleted
```

</details>
