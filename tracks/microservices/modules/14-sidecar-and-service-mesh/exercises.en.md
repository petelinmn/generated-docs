---
title: "Exercises: Sidecar and service mesh"
lang: en
track: microservices
kind: module
doc: exercises
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Exercises: Sidecar and service mesh

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A proxy with retries

**Task:** Implement a proxy that repeats a call up to 3 times on `ConnectionError`. The service fails on the first two attempts. Print the result and the number of service calls.

**Expected result:**

ok after 3 calls

<details><summary>Hint</summary>

A loop over attempts, catching the exception, a call counter in the service.

</details>

<details><summary>Solution</summary>

```python
class Flaky:
    def __init__(self): self.calls = 0
    def work(self):
        self.calls += 1
        if self.calls <= 2:
            raise ConnectionError("temporary")
        return "ok"

def proxy_call(service, retries=3):
    for attempt in range(retries + 1):
        try:
            return service.work()
        except ConnectionError:
            if attempt == retries:
                raise

svc = Flaky()
print(proxy_call(svc), "after", svc.calls, "calls")
```

```text
ok after 3 calls
```

The service code does not know about retries: the proxy performs them.

</details>

## 2. 🟡 Routing weights

**Task:** Implement a router: 90 % of requests to version v1, 10 % to v2 (every tenth request by a counter). For 100 requests print the number of calls to v2.

**Expected result:**

v2 got 10 of 100

<details><summary>Hint</summary>

A request counter and the remainder of division by 10.

</details>

<details><summary>Solution</summary>

```python
def route(i, v2_every=10):
    return "v2" if i % v2_every == 0 else "v1"

counts = {"v1": 0, "v2": 0}
for i in range(1, 101):
    counts[route(i)] += 1
print(f"v2 got {counts['v2']} of 100")
```

```text
v2 got 10 of 100
```

Weights are set by a routing policy, not by service code; this is how a canary works in a mesh ([12 · Deployment and releases](../12-deployment/overview.en.md)).

</details>

## 3. 🔴 Is a mesh needed

**Task:** A company has 6 services in two languages, one team, and needs mTLS between services. Decide whether a service mesh is needed and justify it.

<details><summary>Hint</summary>

Compare price and benefit.

</details>

<details><summary>Solution</summary>

Most likely **no**: six services and two language ecosystems are supported by libraries; mTLS can be provided by the platform or a library with automatic certificate issuing. A mesh would add latency, memory and operational complexity without enough benefit. Revisit the decision when services and languages become many and policies have to change often for all teams ([10 · Security](../10-security/overview.en.md)).

</details>
