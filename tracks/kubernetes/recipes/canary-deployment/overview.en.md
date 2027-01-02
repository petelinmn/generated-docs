---
title: "Canary and blue-green"
lang: en
track: kubernetes
kind: recipe
doc: overview
slug: canary-deployment
part: 2
levels: [1, 2, 3, 4]
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2027-01-02
---

# Canary and blue-green

🌐 [Русский](overview.ru.md) · **English**

> Recipe: releasing a new version gradually with Kubernetes alone — a canary by replica ratio and blue-green by switching the Service selector.

## In short

A Service sends traffic to all pods that match its selector. If two Deployments (old and new) share the label `app`, traffic is split between them roughly in proportion to the number of pods — a replica-based **canary**. If a version label is added to the selector and switched, you get **blue-green**: all traffic moves to the new version at once and returns just as fast. Exact splitting (for example 1% of traffic) needs the Gateway API, an Ingress controller or a service mesh. Verified in kind, Kubernetes 1.37.0.

## Key ideas

- Two Deployments with different `track` labels and a shared `app` label.
- The canary share equals the share of canary pods, and only approximately.
- Blue-green: switching the Service selector with both versions running.
- Rolling back a canary is `scale --replicas=0`; for blue-green restore the selector.
- Balancing is per connection, not per request.

## Minimal example

```console
$ kubectl -n learn-rcan apply -f stable.yaml -f service.yaml -f client.yaml > /dev/null
$ kubectl -n learn-rcan rollout status deployment/web-stable --timeout=180s > /dev/null
$ kubectl -n learn-rcan wait --for=condition=ready pod/client --timeout=60s > /dev/null
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
```

```console
$ kubectl -n learn-rcan apply -f canary.yaml > /dev/null
$ kubectl -n learn-rcan rollout status deployment/web-canary --timeout=180s > /dev/null
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    154 v1
     46 v2
```

## When to use and when not

| Situation | Approach |
|---|---|
| A simple check of a new version | a replica canary |
| Instant switch and rollback | blue-green |
| Exact percentages, header-based routing | [Gateway API](../../modules/09-ingress-and-gateway-api/overview.en.md) or a mesh |
| The versions are incompatible in data | neither: a migration plan is needed |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a canary by replica ratio, blue-green by switching the selector |
| [2. Advanced theory](advanced.en.md) | limits of replica ratios, exact traffic splitting, rollback |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes recipes/canary-deployment level 5` |
| 6. Tests | not created yet — `/learn kubernetes recipes/canary-deployment level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [06 · Services](../../modules/06-services/overview.en.md)
- [05 · Deployment and ReplicaSet](../../modules/05-deployments/overview.en.md)
- [09 · Ingress and Gateway API](../../modules/09-ingress-and-gateway-api/overview.en.md)
- [Zero-downtime deployment](../zero-downtime-deploy/overview.en.md)
