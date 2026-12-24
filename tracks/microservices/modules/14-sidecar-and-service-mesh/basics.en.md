---
title: "Sidecar and service mesh: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Sidecar and service mesh: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In the modules on resilience ([06 · Resilience](../06-resilience/overview.en.md)), security ([10 · Security](../10-security/overview.en.md)) and observability ([09 · Observability](../09-observability/overview.en.md)) every service must be able to retry calls, encrypt traffic and expose metrics. If all that is implemented in every service, duplication and divergence result. The module explains how to move these tasks out of code. By the end the reader can:

- explain the sidecar pattern and its benefit;
- describe a service mesh: the data plane and the control plane;
- weigh the price of a mesh and decide whether it is needed.

The module relies on retries and timeouts ([06 · Resilience](../06-resilience/overview.en.md)), mTLS ([10 · Security](../10-security/overview.en.md)), metrics and tracing ([09 · Observability](../09-observability/overview.en.md)).

## The problem: the same tasks in every service

An analogy: every department of a company has its own secretary who sends mail, keeps a journal and checks passes. It is expensive and each has its own habits. A shared service, but close to the department, is better.

All services need the same things: retries, timeouts, encryption, metrics, routing. An implementation in a library works while the language is one; with a dozen languages the libraries have to be maintained a dozen times, and updating a policy requires rebuilding all services.

## Sidecar

A **sidecar** (literally a motorcycle sidecar) is a separate process beside a service instance (in the same pod, [Kubernetes](../../../kubernetes/overview.en.md)). It intercepts the service's incoming and outgoing traffic and performs cross-cutting tasks. The service talks only to the local proxy.

```mermaid
flowchart LR
    subgraph Pod A
      A[Orders service] --> SA[Sidecar]
    end
    subgraph Pod B
      SB[Sidecar] --> B[Payment service]
    end
    SA -->|mTLS, retries, metrics| SB
```

```python
# Sidecar: a proxy next to the service handles retries and telemetry, so the service code stays plain.
import random
random.seed(5)

class Payment:                              # business code: knows nothing about retries or metrics
    def __init__(self): self.calls = 0
    def charge(self, amount):
        self.calls += 1
        if random.random() < 0.4:
            raise ConnectionError("temporary failure")
        return f"charged {amount}"

class Sidecar:                              # cross-cutting concerns live here
    def __init__(self, target, retries=3):
        self.target, self.retries = target, retries
        self.metrics = {"requests": 0, "retries": 0, "errors": 0}
    def call(self, method, *args):
        self.metrics["requests"] += 1
        for attempt in range(self.retries + 1):
            try:
                return getattr(self.target, method)(*args)
            except ConnectionError:
                if attempt < self.retries:
                    self.metrics["retries"] += 1
        self.metrics["errors"] += 1
        return "failed"

svc = Payment()
proxy = Sidecar(svc)
results = [proxy.call("charge", 10) for _ in range(20)]
print("ok:", sum(r.startswith("charged") for r in results), "of 20")
print("sidecar metrics:", proxy.metrics)
print("service saw calls:", svc.calls)
```

Output:

```text
ok: 20 of 20
sidecar metrics: {'requests': 20, 'retries': 12, 'errors': 0}
service saw calls: 32
```

### Walkthrough

- The `Payment` service contains only business logic and sometimes fails (`temporary failure`).
- The `Sidecar` retries a call up to three times and counts metrics. All 20 calls succeeded although the service saw 32 calls: 12 of them are retries (`retries: 12`).
- The payment code did not change: retries and metrics are moved outside. If the retry policy changes, payment need not be rebuilt.
- The flip side: retries multiply the load on the service (32 calls instead of 20): the retry-storm rules from module [06 · Resilience](../06-resilience/overview.en.md) apply to the proxy as well.

## Service mesh

One sidecar is a pattern. When such proxies stand beside all services and a common component manages them, the result is a **service mesh**. It consists of two parts:

