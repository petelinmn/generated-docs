---
title: "Упражнения: Развёртывание в Kubernetes"
lang: ru
track: cicd
kind: recipe
doc: exercises
slug: deploy-to-kubernetes
part: 2
tags: [cicd, deployment, kubernetes, kustomize, rollback, github-actions]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Упражнения: Развёртывание в Kubernetes

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. История ревизий

**Задача:** посмотрите историю ревизий после всех выкаток.

**Ожидаемый результат:** список ревизий.

<details><summary>Подсказка</summary>

`rollout history`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n staging rollout history deployment/web
deployment.apps/web
REVISION  CHANGE-CAUSE
1         <none>
5         <none>
6         <none>
```

</details>

## 2. Перезапуск без изменений

**Задача:** перезапустите pod'ы и дождитесь готовности.

**Ожидаемый результат:** успешная выкатка.

<details><summary>Подсказка</summary>

`rollout restart`.

</details>

<details><summary>Решение</summary>

```console
$ kubectl -n staging rollout restart deployment/web
deployment.apps/web restarted
$ kubectl -n staging rollout status deployment/web --timeout=90s
Waiting for deployment "web" rollout to finish: 1 out of 2 new replicas have been updated...
Waiting for deployment "web" rollout to finish: 1 out of 2 new replicas have been updated...
Waiting for deployment "web" rollout to finish: 1 old replicas are pending termination...
Waiting for deployment "web" rollout to finish: 1 old replicas are pending termination...
Waiting for deployment "web" rollout to finish: 1 old replicas are pending termination...
deployment "web" successfully rolled out
```

</details>

## 3. Smoke-тест в workflow

**Задача:** добавьте после выкатки проверку HTTP-ответа.

**Ожидаемый результат:** actionlint без замечаний.

<details><summary>Подсказка</summary>

`curl --fail`.

</details>

<details><summary>Решение</summary>

`.github/workflows/deploy.yml`:

```yaml
on: workflow_dispatch
jobs:
  smoke:
    runs-on: ubuntu-latest
    environment: staging
    steps:
      - run: curl --fail --retry 5 --retry-all-errors "$URL/"
        env:
          URL: ${{ vars.STAGING_URL }}
```

</details>
