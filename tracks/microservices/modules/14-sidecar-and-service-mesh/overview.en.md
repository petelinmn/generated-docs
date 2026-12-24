---
title: "Sidecar and service mesh"
lang: en
track: microservices
kind: module
doc: overview
slug: 14-sidecar-and-service-mesh
part: 3
levels: [1, 2, 3, 4]
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Sidecar and service mesh

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Retries, encryption, metrics and routing are needed by every service. Writing them in every service in every language is expensive and leads to divergence. The sidecar pattern moves them into a proxy beside the service, and a service mesh unites such proxies under common control: a policy changes in one place and reaches everyone. The price is extra latency, resources and operational complexity.

## Key ideas

- Cross-cutting concerns (retries, timeouts, mTLS, metrics) are not business logic.
- A sidecar is a separate proxy process beside each service instance.
- The service talks to the proxy and the proxy talks to other proxies; the service code stays simple.
- A service mesh = a data plane (proxies) + a control plane (policies).
- A policy (mTLS, retries, routes) is changed centrally, without rebuilding services.
- The price: latency on every hop, memory for proxies, new complexity.
- A mesh is justified with many services and languages; a small system is fine with a library.

## Minimal example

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

## When to use and when not

- ✅ Dozens of services in different languages: uniform retries, mTLS and metrics without code changes.
- ✅ A centralised security and traffic policy is needed.
- ❌ A small system of a few services: a library is simpler.
- ❌ Strict latency requirements: each hop through a proxy adds time.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | sidecar and the control plane on models, the price of a proxy |
| [2. Advanced](advanced.en.md) | ambassador, proxies without a sidecar (ambient), comparison with a library, routing |
| [3. Expert](expert.en.md) | mesh gotchas, operation, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: migrating from a monolith](../13-migration/overview.en.md)
- Next module: [15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)
- [Resilience](../06-resilience/overview.en.md)
- [Security](../10-security/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Track glossary](../../glossary.en.md)
