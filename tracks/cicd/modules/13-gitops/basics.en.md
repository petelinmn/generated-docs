---
title: "GitOps in the pipeline: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 13-gitops
part: 3
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# GitOps in the pipeline: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [08 · Containers in CI](../08-containers-in-ci/basics.en.md) and [Kubernetes: Kustomize](../../../kubernetes/modules/14-kustomize/basics.en.md). The manifests were rendered with `kubectl kustomize` (kubectl 1.36.1, kustomize 5.8.1) without a cluster; git operations were run in local repositories. No GitOps agent was run in this module — its work is shown in [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/basics.en.md).

## What is GitOps

The OpenGitOps 1.0 principles:

| Principle | Meaning |
|---|---|
| Declarative | the desired state is expressed declaratively |
| Versioned and Immutable | it is stored with a complete version history and is not changed retroactively |
| Pulled Automatically | agents pull the description from the source themselves |
| Continuously Reconciled | agents constantly compare the actual state with the desired one and align them |

## Push and pull

| | Push (CI deploys itself) | Pull (GitOps) |
|---|---|---|
| Who applies | a CI job: `kubectl apply`, `helm upgrade` | an agent in the cluster |
| Cluster credentials | in CI secrets | only inside the cluster |
| Drift (manual edits) | stays until the next rollout | is fixed automatically |
| Source of truth | the last successful pipeline | Git |
| Rollback | rerunning an old pipeline | `git revert` |

## Two repositories

```text
shop/                      app repository: code, Dockerfile, CI
shop-config/               config repository: what runs where
├── base/
│   ├── deployment.yaml
│   └── kustomization.yaml
├── overlays/
│   ├── staging/kustomization.yaml
│   └── production/kustomization.yaml
└── scripts/set_image.py
```

- **The application repository** — code, tests, Dockerfile; its CI builds and publishes the image.
- **The configuration repository** — manifests of all environments; the GitOps agent reads it.

This way the deployment history does not mix with the code history, the configuration has its own permissions (who may change production), and CI tag commits do not trigger an application build.

## Environments as overlays

The shared part is in `base`:

```yaml
# base/deployment.yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
spec:
  replicas: 1
  selector:
    matchLabels:
      app: shop
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: shop
          image: ghcr.io/example/shop
          ports:
            - containerPort: 8000
```

Environments differ only in what is really different:

```yaml
# overlays/staging/kustomization.yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: shop-staging
resources:
- ../../base
images:
- name: ghcr.io/example/shop
  newTag: 1.4.2
```

```yaml
# overlays/production/kustomization.yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: shop-production
resources:
- ../../base
replicas:
- name: shop
  count: 3
images:
- name: ghcr.io/example/shop
  newTag: 1.4.2
```

The difference between environments is visible with one command (staging is already on 1.5.0):

```console
$ diff <(kubectl kustomize overlays/staging) <(kubectl kustomize overlays/production)
5c5
<   namespace: shop-staging
---
>   namespace: shop-production
7c7
<   replicas: 1
---
>   replicas: 3
17c17
<       - image: ghcr.io/example/shop:1.5.0
---
>       - image: ghcr.io/example/shop:1.4.2
```

## CI changes the tag

The CI step after publishing the image is to change `newTag` in the environment overlay. `kustomize edit set image` does this; here the same in Python, so as not to depend on the binary:

```python
# scripts/set_image.py
"""Set the image tag in an overlay's kustomization.yaml (what `kustomize edit set image` does)."""
import sys

import yaml

path, image, tag = sys.argv[1:4]
doc = yaml.safe_load(open(path, encoding="utf-8"))
for entry in doc.setdefault("images", []):
    if entry["name"] == image:
        old = entry.get("newTag")
        entry["newTag"] = tag
        break
else:
    old = None
    doc["images"].append({"name": image, "newTag": tag})
with open(path, "w", encoding="utf-8", newline="\n") as f:
    yaml.safe_dump(doc, f, sort_keys=False)
print(f"{path}: {image} {old} -> {tag}")
```

```console
$ python scripts/set_image.py overlays/staging/kustomization.yaml ghcr.io/example/shop 1.5.0
overlays/staging/kustomization.yaml: ghcr.io/example/shop 1.4.2 -> 1.5.0
$ git diff
--- a/overlays/staging/kustomization.yaml
+++ b/overlays/staging/kustomization.yaml
@@ -5,4 +5,4 @@ resources:
 - ../../base
 images:
 - name: ghcr.io/example/shop
-  newTag: 1.4.2
+  newTag: 1.5.0
$ kubectl kustomize overlays/staging
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
  namespace: shop-staging
spec:
  replicas: 1
  selector:
    matchLabels:
      app: shop
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
      - image: ghcr.io/example/shop:1.5.0
        name: shop
        ports:
        - containerPort: 8000
```

The `deploy(staging): shop 1.5.0` commit is the only thing CI does. The GitOps agent sees the new commit and brings the cluster to it.

## Common mistakes

- `kubectl apply` from CI "just in case" next to GitOps — two sources of truth.
- The `latest` tag in manifests: Git does not change, the agent sees no new version.
- Environments in `staging`, `production` branches instead of directories.
- Plain-text secrets in the configuration repository — you need Sealed Secrets, SOPS or External Secrets.
- Write access to the config repository for every developer.

## Related materials

- [Advanced theory](advanced.en.md): promotion, races, tokens, Flux
- [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/overview.en.md) — Argo CD, sync, drift
- [11 · Deployment strategies](../11-deployment-strategies/overview.en.md)

## Sources

- [OpenGitOps: Principles](https://opengitops.dev/)
- [Kustomize: images](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/images/)
- [Argo CD: Declarative setup](https://argo-cd.readthedocs.io/en/stable/operator-manual/declarative-setup/)
- [Flux: Kustomization](https://fluxcd.io/flux/components/kustomize/kustomizations/)
