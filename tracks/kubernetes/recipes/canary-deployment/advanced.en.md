---
title: "Canary and blue-green: advanced theory"
lang: en
track: kubernetes
kind: recipe
doc: advanced
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Canary and blue-green: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md).

## Blue-green

Both versions run, and the Service selector points to one of them. Switching changes only the selector:

```console
$ kubectl -n learn-rcan scale deployment/web-canary --replicas=4
deployment.apps/web-canary scaled
$ kubectl -n learn-rcan rollout status deployment/web-canary --timeout=180s > /dev/null
$ kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":"stable"}}}'
service/web patched
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
$ kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":"canary"}}}'
service/web patched
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v2
$ kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":"stable"}}}'
service/web patched
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v1
```

Traffic moves entirely: new connections do not mix versions. Resources for two full copies are needed.

## What the Service sees

The EndpointSlice lists the pods matched by the selector:

```console
$ kubectl -n learn-rcan get endpointslices -l kubernetes.io/service-name=web -o jsonpath='{range .items[*].endpoints[*]}{.targetRef.name}{"\n"}{end}' | sed 's/-[a-z0-9]*-[a-z0-9]*$//' | sort | uniq -c
      4 web-stable
```

## Client affinity

`sessionAffinity: ClientIP` sends all connections of one client to one pod:

```console
$ kubectl -n learn-rcan patch service web -p '{"spec":{"selector":{"app":"web","track":null}}}'
service/web patched
$ kubectl -n learn-rcan patch service web -p '{"spec":{"sessionAffinity":"ClientIP"}}'
service/web patched
$ sleep 3
$ kubectl -n learn-rcan exec client -- sh -c 'for i in $(seq 1 200); do wget -qO- http://web/; done' | sort | uniq -c
    200 v2
```

All requests of one client get the same version, so the canary share no longer matches the replica share: it depends on the number of clients.

## Limits of a replica canary

- The share step is `1 / number of pods`: 1% needs hundreds of pods.
- Balancing is per connection: clients with keep-alive "stick" to a pod.
- Autoscaling each version changes the share.
- No routing by user or header.

## Exact traffic splitting

In the Gateway API a route sets `backendRefs` with weights:

```yaml
rules:
  - backendRefs:
      - {name: web-stable, port: 80, weight: 99}
      - {name: web-canary, port: 80, weight: 1}
```

> ⚠️ Check: weighted routing needs an installed Gateway API controller; it was not run here.

## Common mistakes

- **Changing the `track` label in a Deployment selector after creation:** a Deployment selector is immutable.
- **A shared selector of two Deployments** (without `track`) — pods get adopted.
- **Not watching canary errors:** without metrics a canary proves nothing.
- **An incompatible database schema:** both versions write to one database.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [09 · Ingress and Gateway API](../../modules/09-ingress-and-gateway-api/overview.en.md)
- [16 · Observability](../../modules/16-observability/overview.en.md)

## Sources

- [Kubernetes: Session affinity](https://kubernetes.io/docs/reference/networking/virtual-ips/#session-affinity)
- [Gateway API: Traffic splitting](https://gateway-api.sigs.k8s.io/guides/traffic-splitting/)