- the **data plane**: the proxies beside services, through which all traffic flows;
- the **control plane**: a component that knows all proxies and hands them policies.

```python
# Service mesh control plane: one policy change reaches every sidecar without redeploying services.
class Sidecar:
    def __init__(self, name): self.name, self.policy = name, {"retries": 1, "mtls": False}
    def apply(self, policy): self.policy = {**self.policy, **policy}

class ControlPlane:
    def __init__(self): self.proxies = []
    def register(self, proxy): self.proxies.append(proxy)
    def push(self, policy):
        for p in self.proxies:
            p.apply(policy)

cp = ControlPlane()
fleet = [Sidecar(n) for n in ("orders", "stock", "payment", "shipping")]
for s in fleet:
    cp.register(s)
print("before:", [(s.name, s.policy["mtls"], s.policy["retries"]) for s in fleet][:2], "...")
cp.push({"mtls": True})                      # enable mTLS everywhere
cp.push({"retries": 3})
print("after :", [(s.name, s.policy["mtls"], s.policy["retries"]) for s in fleet][:2], "...")
print("all mtls:", all(s.policy["mtls"] for s in fleet), "| proxies updated:", len(fleet))
```

Output:

```text
before: [('orders', False, 1), ('stock', False, 1)] ...
after : [('orders', True, 3), ('stock', True, 3)] ...
all mtls: True | proxies updated: 4
```

### Walkthrough

- At first the proxies have no mTLS and one retry.
- A single call to the control plane (`push`) enabled mTLS and set three retries on all four proxies (`proxies updated: 4`). The services were neither rebuilt nor restarted.
- This is the main benefit of a mesh: the security and traffic policy changes centrally. Implementation examples: Istio, Linkerd.

## The price

A mesh is not free.

```python
# The price of a sidecar: every call passes two extra proxies (client side and server side).
PROXY_MS = 1.5          # assumed added latency per proxy hop, measure it in your own mesh
APP_MS = 20             # time spent in the service itself

def chain_latency(services, mesh):
    hops = services - 1                      # calls between services
    network = hops * (2 * PROXY_MS if mesh else 0)
    return services * APP_MS + network

for n in (2, 5, 10):
    plain, meshed = chain_latency(n, False), chain_latency(n, True)
    print(f"{n:2} services: without mesh {plain:5.1f} ms, with mesh {meshed:5.1f} ms (+{meshed - plain:.1f})")
sidecars, mem = 200, 50
print(f"{sidecars} pods x {mem} MB sidecar = {sidecars * mem / 1024:.1f} GB extra memory")
```

Output:

```text
 2 services: without mesh  40.0 ms, with mesh  43.0 ms (+3.0)
 5 services: without mesh 100.0 ms, with mesh 112.0 ms (+12.0)
10 services: without mesh 200.0 ms, with mesh 227.0 ms (+27.0)
200 pods x 50 MB sidecar = 9.8 GB extra memory
```

### Walkthrough

- Each call between services passes two extra proxies (on the client and server sides). Assuming 1.5 ms per proxy, a chain of 10 services gets +27 ms (from 200 to 227 ms). The latency values are assumed: in a real mesh they are measured.
- Every instance gets its own proxy: 200 pods of 50 MB give about 9.8 GB of extra memory.
- Complexity is added on top: one more layer to configure, upgrade and debug.

## A scenario: a single policy for twenty services

The shop has grown to twenty services in three languages. The security team requires: all traffic between services is encrypted, failed calls are retried at most three times, and every service exposes metrics in a single format. Let us see how this looks without a mesh and with one.

### Without a mesh

Each team plugs in the library of its language. In three languages there are three different libraries with different settings. The requirement "at most three retries" turns into twenty places with settings, and half of the teams skip the update. Half a year later it turns out that in one service retries are disabled altogether, and in another there are ten attempts, and on a payment failure it causes a storm ([06 · Resilience](../06-resilience/overview.en.md)). To enable encryption, all services must be built and released.

### With a mesh

