---
title: "Canary and blue-green: expert theory"
lang: en
track: kubernetes
kind: recipe
doc: expert
slug: canary-deployment
part: 2
tags: [canary,blue-green,service,deployment,traffic-splitting,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Canary and blue-green: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Strategy comparison

| Strategy | How traffic is split | Resources | Rollback | Verified |
|---|---|---|---|---|
| RollingUpdate | as pods are replaced | +`maxSurge` | `rollout undo` | [a separate recipe](../zero-downtime-deploy/overview.en.md) |
| Recreate | all at once after downtime | 1× | redeploy | not run |
| Replica canary | by pod share | +canary | `scale 0` | yes |
| Blue-green | 100% by switching | 2× | restore the selector | yes |
| Weighted canary (Gateway API, mesh) | exact percentages | +canary | change weights | no |
| Argo Rollouts, Flagger | steps and metric analysis | +canary | automatic | no |

> ⚠️ Check: rows with the status "no" — see the documentation; not run.

## Internals

The EndpointSlice controller puts into slices the addresses of ready pods matching the Service selector. kube-proxy programs rules on the nodes that pick one of those addresses for a **new connection** (in iptables mode — randomly with equal probability). So the traffic share is determined by the number of pods and connections, not by the volume of requests.

> ⚠️ Check: IPVS, nftables and eBPF implementations behave differently; only a kind cluster with default settings was checked here.

## Gotchas

- **A Deployment selector is immutable:** for blue-green you change the Service selector, not the Deployment's.
- **Already open connections do not switch:** after a selector change they keep going to the old pods.
- **A ConfigMap is updated in a pod with a delay** and does not restart it.
- **200 requests are a small sample:** spread in the shares is normal.
- **Labels must differ:** otherwise two ReplicaSets compete for pods.

> ⚠️ Check: the behaviour of long-lived connections during a switch — see the documentation; not checked.

## Trade-offs and alternatives

- **Feature flags:** new behaviour is enabled in code, without a second Deployment.
- **Shadow traffic (mirroring):** the new version gets a copy of requests without answering users.
- **A service mesh:** exact splitting and metrics at the price of complexity.

> ⚠️ Check: mirroring and service meshes — see the documentation; not run.

## Interview questions

<details><summary>1. How to do a canary with no extra tools?</summary>

Two Deployments with a shared label, the Service selects both versions, the share is set by replica counts.

→ [basics](basics.en.md#the-canary)

</details>

<details><summary>2. How does a canary differ from blue-green?</summary>

A canary gives the new version part of the traffic; blue-green switches all traffic at once.

→ [advanced](advanced.en.md#blue-green)

</details>

<details><summary>3. What share does 1 canary get with 4 stable?</summary>

About 20% on average, with spread.

→ [basics](basics.en.md#the-canary)

</details>

<details><summary>4. Why is 1% awkward with replicas?</summary>

About a hundred pods are needed.

→ [advanced](advanced.en.md#limits-of-a-replica-canary)

</details>

<details><summary>5. What does `sessionAffinity: ClientIP` do?</summary>

It ties a client to one pod, so the version share depends on the number of clients.

→ [advanced](advanced.en.md#client-affinity)

</details>

<details><summary>6. Do open connections switch when the selector changes?</summary>

No: the rule picks a pod only for new connections.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>7. Can a Deployment selector be changed?</summary>

No, it is immutable; you change the Service selector.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>8. How to get exact traffic percentages?</summary>

Weights in the Gateway API, an Ingress controller or a service mesh.

→ [advanced](advanced.en.md#exact-traffic-splitting)

</details>

<details><summary>9. How to roll a canary back?</summary>

Scale the canary to 0.

→ [basics](basics.en.md#aborting)

</details>

<details><summary>10. What is needed besides the canary itself?</summary>

Metrics and a success criterion, otherwise there is nothing to check.

→ [advanced](advanced.en.md#common-mistakes)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [20 · GitOps](../../modules/20-gitops/overview.en.md)
- [06 · Services](../../modules/06-services/overview.en.md)

## Sources

- [Kubernetes: Managing workloads](https://kubernetes.io/docs/concepts/workloads/management/)
- [Kubernetes: Virtual IPs and service proxies](https://kubernetes.io/docs/reference/networking/virtual-ips/)
- [Argo Rollouts: Concepts](https://argo-rollouts.readthedocs.io/en/stable/concepts/)
