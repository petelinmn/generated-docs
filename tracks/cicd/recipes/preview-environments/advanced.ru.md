---
title: "Preview-окружение для pull request: продвинутая теория"
lang: ru
track: cicd
kind: recipe
doc: advanced
slug: preview-environments
part: 3
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Preview-окружение для pull request: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Несколько окружений и проверка

```console
$ kubectl get namespaces -l preview=true -L pr
NAME   STATUS   AGE   PR
pr-7   Active   3s    7
pr-8   Active   1s    8
```

```console
$ kubectl -n pr-7 exec deployment/web -- wget -qO- http://web
<title>Welcome to nginx!</title>
```

Внутри кластера сервис отвечает по имени; наружу его выводят Ingress или Gateway с wildcard DNS вида `*.preview.example.com`.

## Квоты

```console
$ kubectl -n pr-7 describe resourcequota preview
Name:                   preview
Namespace:              pr-7
Resource                Used  Hard
--------                ----  ----
pods                    1     5
requests.cpu            10m   200m
requests.memory         16Mi  256Mi
services.loadbalancers  0     0
```

Попытка увеличить число реплик до восьми:

```console
$ kubectl -n pr-7 scale deployment/web --replicas=8
$ kubectl -n pr-7 get deployment web -o jsonpath='{.status.replicas}'
5
$ kubectl -n pr-7 get events --field-selector reason=FailedCreate -o jsonpath='{.items[0].message}'
Error creating: pods "web-867f9c6b76-7qh5q" is forbidden: exceeded quota: preview, requested: pods=1, used: pods=5, limited: pods=5
```

Квота отклоняет создание лишних pod'ов, а сама команда `scale` проходит успешно. Ещё одно следствие: раз квота ограничивает `requests`, pod без них не создаётся:

```console
$ kubectl -n pr-7 create deployment extra --image=learn/web:pr
deployment.apps/extra created
$ kubectl -n pr-7 get events --field-selector reason=FailedCreate
… is forbidden: failed quota: preview: must specify requests.cpu for: web; requests.memory for: web
```

`LimitRange` может подставлять значения по умолчанию.

## Уборка сирот

`preview-sweep.sh`:

```bash
#!/usr/bin/env bash
# Delete preview namespaces whose pull request is no longer open.
set -euo pipefail
open=" $(echo $OPEN_PRS) "
for pr in $(kubectl get namespaces -l preview=true -o jsonpath='{.items[*].metadata.labels.pr}'); do
  if [[ "$open" == *" $pr "* ]]; then
    echo "keep pr-$pr"
  else
    echo "delete pr-$pr"
    kubectl delete namespace "pr-$pr" --wait=false
  fi
done
```

Открыты pull request 8 и 12:

```console
$ OPEN_PRS='8 12' bash preview-sweep.sh
delete pr-7
namespace "pr-7" deleted
keep pr-8
```

`.github/workflows/preview-sweep.yml`:

```yaml
name: preview-sweep
on:
  schedule:
    - cron: '17 */6 * * *'
  workflow_dispatch:
permissions:
  contents: read
  pull-requests: read
jobs:
  sweep:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: azure/k8s-set-context@v5
        with:
          method: kubeconfig
          kubeconfig: ${{ secrets.PREVIEW_KUBE_CONFIG }}
      - run: |
          OPEN_PRS=$(gh pr list --state open --limit 1000 --json number --jq '.[].number')
          export OPEN_PRS
          bash preview-sweep.sh
        env:
          GH_TOKEN: ${{ github.token }}
          GH_REPO: ${{ github.repository }}
```

Если список открытых pull request получить не удалось, `set -e` прервёт шаг до удаления. Пустой, но успешный список удалит все окружения — это ожидаемо, только когда открытых pull request нет.

## Удаление повторно

```console
$ bash preview-down.sh 8
namespace "pr-8" deleted
$ bash preview-down.sh 8
```

`--ignore-not-found` делает уборку идемпотентной.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
