---
title: "Preview-окружение для pull request: базовая теория"
lang: ru
track: cicd
kind: recipe
doc: basics
slug: preview-environments
part: 3
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Preview-окружение для pull request: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Минимальное рабочее решение: шаблон манифеста, два скрипта и workflow на события pull request.

## Шаблон окружения

`preview.yaml`:

```yaml
apiVersion: v1
kind: ResourceQuota
metadata:
  name: preview
spec:
  hard:
    pods: "5"
    requests.cpu: 200m
    requests.memory: 256Mi
    services.loadbalancers: "0"
---
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 1
  selector:
    matchLabels:
      app: web
  template:
    metadata:
      labels:
        app: web
    spec:
      automountServiceAccountToken: false
      containers:
        - name: web
          image: ${IMAGE}
          ports:
            - containerPort: 80
          readinessProbe:
            httpGet:
              path: /
              port: 80
          resources:
            requests:
              cpu: 10m
              memory: 16Mi
            limits:
              memory: 64Mi
---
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

## Поднять и убрать

`preview-up.sh`:

```bash
#!/usr/bin/env bash
set -euo pipefail
pr=$1
image=$2
[[ "$pr" =~ ^[0-9]+$ ]] || { echo "invalid PR number: $pr" >&2; exit 2; }
ns="pr-$pr"
kubectl create namespace "$ns" --dry-run=client -o yaml | kubectl apply -f -
kubectl label namespace "$ns" preview=true "pr=$pr" --overwrite
sed "s|\${IMAGE}|$image|" preview.yaml | kubectl -n "$ns" apply -f -
kubectl -n "$ns" rollout status deployment/web --timeout=90s
```

`preview-down.sh`:

```bash
#!/usr/bin/env bash
set -euo pipefail
pr=$1
[[ "$pr" =~ ^[0-9]+$ ]] || { echo "invalid PR number: $pr" >&2; exit 2; }
kubectl delete namespace "pr-$pr" --ignore-not-found
```

Номер проверяется, потому что из него строится имя namespace и команда.

## Проверка

```console
$ bash preview-up.sh 7 learn/web:pr
namespace/pr-7 created
namespace/pr-7 labeled
resourcequota/preview created
deployment.apps/web created
service/web created
deployment "web" successfully rolled out
```

Повторный запуск — как после нового push — ничего не ломает:

```console
$ bash preview-up.sh 7 learn/web:pr
namespace/pr-7 unchanged
namespace/pr-7 not labeled
resourcequota/preview unchanged
deployment.apps/web unchanged
service/web unchanged
deployment "web" successfully rolled out
```

```console
$ bash preview-up.sh '7;whoami' learn/web:pr
invalid PR number: 7;whoami
```

## Workflow

`.github/workflows/preview.yml`:

```yaml
name: preview
on:
  pull_request:
    types: [opened, synchronize, reopened, closed]
permissions:
  contents: read
concurrency:
  group: preview-${{ github.event.pull_request.number }}
  cancel-in-progress: false
jobs:
  preview:
    if: github.event.pull_request.head.repo.full_name == github.repository
    runs-on: ubuntu-latest
    env:
      PR: ${{ github.event.pull_request.number }}
    steps:
      - uses: actions/checkout@v7
      - uses: azure/k8s-set-context@v5
        with:
          method: kubeconfig
          kubeconfig: ${{ secrets.PREVIEW_KUBE_CONFIG }}
      - if: github.event.action != 'closed'
        run: bash preview-up.sh "$PR" "ghcr.io/${GITHUB_REPOSITORY,,}:pr-$PR"
      - if: github.event.action == 'closed'
        run: bash preview-down.sh "$PR"
```

Условие `head.repo.full_name == github.repository` исключает форки: у них нет секретов, и их код не должен попадать в ваш кластер. `cancel-in-progress: false` не даёт прервать начатое создание или удаление.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [11 · Стратегии развёртывания](../../modules/11-deployment-strategies/overview.ru.md)
- [14 · Безопасность конвейера](../../modules/14-pipeline-security/overview.ru.md)
- [Развёртывание в Kubernetes](../../recipes/deploy-to-kubernetes/overview.ru.md)
- [Образ в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)
- [GitHub CLI](../../tools/gh/overview.ru.md)
- [Пробы и ресурсы](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)

## Источники

- [Resource quotas](https://kubernetes.io/docs/concepts/policy/resource-quotas/)
- [Events that trigger workflows: pull_request](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#pull_request)
- [Secure use of pull_request_target](https://docs.github.com/en/actions/reference/security/secure-use)
- [Deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [gh pr comment](https://cli.github.com/manual/gh_pr_comment)
- [Pull Request Generator](https://argo-cd.readthedocs.io/en/stable/operator-manual/applicationset/Generators-Pull-Request/)
