---
title: "Развёртывание в Kubernetes: продвинутая теория"
lang: ru
track: cicd
kind: recipe
doc: advanced
slug: deploy-to-kubernetes
part: 2
tags: [cicd, deployment, kubernetes, kustomize, rollback, github-actions]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Развёртывание в Kubernetes: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Отличия окружений

`k8s/overlays/production/kustomization.yaml`:

```yaml
namespace: production
resources:
  - ../../base
replicas:
  - name: web
    count: 3
```

```console
$ kubectl kustomize k8s/overlays/production
kind: Service
  namespace: production
kind: Deployment
  namespace: production
  replicas: 3
      - image: learn/web:v1
```

`kubectl kustomize` показывает результат без обращения к кластеру.

## Что изменится

Без изменений:

```console
$ kubectl diff -k k8s/overlays/staging
$ echo $?
0
```

После замены тега на `v2`:

```console
$ kubectl diff -k k8s/overlays/staging
-  generation: 1
+  generation: 2
-      - image: learn/web:v1
+      - image: learn/web:v2
$ echo $?
1
```

`kubectl diff` возвращает 0, если различий нет, и 1, если есть; больше 1 — ошибка. В скрипте с `set -e` это нужно учитывать.

```console
$ kubectl apply -k k8s/overlays/staging
service/web unchanged
deployment.apps/web configured
$ kubectl -n staging rollout status deployment/web --timeout=60s
deployment "web" successfully rolled out
```

```console
$ kubectl -n staging rollout history deployment/web
deployment.apps/web
REVISION  CHANGE-CAUSE
1         <none>
2         <none>
```

## Неудачная выкатка

Тега `v3` не существует:

```console
$ kubectl apply -k k8s/overlays/staging
service/web unchanged
deployment.apps/web configured
$ kubectl -n staging rollout status deployment/web --timeout=60s
Waiting for deployment "web" rollout to finish: 1 out of 2 new replicas have been updated...
error: deployment "web" exceeded its progress deadline
$ echo $?
1
```

```console
$ kubectl -n staging get pods --sort-by=.metadata.creationTimestamp
NAME                   READY   STATUS             RESTARTS   AGE
web-5dd8cd5cc5-2k8tb   1/1     Running            0          34s
web-5dd8cd5cc5-7p8vj   1/1     Running            0          32s
web-867bd697cd-chmv6   0/1     ImagePullBackOff   0          31s
```

Старые pod'ы работают: `maxUnavailable: 0` не даёт убрать их, пока новый не готов.

```console
$ kubectl -n staging get deployment web -o jsonpath='{range .status.conditions[*]}{.type}={.status} {.reason}{"\n"}{end}'
Available=True MinimumReplicasAvailable
Progressing=False ProgressDeadlineExceeded
```

Через `progressDeadlineSeconds` Deployment помечается как не прогрессирующий. Сам по себе кластер ничего не откатывает.

## Откат

```console
$ kubectl -n staging rollout undo deployment/web
Warning: resource deployments/web was previously managed with 'kubectl apply'. Rolling back will not update the kubectl.kubernetes.io/last-applied-configuration annotati…
deployment.apps/web rolled back
$ kubectl -n staging rollout status deployment/web --timeout=60s
deployment "web" successfully rolled out
$ kubectl -n staging get deployment web -o jsonpath='{.spec.template.spec.containers[0].image}'
learn/web:v2
```

Кластер вернулся к `v2`, но в манифестах по-прежнему `v3`:

```console
$ kubectl diff -k k8s/overlays/staging
-      - image: learn/web:v2
+      - image: learn/web:v3
```

Следующий `apply` снова выкатит сломанную версию. Откатите и изменение в git.

## Скрипт выкатки

`deploy.sh`:

```bash
#!/usr/bin/env bash
set -euo pipefail
env=$1
if kubectl apply -k "k8s/overlays/$env" &&
   kubectl -n "$env" rollout status deployment/web --timeout=60s; then
  echo "deployed to $env"
else
  echo "rollout failed, rolling back" >&2
  kubectl -n "$env" rollout undo deployment/web
  kubectl -n "$env" rollout status deployment/web --timeout=60s
  exit 1
fi
```

Первый запуск — с тегом `v2`, второй — с отсутствующим `v3`:

```console
$ bash deploy.sh staging
service/web unchanged
deployment.apps/web configured
deployment "web" successfully rolled out
deployed to staging
$ echo $?
0
$ bash deploy.sh staging
service/web unchanged
deployment.apps/web configured
error: deployment "web" exceeded its progress deadline
rollout failed, rolling back
Warning: resource deployments/web was previously managed with 'kubectl apply'. Rolling back will not update the kubectl.kubernetes.io/last-applied-configuration annotation, which may cause unexpected behavior on future 'kubectl apply' operations. Consider using 'kubectl apply' with your previous configuration file instead.
deployment.apps/web rolled back
deployment "web" successfully rolled out
$ echo $?
1
```

Скрипт сам откатывается и всё равно завершается с ошибкой, чтобы конвейер стал красным. Ловушка: при самой первой выкатке прошлой ревизии нет и откатывать нечего.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [11 · Стратегии развёртывания](../../modules/11-deployment-strategies/overview.ru.md)
- [13 · GitOps](../../modules/13-gitops/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [Deployment в Kubernetes](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [Namespaces и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [Образ в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)

## Источники

- [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [Kustomize](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/kustomization/)
- [kubectl diff](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_diff/)
- [Using RBAC](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [k8s-set-context](https://github.com/Azure/k8s-set-context/blob/v5/README.md)
- [Deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
