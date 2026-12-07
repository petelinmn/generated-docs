---
title: "03 · Compute"
lang: en
track: cloud
kind: module
doc: overview
slug: 03-compute
part: 1
levels: [1, 2, 3, 4]
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# 03 · Compute

🌐 [Русский](overview.ru.md) · **English**

> Compute in Azure is a spectrum from a virtual machine, where you do everything, to functions, where the platform runs your code on an event.

## In short

The choice depends on how much control you need and how the load varies. What can be reproduced locally — configuration, scaling and shutdown — was run on .NET 11.

## Key ideas

- A stopped VM and a deallocated VM are billed differently.
- Apps in one App Service plan share the same machines.
- Scale out and keep instances stateless.
- A narrow gap between thresholds causes flapping.
- An instance may be stopped at any time: shut down gracefully.

## Minimal example

```console
$ az vm deallocate --resource-group learn --name vm1   # releases the hardware
$ az webapp deployment slot swap --resource-group learn --name shop --slot staging
```

## When to use and when not

| Need | Service |
|---|---|
| Your own OS, special software, drivers | Virtual Machines, Scale Sets |
| A web app or API without managing the OS | App Service |
| Containers with scaling, including to zero | Container Apps |
| Code on events | Azure Functions |
| Full Kubernetes | AKS |
| Batch jobs | Azure Batch, Container Apps jobs |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | compute services and choice, VM states, plans |
| [2. Advanced theory](advanced.en.md) | configuration, slots, autoscaling, graceful shutdown |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 03-compute level 5` |
| 6. Tests | not created yet — `/learn cloud 03-compute level 6` |

## Related materials

- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)
- [Kubernetes probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
- [Cloud: networking](../05-networking/overview.en.md)
- [Cloud: serverless](../08-serverless/overview.en.md)
- [Cloud: containers in Azure](../09-containers/overview.en.md)
- [Cloud: cost management](../15-cost-management/overview.en.md)
