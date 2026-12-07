---
title: "01 · Cloud and Azure fundamentals"
lang: en
track: cloud
kind: module
doc: overview
slug: 01-cloud-fundamentals
part: 1
levels: [1, 2, 3, 4]
tags: [cloud, azure, resource-manager, shared-responsibility, availability-zones]
versions: "Azure Resource Manager; Azure CLI 2.90.0; Azure.ResourceManager 1.14.0; .NET 11"
status: draft
updated: 2026-12-04
---

# 01 · Cloud and Azure fundamentals

🌐 [Русский](overview.ru.md) · **English**

> The cloud is compute, storage and networking ordered through an API and paid for by consumption. In Azure everything you create is a resource in a hierarchy, and Azure Resource Manager manages that hierarchy.

## In short

The higher the service model (IaaS → PaaS → SaaS), the less you operate yourself, but data, accounts and access are always yours. The C# examples ran without a subscription: an in-process stub answers instead of Azure, which shows exactly which requests the SDK sends.

## Key ideas

- Hierarchy: management group → subscription → resource group → resource.
- All management goes through Resource Manager — a REST API.
- The control plane and the data plane are different things with different permissions.
- A zone protects against a datacenter failure, not a region failure.
- Tags are not inherited; locks are.

## Minimal example

```console
$ az group create --name learn-demo --location westeurope
$ az group delete --name learn-demo   # deletes everything inside
```

## When to use and when not

| Situation | Choice |
|---|---|
| Full control over the OS | IaaS: virtual machines |
| Run an application, not servers | PaaS or serverless |
| Just use a ready program | SaaS |
| Steady predictable load and strict hardware needs | your own servers may be cheaper |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | service models, hierarchy, regions and zones, CLI |
| [2. Advanced theory](advanced.en.md) | Resource Manager as an API, planes, locks, tags, deployment modes |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 01-cloud-fundamentals level 5` |
| 6. Tests | not created yet — `/learn cloud 01-cloud-fundamentals level 6` |

## Related materials

- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Containers and Docker](../../../docker/modules/01-containers-and-docker/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)
- [Cloud: identity and access](../02-identity-and-access/overview.en.md)
- [Cloud: compute](../03-compute/overview.en.md)
- [Cloud: storage](../04-storage/overview.en.md)
- [Cloud: networking](../05-networking/overview.en.md)
- [Cloud: infrastructure as code](../10-infrastructure-as-code/overview.en.md)
- [Cloud: reliability and disaster recovery](../13-reliability-and-disaster-recovery/overview.en.md)
- [Cloud: cost management](../15-cost-management/overview.en.md)
- [Cloud: multicloud and migration](../17-multicloud-and-migration/overview.en.md)
