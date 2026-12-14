---
title: "Развёртывание в Kubernetes: базовая теория"
lang: ru
track: cicd
kind: recipe
doc: basics
slug: deploy-to-kubernetes
part: 2
tags: [cicd, deployment, kubernetes, kustomize, rollback, github-actions]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Развёртывание в Kubernetes: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Минимальное рабочее решение: манифесты, применение и ожидание готовности.

## Манифесты

`k8s/base/deployment.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 2
  revisionHistoryLimit: 5
  progressDeadlineSeconds: 30
  selector:
    matchLabels:
      app: web
  strategy:
    rollingUpdate:
      maxSurge: 1
      maxUnavailable: 0
  template:
    metadata:
      labels:
        app: web
    spec:
      containers:
        - name: web
          image: learn/web
          ports:
            - containerPort: 80
          readinessProbe:
            httpGet:
              path: /
              port: 80
            periodSeconds: 2
          resources:
            requests:
              cpu: 10m
              memory: 16Mi
            limits:
              memory: 64Mi
```

`k8s/base/service.yaml`:

```yaml
apiVersion: v1
kind: Service
metadata:
  name: web
spec:
  selector:
    app: web
  ports:
    - port: 80
```

`k8s/base/kustomization.yaml`:

```yaml
resources:
  - deployment.yaml
  - service.yaml
images:
  - name: learn/web
    newTag: v1
```

`k8s/overlays/staging/kustomization.yaml`:

```yaml
namespace: staging
resources:
  - ../../base
```

## Первая выкатка

```console
$ kubectl apply -k k8s/overlays/staging
service/web created
deployment.apps/web created
$ kubectl -n staging rollout status deployment/web --timeout=60s
deployment "web" successfully rolled out
```

```console
$ kubectl -n staging get deployment web -o custom-columns=NAME:.metadata.name,READY:.status.readyReplicas,IMAGE:.spec.template.spec.containers[0].image
NAME   READY   IMAGE
web    2       learn/web:v1
```

`apply -k` собирает манифесты Kustomize и отправляет их в кластер. `rollout status` ждёт готовности и возвращает ненулевой код при неудаче.

## Workflow

`.github/workflows/deploy.yml`:

```yaml
name: deploy
on:
  push:
    branches: [main]
jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: azure/setup-kubectl@v5
      - uses: azure/k8s-set-context@v5
        with:
          method: kubeconfig
          kubeconfig: ${{ secrets.KUBE_CONFIG }}
      - run: kubectl apply -k k8s/overlays/staging
      - run: kubectl -n staging rollout status deployment/web --timeout=120s
```

`KUBE_CONFIG` — секрет с учётными данными ограниченного пользователя, не администратора.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
