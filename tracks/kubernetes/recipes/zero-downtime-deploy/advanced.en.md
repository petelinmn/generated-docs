---
title: "Zero-downtime deployment: advanced theory"
lang: en
track: kubernetes
kind: recipe
doc: advanced
slug: zero-downtime-deploy
part: 2
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Zero-downtime deployment: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Pod termination

When a pod is deleted two processes happen at once: the controller removes its address from the EndpointSlice, and the kubelet runs `preStop` and then sends SIGTERM. Until the routing rules are updated on all nodes, requests still reach the terminating pod. So you need: a `preStop` pause, SIGTERM handling (finish in-flight requests) and a `terminationGracePeriodSeconds` larger than the pause plus the longest request. When it expires SIGKILL is sent.

> ⚠️ Check: the order of rule updates across several nodes — see the documentation; a single-node cluster does not show it.

## PodDisruptionBudget

A PDB limits how many pods may be evicted voluntarily (for example during `kubectl drain`):

```console
$ kubectl -n learn-rzd create poddisruptionbudget web --selector=app=web --min-available=3
poddisruptionbudget.policy/web created
$ sleep 3
$ kubectl -n learn-rzd get pdb web
NAME   MIN AVAILABLE   MAX UNAVAILABLE   ALLOWED DISRUPTIONS   AGE
web    3               N/A               0                     <age>
```

With `min-available=3` and three replicas not a single pod can be evicted. A direct eviction request is rejected:

```console
$ POD=$(kubectl -n learn-rzd get pod -l app=web -o jsonpath='{.items[0].metadata.name}'); echo '{"apiVersion":"policy/v1","kind":"Eviction","metadata":{"name":"'$POD'","namespace":"learn-rzd"}}' | kubectl create --raw /api/v1/namespaces/learn-rzd/pods/$POD/eviction -f -
Error from server (TooManyRequests): Cannot evict pod as it would violate the pod's disruption budget.
```

With `min-available=2` the same eviction succeeds:

```console
$ kubectl -n learn-rzd delete pdb web
poddisruptionbudget.policy "web" deleted from learn-rzd namespace
$ kubectl -n learn-rzd create poddisruptionbudget web --selector=app=web --min-available=2
poddisruptionbudget.policy/web created
$ sleep 3
$ POD=$(kubectl -n learn-rzd get pod -l app=web -o jsonpath='{.items[0].metadata.name}'); echo '{"apiVersion":"policy/v1","kind":"Eviction","metadata":{"name":"'$POD'","namespace":"learn-rzd"}}' | kubectl create --raw /api/v1/namespaces/learn-rzd/pods/$POD/eviction -f -
{"kind":"Status","apiVersion":"v1","metadata":{},"status":"Success","code":201}
```

A PDB does not protect against a node failure and has no effect on `kubectl delete pod`.

## A failed update and rollback

The image does not exist: the new pod never becomes ready, the old ones stay thanks to `maxUnavailable: 0`:

```console
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s > /dev/null
$ kubectl -n learn-rzd set image deployment/web web=nginx:does-not-exist
deployment.apps/web image updated
$ kubectl -n learn-rzd rollout status deployment/web --timeout=30s
error: timed out waiting for the condition
$ kubectl -n learn-rzd get deployment web
NAME   READY   UP-TO-DATE   AVAILABLE   AGE
web    3/3     1            3           <age>
$ kubectl -n learn-rzd rollout undo deployment/web
deployment.apps/web rolled back
Warning: resource deployments/web was previously managed with 'kubectl apply'. Rolling back will not update the kubectl.kubernetes.io/last-applied-configuration annotation, which may cause unexpected behavior on future 'kubectl apply' operations. Consider using 'kubectl apply' with your previous configuration file instead.
$ kubectl -n learn-rzd rollout status deployment/web --timeout=180s
deployment "web" successfully rolled out
```

```console
$ kubectl -n learn-rzd rollout history deployment/web
deployment.apps/web 
REVISION  CHANGE-CAUSE
2         <none>
3         <none>
```

## Common mistakes

- **No readiness probe** — the main cause of errors during updates.
- **The default `maxUnavailable` (25%):** capacity drops temporarily.
- **The application does not handle SIGTERM** (or is started through `sh -c` without `exec`, so the signal does not arrive).
- **A PDB that forbids any eviction:** it blocks node maintenance.
- **Schema migrations incompatible with the old version:** both run during the update.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [18 · Scheduling](../../modules/18-scheduling/overview.en.md)
- [11 · Probes and resources](../../modules/11-probes-and-resources/overview.en.md)

## Sources

- [Kubernetes: Pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
- [Kubernetes: Disruptions](https://kubernetes.io/docs/concepts/workloads/pods/disruptions/)
- [Kubernetes: API-initiated eviction](https://kubernetes.io/docs/concepts/scheduling-eviction/api-eviction/)
