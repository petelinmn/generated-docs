---
title: "Sidecar and service mesh: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Sidecar and service mesh: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): sidecar, data and control planes, the price.

## Ambassador and adapter

Related patterns of a proxy beside a service:

| Pattern | Role |
|---|---|
| sidecar | extends a service: cross-cutting concerns, traffic in both directions |
| ambassador | represents a client: serves its outgoing calls (retries, routing) |
| adapter | brings the service interface to the expected one (metrics format, protocol) |

## What a mesh gives

| Capability | Description |
|---|---|
| mTLS and identity | certificates are issued and renewed by the control plane ([10 · Security](../10-security/overview.en.md)) |
| retries and timeouts | a policy at the route level ([06 · Resilience](../06-resilience/overview.en.md)) |
| routing | weights, canary, traffic mirroring ([12 · Deployment and releases](../12-deployment/overview.en.md)) |
| observability | metrics and traces without instrumenting code ([09 · Observability](../09-observability/overview.en.md)) |
| authorisation | rules "who may call whom" ([10 · Security](../10-security/overview.en.md)) |

Traces still require the application to pass the context: the proxy does not know which incoming request produced an outgoing one.

## Deployment modes

- **A sidecar on every pod**: isolation and a simple model, but memory and latency per instance.
- **A per-node proxy or sidecarless (ambient)**: fewer resources, a different isolation and failure model; maturity depends on the implementation (⚠️ Проверить: the state in your version).

## Mesh and gateway

The gateway ([05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md)) handles "north-south" traffic (from outside into the system), the mesh handles "east-west" (between services). They complement each other.

## Ejecting failing instances

A proxy sees every instance's responses and can stop sending requests to one that keeps answering with errors (outlier detection).

```python
# Outlier ejection: a proxy stops sending requests to an instance that keeps failing.
def run(eject_after, max_ejected):
    failures = {"a": 0, "b": 0, "c": 0}
    ejected, errors, turn = set(), 0, 0
    for _ in range(300):
        pool = [i for i in failures if i not in ejected]
        instance = pool[turn % len(pool)]
        turn += 1
        if instance in broken:
            errors += 1
            failures[instance] += 1
            if failures[instance] >= eject_after and len(ejected) < max_ejected:
                ejected.add(instance)
        else:
            failures[instance] = 0      # only consecutive failures count
    return errors, sorted(ejected)

broken = {"b"}
print("no ejection    :", run(eject_after=10**9, max_ejected=0))
print("eject after 5  :", run(eject_after=5, max_ejected=1))
broken = {"a", "b", "c"}                # a shared dependency is down
print("all fail, cap 2:", run(eject_after=5, max_ejected=2))
```

Output:

```text
no ejection    : (100, [])
eject after 5  : (5, ['b'])
all fail, cap 2: (300, ['a', 'c'])
```

Without ejection every third request fails. With ejection after five consecutive errors users see only those five. The last line is the case of a broken shared dependency: ejection does not help, all 300 requests fail and the load has concentrated on one instance. That is why the share of ejected instances is capped.

Real proxies return an instance to the pool after a while and lengthen the pause on repeated ejection; the model does not. Setting names and defaults differ between meshes, so take them from the documentation of yours.

## When to use

| Situation | Approach |
|---|---|
| a uniform mTLS policy is needed | mesh |
| gradual release by weights | mesh routing |
| there is a gateway but no service-to-service policy | add a mesh or a library |
| resources are limited | a per-node proxy or a library |
| not suitable: relying on the mesh instead of idempotency | retries in the proxy are dangerous for non-idempotent operations |

## Try it yourself

1. How does an ambassador differ from a sidecar?
2. Why does tracing not work entirely on the proxy alone?
3. Which traffic does the gateway handle and which the mesh?

<details><summary>Answers</summary>

1. An ambassador represents the client and serves outgoing calls; a sidecar is broader: traffic in both directions and any helper functions.
2. The proxy does not know which incoming request produced an outgoing one: the application passes the context.
3. The gateway handles external traffic into the system, the mesh traffic between services.

</details>

## Common mistakes

- ❌ Retries in the proxy for non-idempotent operations.
- ❌ Expecting tracing without passing the context.
- ❌ Not planning proxy upgrades.

## Related materials

- [Previous module: migrating from a monolith](../13-migration/overview.en.md)
- Next module: [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)
- [Resilience](../06-resilience/overview.en.md)
- [Security](../10-security/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Microsoft. Sidecar pattern](https://learn.microsoft.com/azure/architecture/patterns/sidecar)
- [Microsoft. Ambassador pattern](https://learn.microsoft.com/azure/architecture/patterns/ambassador)
- [Istio. What is Istio?](https://istio.io/latest/about/service-mesh/)
- [Linkerd. What is a service mesh?](https://linkerd.io/what-is-a-service-mesh/)
