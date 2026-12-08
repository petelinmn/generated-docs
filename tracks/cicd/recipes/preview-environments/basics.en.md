---
title: "Preview environments for pull requests: basics"
lang: en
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

# Preview environments for pull requests: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The minimal working solution: a manifest template, two scripts and a workflow on pull request events.

## The environment template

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

## Up and down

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

The number is validated because it becomes the namespace name and part of a command.

## Trying it

```console
$ bash preview-up.sh 7 learn/web:pr
namespace/pr-7 created
namespace/pr-7 labeled
resourcequota/preview created
deployment.apps/web created
service/web created
deployment "web" successfully rolled out
```

A rerun, as after a new push, breaks nothing:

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

## The workflow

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

The `head.repo.full_name == github.repository` condition excludes forks: they get no secrets, and their code must not reach your cluster. `cancel-in-progress: false` keeps a started creation or deletion from being interrupted.

## Related materials

- [Advanced theory](advanced.en.md)
- [11 · Deployment strategies](../../modules/11-deployment-strategies/overview.en.md)
- [14 · Pipeline security](../../modules/14-pipeline-security/overview.en.md)
- [Deploying to Kubernetes](../../recipes/deploy-to-kubernetes/overview.en.md)
- [Image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)
- [GitHub CLI](../../tools/gh/overview.en.md)
- [Probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)

## Sources

- [Resource quotas](https://kubernetes.io/docs/concepts/policy/resource-quotas/)
- [Events that trigger workflows: pull_request](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#pull_request)
- [Secure use of pull_request_target](https://docs.github.com/en/actions/reference/security/secure-use)
- [Deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [gh pr comment](https://cli.github.com/manual/gh_pr_comment)
- [Pull Request Generator](https://argo-cd.readthedocs.io/en/stable/operator-manual/applicationset/Generators-Pull-Request/)
