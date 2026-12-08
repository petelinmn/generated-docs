---
title: "03 · Compute: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 03-compute
part: 1
tags: [compute, virtual-machines, app-service, container-apps, autoscaling]
versions: "Azure VMs, App Service, Container Apps, Functions; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 03 · Compute: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Which services exist and what you pay for.

## The spectrum of services

| Service | Unit | You manage | Scaling |
|---|---|---|---|
| Virtual Machines | a machine | the OS and above | manual |
| Virtual Machine Scale Sets | a group of machines | OS and image | automatic |
| App Service | an app in a plan | the application | by plan |
| Container Apps | a container, a revision | the image | rules, down to zero |
| Azure Functions | a function | code | by events |
| AKS | a Kubernetes cluster | manifests and node pools | Kubernetes means |

Scale Sets have two orchestration modes, Uniform and Flexible; the mode is chosen at creation and cannot be changed.

## VM power states and billing

| State | Hardware | Compute billed |
|---|---|---|
| Running | allocated | yes |
| Stopped (shut down from inside or `az vm stop`) | allocated | yes |
| Stopped (deallocated) | released | no |

Disks and networking resources are billed in any state. The CLI itself warns about it:

```console
$ az vm stop --help
    az vm stop : Power off (stop) a running VM.
        The VM will continue to be billed. To avoid this, you can deallocate the VM through "az vm
        deallocate".
```

To save money you need `az vm deallocate`, not a shutdown from the OS.

## The App Service plan

A plan is a set of machines you pay for (except the free tier). All apps and slots in a plan share those machines and scale together. So several small apps in one plan save money, but a hungry app hurts its neighbours. Free and Shared tiers cannot scale out.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [Scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)
- [Kubernetes probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)

## Sources

- [Compute decision tree](https://learn.microsoft.com/en-us/azure/architecture/guide/technology-choices/compute-decision-tree)
- [VM states and billing](https://learn.microsoft.com/en-us/azure/virtual-machines/states-billing)
- [Virtual Machine Scale Sets](https://learn.microsoft.com/en-us/azure/virtual-machine-scale-sets/overview)
- [App Service plans](https://learn.microsoft.com/en-us/azure/app-service/overview-hosting-plans)
- [Deployment slots](https://learn.microsoft.com/en-us/azure/app-service/deploy-staging-slots)
- [Container Apps scaling](https://learn.microsoft.com/en-us/azure/container-apps/scale-app)
- [Azure Functions hosting](https://learn.microsoft.com/en-us/azure/azure-functions/functions-scale)
- [Autoscale best practices](https://learn.microsoft.com/en-us/azure/azure-monitor/autoscale/autoscale-best-practices)
- [Spot VMs](https://learn.microsoft.com/en-us/azure/virtual-machines/spot-vms)
