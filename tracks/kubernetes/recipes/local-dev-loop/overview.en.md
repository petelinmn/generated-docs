---
title: "A fast development loop"
lang: en
track: kubernetes
kind: recipe
doc: overview
slug: local-dev-loop
part: 2
levels: [1, 2, 3, 4]
tags: [kind,local-development,image-pull-policy,port-forward,skaffold,tilt]
versions: "Kubernetes 1.37, kind"
status: draft
updated: 2027-01-02
---

# A fast development loop

🌐 [Русский](overview.ru.md) · **English**

> Recipe: a fast "edit code → see the result" loop in a local kind cluster without an image registry.

## In short

The inner development loop in Kubernetes: build an image, deliver it to the cluster, update the Deployment, check. In kind there is no need to publish the image to a registry — `kind load docker-image` copies it straight to the node. The main trap: reusing one tag (`:dev`) does not update running pods, because the Deployment template did not change. The fix is a unique tag (for example a hash of the sources). Skaffold and Tilt automate the same loop. Verified in kind, Kubernetes 1.37.0.

## Key ideas

- `kind load docker-image` instead of pushing to a registry.
- `imagePullPolicy: IfNotPresent`, otherwise the cluster looks for the image in a registry.
- The same tag triggers no update; use a new tag or `rollout restart`.
- A script of a few commands is already a working loop.
- `kubectl port-forward` gives access from the developer's machine.
- Skaffold and Tilt add file watching and syncing.

## Minimal example

```console
$ sed -i 's/"v2"/"v3"/' app.py
$ bash dev.sh
deployed dev-<hash>
$ sleep 5
$ kubectl -n learn-rdev exec deploy/web -- python -c "import urllib.request as u; print(u.urlopen('http://web/').read().decode().strip())"
v3
$ bash dev.sh
deployed dev-<hash>
```

## When to use and when not

| Situation | Approach |
|---|---|
| Checking behaviour specifically in Kubernetes | this loop |
| Ordinary debugging of business logic | run locally or [Compose](../../../docker/recipes/hot-reload-dev/overview.en.md) |
| Many services and frequent edits | Skaffold or Tilt |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | build, load into kind, restart; a one-command script |
| [2. Advanced theory](advanced.en.md) | unique tags, copying files without a rebuild, port forwarding, Skaffold and Tilt |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes recipes/local-dev-loop level 5` |
| 6. Tests | not created yet — `/learn kubernetes recipes/local-dev-loop level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [03 · Local cluster and kubectl](../../modules/03-local-cluster-and-kubectl/overview.en.md)
- [05 · Deployment and ReplicaSet](../../modules/05-deployments/overview.en.md)
- [Docker: hot reload](../../../docker/recipes/hot-reload-dev/overview.en.md)
