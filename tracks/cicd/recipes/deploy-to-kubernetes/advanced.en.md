---
title: "Deploying to Kubernetes: advanced"
lang: en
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

# Deploying to Kubernetes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Production ready: environments, preview and rollback.

## Environment differences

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

`kubectl kustomize` shows the result without contacting the cluster.

## What will change

With nothing to change:

```console
$ kubectl diff -k k8s/overlays/staging
$ echo $?
0
```

After switching the tag to `v2`:

```console
$ kubectl diff -k k8s/overlays/staging
-  generation: 1
+  generation: 2
-      - image: learn/web:v1
+      - image: learn/web:v2
$ echo $?
1
```

`kubectl diff` returns 0 when there are no differences and 1 when there are; above 1 is an error. A `set -e` script must account for that.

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

## A failed rollout

Tag `v3` does not exist:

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

The old pods keep serving: `maxUnavailable: 0` forbids removing them until a new one is ready.

```console
$ kubectl -n staging get deployment web -o jsonpath='{range .status.conditions[*]}{.type}={.status} {.reason}{"\n"}{end}'
Available=True MinimumReplicasAvailable
Progressing=False ProgressDeadlineExceeded
```

After `progressDeadlineSeconds` the Deployment is marked as not progressing. The cluster rolls nothing back by itself.

## Rollback

```console
$ kubectl -n staging rollout undo deployment/web
Warning: resource deployments/web was previously managed with 'kubectl apply'. Rolling back will not update the kubectl.kubernetes.io/last-applied-configuration annotati…
deployment.apps/web rolled back
$ kubectl -n staging rollout status deployment/web --timeout=60s
deployment "web" successfully rolled out
$ kubectl -n staging get deployment web -o jsonpath='{.spec.template.spec.containers[0].image}'
learn/web:v2
```

The cluster is back on `v2`, but the manifests still say `v3`:

```console
$ kubectl diff -k k8s/overlays/staging
-      - image: learn/web:v2
+      - image: learn/web:v3
```

The next `apply` would roll the broken version out again. Revert the change in git too.

## The rollout script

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

The first run uses tag `v2`, the second the missing `v3`:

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

The script rolls back by itself and still exits with an error so the pipeline turns red. A trap: on the very first deployment there is no previous revision to return to.

## Related materials

- [Expert theory](expert.en.md)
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
