---
title: "GitOps and Argo CD: basics"
lang: en
track: kubernetes
kind: module
doc: basics
slug: 20-gitops
part: 3
tags: [gitops, argocd, application, sync, declarative, drift]
versions: "Kubernetes 1.37.0 (kind v0.34), Argo CD v3.6.2, kubectl 1.36.1"
status: draft
updated: 2026-11-23
---

# GitOps and Argo CD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Deployment](../05-deployments/overview.en.md), [19 · CRDs and operators](../19-crd-and-operators/overview.en.md) · **Time:** ~2 h

**Practicum:** all the commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md). Here commands are only mentioned.

All examples were run in kind (Kubernetes 1.37.0), Argo CD v3.6.2. The manifest source is the public repository `argoproj/argocd-example-apps` (the `guestbook` application), so you do not need your own repository for the experiments.

## What this module is about

Modules 13–14 described how to assemble manifests for different environments, and [module 05](../05-deployments/basics.en.md) showed how to update a Deployment. The question of process remains: who applies the manifests and when, and what to do if the cluster's state has diverged from the description. GitOps answers it: Git serves as the source of truth, and a controller in the cluster brings the actual state to the described one.

By the end of the module the reader can:

- state the four GitOps principles and explain how a "pull" scheme differs from running `kubectl apply` from CI;
- describe the reconciliation loop and drift detection;
- roll a change back by reverting a commit;
- create an application in Argo CD and read its Sync and Health statuses.

## Why it matters

Without GitOps a rollout looks like this: someone runs `kubectl apply` or a CI script. Later it is unclear what exactly is in the cluster now, who changed it and when, and how to get the previous state back. GitOps answers: "what is in Git is the truth; the cluster must match it". From that follow audit (commit history), rollback (revert), reproducibility (the same repository creates the same cluster) and self-healing.

## Principles

1. **Declarative:** the desired state is described by manifests, not commands.
2. **Versioned:** manifests live in Git, every change has an author and history.
3. **Automatic pull:** a controller in the cluster fetches changes itself.
4. **Continuous reconciliation:** the controller keeps comparing the actual state with the desired one and removes divergences.

## Installing Argo CD

```text
$ kubectl create namespace argocd
$ kubectl apply -n argocd --server-side \
    -f https://raw.githubusercontent.com/argoproj/argo-cd/stable/manifests/install.yaml
$ kubectl -n argocd get pods
argocd-application-controller-0                    1/1   Running
argocd-applicationset-controller-76c9bbbc9f-kkk82  1/1   Running
argocd-dex-server-c5c68fc58-mtbvs                  1/1   Running
argocd-notifications-controller-67bf66d585-78dmn   1/1   Running
argocd-redis-665bf4467d-wb62t                      1/1   Running
argocd-repo-server-7fb4dfb7fb-s92mr                1/1   Running
argocd-server-7c54fc4fd9-qhrxs                     1/1   Running
$ kubectl get crd | grep argoproj
applications.argoproj.io   applicationsets.argoproj.io   appprojects.argoproj.io
```

