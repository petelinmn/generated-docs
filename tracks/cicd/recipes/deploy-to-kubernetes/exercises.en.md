---
title: "Exercises: Deploying to Kubernetes"
lang: en
track: cicd
kind: recipe
doc: exercises
slug: deploy-to-kubernetes
part: 2
tags: [cicd, deployment, kubernetes, kustomize, rollback, github-actions]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Exercises: Deploying to Kubernetes

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Revision history

**Task:** inspect the revision history after all the rollouts.

**Expected result:** a list of revisions.

<details><summary>Hint</summary>

`rollout history`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n staging rollout history deployment/web
deployment.apps/web
REVISION  CHANGE-CAUSE
1         <none>
5         <none>
6         <none>
```

</details>

## 2. Restart without changes

**Task:** restart the pods and wait until ready.

**Expected result:** a successful rollout.

<details><summary>Hint</summary>

`rollout restart`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl -n staging rollout restart deployment/web
deployment.apps/web restarted
$ kubectl -n staging rollout status deployment/web --timeout=90s
Waiting for deployment "web" rollout to finish: 1 out of 2 new replicas have been updated...
Waiting for deployment "web" rollout to finish: 1 out of 2 new replicas have been updated...
Waiting for deployment "web" rollout to finish: 1 old replicas are pending termination...
Waiting for deployment "web" rollout to finish: 1 old replicas are pending termination...
Waiting for deployment "web" rollout to finish: 1 old replicas are pending termination...
deployment "web" successfully rolled out
```

</details>

## 3. A smoke test in the workflow

**Task:** add an HTTP check after the rollout.

**Expected result:** no actionlint findings.

<details><summary>Hint</summary>

`curl --fail`.

</details>

<details><summary>Solution</summary>

`.github/workflows/deploy.yml`:

```yaml
on: workflow_dispatch
jobs:
  smoke:
    runs-on: ubuntu-latest
    environment: staging
    steps:
      - run: curl --fail --retry 5 --retry-all-errors "$URL/"
        env:
          URL: ${{ vars.STAGING_URL }}
```

</details>
