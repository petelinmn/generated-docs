---
title: "Zero-downtime deployment"
lang: en
track: kubernetes
kind: recipe
doc: overview
slug: zero-downtime-deploy
part: 2
levels: [1, 2, 3, 4]
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2027-01-02
---

# Zero-downtime deployment

🌐 [Русский](overview.ru.md) · **English**

> Recipe: updating an application in Kubernetes without lost requests — a RollingUpdate with no unavailable pods, a readiness probe, a pause before termination and a PodDisruptionBudget.

## In short

A rolling update replaces pods gradually, but by itself does not guarantee no downtime. You need: `maxUnavailable: 0` (an old pod is not removed until a new one is ready), a readiness probe (otherwise a just-started container counts as ready), a `preStop` pause (while the pod is being removed from the Service it keeps serving requests) and correct SIGTERM handling. A PodDisruptionBudget protects against simultaneous eviction during node maintenance. Verified under load in kind, Kubernetes 1.37.0.

## Key ideas

- Without a readiness probe Kubernetes considers a pod ready as soon as the container starts.
- `maxUnavailable: 0` and `maxSurge: 1` keep full capacity during the update.
- Removing a pod from the Service and sending SIGTERM happen in parallel, so a pause is needed.
- A PDB limits voluntary disruptions (eviction, drain), not failures.
- A failed update does not remove the old pods; rollback is `kubectl rollout undo`.

## Minimal example

`good.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: web
spec:
  replicas: 3
  minReadySeconds: 3
  strategy:
    rollingUpdate: {maxSurge: 1, maxUnavailable: 0}
  selector:
    matchLabels: {app: web}
  template:
    metadata:
      labels: {app: web}
    spec:
      terminationGracePeriodSeconds: 30
      containers:
        - name: web
          image: nginx:1.28
          command: ["sh", "-c", "sleep 5; exec nginx -g 'daemon off;'"]
          readinessProbe:
            httpGet: {path: /, port: 80}
            periodSeconds: 1
          lifecycle:
            preStop:
              # keep serving while the endpoint is removed from the Service
              exec:
                command: ["sleep", "5"]
```

```console
$ kubectl -n learn-rzd apply -f good.yaml -f service.yaml > /dev/null
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s > /dev/null
$ kubectl -n learn-rzd apply -f load.yaml > /dev/null && kubectl -n learn-rzd wait --for=condition=ready pod/load --timeout=60s > /dev/null
$ sleep 3
$ kubectl -n learn-rzd set image deployment/web web=nginx:1.29
deployment.apps/web image updated
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
$ sleep 8
$ kubectl -n learn-rzd logs load | sort | uniq -c
    345 ok
$ kubectl -n learn-rzd delete pod load --wait=true > /dev/null; kubectl -n learn-rzd delete deployment web --wait=true > /dev/null
```

## When to use and when not

| Situation | Approach |
|---|---|
| A stateless service behind a Service | RollingUpdate, as here |
| Two versions cannot run together | Recreate (with downtime) or two-step migrations |
| The new version needs checking on part of the traffic | canary |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the RollingUpdate strategy, a readiness probe, checking under load |
| [2. Advanced theory](advanced.en.md) | preStop and graceful termination, PodDisruptionBudget, rollback |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes recipes/zero-downtime-deploy level 5` |
| 6. Tests | not created yet — `/learn kubernetes recipes/zero-downtime-deploy level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [05 · Deployment and ReplicaSet](../../modules/05-deployments/overview.en.md)
- [11 · Probes and resources](../../modules/11-probes-and-resources/overview.en.md)
- [06 · Services](../../modules/06-services/overview.en.md)
- [Canary and blue-green](../canary-deployment/overview.en.md)