The manifest was taken from the `stable` branch, and in the experiment it is the image `quay.io/argoproj/argocd:v3.6.2`. For reproducibility in production pin a version, not a branch. Seven components and three CRDs were installed; their roles are in the [expert theory](expert.en.md#internals).

## The first Application

```yaml
apiVersion: argoproj.io/v1alpha1
kind: Application
metadata: {name: guestbook, namespace: argocd}
spec:
  project: default
  source:
    repoURL: https://github.com/argoproj/argocd-example-apps.git
    targetRevision: HEAD
    path: guestbook
  destination: {server: https://kubernetes.default.svc, namespace: learn-20}
  syncPolicy:
    syncOptions: [CreateNamespace=true]
```

- `source` — where the manifests are (repository, revision, path).
- `destination` — where to apply: `https://kubernetes.default.svc` means "the cluster where Argo CD runs".
- `project: default` — an Argo CD project (boundaries: which repositories and clusters are allowed).
- `syncOptions: [CreateNamespace=true]` — create the destination namespace if it does not exist.

An Application is an object in the `argocd` namespace, not in the application's namespace.

## Statuses: Sync and Health

Right after creation:

```text
$ kubectl -n argocd get app guestbook --no-headers
guestbook   OutOfSync   Missing
$ kubectl -n argocd get app guestbook -o jsonpath='{range .status.resources[*]}{.kind}/{.name} {.status}{"\n"}{end}'
Service/guestbook-ui OutOfSync
Deployment/guestbook-ui OutOfSync
```

- **Sync status:** `Synced` — the cluster matches Git, `OutOfSync` — it does not.
- **Health status:** `Healthy`, `Progressing`, `Degraded`, `Missing` (the object is not in the cluster) and others.

Argo CD read Git, saw two objects, but they are not in the cluster: `OutOfSync` and `Missing`. There is no automatic sync by default, so nothing has been applied yet.

## Sync

A sync applies the manifests from Git. It is started with the command `argocd app sync` (the CLI) or in the UI. Without the CLI, the same is done by writing the `operation` field of the application:

```text
$ kubectl -n argocd patch app guestbook --type=merge \
    -p '{"operation":{"sync":{"syncOptions":["CreateNamespace=true"]}}}'
$ kubectl -n argocd get app guestbook --no-headers
guestbook   Synced   Progressing
$ kubectl -n learn-20 get deploy,svc --no-headers
deployment.apps/guestbook-ui   0/1
service/guestbook-ui           ClusterIP
$ kubectl -n argocd get app guestbook -o jsonpath='{.status.operationState.phase}'
Succeeded
```

`Synced` — the manifests are applied; `Progressing` — the Deployment is still starting a pod; then `Healthy`.

The first sync attempt in the experiment ended with an error:

```text
one or more objects failed to apply, reason: namespaces "learn-20" not found
```

The cause: in a manual operation the option `CreateNamespace=true` must be given explicitly (the application's policy is not inherited in the operation), more in the [advanced theory](advanced.en.md#sync-options-and-operations).

## A scenario: a reconciliation loop in ten lines

The GitOps principle is easier to grasp on a model than on a ready tool. The repository contains the manifest `web.yaml`, and the script `sync.sh` performs one reconciliation pass: `kubectl diff` compares the file with the cluster, and on a divergence the script prints the differing lines and applies the manifest. Argo CD and Flux do the same continuously and with handling of many nuances.

`web.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata: {name: web}
spec:
  replicas: 2
  selector: {matchLabels: {app: web}}
  template:
    metadata: {labels: {app: web}}
    spec:
      containers:
        - name: web
          image: nginx:1.28
          imagePullPolicy: IfNotPresent
```

`sync.sh`:

```bash
#!/usr/bin/env bash
# One reconcile pass: report drift, then make the cluster match Git.
set -euo pipefail
ctx=(--context kind-learn -n learn-20)
if kubectl "${ctx[@]}" diff -f web.yaml >drift.txt; then
  echo "in sync"
else
  echo "drift detected:"; grep -E '^[+-] .*(replicas|image):' drift.txt || true
  kubectl "${ctx[@]}" apply -f web.yaml
fi
```

Five steps: the first sync, a manual intervention (drift), a bad commit, reverting the commit (`git revert`):

```text
$ git init && git add web.yaml && git commit -m "web: 2 replicas, nginx 1.28"
$ ./sync.sh
drift detected:
+  replicas: 2
+      - image: nginx:1.28
deployment.apps/web created
$ kubectl -n learn-20 scale deploy web --replicas=5      # a manual change
deployment.apps/web scaled
$ ./sync.sh
drift detected:
-  replicas: 5
+  replicas: 2
deployment.apps/web configured
$ sed -i 's/nginx:1.28/nginx:9.9.9/' web.yaml && git commit -am "bump nginx to 9.9.9"
$ ./sync.sh
drift detected:
-      - image: nginx:1.28
+      - image: nginx:9.9.9
deployment.apps/web configured
$ kubectl -n learn-20 get pods
web-54df7b54ff-7482z   0/1   ErrImagePull
web-5c4f6f6d4f-khghk   1/1   Running
web-5c4f6f6d4f-pbcdz   1/1   Running
$ git revert --no-edit HEAD && git log --oneline
8583074 Revert "bump nginx to 9.9.9"
6342aad bump nginx to 9.9.9
aef6225 web: 2 replicas, nginx 1.28
$ ./sync.sh
drift detected:
-      - image: nginx:9.9.9
+      - image: nginx:1.28
deployment.apps/web configured
$ kubectl -n learn-20 get deploy web
web   2/2   2     2
```

### Walkthrough

- First pass: the cluster is empty, `diff` sees all lines added, the script applies the manifest. A repeated run without changes reports `in sync` and does nothing: reconciliation is idempotent.
- The manual `scale --replicas=5` created drift: the actual 5 replicas diverge from `replicas: 2` in Git. The reconciliation pass showed the lines `-  replicas: 5` and `+  replicas: 2` and returned the cluster to the description. This is self-healing: manual edits in the cluster do not live longer than the next reconciliation, so state must be changed by a commit.
- The bad commit with a non-existent image tag was applied but did not take the service down: the new Pod hung in `ErrImagePull` while two old replicas kept working ([module 05](../05-deployments/basics.en.md)). GitOps does not replace safe rollout strategies but uses them.
- The rollback is an ordinary `git revert`: a new commit restores the former content and reconciliation applies it. The history keeps both the bad commit and its revert, so it is visible who changed what and when. This is the audit that GitOps is introduced for.
- Real tools differ from the model in details: they fetch changes from a remote repository themselves (pull), work continuously, delete objects that disappeared from Git (prune), show the Sync and Health statuses and know Helm and Kustomize templates ([module 13](../13-helm/basics.en.md), [module 14](../14-kustomize/basics.en.md)).

## Pull and push schemes

In a push scheme CI itself runs `kubectl apply` after the build, which requires cluster credentials. They are kept in the CI system, i.e. outside the cluster and, as a rule, with wide rights. In a pull scheme CI only builds an image and updates the manifests in Git, and a controller inside the cluster fetches changes itself: the cluster is not opened to the outside, and the controller's rights are limited to its namespace or a set of resources. This reduces the attack surface and makes the cluster the only place where it is decided what to apply.

The second difference is reconciliation. A CI script runs once on an event and knows nothing about later manual edits, while a controller compares state constantly. So GitOps detects drift, not only applies the new. The price of this approach: a change goes in two steps (a commit and waiting for reconciliation), and secrets cannot be kept in Git in clear text: encryption (Sealed Secrets, SOPS) or external stores are needed ([module 07](../07-config-and-secrets/basics.en.md)).

## When to use what

| Approach | Fits | Does not fit |
|---|---|---|
| `kubectl apply` by hand | experiments, one developer | a team, production: no audit |
| `kubectl apply` from CI (a "push" scheme) | simple projects | a cluster out of CI's reach, drift is not healed |
| GitOps: Argo CD or Flux (a "pull" scheme) | several environments and clusters, audit, self-healing | quick experiments: every change goes through Git |
| Helm without GitOps | installing third-party software | no reconciliation: drift stays |
| Terraform | cloud infrastructure, the clusters themselves | frequent application changes |

Comparison: Argo CD and Flux solve the same task. Argo CD gives a web interface and clear statuses, Flux consists of a set of controllers without its own interface and is closer to "pure" Kubernetes. The choice is often determined by the team's habits. The CI/CD track ([CI/CD](../../../cicd/overview.en.md)) covers how to build images and update the manifest repository, after which the GitOps controller rolls out the result.

## Try it yourself

1. Run `sync.sh` twice in a row without changes. What will the second run print?
2. Change the replica count by hand with `kubectl scale`, then run `sync.sh`. What will remain in the cluster?
3. Make a commit with a typo in the image tag and revert it. How many commits will the history have?

<details>
<summary>Answers</summary>

1. `in sync`: there are no differences and the script applies nothing.
2. The replica count from Git (2): reconciliation detected the drift and overwrote the manual change.
3. Three: the original, the bad one and the revert; `git revert` does not delete history but adds a commit.

</details>

## Beginner mistakes

- ❌ Expecting an `Application` to apply the manifests itself → ✅ a sync is needed (manual or `automated`).
- ❌ Confusing `OutOfSync` (divergence from Git) with `Degraded` (the application is unhealthy).
- ❌ Taking manifests from `HEAD` without pinning in production → ✅ a tag or commit in `targetRevision`.
- ❌ Creating an `Application` outside `argocd` → ✅ by default Argo CD watches its own namespace.
- ❌ Editing objects in the cluster by hand → ✅ change Git.

## Summary

- GitOps: the desired state lies in Git, a controller in the cluster pulls changes and continuously reconciles the actual state with the described one.
- Manual edits in the cluster count as drift and are undone by reconciliation, so state is changed by a commit.
- A rollback is `git revert`: history is preserved and the previous state is restored by reconciliation.
- GitOps does not cancel safe rollouts: a bad image still stops the rollout on Pods that did not become ready.
- Argo CD shows the Sync status (does it match Git) and the Health status (is the resource healthy).

**Next:** the analysis of typical failures remains. [Module 21](../21-troubleshooting/basics.en.md) gathers working techniques for diagnosing a cluster.

## Related materials

- Next: [advanced theory](advanced.en.md) — auto-sync, self-heal, Helm, deletion
- CRDs and operators: [19 · CRDs and operators](../19-crd-and-operators/overview.en.md)
- Deployment: [05 · Deployment](../05-deployments/overview.en.md)

## Sources

- [Argo CD: Getting Started](https://argo-cd.readthedocs.io/en/stable/getting_started/)
- [Argo CD: Declarative Setup](https://argo-cd.readthedocs.io/en/stable/operator-manual/declarative-setup/)
- [Argo CD: Automated Sync Policy](https://argo-cd.readthedocs.io/en/stable/user-guide/auto_sync/)
- [argocd-example-apps](https://github.com/argoproj/argocd-example-apps)
- [OpenGitOps: principles](https://opengitops.dev/)
