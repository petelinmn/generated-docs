---
title: "Gateway and service discovery: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 05-gateway-and-discovery
part: 1
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Gateway and service discovery: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics level](basics.en.md): a gateway, BFF, registry, balancing.

## Two ways of discovery

| Way | Who looks for the address | Example | Notes |
|---|---|---|---|
| client-side | the client queries the registry and picks an instance itself | a client library, a registry like Consul or Eureka | flexible balancing, but logic in every client |
| server-side | the client calls a balancer that knows the instances | a cloud balancer, a Service in Kubernetes | clients are simple, the balancer is an infrastructure component |

In an orchestrator the second way is used most often: the client calls the service by name and the platform distributes requests. For fine policy (retries, observability, encryption between services) a service mesh (14 · Sidecar and service mesh) is added.

## Health checks

The balancer and registry rely on health checks:

- **liveness**: the process is alive; if the check fails, the instance is restarted;
- **readiness**: the instance is ready to take requests (warmed the cache, connected to the database); if not, it is taken out of rotation but not restarted.

A typical mistake is a check that depends on external systems: the database being unavailable switches off all instances at once and the service "falls" entirely. The readiness check is based on the instance's own state, and external dependencies are handled by call resilience (06 · Resilience).

## Gateway failure

A gateway is a point of failure and a bottleneck, so:

- run several instances behind a balancer;
- keep no state in the gateway (keep sessions outside);
- limit response time and request size;
- allocate separate gateways for different clients: a failure of the web gateway does not stop the mobile app.

## Gateway and service mesh

A gateway manages **north-south** traffic (client → system), a service mesh manages **east-west** traffic (service → service). They complement and do not replace each other: the gateway deals with external clients and their policies, the mesh with encryption, retries and metrics between services.

## A stale address list as a model

A client that balances by itself keeps a copy of the instance list, and for a while after an instance stops it is wrong.

```python
# A cached list of instances goes stale: a retry on another instance hides it.
alive = {"a", "b", "c"}
cache = sorted(alive)
alive.remove("b")                     # "b" stopped, the client does not know yet

def call(n, retry):
    first = cache[n % len(cache)]
    if first in alive:
        return True
    return retry and cache[(n + 1) % len(cache)] in alive

for retry in (False, True):
    failed = sum(not call(n, retry) for n in range(300))
    print(f"stale list, retry={retry}: {failed} of 300 failed")

cache = sorted(alive)                 # the list is refreshed
print("after refresh:", sum(not call(n, False) for n in range(300)), "of 300 failed")
```

Output:

```text
stale list, retry=False: 100 of 300 failed
stale list, retry=True: 0 of 300 failed
after refresh: 0 of 300 failed
```

Without a retry every third request is lost — the share of the stopped instance. One retry on the next address hides the failure completely while that address is alive. Refreshing the list removes the wasted attempts too.

Hence the order of stopping an instance: first tell the registry and start failing the readiness check, wait longer than clients cache the list, and only then exit. A retry is safe only if the request did not reach the service or the operation is idempotent: a refused connection guarantees that, a response timeout does not.

## When to use

| Situation | Approach |
|---|---|
| an external client | a gateway or a BFF |
| calls between services inside a cluster | the platform's discovery (DNS, Service) |
| a uniform policy of retries and encryption between services is needed | a service mesh |
| the readiness check depends on the database | separate liveness and readiness, do not include external dependencies in liveness |
| not suitable: a single gateway instance | run at least two behind a balancer |

## Try it yourself

1. How does liveness differ from readiness and what to do if readiness fails?
2. Why is a liveness check that queries the database dangerous?
3. Why must a gateway not keep sessions in memory?

<details><summary>Answers</summary>

1. Liveness answers "the process is alive" (otherwise restart), readiness "ready to take requests" (otherwise take out of rotation but do not restart).
2. If the database is unavailable, all instances fail the check and are restarted at once: a short failure becomes a full outage of the service.
3. A session in memory ties the client to an instance, breaks scaling and is lost on restart; sessions are kept in an external store.

</details>

## Common mistakes

- ❌ One health check for everything.
- ❌ A gateway with state.
- ❌ Treating a service mesh as a replacement for a gateway.

## Related materials

- [Previous module: data in microservices](../04-data-management/overview.en.md)
- Next module: 06 · Resilience
- Security at the edge: 10 · Security
- [Kubernetes: Service and Ingress](../../../kubernetes/overview.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Microservices.io. API gateway](https://microservices.io/patterns/apigateway.html)
- [Microservices.io. Service registry](https://microservices.io/patterns/service-registry.html)
- [Microsoft. API gateways](https://learn.microsoft.com/azure/architecture/microservices/design/gateway)
- [Newman. Backends for frontends](https://samnewman.io/patterns/architectural/bff/)
