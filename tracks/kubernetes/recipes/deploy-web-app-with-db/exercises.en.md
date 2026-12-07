---
title: "Exercises: a web application with a database"
lang: en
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

# Exercises: a web application with a database

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on: kind (Kubernetes 1.37.0).

## 1. 🟢 Check readiness

**Task:** call `/readyz` from the application pod.

**Expected result:** `{"db":"ok"}`.

<details><summary>Hint</summary>

`kubectl exec` and `urllib`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rdb exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/readyz').read().decode().strip())"
{"db":"ok"}
```

</details>

## 2. 🟡 Look at the table

**Task:** count the rows of `visits` directly in the database.

**Expected result:** a number equal to the number of visits.

<details><summary>Hint</summary>

`kubectl exec db-0 -- psql`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rdb exec db-0 -- psql -U app -d app -tAc 'SELECT count(*) FROM visits'
4
```

</details>

## 3. 🔴 Scaling the application

**Task:** scale `web` to 3 replicas and wait for readiness.

**Expected result:** 3/3 ready.

<details><summary>Hint</summary>

`kubectl scale`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n learn-rdb scale deployment/web --replicas=3
deployment.apps/web scaled
$ kubectl -n learn-rdb rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
$ kubectl -n learn-rdb get deployment web -o jsonpath='{.status.readyReplicas}'; echo
3
```

</details>

## 4. 🔴 Cleanup

**Task:** delete the namespace together with the volume.

**Expected result:** the namespace is deleted.

<details><summary>Hint</summary>

`kubectl delete ns`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl delete namespace learn-rdb --wait=true
namespace "learn-rdb" deleted
```

</details>
