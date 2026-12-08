---
title: "Deploying to Kubernetes: basics"
lang: en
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

# Deploying to Kubernetes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The minimal working solution: manifests, apply and wait for readiness.

## Manifests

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

## The first rollout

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

`apply -k` builds the Kustomize manifests and sends them to the cluster. `rollout status` waits for readiness and returns a non-zero code on failure.

## The workflow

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

`KUBE_CONFIG` is a secret holding credentials of a limited identity, not an administrator.

## Related materials

- [Advanced theory](advanced.en.md)
- [11 · Deployment strategies](../../modules/11-deployment-strategies/overview.en.md)
- [13 · GitOps](../../modules/13-gitops/overview.en.md)
- [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)
- [Kubernetes Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [Image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)

## Sources

- [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [Kustomize](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/kustomization/)
- [kubectl diff](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_diff/)
- [Using RBAC](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)
- [k8s-set-context](https://github.com/Azure/k8s-set-context/blob/v5/README.md)
- [Deployment environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
