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
updated: 2026-12-28
---

# GitOps in the pipeline: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [08 · Containers in CI](../08-containers-in-ci/basics.en.md) and [Kubernetes: Kustomize](../../../kubernetes/modules/14-kustomize/basics.en.md). The manifests were rendered with `kubectl kustomize` (kubectl 1.36.1, kustomize 5.8.1) without a cluster; git operations were run in local repositories. No GitOps agent was run in this module — its work is shown in [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/basics.en.md).

## What this module is about

If a pipeline itself runs `kubectl apply` and keeps access to the cluster the actual state of the cluster is known only to the last run and manual edits remain unnoticed. GitOps inverts the scheme: the desired state lies in Git and an agent inside the cluster constantly pulls it and aligns. The module explains the OpenGitOps principles, the difference between push and pull, two repositories, environments as overlays and the role of CI that only changes the image tag; the through scenario in Python models the reconciliation loop, drift and rollback. It builds on [module 11](../11-deployment-strategies/basics.en.md) (how to roll out) and [module 06](../06-secrets-and-environments/basics.en.md) (CI access to environments — which GitOps reduces); Kubernetes manifests are described in the [Kubernetes track](../../../kubernetes/overview.en.md).

By the end of the module the reader can:

- name the four OpenGitOps principles;
- compare push and pull deployment;
- separate application and configuration repositories;
- perform a rollback as `git revert`.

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

## An analogy: a blueprint and a foreman

A blueprint of a building is kept in an archive (Git) with a history of edits. A foreman (an agent) compares the construction with the blueprint every day and fixes deviations even if someone moved a wall their own way. To change the building the blueprint is edited and not the wall. A rollback is returning the previous edition of the blueprint.

```mermaid
flowchart LR
  A[app repo CI] -->|builds image, commits new tag| G[(config repo in Git)]
  G -->|pulls| AG[agent in the cluster]
  AG -->|reconcile| K[cluster]
  K -.drift.-> AG
```

## A scenario: a reconciliation loop

`render` assembles the state of an environment as "base plus overlay" and substitutes the image. `Git` keeps history and a rollback is a new commit with the old value. `reconcile` compares the desired and actual state, aligns it and returns the list of changes. The script `gitops.py` uses only the standard library (Python 3.13); real agents are Argo CD and Flux:

```python
import copy

base = {"image": "shop:1.0.0", "replicas": 2, "env": "base"}
overlays = {"staging": {"env": "staging"}, "production": {"env": "production", "replicas": 5}}

def render(environment, commit_image):
    """Kustomize-like: base + overlay patch; CI only changes the image tag in the config repo."""
    state = {**copy.deepcopy(base), **overlays[environment]}
    state["image"] = commit_image
    return state

class Git:
    """The source of truth: an append-only history; a rollback is a new commit."""
    def __init__(self): self.history = []
    def commit(self, image): self.history.append(image)
    def revert(self): self.history.append(self.history[-2])
    @property
    def head(self): return self.history[-1]

def reconcile(desired, actual):
    """The agent compares and aligns; returns the list of changes it made."""
    changes = [f"{k}: {actual.get(k)} -> {v}" for k, v in desired.items() if actual.get(k) != v]
    actual.update(desired)
    return changes

git = Git()
git.commit("shop:1.0.0")
cluster = {}
print("first sync:", reconcile(render("production", git.head), cluster))
print("in sync   :", reconcile(render("production", git.head), cluster))

cluster["replicas"] = 1                       # someone edited the cluster by hand (drift)
print("drift fixed:", reconcile(render("production", git.head), cluster))

git.commit("shop:1.1.0")                      # CI committed a new image tag
print("deploy    :", reconcile(render("production", git.head), cluster))
git.revert()                                  # rollback = git revert, then the same loop
print("rollback  :", reconcile(render("production", git.head), cluster), "| history:", git.history)

# Push model for comparison: nothing fixes drift until the next pipeline run.
push_cluster = render("production", "shop:1.0.0"); push_cluster["replicas"] = 1
print("push model keeps drift:", push_cluster["replicas"])
print("staging vs production:", render("staging", "shop:1.0.0")["replicas"], render("production", "shop:1.0.0")["replicas"])
```

```text
first sync: ['image: None -> shop:1.0.0', 'replicas: None -> 5', 'env: None -> production']
in sync   : []
drift fixed: ['replicas: 1 -> 5']
deploy    : ['image: shop:1.0.0 -> shop:1.1.0']
rollback  : ['image: shop:1.1.0 -> shop:1.0.0'] | history: ['shop:1.0.0', 'shop:1.1.0', 'shop:1.0.0']
push model keeps drift: 1
staging vs production: 2 5
```

### Walkthrough

- The first synchronization applied the whole state and the second changed nothing (`[]`): reconciliation is idempotent and it is safe to run constantly.
- Drift: the manual edit `replicas = 1` was fixed by the agent (`replicas: 1 -> 5`) without a person. In the push model the edit would remain until the next pipeline run (the last lines of output).
- Rollout and rollback: CI only recorded a new tag in the configuration repository and the agent applied it; the rollback is `git revert`, i.e. one more commit (the history has three records) and the agent returned `shop:1.0.0`. History is not rewritten: it is visible who changed production and when.
- Overlays: `staging` gets `replicas=2` from the base and `production` overrides it with `5`. The common part is stored once and the differences separately.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| GitOps (pull) | Kubernetes, many environments, audit and rollback matter | one server without an orchestrator: a script or push |
| push from CI | a simple environment, few environments | the requirement "CI has no access to production" |
| two repositories | different permissions for code and configuration | a small project: one repository suffices |
| overlays | environments differ little | environments are fundamentally different |

Comparison: Argo CD and Flux are two popular GitOps agents; Helm and Kustomize describe the manifests themselves. Secrets are stored in Git only encrypted (Sealed Secrets, SOPS) or pulled from an external store ([pipeline security](../14-pipeline-security/basics.en.md)).

## Try it yourself

1. Assign `cluster["image"] = "hack"` and run `reconcile`. What is returned?
2. Add the value `replicas: 1` to the overlay `staging`. Will `production` change?
3. What happens if the agent is stopped?

<details>
<summary>Answers</summary>

1. `['image: hack -> shop:1.0.0']`: the agent returned the image from Git.
2. No: an overlay is applied only to its own environment and `production` remains with `5`.
3. The cluster keeps working but stops synchronizing: new commits are not applied and drift is not fixed until the agent returns. That is why the state of the agent is monitored too.

</details>

## Summary

- GitOps: the desired state is in Git and an agent in the cluster pulls and aligns.
- Pull removes access to the cluster from CI and fixes drift automatically.
- CI builds an image and only changes the tag in the configuration repository.
- A rollback is a `git revert` commit and the history stays complete.

**Next:** automation extends capabilities but also the attack surface: what can go wrong in the pipeline itself is in the module [Pipeline security](../14-pipeline-security/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md): promotion, races, tokens, Flux
- [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/overview.en.md) — Argo CD, sync, drift
- [11 · Deployment strategies](../11-deployment-strategies/overview.en.md)

## Sources

- [OpenGitOps: Principles](https://opengitops.dev/)
- [Kustomize: images](https://kubectl.docs.kubernetes.io/references/kustomize/kustomization/images/)
- [Argo CD: Declarative setup](https://argo-cd.readthedocs.io/en/stable/operator-manual/declarative-setup/)
- [Flux: Kustomization](https://fluxcd.io/flux/components/kustomize/kustomizations/)