A proxy runs beside every service, and the control plane stores the policy: "mTLS is mandatory", "at most three retries for idempotent calls", "metrics are on". A policy change is one change in the control plane that reaches all proxies without rebuilding services. Observability is uniform: all proxies expose metrics the same way ([09 · Observability](../09-observability/overview.en.md)).

### What stays with services

A mesh does not know the business. It will not understand whether it is safe to repeat a charge request: the service knows that ([03 · Service communication](../03-communication/overview.en.md)). It will not replace the authorisation "a customer reads only their own orders" ([10 · Security](../10-security/overview.en.md)). It will not pass the trace context from an incoming request to an outgoing one. So idempotency, authorisation and context passing remain in services.

### How to choose between a library and a mesh

| Question | Leans to a library | Leans to a mesh |
|---|---|---|
| number of services | a few | dozens and more |
| number of languages | one or two | many |
| a platform team | none | exists |
| latency requirements | very strict | moderate |
| frequency of policy change | rare | frequent |

### What to consider when adopting

- Measure latency and memory before and after on a real service, not by advertised figures.
- Enable the mesh gradually: first one service or namespace, then the rest.
- Plan for control plane failure: proxies must keep working with the last configuration.
- Prepare a proxy upgrade procedure: it requires restarting pods.
- Prepare diagnostics: the error can be in the application, the proxy, a policy or a certificate.

### A typical sequence

1. Enable metric collection through the proxy (low risk, high value).
2. Enable mTLS in "permissive" mode (accepts both encrypted and plain traffic).
3. Switch to "strict" mode when all services are under the mesh.
4. Add routing, retry and timeout policies.
5. Use weight-based routing for canary releases ([12 · Deployment and releases](../12-deployment/overview.en.md)).

Such a ladder lowers the risk: each step can be stopped and reverted.

## When to use

| Situation | Approach |
|---|---|
| dozens of services in different languages | service mesh |
| one or two languages, few services | a library in code |
| mTLS and a policy for all without code changes | mesh |
| very strict latency | a library or no proxy |
| not suitable: adding a mesh "just in case" | price without benefit |

Comparison of approaches:

| Criterion | A library in code | Sidecar mesh | A gateway at the edge |
|---|---|---|---|
| many languages supported | hard | yes | yes (entry only) |
| centralised policy | no | yes | partly |
| latency and resources | small | higher | on one node |
| operational complexity | low | high | medium |
| service-to-service traffic | yes | yes | no |

The edge gateway is [05 · Gateway and service discovery](../05-gateway-and-discovery/overview.en.md); the platform is [Kubernetes](../../../kubernetes/overview.en.md).

## Try it yourself

1. In the sidecar model set `retries=0`. How many calls end in success?
2. Why does the latency in the price model grow by 3 ms for two services and by 27 ms for ten?
3. What changes in the `push` mechanism if a fifth proxy is added after the broadcast?

<details><summary>Answers</summary>

1. 14 of 20: without retries the service errors reach the client (6 errors); the service receives exactly 20 calls.
2. There is one fewer hop between services than services (1 and 9), and each adds two proxies of 1.5 ms: 3 and 27 ms.
3. It gets the policy only after the next `push` (or on registration): the control plane must hand the policy to newly registered proxies.

</details>

## Common beginner mistakes

- ❌ Introducing a mesh into a system of three services.
- ❌ Stacking retries in code and in the proxy: the load multiplies.
- ❌ Not measuring the proxy's latency and memory.
- ❌ Assuming a mesh replaces authorisation in the service.
- ❌ Not planning for a control plane failure.

## Summary

- A sidecar moves cross-cutting concerns out of code into a proxy beside the service.
- A service mesh = a data plane (proxies) + a control plane (policies).
- A policy is changed centrally, without rebuilding services.
- The price: latency on hops, memory, operational complexity.
- A mesh is justified with many services and languages.

**Next:** how to evolve APIs and events without breaking consumers is in module [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md).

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
