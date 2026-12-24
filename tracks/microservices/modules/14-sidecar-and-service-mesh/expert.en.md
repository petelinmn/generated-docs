---
title: "Sidecar and service mesh: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 14-sidecar-and-service-mesh
part: 3
tags: [sidecar, service-mesh, ambassador, control-plane, mtls, istio]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Sidecar and service mesh: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

The proxy intercepts traffic at the pod network level: redirection rules (for example iptables) send the service's incoming and outgoing connections into the proxy. The service need not know about the proxy: it opens a connection "directly" and the interception is transparent. The control plane computes the configuration (routes, clusters, certificates) and passes it to the proxies via a dynamic configuration protocol; proxies apply it without a restart.

**mTLS**: the control plane issues each proxy a certificate with the service identity and renews it regularly; proxies terminate TLS, so the application needs no encryption, but the "application to local proxy" segment inside the pod stays unencrypted.

## Reference

| Concept | Meaning |
|---|---|
| data plane | the proxies through which traffic flows |
| control plane | the component that hands out configuration |
| sidecar injection | automatically adding a proxy to a pod |
| north-south / east-west | external traffic / traffic between services |
| xDS | a family of dynamic proxy configuration APIs |
| circuit breaking / outlier detection | disabling sick instances at the proxy level |
| traffic mirroring | a copy of traffic to a new version |
| ambient mesh | a model without a sidecar on every pod |

## Gotchas

### Double retries

A retry in the proxy and in client code multiply: 3 × 3 = 9 attempts. Set the retry policy in one place ([06 · Resilience](../06-resilience/overview.en.md)).

### Retrying non-idempotent operations

The proxy does not know whether it is safe to retry a `POST`. Enable retries for idempotent operations ([03 · Service communication](../03-communication/overview.en.md)).

### Control plane failure

Proxies keep working with the last configuration, but new policies and certificates are not handed out; expired certificates eventually stop communication. Monitoring and a failure plan are needed.

### Latency and the tail

Every hop adds latency, and the distribution tail grows more than the average ([09 · Observability](../09-observability/overview.en.md)). Measure percentiles.

### Debugging complexity

An error can be in the application, the proxy, a policy or a certificate. Observability of the mesh itself and the ability to read proxy logs are needed.

### Upgrades

Versions of the proxy and the control plane must be compatible; a mass sidecar upgrade requires restarting pods.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| libraries | low latency and resources | per-language maintenance, code updates |
| sidecar mesh | a single policy, any language | resources, latency, complexity |
| ambient mesh | fewer resources | a new model, maturity |
| gateway only | simple | no service-to-service policy |

The trade-off: **centralised control versus price and complexity**. A mesh pays off with many services and teams.

## Interview questions

## Service mesh checklist

1. It is clear which cross-cutting concerns move out and why a library is not enough.
2. The extra latency and memory of the proxy are measured.
3. Policies (mTLS, retries, timeouts) are set centrally and versioned.
4. Retries in the proxy and in code do not add up to a storm.
5. The mesh itself is observable and there is a plan for control plane failure.
6. The procedure for upgrading proxies and the mesh is rehearsed.
7. The choice of a mesh is justified by the number of services and languages.

## Interview questions

<details><summary>1. What is a sidecar and why is it needed?</summary>

A separate proxy process beside a service instance that takes over cross-cutting concerns (retries, mTLS, metrics), keeping service code simple and language-independent.

</details>

<details><summary>2. What is a service mesh?</summary>

A layer of proxies beside services (the data plane) and a common control plane that hands out policies; it gives mTLS, retries, routing and telemetry without code changes.

</details>

<details><summary>3. How does the data plane differ from the control plane?</summary>

The data plane is the proxies through which traffic flows; the control plane computes and hands them configuration and certificates.

</details>

<details><summary>4. What is the price of a service mesh?</summary>

Extra latency on every hop, memory and CPU for proxies, operational and upgrade complexity.

</details>

<details><summary>5. When is a mesh not needed?</summary>

In a small system with one or two languages: a library is enough; with very strict latency requirements.

</details>

<details><summary>6. How does a mesh differ from an API gateway?</summary>

A gateway handles external traffic into the system (north-south), a mesh handles traffic between services (east-west); they complement each other.

</details>

<details><summary>7. What are an ambassador and an adapter?</summary>

An ambassador is a client's proxy for outgoing calls; an adapter brings a service interface to the expected one (metrics format, protocol).

</details>

<details><summary>8. How does a mesh provide mTLS?</summary>

The control plane issues each proxy a certificate with the service identity and renews it; proxies terminate TLS between themselves.

</details>

<details><summary>9. Gotcha: what happens with retries in both the proxy and the code?</summary>

They multiply (for example 3 × 3 = 9 attempts) and can cause a storm; set the policy in one place.

</details>

<details><summary>10. Gotcha: does a mesh give tracing "for free"?</summary>

Not entirely: the proxy does not know which incoming request produced an outgoing one, so the application must pass the trace context.

</details>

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
